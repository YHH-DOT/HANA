#region DocumentInfomation
/*
 * File			: FindTextEdit
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 코드검색이 가능한 텍스트박스
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

using GMINMES.Models;
using GMINMES.View.Helper;
using GMINMES.Util.Handler;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Util;
using GMINMES.View.Controls;
using DevExpress.Utils.Controls;

namespace GMINMES.View.UserControls
{
    [ToolboxItem(true)]
    public partial class FindTextEdit : XtraUserControl, IXtraResizableControl
    {
        #region IXtraResizableControl Members

        public event EventHandler Changed;

        bool IXtraResizableControl.IsCaptionVisible
        {
            get { return true; }
        }

        Size IXtraResizableControl.MaxSize
        {
            get { return new Size(0, Math.Max(txtCodeNm.Height, txtCodeId.Height)); }
        }

        Size IXtraResizableControl.MinSize
        {
            get { return new Size(0, Math.Max(txtCodeNm.Height, txtCodeId.Height)); }
        }

        #endregion


        #region // Variables //////////////////////////////////////////////////
        public bool mIsEnable = true;
        #region 부가
        private OptionSearType mpOptionSearchType;
        public enum OptionSearType
        {
            None,
            [Description("재고")]
            PrdtInv
        }
        public bool isOptionBoxHidden = true;
        [Browsable(true)]
        public bool OptionBoxHidden
        {
            get { return isOptionBoxHidden; }
            set
            {
                isOptionBoxHidden = value;

                if (!isOptionBoxHidden)
                {
                    this.lblEtcLabel.Text = EnumHandler.GetDescriptionFromEnumValue(mpOptionSearchType);
                    lblEtcLabel.Visible = true;
                    txtEtcValue.Visible = true;
                }
                else
                {
                    if (isOptionBoxHidden || mpOptionSearchType == OptionSearType.None)
                    {
                        //this.Width = 300;
                        lblEtcLabel.Visible = false;
                        txtEtcValue.Visible = false;
                    }
                    else
                    {
                        //this.Width = 400;
                        this.lblEtcLabel.Text = EnumHandler.GetDescriptionFromEnumValue(mpOptionSearchType);
                        lblEtcLabel.Visible = true;
                        txtEtcValue.Visible = true;
                    }
                }
            }
        }

        public OptionSearType mOptionSearchType { get { return mpOptionSearchType; } set { mpOptionSearchType = value; } }
        public Dictionary<string, object> mOptionInputParameter = new Dictionary<string, object>();
        public object mOptionBoxValue { get { return txtEtcValue.EditValue; } set { txtEtcValue.EditValue = value; } }
        #endregion

        private bool mProductsSP = false;
        public Dictionary<string, object> mProductsSPParameter = new Dictionary<string, object>();
        private string mCodeField;
        private string mNameField;
        private object mParameter;		//List<object>
        public string mLoadCodeField = string.Empty;
        public string mLoadNameField = string.Empty;
        private CodeHelpTypeEnum mCodeType;
        private object mReturnValue;    //DataParam
        public int mNameBoxWidth { get { return txtCodeId.Width; } set { txtCodeId.Width = value; } }
        public bool mCodeBoxVisible { set { txtCodeId.Visible = value; } }
        public EditorButtonCollection mCodeNmButtons { get { return txtCodeNm.Properties.Buttons; } }
        public ButtonEditEx mControlCodeNm { get { return txtCodeNm; } }

        /// <summary>
        /// 데이터가 없을 경우 등록창 열기여부(데이터가 없을 경우 반환되는 값이 DataParam 아닌 true)
        /// </summary>
        public bool isRegFormShow = false;
        /// <summary>
        /// 검색 팝업창 검색어 필수 여부
        /// </summary>
        public bool isSearchTextRequire = false;

        #endregion

        #region // Delegate Events ////////////////////////////////////////////
        public delegate void EditValueChangedEventHandler(object value);
        public event EditValueChangedEventHandler EditValueChanged = null;
        public delegate void ButtonClickEventHandler(object sender, ButtonPressedEventArgs e);
        public event ButtonClickEventHandler ButtonClicked = null;
        public event ButtonClickEventHandler DeleteButtonClicked = null;
        public event ButtonClickEventHandler OtherButtonClicked = null;

        #endregion

        #region // Constructor ////////////////////////////////////////////////
        /// <summary>
        /// 생성메서드
        /// </summary>
        public FindTextEdit()
        {
            InitializeComponent();
            Init();

            txtCodeNm.Properties.ButtonClick += txtCodeId_ButtonClick;
            txtCodeNm.KeyDown += txtCodeNm_KeyDown;
            txtCodeNm.EditValueChanged += txtCodeNm_EditValueChanged;
        }

        #endregion

        #region // Init ///////////////////////////////////////////////////////
        /// <summary>
        /// 초기설정
        /// </summary>
        public void Init()
        {
            //this.mParameter = new List<object>();
            //this.mReturnValue = new DataParam();

            if (!isOptionBoxHidden)
            {
                this.lblEtcLabel.Text = EnumHandler.GetDescriptionFromEnumValue(mpOptionSearchType);
                lblEtcLabel.Visible = true;
                txtEtcValue.Visible = true;
            }
            else
            {
                if (isOptionBoxHidden || mpOptionSearchType == OptionSearType.None)
                {
                    //this.Width = 300;
                    lblEtcLabel.Visible = false;
                    txtEtcValue.Visible = false;
                }
                else
                {
                    //this.Width = 400;
                    this.lblEtcLabel.Text = EnumHandler.GetDescriptionFromEnumValue(mpOptionSearchType);
                    lblEtcLabel.Visible = true;
                    txtEtcValue.Visible = true;
                }
            }

            this.mCodeField = "ID";
            this.mNameField = "NM";

            this.txtCodeId.SetEnable(false);
        }

        public void SetInit(CodeHelpTypeEnum codeHelpType)
        {
            Init();
            this.mCodeType = codeHelpType;
        }
        public void SetInit(CodeHelpTypeEnum codeHelpType, List<object> parameter)
        {
            Init();
            this.mCodeType = codeHelpType;
            this.mParameter = parameter;
        }

        /// <summary>
        /// 상품코드검색
        /// </summary>
        /// <param name="codeHelpType">CodeHelpTypeEnum.GetProducts</param>
        /// <param name="findType">검색구분(null:전체(default), S: 매출상품, N: 비매출상품, A: A/S상품)</param>
        /// <param name="dwgpCd">회사코드</param>
        /// <param name="whCd">창고코드</param>
        /// <param name="custCd">거래처코드</param>
        /// <param name="findText">검색어</param>
        /// <param name="eopurYn">단종여부(Y, N(default))</param>
        /// <param name="stockYn">재고여부(Y, N(default))</param>
        /// <param name="purTp">구매유형(V:벤더, M:시장, default(null))</param>
        /// <param name="invTp">재고유형(0:유통, 1:빅딜, 2:A/S, 3:판촉(비매출), default(0+1))</param>
        /// <param name="conTp">재고상태(0:양품(default), 1:불량, 2:리퍼, 3:DOA)</param>
        /// <returns>DataParam 객체</returns>
        public void SetInit(CodeHelpTypeEnum codeHelpType, object findType, object dwgpCd, object whCd, object custCd = null, object findText = null
            , object eopurYn = null, object stockYn = null, object purTp = null, object invTp = null, object conTp = null)
        {
            Init();
            this.mCodeType = codeHelpType;
            mProductsSP = true;
            mProductsSPParameter.Add("findType", findType);
            mProductsSPParameter.Add("dwgpCd", dwgpCd);
            mProductsSPParameter.Add("whCd", whCd);
            mProductsSPParameter.Add("custCd", custCd);
            mProductsSPParameter.Add("findText", findText);
            mProductsSPParameter.Add("eopurYn", eopurYn);
            mProductsSPParameter.Add("stockYn", stockYn);
            mProductsSPParameter.Add("purTp", purTp);
            mProductsSPParameter.Add("invTp", invTp);
            mProductsSPParameter.Add("conTp", conTp);
        }

        public void SetInit(CodeHelpTypeEnum codeHelpType, string codeField, string nameField)
        {
            Init();
            this.mCodeType = codeHelpType;
            this.mCodeField = codeField;
            this.mNameField = nameField;
        }
        public void SetInit(CodeHelpTypeEnum codeHelpType, string codeField, string nameField, List<object> parameter)
        {
            Init();
            this.mCodeType = codeHelpType;
            this.mCodeField = codeField;
            this.mNameField = nameField;
            this.mParameter = parameter;
        }

        public void SetInit(CodeHelpTypeEnum codeHelpType, string codeField, string nameField, string loadCodeField, string loadNameField, List<object> parameter)
        {
            Init();
            this.mCodeType = codeHelpType;
            this.mCodeField = codeField;
            this.mNameField = nameField;
            this.mParameter = parameter;
            this.mLoadCodeField = loadCodeField;
            this.mLoadNameField = loadNameField;
        }

        #endregion

        #region // Events /////////////////////////////////////////////////////

        /// <summary>
        /// 코드ID의 버튼을 클릭한 경우의 이벤트 처리
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void txtCodeId_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Ellipsis)
            {
                if (ButtonClicked != null)
                    ButtonClicked(sender, e);
                else
                    SearchForm();
            }
            else if (e.Button.Kind == ButtonPredefines.Delete)
            {
                txtCodeNm.EditValue = null;
                txtCodeId.EditValue = null;
                txtEtcValue.EditValue = null;

                if (EditValueChanged != null)
                    EditValueChanged(null);

                if (DeleteButtonClicked != null)
                    DeleteButtonClicked(sender, e);
            }
            else
            {
                if (OtherButtonClicked != null)
                    OtherButtonClicked(sender, e);
            }
        }

        /// <summary>
        /// 코드ID 입력란에서 엔터키를 누른 경우의 이벤트 처리
        /// 코드검색을 실행한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void txtCodeNm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtCodeNm.Properties.ReadOnly == false && txtCodeNm.Enabled == true)
                {
                    SearchCode();
                }
            }
        }

        public void txtCodeNm_EditValueChanged(object sender, EventArgs e)
        {
            if (txtCodeNm.EditValue == null || String.IsNullOrEmpty(txtCodeNm.EditValue.ToString()) || String.IsNullOrEmpty(txtCodeNm.Text.Trim()))
            {
                txtCodeId.EditValue = null;
                if (EditValueChanged != null)
                    EditValueChanged(null);
            }
            else
            {
                txtEtcValue.Text = "";
                txtEtcValue.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;

                if (mOptionSearchType == OptionSearType.PrdtInv)
                {
                    txtEtcValue.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

                    DataParam param = new DataParam();
                    param.Add("PRDT_CD", txtCodeId.Text.Trim());
                    DataTable dtInv = ServerProcRequestToDataTable("USP_SELECT_INV_MST_DATA1", param, 0);

                    if (dtInv.Rows.Count > 0)
                    {
                        string expression = null;
                        if (mOptionInputParameter.ContainsKey("WH_CD"))
                        {
                            expression = string.Format("WH_CD = '{0}'", mOptionInputParameter["WH_CD"].ToString());
                        }
                        txtEtcValue.Text = dtInv.Compute("SUM(INV_UCAN_QTY)", expression).GetNullToZero().ToString("N0");
                    }
                    else
                    {
                        txtEtcValue.Text = "0";
                    }

                }
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            txtCodeNm.Focus();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            //this.Height = txtCodeId.Height;
        }
        #endregion

        #region // Extended Properties ////////////////////////////////////////

        /// <summary>
        /// 코드ID
        /// </summary>
        [Browsable(false)]
        public object CodeId
        {
            get { return txtCodeId.EditValue; }
            set { txtCodeId.EditValue = value; }
        }

        /// <summary>
        /// 코드명
        /// </summary>
        [Browsable(false)]
        public object CodeName
        {
            get { return txtCodeNm.EditValue; }
            set { txtCodeNm.EditValue = value; }
        }

        /// <summary>
        /// 상위코드(그룹코드)
        /// </summary>
        [Browsable(false)]
        public object Parameter
        {
            get { return this.mParameter; }
            set { this.mParameter = value; }
        }

        /// <summary>
        /// 코드검색유형
        /// CodeHelpTypeEnum 참조
        /// </summary>
        [Browsable(false)]
        public CodeHelpTypeEnum CodeType
        {
            get { return this.mCodeType; }
            set { this.mCodeType = value; }
        }

        /// <summary>
        /// 코드필드명
        /// </summary>
        [Browsable(false)]
        public string CodeField
        {
            get { return this.mCodeField; }
            set { this.mCodeField = value; }
        }

        /// <summary>
        /// 명칭필드명
        /// </summary>
        [Browsable(false)]
        public string NameField
        {
            get { return this.mNameField; }
            set { this.mNameField = value; }
        }
        [Browsable(false)]
        public object ReturnValue
        {
            get { return this.mReturnValue; }
            set { this.mReturnValue = value; }
        }
        [Browsable(false)]
        public object EditValue
        {
            get { return this.txtCodeId.EditValue; }
            set { this.txtCodeId.EditValue = value; }
        }

        #endregion

        #region // Extended Methods ///////////////////////////////////////////

        public void SetEnable(bool bEnable = false, Color? backColor = null)
        {
            mIsEnable = bEnable;
            txtCodeNm.SetEnable(bEnable, backColor);
        }

        public void Clear()
        {
            txtCodeNm.EditValue = null;
            txtCodeId.EditValue = null;
        }

        private void SearchCode()
        {
            try
            {
                if (this.mCodeType == CodeHelpTypeEnum.GetProducts && mProductsSP)
                {
                    if (txtCodeNm.EditValue == null || String.IsNullOrEmpty(txtCodeNm.Text))
                    {
                        SearchForm();
                        return;
                    }

                    using (CodeHelpPrdtFindForm findForm = new CodeHelpPrdtFindForm())
                    {
                        findForm.ParamData = new DataParam()
                        {
                            {"FIND_TYPE", mProductsSPParameter["findType"]},
                            {"DWGP_CD", mProductsSPParameter["dwgpCd"]},
                            {"WH_CD", mProductsSPParameter["whCd"]},
                            {"CUST_CD", mProductsSPParameter["custCd"]},
                            {"FIND_TEXT", txtCodeNm.Text},
                            {"EOPUR_YN", mProductsSPParameter["eopurYn"]},
                            {"STOCK_YN", mProductsSPParameter["stockYn"]},
                            {"PUR_TP", mProductsSPParameter["purTp"]},
                            {"INV_TP", mProductsSPParameter["invTp"]},
                            {"CON_TP", mProductsSPParameter["conTp"]}
                        };
                        if (findForm.ShowDialog() == DialogResult.OK)
                        {
                            this.mReturnValue = findForm.ReturnData;
                            txtCodeId.EditValue = ((DataParam)this.mReturnValue).GetValue("PRDT_CD");
                            txtCodeNm.EditValue = ((DataParam)this.mReturnValue).GetValue("PRDT_NM");

                            if (this.EditValueChanged != null)
                                this.EditValueChanged(this.mReturnValue);

                        }
                    }
                }
                else
                {
                    if (txtCodeNm.EditValue == null || String.IsNullOrEmpty(txtCodeNm.Text))
                    {
                        SearchForm();
                        return;
                    }


                    List<object> paramList = GetParameters((List<object>)this.Parameter);
                    if (paramList == null) paramList = new List<object>();

                    //검색어 추가
                    if (paramList.Count == 0)
                        paramList.Add(txtCodeNm.EditValue);
                    else
                        paramList[paramList.Count - 1] = txtCodeNm.EditValue;

                    //서버에 데이터 요청
                    object data = CodeHelp.FindData(this.mCodeType, paramList, isRegFormShow, isSearchTextRequire);
                    if (data != null)
                    {
                        if (data.GetType() == typeof(bool))
                        {
                            this.mReturnValue = data;

                            if (this.EditValueChanged != null)
                                this.EditValueChanged(this.mReturnValue);
                        }
                        else
                        {

                            this.mReturnValue = data;
                            txtCodeId.EditValue = ((DataParam)this.mReturnValue).GetValue(this.mCodeField);
                            txtCodeNm.EditValue = ((DataParam)this.mReturnValue).GetValue(this.mNameField);

                            if (this.EditValueChanged != null)
                                this.EditValueChanged(this.mReturnValue);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        private void SearchForm()
        {
            if (this.mCodeType == CodeHelpTypeEnum.GetProducts && mProductsSP)
            {
                using (CodeHelpPrdtFindForm findForm = new CodeHelpPrdtFindForm())
                {
                    findForm.ParamData = new DataParam()
                    {
                        {"FIND_TYPE", mProductsSPParameter["findType"]},
                        {"DWGP_CD", mProductsSPParameter["dwgpCd"]},
                        {"WH_CD", mProductsSPParameter["whCd"]},
                        {"CUST_CD", mProductsSPParameter["custCd"]},
                        {"FIND_TEXT", mProductsSPParameter["findText"]},
                        {"EOPUR_YN", mProductsSPParameter["eopurYn"]},
                        {"STOCK_YN", mProductsSPParameter["stockYn"]},
                        {"PUR_TP", mProductsSPParameter["purTp"]},
                        {"INV_TP", mProductsSPParameter["invTp"]},
                        {"CON_TP", mProductsSPParameter["conTp"]}
                    };
                    if (findForm.ShowDialog() == DialogResult.OK)
                    {
                        this.mReturnValue = findForm.ReturnData;
                        txtCodeId.EditValue = ((DataParam)this.mReturnValue).GetValue("PRDT_CD");
                        txtCodeNm.EditValue = ((DataParam)this.mReturnValue).GetValue("PRDT_NM");

                        if (this.EditValueChanged != null)
                            this.EditValueChanged(this.mReturnValue);

                    }
                }
            }
            else
            {
                if (mOptionSearchType == OptionSearType.PrdtInv && !mOptionInputParameter.ContainsKey("WH_CD"))
                {
                    MsgBox.Show(GMINMES.Util.Resources.MessageResource.창고를선택하여주십시오);
                    return;
                }

                List<object> paramList = GetParameters((List<object>)this.Parameter);
                if (paramList == null) paramList = new List<object>();

                //검색어 추가
                if (paramList.Count == 0)
                    paramList.Add(txtCodeNm.EditValue);
                else
                    paramList[paramList.Count - 1] = txtCodeNm.EditValue;

                //object data = CodeHelp.FindData(this.mCodeType, paramList);
                //if (data != null)
                //{
                //	this.mReturnValue = data;
                //	txtCodeId.EditValue = ((DataParam)this.mReturnValue).GetValue(this.mCodeField);
                //	txtCodeNm.EditValue = ((DataParam)this.mReturnValue).GetValue(this.mNameField);

                //	if (this.EditValueChanged != null)
                //		this.EditValueChanged(this.mReturnValue);
                //}

                object data = CodeHelp.FindData(this.mCodeType, paramList, isRegFormShow, isSearchTextRequire);
                if (data != null)
                {
                    if (data.GetType() == typeof(bool))
                    {
                        this.mReturnValue = data;

                        if (this.EditValueChanged != null)
                            this.EditValueChanged(this.mReturnValue);
                    }
                    else
                    {

                        this.mReturnValue = data;
                        txtCodeId.EditValue = ((DataParam)this.mReturnValue).GetValue(this.mCodeField);
                        txtCodeNm.EditValue = ((DataParam)this.mReturnValue).GetValue(this.mNameField);

                        if (this.EditValueChanged != null)
                            this.EditValueChanged(this.mReturnValue);
                    }
                }
            }

        }

        public Font GetFontCodeText()
        {
            return txtCodeId.Font;
        }
        public void SetFontCodeText(Font value)
        {
            txtCodeId.Font = value;
        }
        public Font GetFontNameText()
        {
            return txtCodeNm.Font;
        }
        public void SetFontNameText(Font value)
        {
            txtCodeNm.Font = value;
        }

        /// <summary>
        /// 코드헬프 데이터 중 지정한 열의 데이터를 기본값으로 설정한다.
        /// </summary>
        /// <param name="codeHelpType">코드헬프타입</param>
        /// <param name="codeField">코드 컬럼명</param>
        /// <param name="nameField">이름 컬럼명</param>
        /// <param name="parameter">코드헬프 파라미터</param>
        /// <param name="index">인덱스</param>
        public void SetDefaultInit(CodeHelpTypeEnum codeHelpType, string codeField, string nameField, List<object> parameter, int index = 0)
        {
            DataTable dt = CodeHelp.FindList(codeHelpType, parameter);
            
            if (dt.Rows.Count >= index)
            {
                txtCodeId.Text = dt.Rows[index][codeField].ToString();
                txtCodeNm.Text = dt.Rows[index][nameField].ToString();
            }
            else
            {
                txtCodeId.Text = dt.Rows[0][codeField].ToString();
                txtCodeNm.Text = dt.Rows[0][nameField].ToString();
            }
        }

        protected virtual DataTable ServerProcRequestToDataTable(string spName, DataParam param, int tableIndex = 0)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.Param = param;

                DataResult result = (new ProcHttpClient()).Execute(req);

                return result.GetData(tableIndex);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
            }
        }

        private List<object> GetParameters(List<object> param)
        {
            if (param == null || param.Count == 0)
            {
                return null;
            }
            else
            {
                List<object> returnParams = new List<object>();
                for (int i = 0; i < param.Count; i++)
                {
                    if (param[i] == null || param[i] == DBNull.Value)
                    {
                        returnParams.Add(null);
                    }
                    else if (param[i].GetType() == typeof(ButtonEditEx))
                    {
                        returnParams.Add(((ButtonEditEx)param[i]).EditValue);
                    }
                    else if (param[i].GetType() == typeof(DateEditEx))
                    {
                        returnParams.Add(((DateEditEx)param[i]).EditValueChar8);
                    }
                    else if (param[i].GetType() == typeof(LookUpEditEx))
                    {
                        returnParams.Add(((LookUpEditEx)param[i]).EditValue);
                    }
                    else if (param[i].GetType() == typeof(MemoEditEx))
                    {
                        returnParams.Add(((MemoEditEx)param[i]).EditValue);
                    }
                    else if (param[i].GetType() == typeof(SearchLookUpEditEx))
                    {
                        returnParams.Add(((SearchLookUpEditEx)param[i]).EditValue);
                    }
                    else if (param[i].GetType() == typeof(SpinEditEx))
                    {
                        returnParams.Add(((SpinEditEx)param[i]).EditValue);
                    }
                    else if (param[i].GetType() == typeof(TextEditEx))
                    {
                        returnParams.Add(((TextEditEx)param[i]).EditValue);
                    }
                    else if (param[i].GetType() == typeof(TreeListLookUpEditEx))
                    {
                        returnParams.Add(((TreeListLookUpEditEx)param[i]).EditValue);
                    }
                    else if (param[i].GetType() == typeof(FindTextEdit))
                    {
                        returnParams.Add(((FindTextEdit)param[i]).EditValue);
                    }
                    else
                    {
                        returnParams.Add(param[i]);
                    }
                }
                return returnParams;
            }
        }
        #endregion

    }
}
