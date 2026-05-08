#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : SM310110L10
// Description  : 수주등록
// Create By    : 2016.11.07 Kang Sang Kyu
//
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;
using System.Globalization;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid;
using DevExpress.XtraBars;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.View.Controls;
using GMINMES.View.ZipCode;
using GMINMES.View.Handler;
using GMINMES.View.GridControls;
using GMINMES.Util;
using GMINMES.View.PD;

#endregion

namespace GMINMES.View.SM
{
    public partial class SM310110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public SM310110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += delegate (object sender, EventArgs e)
            {
                //TODO : Young 다른 페이지에서 폼을 부를 때, 모든 Edit Enable
                if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.SM.SM410110L10"))
                {
                    controls.CallMethod("SetEnable");
                    //사용할 Edit 혹은 Grid만 able해준다.
                    editListView.MainGrid.SetEditable("REQ_TM_CLS");
                }

                lupRordCls.Focus();
            };
            editListView.ActAddClicked += editListView_ActAddClicked;
            editListView.ActDeleteClicked += editListView_ActDeleteClicked;
            editListView.ActLinkClicked += editListView_ActLinkClicked;
            btn_PosiSearch.Click += btn_PosiSearch_Click;
            lupRordCls.EditValueChanged += lupRordCls_EditValueChanged;
        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            if (this.MainParent.Contains("SM310150L10"))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Confirm = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Export = false,
                    Preview = false,
                    Print = false,
                    Cancel = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Delete = false,
                    New = false

                });
            }
            else if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.SM.SM410110L10"))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    New = false,
                    Save = true,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Cancel = false,
                    Delete = false,
                    Confirm = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Copy = false,
                    Refresh = false,
                    Export = true,
                    Print = true,
                    Preview = true
                });
            }
            else
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Confirm = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Cancel = false,
                    Export = true,
                    Print = true,
                    Preview = false
                });
            }

        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            // 필수항목

            lcItemRordDt.Tag = true;
            lcItemRordCls.Tag = true;
            lcItemRordOrgNo.Tag = true;
            lcItemRordEmpNo.Tag = true;
            lcItemRordVendNo.Tag = true;
            lcItemSmReqDt.Tag = true;

            //레이블 명칭 설정
            SetFieldNames();
            lcItemReqTmCls.Text = DomainResourceHandler.GetFieldName("REQ_TMCLS");

            txtRordNo.SetEnable();
            txtDataRegnt.SetEnable();
            txtDataRegdt.SetEnable();
            spnRordVendSq.SetEnable();
            spnAmt.SetEnable();
            spnTot.SetEnable();
            txtVendTpy.SetEnable(false);


            txtRordEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", "RORD_EMP_NO", "RORD_EMP_NO_NM", new List<object> { GlobalVar.CorpCd, txtRordEmpNo.CodeName });
            txtRordEmpNo.EditValueChanged += (object value) =>
             {
                 DataParam param = value as DataParam;
                 if (param != null)
                 {
                     txtRordEmpNo.CodeId = param["EMP_NO"].ToString();
                     txtRordEmpNo.CodeName = param["EMP_NAME"].ToString();
                     txtRordOrgNo.CodeId = param["ORG_NO"].ToString();
                     txtRordOrgNo.CodeName = param["ORG_NM"].ToString();
                 }
             };
            txtRordEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
             {
                 txtRordEmpNo.CodeId = "";
                 txtRordEmpNo.CodeName = "";
                 txtRordOrgNo.CodeId = "";
                 txtRordOrgNo.CodeName = "";
             };
            txtRordOrgNo.txtCodeNm.Properties.Buttons.Clear();
            txtRordOrgNo.txtCodeNm.SetEnable(false);
            txtRordOrgNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "ORG_NO", "ORG_NM", "RORD_ORG_NO", "RORD_ORG_NO_NM", new List<object> { GlobalVar.CorpCd, txtRordEmpNo.CodeName });

            txtRordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv5, "VEND_NO", "VEND_NM", "RORD_VEND_NO", "RORD_VEND_NO_NM", new List<object> { GlobalVar.CorpCd, txtRordVendNo.CodeName });
            txtRordVendNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    spnRordVendSq.EditValue = param["CD_VEND_SQ"].GetNullToZero();
                    txtVendRepr.EditValue = param["DSALE_CLS_NM"].GetNullToEmpty();
                    lupRegnCls.EditValue = param["REGN_CLS"].GetNullToEmpty();
                    ConfirmVenderStat(param["VEND_STA"].GetNullToZero());
                    txtVendTpy.EditValue = param["VEND_TPY_NM"].GetNullToEmpty();
                }
            };

            spnTot.SetFormat("n0");
            spnVat.SetFormat("n0");
            spnAmt.SetFormat("n0");
            spnRordVendSq.SetFormat("n0");

            spnAmt.Properties.Buttons.Clear();
            spnTot.Properties.Buttons.Clear();
            spnVat.Properties.Buttons.Clear();
            spnVat.Properties.Buttons.Clear();
            spnRordVendSq.Properties.Buttons.Clear();

            spnAmt.EditValueChanged += (object sender, EventArgs e) =>
             {
                 spnVat.EditValue = spnAmt.EditValue.GetIntNullToZero() * 0.1;
                 spnTot.EditValue = spnAmt.EditValue.GetIntNullToZero() + spnVat.EditValue.GetIntNullToZero();
             };
            spnVat.EditValueChanged += (object sender, EventArgs e) =>
            {
                spnTot.EditValue = spnAmt.EditValue.GetIntNullToZero() + spnVat.EditValue.GetIntNullToZero();
            };

            if (this.MainParent.Contains("SM310150L10"))
            {
                controls.CallMethod("SetEnable");
            }


        }



        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                editListView.MainGrid.Init();
                editListView.MainGrid.AddColumn("RORD_NO", "수주번호", false);
                editListView.MainGrid.AddColumn("RORD_SQ", "수주순번", false);
                editListView.MainGrid.AddColumn("CAU_RORD_NO", "원인수주번호", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("CAU_RORD_SQ", "순번");
                editListView.MainGrid.AddColumn("PROV_CLS", "사급구분", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("ITEM_NM", "품목명");
                editListView.MainGrid.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("ITEM_RV", "품목리비전",false);
                editListView.MainGrid.AddColumn("TEAM_CLS", "사업부", false);
                editListView.MainGrid.AddColumn("ITEM_SIZE", "규격");
                editListView.MainGrid.AddColumn("SUB_SIZE", "하위규격");
                editListView.MainGrid.AddColumn("ITEM2_CLS_NM", "중분류");
                editListView.MainGrid.AddColumn("ITEM3_CLS_NM", "소분류");
                editListView.MainGrid.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                editListView.MainGrid.AddColumn("UNIT_CD", "단위코드", false);
                editListView.MainGrid.AddColumn("UNIT_NM", "단위");
                editListView.MainGrid.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0");
                editListView.MainGrid.AddColumn("HVAT", "부가세", HorzAlignment.Far, FormatType.Numeric, "n0");
                editListView.MainGrid.AddColumn("HTOT", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");
                editListView.MainGrid.AddColumn("REQ_DT", "납품요구일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editListView.MainGrid.AddColumn("REQ_TM_CLS", "납품시간", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("REMK", "비고");
                editListView.MainGrid.AddColumn("ISEDIT", "버튼구분", false);
                editListView.MainGrid.AddColumn("BUTTON", "BOM등록", false);
                editListView.MainGrid.AddColumn("BOM_CD", "BOM코드", false);
                editListView.MainGrid.AddColumn("BOM_RV", "BOM리비전", false);

                editListView.MainGrid.SetRepositoryItemSpinEdit("QTY", "n2", null, true);
                editListView.MainGrid.SetRepositoryItemSpinEdit("UPR", "n0", null, true);
                editListView.MainGrid.SetRepositoryItemSpinEdit("AMT", "n0", null, true);
                editListView.MainGrid.SetRepositoryItemSpinEdit("HVAT", "n0", null, true);
                editListView.MainGrid.SetRepositoryItemSpinEdit("HTOT", "n0", null, true);

                editListView.MainGrid.SetEditable(false, "REQ_DT");


                //BOM 등록 버튼
                editListView.MainGrid.SetRepositoryItemButtonEdit("BUTTON", true, "BOM등록", DevExpress.Images.ImageResourceCache.Default.GetImage("images/business%20objects/boreport_16x16.png"));
                editListView.MainGrid.SetEditable("BUTTON");

                //그리드 컬럼내 버튼 이벤트
                ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;


                //납품시간
                editListView.MainGrid.SetRepositoryItemLookUpEdit("REQ_TM_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "SM1080", GlobalVar.CorpCd, editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "REQ_TM_CLS") });

                //사급구분
                editListView.MainGrid.SetRepositoryItemLookUpEdit("PROV_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD1090", GlobalVar.CorpCd, editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PROV_CLS") });

                //MST 합계금액계산
                editListView.MainGrid.CellValueChanged += (object sender, CellValueChangedEventArgs e) =>
                {
                    try
                    {  //금액 = sum(단가*수량)
                        spnAmt.EditValue = editListView.MainGrid.DataTable.AsEnumerable().Sum(row => row["UPR"].GetDecimalNullToZero() * row["QTY"].GetDecimalNullToZero());

                        int rowHandle = editListView.MainGrid.FocusedRowHandle;

                        decimal upr = editListView.MainGrid.DataTable.Rows[rowHandle]["UPR"].GetDecimalNullToZero(); //단가
                        decimal qty = editListView.MainGrid.DataTable.Rows[rowHandle]["QTY"].GetDecimalNullToZero(); //수량
                        decimal amt = Math.Round(upr * qty,1); //금액 = 단가*수량
                        decimal hvat = (amt * Convert.ToDecimal(0.1)); //부가세 = 금액 * 0.1
                        decimal htot = amt + hvat; // 합계 = 금액 + 부가세
                        string VendTpy = txtVendTpy.EditValue.GetNullToEmpty();

                        //if (upr != 0)
                        //{
                        //    editListView.MainGrid.DataTable.Rows[rowHandle]["AMT"] = amt;
                        //    editListView.MainGrid.DataTable.Rows[rowHandle]["HVAT"] = hvat;
                        //    editListView.MainGrid.DataTable.Rows[rowHandle]["HTOT"] = htot;
                        //}
                        
                        //수주에서 거래처 과세구분에 따라 부가세를 판단하려고했지만 어차피 수불에서 부가세를 넣지 않기때문에 삭제함 2020.12.29
                        //하나푸드에서 수주내릴 때 혼란스럽다고 하셔서 수주에서만 부가세 없게 보이기 2021.02.23

                        if (VendTpy == "과세" && upr != 0)
                        {
                            editListView.MainGrid.DataTable.Rows[rowHandle]["AMT"] = amt; // 금액
                            editListView.MainGrid.DataTable.Rows[rowHandle]["HVAT"] = hvat; // 부가세
                            editListView.MainGrid.DataTable.Rows[rowHandle]["HTOT"] = htot; // 합계
                        }

                       else if (VendTpy == "면세" || VendTpy == "영세" && upr != 0)
                        {
                            editListView.MainGrid.DataTable.Rows[rowHandle]["AMT"] = amt; // 금액
                            editListView.MainGrid.DataTable.Rows[rowHandle]["HVAT"] = 0; // 부가세
                            editListView.MainGrid.DataTable.Rows[rowHandle]["HTOT"] = amt; // 합계(부가세가 0이므로 금액이 곧 합계)
                        }

                        else
                        {
                            if (e.Column.FieldName.Equals("UPR"))
                            {
                                editListView.MainGrid.DataTable.Rows[rowHandle]["AMT"] = 0;
                                editListView.MainGrid.DataTable.Rows[rowHandle]["HVAT"] = 0;
                                editListView.MainGrid.DataTable.Rows[rowHandle]["HTOT"] = 0;
                            }
                            else
                            {
                                amt = editListView.MainGrid.DataTable.Rows[rowHandle]["AMT"].GetIntNullToZero();
                                hvat = (amt * Convert.ToDecimal(0.1));
                                htot = amt + hvat;

                                editListView.MainGrid.DataTable.Rows[rowHandle]["HVAT"] = hvat;
                                editListView.MainGrid.DataTable.Rows[rowHandle]["HTOT"] = htot;
                            }
                        }


                    }
                    catch (Exception ex)
                    {
                        ShowErrBox(ex);
                    }
                };

                //제품코드
                editListView.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                editListView.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExItem_KeyDown;
                editListView.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExItem_EditValueChanged;
                ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExItem_ButtonClick;

                //원인수주번호
                editListView.MainGrid.SetRepositoryItem("CAU_RORD_NO", new RepositoryItemButtonEdit());
                editListView.MainGrid.Columns["CAU_RORD_NO"].ColumnEdit.KeyDown += gridExRord_KeyDown;
                editListView.MainGrid.Columns["CAU_RORD_NO"].ColumnEdit.EditValueChanged += gridExRord_EditValueChanged;
                ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["CAU_RORD_NO"].ColumnEdit).ButtonClick += gridExRord_ButtonClick;
                
                //단위
                editListView.MainGrid.SetRepositoryItem("UNIT_NM", new RepositoryItemButtonEdit());
                editListView.MainGrid.Columns["UNIT_NM"].ColumnEdit.KeyDown += gridExUnit_KeyDown;
                editListView.MainGrid.Columns["UNIT_NM"].ColumnEdit.EditValueChanged += gridExUnit_EditValueChanged;
                ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["UNIT_NM"].ColumnEdit).ButtonClick += gridExUnit_ButtonClick;

                editListView.MainGrid.Editable = true;
                editListView.ButtonLinkVisible = false;
                editListView.ButtonDeleteVisible = true;
                editListView.ButtonAddVisible = true;
                editListView.ButtonUnlinkVisible = false;
                editListView.ButtonExportVisible = false;
                if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.SM.SM410110L10"))
                {

                }
                else
                {
                    editListView.MainGrid.SetEditable(new List<string>
                    {
                         "ITEM_NM",  "REQ_TM_CLS"
                        , "REMK", "QTY", "UPR", "PROV_CLS"
                        , "AMT", "HVAT", "HTOT"
                        , "UNIT_NM"
                    });
                }


                editListView.MainGrid.SetWidth("ITEM_SIZE", 180);
                editListView.MainGrid.SetWidth("SUB_SIZE", 180);
                editListView.MainGrid.SetWidth("ITEM_NM", 160);
                editListView.MainGrid.SetWidth("ITEM_CD", 120);
                editListView.MainGrid.SetWidth("QTY", 80);
                editListView.MainGrid.SetWidth("UPR", 80);
                editListView.MainGrid.SetWidth("AMT", 120);
                editListView.MainGrid.SetWidth("HVAT", 100);
                editListView.MainGrid.SetWidth("HTOT", 120);
                editListView.MainGrid.SetWidth("REQ_DT", 120);
                editListView.MainGrid.SetWidth("REMK", 130);
                editListView.MainGrid.SetWidth("CAU_RORD_NO", 130);
                editListView.MainGrid.EmptyDataTableBinding(true);
                //editListView.MainGrid.SetEnable


                //editListView.MainGrid.DataTable.Columns["AMT"].Expression = "UPR * QTY";
                //editListView.MainGrid.DataTable.Columns["HVAT"].Expression = "Convert((AMT) / 10, 'System.Int32') - IIF(Convert((AMT), 'System.Int32') % 10 > 4, 1, 0)";
                //editListView.MainGrid.DataTable.Columns["HTOT"].Expression = "AMT+HVAT";

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //수주구분
                lupRordCls.SetDefault();
                lupRordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1010", GlobalVar.CorpCd);

                //지역구분
                lupRegnCls.SetDefault();
                lupRegnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1050", GlobalVar.CorpCd);

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            controls.CallMethod("Clear");
            rdoEordCls.EditValue = "N";
            rdoReqTmCls.EditValue = "10";
            lupRordCls.EditValue = "10";
            //피엔씨는 지역구분 입력 안함 00, 미지정으로 지정
            lupRegnCls.EditValue = "00";
            dteRordDt.DateTime = DateTime.Now;
            dteReqDt.DateTime = DateTime.Now.AddDays(+1);

            txtRordEmpNo.CodeId = GlobalVar.EmpNo;
            txtRordEmpNo.CodeName = GlobalVar.EmpNm;

            txtRordOrgNo.CodeId = GlobalVar.OrgNo;
            txtRordOrgNo.CodeName = GlobalVar.OrgNm;

            editListView.MainGrid.DataSource = null;
            editListView.MainGrid.EmptyDataTableBinding();

            editListView.SetToolbarVisible(true);
            editListView.ButtonAddVisible = true;
            editListView.ButtonAddEnabled = true;
            editListView.ButtonDeleteVisible = true;
            editListView.ButtonDeleteEnabled = true;
            editListView.SetEnable(true);

            this.EditMode = Enums.EditModeEnum.New;
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                DataInit();
                return;
            }


            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_RORD_NO", param.ToString());

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM310110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        string EordCls = null;

                        dr.lcGroupBind(lc);
                        EordCls = dr["EORD_CLS"].GetNullToEmpty();

                        if (EordCls == "Y")
                        {
                            rdoEordCls.EditValue = "Y";
                        }
                        else
                        {
                            rdoEordCls.EditValue = "N";
                        }

                        if (!string.IsNullOrEmpty(txtRordNo.Text))
                        {
                            this.EditMode = EditModeEnum.Modify;

                            txtRordNo.ReadOnly = true;
                            dteRordDt.ReadOnly = true;
                            lupRordCls.ReadOnly = true;
                            rdoEordCls.SetEnable(false);
                            txtRordVendNo.SetEnable(false);
                            txtVendRepr.ReadOnly = true;
                            txtRordEmpNo.SetEnable(false);
                            txtRordOrgNo.SetEnable(false);
                            txtRcvRepr.SetEnable(false);
                            memReqPosi.ReadOnly = true;
                            rdoReqTmCls.SetEnable(false);
                            dteReqDt.SetEnable(false);
                            memRemk.SetEnable(false);

                            editListView.ButtonAddVisible = false;
                            editListView.ButtonDeleteVisible = false;

                        }
                        ListView_Load(param.ToString());
                    }
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        void ListView_Load(string RordNo)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("RORD_NO", RordNo);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM310110E10_A20 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    editListView.DataSource = res.GetData(0).GetDataTableColumnConvert("REQ_DT", typeof(DateTime));

                    editListView.BestFitColumns();

                    string RegTmCls = null;
                    RegTmCls = editListView.MainGrid.GetValue(0, "REQ_TM_CLS").GetNullToEmpty();
                    if (RegTmCls == "10")
                    {
                        rdoReqTmCls.EditValue = "10";
                    }
                    else
                    {
                        rdoReqTmCls.EditValue = "50";
                    }
                    //editListView.MainGrid.DataTable.Columns["AMT"].Expression = "UPR * QTY";
                    //editListView.MainGrid.DataTable.Columns["HVAT"].Expression = "Convert((AMT) / 10, 'System.Int32') - IIF(Convert((AMT), 'System.Int32') % 10 > 4, 1, 0)";
                    //editListView.MainGrid.DataTable.Columns["HTOT"].Expression = "AMT+HVAT";
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.UpdateCurrentRow();
            if (DataValidate(lc) == false) return;
            if (editListViewtDataValidate() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_DEL_YN", "N");
                DataTable dtDtl = editListView.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();

                sendValue.USP_SM310110E10_A10 = new object[] { dtMst, "V_RORD_NO" };
                sendValue.USP_SM310110E10_A20 = dtDtl;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion


        #region DataDelete
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "D10");

                sendValue.USP_SM310110E10_A10 = dtMst;

                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion

        #region // 납품장소, 받는분정보 검색 //
        void btn_PosiSearch_Click(object sender, EventArgs e)
        {
            if (txtRordVendNo.EditValue.GetNullToEmpty() == "")
            {
                MsgBox.Show("수주업체코드를 선택해주세요.");
                return;
            }
            else
            {
                PosiDataFind();
            }
        }

        void PosiDataFind()
        {
            SM310110E20 form = new SM310110E20();
            form.rordVendNo = txtRordVendNo.EditValue.GetNullToEmpty();
            form.rordVendNm = txtRordVendNo.CodeName.GetNullToEmpty();
            form.SetOpenFormSub(this, true, EditModeEnum.List, txtRordVendNo.EditValue.GetNullToEmpty());
            form.ShowDialog();

            if (form.DialogResult == DialogResult.OK)
            {

                DataRowView drv = form.returnValue as DataRowView;

                txtRcvRepr.EditValue = drv["RCV_REPR"].GetNullToEmpty();
                memReqPosi.EditValue = drv["REQ_POSI"].GetNullToEmpty();
            }
        }
        #endregion

        #region
        //BOM등록
        private void Button_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (editListView.MainGrid.GetValue(e.Button.Index, "ITEM_CD").GetNullToEmpty() != "")
            {
                DataParam returnValues = null;

                DataParam param = new DataParam();
                param.Add("ITEM_CD", editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD"));
                param.Add("ITEM_RV", editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_RV"));
                param.Add("BOM_CD", editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BOM_CD"));

                param.Add("BOM_RV", editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BOM_RV"));

                PD110250E30 form = new PD110250E30();
                form.SetOpenFormSub(this, false, EditModeEnum.New, param);
                form.ShowDialog();

                if (form.DialogResult == DialogResult.OK)
                {

                    if (form.ReturnDatas != null && form.ReturnDatas.Count > 0)
                    {
                        returnValues = form.ReturnDatas;
                    }

                    if (returnValues.GetType() == typeof(DataParam))
                    {
                        editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BOM_CD", returnValues["BOM_CD"]);
                        editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BOM_RV", returnValues["BOM_RV"]);
                    }
                }
            }
        }
        #endregion

        #region // 그리드 추가, 삭제 //
        void editListView_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }
        void editListView_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editListView.MainGrid.FocusedRowHandle < 0)
                return;

            editListView.MainGrid.MainView.DeleteRow(editListView.MainGrid.FocusedRowHandle);

        }
        private void AddNewRow()
        {
            editListView.MainGrid.MainView.PostEditor();
            string ItemCd = null;
            string VendNo = null;
            int Rowcnt = 0;
            Rowcnt = editListView.MainGrid.MainView.RowCount;
            ItemCd = editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD").GetNullToEmpty();
            VendNo = txtRordVendNo.EditValue.GetNullToEmpty();
            if (VendNo == "")
            {
                MsgBox.Show("먼저 수주업체코드를 선택 해주세요.");
                return;
            }
            else if (ItemCd == "" && Rowcnt != 0)
            {
                MsgBox.Show("데이터를 선택 후 추가해주세요.");
                return;
            }
            else
            {
                editListView.MainGrid.MainView.AddNewRow();
                editListView.MainGrid.MainView.Focus();
                editListView.MainGrid.MainView.UpdateCurrentRow();
                editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT", "Y");
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "CAU_RORD_SQ", 0);
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PROV_CLS", "10");
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "RORD_NO", txtRordNo.EditValue.GetNullToEmpty());
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "REQ_DT", dteReqDt.EditValue.GetDateTimeConvert("yyyy-MM-dd").ToString());
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "REQ_TM_CLS", rdoReqTmCls.EditValue.GetNullToEmpty());
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UPR", 0);
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "AMT", 0);
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "HVAT", 0);
                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "HTOT", 0);
            }

        }
        #endregion

        #region // 수주 구분 //
        private void lupRordCls_EditValueChanged(object sender, EventArgs e)
        {
            string RordCls = lupRordCls.EditValue.GetNullToEmpty();
            if (RordCls == "10")
            {
                editListView.MainGrid.SetEditable(new List<string>
                    {
                         "ITEM_NM", "REQ_TM_CLS"
                        , "REMK", "QTY", "UPR", "PROV_CLS"
                    });
                editListView.MainGrid.SetColumnEditable("CAU_RORD_NO", false);
            }
            else
            {
                editListView.MainGrid.SetEditable(new List<string>
                    {
                         "ITEM_NM", "REQ_TM_CLS"
                        , "REMK", "QTY", "UPR", "PROV_CLS", "CAU_RORD_NO"
                    });
            }

        }
        #endregion 

        #region // 제품/자재 검색창 //
        void editListView_ActLinkClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();
            gridExItemNmFind();

        }

        #endregion

        #region // 제품명, 제품코드 //
        void gridExItem_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }
        void gridExItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT").GetNullToEmpty() == "Y")
                {
                    gridExItemNmFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExItem_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT").GetNullToEmpty() == "Y")
                {
                    gridExItemNmFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExItemNmFind()
        {
            try
            {
                editListView.MainGrid.MainView.PostEditor();
                int rowHandle = editListView.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetVendItemUpr, new List<object> { GlobalVar.CorpCd, txtRordVendNo.CodeId, editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_NM") });

                if (data != null)
                {

                    if (data.GetType() == typeof(DataParam))
                    {
                        editListView.MainGrid.SetValue(rowHandle, "CAU_RORD_SQ", 0);
                        editListView.MainGrid.SetValue(rowHandle, "PROV_CLS", "10");
                        editListView.MainGrid.SetValue(rowHandle, "RORD_NO", txtRordNo.EditValue.GetNullToEmpty());
                        editListView.MainGrid.SetValue(rowHandle, "REQ_DT", dteReqDt.EditValue.GetDateTimeConvert("yyyy-MM-dd").ToString());
                        editListView.MainGrid.SetValue(rowHandle, "REQ_TM_CLS", rdoReqTmCls.EditValue.GetNullToEmpty());
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                        if (lupRordCls.EditValue.ToString() == "40") //LOSS수주일때 단가 0으로 설정 (23.02.14박현희 과장님 요청)
                        {
                            editListView.MainGrid.SetValue(rowHandle, "UPR", 0);
                        }
                        else
                        {
                            editListView.MainGrid.SetValue(rowHandle, "UPR", ((DataParam)data).GetValue("UPR"));
                        }
                        editListView.MainGrid.SetValue(rowHandle, "TEAM_CLS", ((DataParam)data).GetValue("TEAM_CLS"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM2_CLS_NM", ((DataParam)data).GetValue("ITEM2_CLS_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM3_CLS_NM", ((DataParam)data).GetValue("ITEM3_CLS_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_SIZE", ((DataParam)data).GetValue("ITEM_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "SUB_SIZE", ((DataParam)data).GetValue("SUB_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", ((DataParam)data).GetValue("UNIT_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", ((DataParam)data).GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "AMT", 0);
                        editListView.MainGrid.SetValue(rowHandle, "QTY", 0);
                        editListView.MainGrid.SetValue(rowHandle, "HVAT", 0);
                        editListView.MainGrid.SetValue(rowHandle, "HTOT", 0);
                        editListView.MainGrid.SetValue(rowHandle, "ISEDIT", "Y");

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;
                        editListView.MainGrid.SetValue(rowHandle, "CAU_RORD_SQ", 0);
                        editListView.MainGrid.SetValue(rowHandle, "PROV_CLS", "10");
                        editListView.MainGrid.SetValue(rowHandle, "RORD_NO", txtRordNo.EditValue.GetNullToEmpty());
                        editListView.MainGrid.SetValue(rowHandle, "REQ_DT", dteReqDt.EditValue.GetDateTimeConvert("yyyy-MM-dd").ToString());
                        editListView.MainGrid.SetValue(rowHandle, "REQ_TM_CLS", rdoReqTmCls.EditValue.GetNullToEmpty());
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_RV", listDataParam.First().GetValue("ITEM_RV"));
                        editListView.MainGrid.SetValue(rowHandle, "UPR", listDataParam.First().GetValue("UPR"));
                        editListView.MainGrid.SetValue(rowHandle, "TEAM_CLS", listDataParam.First().GetValue("TEAM_CLS"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM2_CLS_NM", listDataParam.First().GetValue("ITEM2_CLS_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM3_CLS_NM", listDataParam.First().GetValue("ITEM3_CLS_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_SIZE", listDataParam.First().GetValue("ITEM_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "SUB_SIZE", listDataParam.First().GetValue("SUB_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", listDataParam.First().GetValue("UNIT_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", listDataParam.First().GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "AMT", 0);
                        editListView.MainGrid.SetValue(rowHandle, "QTY", 0);
                        editListView.MainGrid.SetValue(rowHandle, "HVAT", 0);
                        editListView.MainGrid.SetValue(rowHandle, "HTOT", 0);
                        editListView.MainGrid.SetValue(rowHandle, "ISEDIT", "Y");

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();

                        if (listDataParam.Count > 1)
                        {
                            foreach (var item in listDataParam.Skip(1))
                            {
                                editListView.MainGrid.MainView.PostEditor();
                                editListView.MainGrid.MainView.AddNewRow();
                                editListView.MainGrid.MainView.Focus();
                                editListView.MainGrid.MainView.UpdateCurrentRow();
                                editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "CAU_RORD_SQ", 0);
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PROV_CLS", "10");
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "RORD_NO", txtRordNo.EditValue.GetNullToEmpty());
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "REQ_DT", dteReqDt.EditValue.GetDateTimeConvert("yyyy-MM-dd").ToString());
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "REQ_TM_CLS", rdoReqTmCls.EditValue.GetNullToEmpty());
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", item.GetValue("ITEM_CD"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", item.GetValue("ITEM_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", item.GetValue("ITEM_RV"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UPR", item.GetValue("UPR"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "TEAM_CLS", item.GetValue("TEAM_CLS"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM2_CLS_NM", item.GetValue("ITEM2_CLS_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM3_CLS_NM", item.GetValue("ITEM3_CLS_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", item.GetValue("ITEM_SIZE"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", item.GetValue("SUB_SIZE"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_CD", item.GetValue("UNIT_CD"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_NM", item.GetValue("UNIT_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "AMT", 0);
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "HVAT", 0);
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "HTOT", 0);
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT", "Y");

                                editListView.MainGrid.MainView.UpdateCurrentRow();

                                editListView.MainGrid.Focus();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 원인수주번호, 순번 //
        void gridExRord_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "CAU_RORD_SQ", null);
            }
        }
        void gridExRord_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT").GetNullToEmpty() == "Y")
                {
                    gridExRordNoFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExRord_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT").GetNullToEmpty() == "Y")
                {
                    gridExRordNoFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExRordNoFind()
        {
            try
            {
                editListView.MainGrid.MainView.PostEditor();
                int rowHandle = editListView.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetSm3000mv1, new List<object> { GlobalVar.CorpCd
                                                                                                    , editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "CAU_RORD_NO")
                                                                                                    , txtRordVendNo.CodeId
                });

                if (data != null)
                {

                    if (data.GetType() == typeof(DataParam))
                    {
                        editListView.MainGrid.SetValue(rowHandle, "CAU_RORD_NO", ((DataParam)data).GetValue("RORD_NO"));
                        editListView.MainGrid.SetValue(rowHandle, "CAU_RORD_SQ", ((DataParam)data).GetValue("RORD_SQ"));
                        editListView.MainGrid.SetValue(rowHandle, "PROV_CLS", "10");
                        editListView.MainGrid.SetValue(rowHandle, "RORD_NO", txtRordNo.EditValue.GetNullToEmpty());
                        editListView.MainGrid.SetValue(rowHandle, "REQ_DT", dteReqDt.EditValue.GetDateTimeConvert("yyyy-MM-dd").ToString());
                        editListView.MainGrid.SetValue(rowHandle, "REQ_TM_CLS", rdoReqTmCls.EditValue.GetNullToEmpty());
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                        editListView.MainGrid.SetValue(rowHandle, "UPR", ((DataParam)data).GetValue("UPR"));
                        editListView.MainGrid.SetValue(rowHandle, "TEAM_CLS", ((DataParam)data).GetValue("TEAM_CLS"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_SIZE", ((DataParam)data).GetValue("ITEM_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "SUB_SIZE", ((DataParam)data).GetValue("SUB_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "UPR", ((DataParam)data).GetValue("UPR"));
                        editListView.MainGrid.SetValue(rowHandle, "AMT", ((DataParam)data).GetValue("AMT"));
                        editListView.MainGrid.SetValue(rowHandle, "QTY", ((DataParam)data).GetValue("QTY"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", ((DataParam)data).GetValue("UNIT_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", ((DataParam)data).GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "HVAT", ((DataParam)data).GetValue("HVAT"));
                        editListView.MainGrid.SetValue(rowHandle, "HTOT", ((DataParam)data).GetValue("HTOT"));
                        editListView.MainGrid.SetValue(rowHandle, "ISEDIT", "Y");

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;

                        editListView.MainGrid.SetValue(rowHandle, "CAU_RORD_NO", listDataParam.First().GetValue("RORD_NO"));
                        editListView.MainGrid.SetValue(rowHandle, "CAU_RORD_SQ", listDataParam.First().GetValue("RORD_SQ"));
                        editListView.MainGrid.SetValue(rowHandle, "PROV_CLS", "10");
                        editListView.MainGrid.SetValue(rowHandle, "RORD_NO", txtRordNo.EditValue.GetNullToEmpty());
                        editListView.MainGrid.SetValue(rowHandle, "REQ_DT", dteReqDt.EditValue.GetDateTimeConvert("yyyy-MM-dd").ToString());
                        editListView.MainGrid.SetValue(rowHandle, "REQ_TM_CLS", rdoReqTmCls.EditValue.GetNullToEmpty());
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_RV", listDataParam.First().GetValue("ITEM_RV"));
                        editListView.MainGrid.SetValue(rowHandle, "UPR", listDataParam.First().GetValue("UPR"));
                        editListView.MainGrid.SetValue(rowHandle, "TEAM_CLS", listDataParam.First().GetValue("TEAM_CLS"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_SIZE", listDataParam.First().GetValue("ITEM_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "SUB_SIZE", listDataParam.First().GetValue("SUB_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "UPR", listDataParam.First().GetValue("UPR"));
                        editListView.MainGrid.SetValue(rowHandle, "AMT", listDataParam.First().GetValue("AMT"));
                        editListView.MainGrid.SetValue(rowHandle, "QTY", listDataParam.First().GetValue("QTY"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", listDataParam.First().GetValue("UNIT_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", listDataParam.First().GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "HVAT", listDataParam.First().GetValue("HVAT"));
                        editListView.MainGrid.SetValue(rowHandle, "HTOT", listDataParam.First().GetValue("HTOT"));
                        editListView.MainGrid.SetValue(rowHandle, "ISEDIT", "Y");

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();

                        if (listDataParam.Count > 1)
                        {
                            foreach (var item in listDataParam.Skip(1))
                            {
                                editListView.MainGrid.MainView.PostEditor();
                                editListView.MainGrid.MainView.AddNewRow();
                                editListView.MainGrid.MainView.Focus();
                                editListView.MainGrid.MainView.UpdateCurrentRow();
                                editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "CAU_RORD_NO", item.GetValue("RORD_NO"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "CAU_RORD_SQ", item.GetValue("RORD_SQ"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PROV_CLS", "10");
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "RORD_NO", txtRordNo.EditValue.GetNullToEmpty());
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "REQ_DT", dteReqDt.EditValue.GetDateTimeConvert("yyyy-MM-dd").ToString());
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "REQ_TM_CLS", rdoReqTmCls.EditValue.GetNullToEmpty());
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", item.GetValue("ITEM_CD"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", item.GetValue("ITEM_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", item.GetValue("ITEM_RV"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UPR", item.GetValue("UPR"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "TEAM_CLS", item.GetValue("TEAM_CLS"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", item.GetValue("ITEM_SIZE"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", item.GetValue("SUB_SIZE"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UPR", item.GetValue("UPR"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "AMT", item.GetValue("AMT"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "QTY", item.GetValue("QTY"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_CD", item.GetValue("UNIT_CD"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_NM", item.GetValue("UNIT_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "HVAT", item.GetValue("HVAT"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "HTOT", item.GetValue("HTOT"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT", "Y");

                                editListView.MainGrid.MainView.UpdateCurrentRow();

                                editListView.MainGrid.Focus();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 단위명 //
        void gridExUnit_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "UNIT_NM", null);
            }
        }
        void gridExUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT").GetNullToEmpty() == "Y")
                {
                    gridExUnitFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExUnit_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT").GetNullToEmpty() == "Y")
                {
                    gridExUnitFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExUnitFind()
        {
            try
            {
                editListView.MainGrid.MainView.PostEditor();
                int rowHandle = editListView.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPD2500_UNIT_SALES, new List<object> { GlobalVar.CorpCd
                                                                                                            , editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD")
                                                                                                            , editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_RV")});

                if (data != null)
                {

                    if (data.GetType() == typeof(DataParam))
                    {
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", ((DataParam)data).GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM_CD", ((DataParam)data).GetValue("UNIT_NM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", ((DataParam)data).GetValue("UNIT_CD"));
                        //editListView.MainGrid.SetValue(rowHandle, "ISEDIT", "Y");

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;

                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", listDataParam.First().GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM_CD", listDataParam.First().GetValue("UNIT_NM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", listDataParam.First().GetValue("UNIT_CD"));
                        //editListView.MainGrid.SetValue(rowHandle, "ISEDIT", "Y");

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();

                        if (listDataParam.Count > 1)
                        {
                            foreach (var item in listDataParam.Skip(1))
                            {
                                editListView.MainGrid.MainView.PostEditor();
                                editListView.MainGrid.MainView.AddNewRow();
                                editListView.MainGrid.MainView.Focus();
                                editListView.MainGrid.MainView.UpdateCurrentRow();
                                editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_NM", item.GetValue("UNIT_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_NM_CD", item.GetValue("UNIT_NM_CD"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_CD", item.GetValue("UNIT_CD"));
                                //editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT", "Y");

                                editListView.MainGrid.MainView.UpdateCurrentRow();

                                editListView.MainGrid.Focus();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 필수체크 //

        private bool editListViewtDataValidate()
        {
            if (editListView.MainGrid.RecordCount > 0)
            {
                for (int i = 0; i < editListView.MainGrid.MainView.DataRowCount; i++)
                {
                    string ITEM_CD = editListView.MainGrid.GetValue(i, "ITEM_CD").GetNullToEmpty();
                    decimal QTY = editListView.MainGrid.GetValue(i, "QTY").GetDecimalNullToZero();
                    string UNIT_NM = editListView.MainGrid.GetValue(i, "UNIT_NM").GetNullToEmpty();

                    if (ITEM_CD == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 제품코드를 선택해주세요.: ", i + 1));
                        return false;
                    }
                    if (QTY == 0)
                    {
                        MsgBox.Show(string.Format("{0}행의 수량을 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (UNIT_NM == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 단위를 선택해주세요.: ", i + 1));
                        return false;
                    }


                }
            }
            return true;

        }


        #endregion

        #region 거래처 상태 확인
        private void ConfirmVenderStat(decimal Vend_sta)
        {
            if (Vend_sta != 10)
            {
                DialogResult result = MsgBox.Show("거래처 등급 확인 바랍니다!" + Environment.NewLine + "수주등록을 계속 하실려면 OK버튼을 눌러주십시오.", "거래처 상태 확인", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (result == DialogResult.OK)
                {
                    editListView.Enabled = true;
                }
                else
                {
                    editListView.Enabled = false;
                }

                txtRordVendNo.txtCodeNm.ForeColor = Color.Red;
                txtRordVendNo.txtCodeNm.ToolTip = string.Format("{0} 은/는 정상 등급이 아닙니다.", txtRordVendNo.txtCodeNm.Text);
            }
            else
            {
                txtRordVendNo.txtCodeNm.ResetForeColor();
                txtRordVendNo.txtCodeNm.ToolTip = string.Empty;
                editListView.Enabled = true;
            }
        }
        #endregion

        #region Export & Print
        protected override void ActExport()
        {
            lc.ExportToXlsx();
        }
        protected override void ActPreview()
        {
            lc.ShowPrintPreview();
        }
        protected override void ActPrint()
        {
            lc.Print();
        }
        #endregion

        private void dteReqDt_EditValueChanged(object sender, EventArgs e)
        { 
            //디테일 납품요구일자는 상단의 납품요구일자로 자동바인딩
            int cnt = editListView.MainGrid.MainView.RowCount;

            for (int i = 0; i < cnt; i++)
            {
                editListView.MainGrid.SetValue(i, "REQ_DT", dteReqDt.EditValue.GetDateTimeConvert("yyyy-MM-dd"));
            }
        }
    }
}