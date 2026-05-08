#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PS110410E10
// Description  : 지급등록 등록, 수정폼
// Create By    : 2017.07.17 김영회
//
//---------------------------------------------------------------------------
#endregion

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
using System.Text.RegularExpressions;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.Util.Handler;
using GMINMES.View;
using GMINMES.View.Handler;

namespace GMINMES.View.PS
{
    public partial class PS110410E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        int RtOcashNo = 0;
        private bool isSaveAndNew = false;
        #endregion

        public PS110410E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            lupOcashTpy.EditValueChanged += lupOcashTpy_EditValueChanged;
            lupOcashCls.EditValueChanged += lupOcashCls_EditValueChanged;

            //btnCreateBill.Click += btnCreateBill_Clicked;

            //TODO : Young Edit 화면에서 A항목에 코드가 입력(선택)이 되면, B항목에 데이터 자동완성 해주기
            //(공통코드로 SELECT 해준 항목에 대해 DataParam에 모든 데이터가 있으므로 필요한 파라미터를 넣어주면 된다.)
            txtOcashVendNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtBankCd.CodeId = param["BANK_CLS"].GetNullToEmpty();
                    txtBankCd.CodeName = param["BANK_CLS_NM"].GetNullToEmpty();
                    txtBacctNo.EditValue = param["ACCT_NO"].GetNullToEmpty();
                }

                if (param == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
                {
                    txtBankCd.CodeId = null;
                    txtBankCd.CodeName = null;
                    txtBacctNo.EditValue = null;
                }

            };

            txtBillNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtDrawer.EditValue = param["DRAWER"].GetNullToEmpty();
                    datEnDt.EditValue = param["EN_DT"].GetNullToEmpty();
                    spnOcashAmt.EditValue = param["ICASH_AMT"].GetNullToEmpty();
                    datEnDt.SetEnable(false);
                    spnOcashAmt.SetEnable(false);
                    txtDrawer.SetEnable(false);

                }

                if (param == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
                {
                    txtBillNo.EditValue = null;
                    txtDrawer.EditValue = null;
                    datEnDt.EditValue = null;
                    spnOcashAmt.EditValue = null;
                }

            };

            txtRtOcashNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null) {
                    RtOcashNo = param["CH_OCASH_AMT"].GetIntNullToZero();
                }

            };
        }
    

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = true,
                Save = true,
                SaveAndClose = true,
                SaveAndNew = true,
                Delete = true,
                Confirm = false,
                Cancel = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Copy = false,
                Print = false,
                Refresh = false,
                Preview = false
            });

            if (this.MainParent.Contains("PS110410L10"))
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
                    New = true,
                    Save = true,
                    SaveAndClose = true,
                    SaveAndNew = true,
                    Delete = true

                });
            }
        }

        protected override void InitControls()
        {
            lcItemOcashDt.Tag = true;
            lcItemOcashTpy.Tag = true;
            lcItemOcashCls.Tag = true;
            lcItemOcashAmt.Tag = true;
            lcItemOcashVendNo.Tag = true;

            lcItemRtOcashNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            SetFieldNames();

            //지급번호 Disalbe Default
            txtOcashNo.SetEnable(false);

            //계좌번호
            txtOcashVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv7, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtOcashVendNo.CodeName });

            //은행코드
            txtBankCd.SetInit(CodeHelpTypeEnum.GetCd4000mv2, "ID", "NM", new List<object> { "CD1180", GlobalVar.CorpCd, txtBankCd.CodeName });

            //선급금반제코드
            txtRtOcashNo.SetInit(CodeHelpTypeEnum.GetPs30000m, "OCASH_NO", "OCASH_NO", new List<object> { GlobalVar.CorpCd, txtRtOcashNo.CodeName });

            //어음번호
            txtBillNo.SetInit(CodeHelpTypeEnum.GetPs1000m, "BILL_NO", "BILL_NO", new List<object> { GlobalVar.CorpCd, txtBillNo.CodeName });
        }


        protected override void InitCombo()
        {
            //지급타입
            lupOcashTpy.SetDefault();
            lupOcashTpy.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PS1070", GlobalVar.CorpCd);

            //지급구분
            lupOcashCls.SetDefault();
            lupOcashCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PS1050", GlobalVar.CorpCd);
        }
        protected override void InitGrid()
        {
            try
            {


            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void DataInit()
        {
            //TODO : Young Edit 화면에서 SaveAndNew 시 일부 데이터가 남아있게 분기
            if (isSaveAndNew)
            {
                txtOcashNo.Clear();
                txtBillNo.Clear();
                spnOcashAmt.Clear();
                txtDrawer.Clear();
                datEnDt.Clear();
                txtRtOcashNo.Clear();
                txtRemk.Clear();
            }
            else
            {
                controls.CallMethod("Clear");
                datOcashDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
                lupOcashTpy.EditValue = "10";
                lupOcashTpy.SetEnable(true);

                lupOcashCls.EditValue = "20";
                lupOcashCls.SetEnable(true);
            }

            spnOcashAmt.Focus();
            this.EditMode = Enums.EditModeEnum.New;
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                DataInit();
                return;
            }
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {

                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("OCASH_NO", param);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PS110410E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];

                        txtOcashNo.EditValue = dr["OCASH_NO"];
                        txtOcashVendNo.CodeId = dr["OCASH_VEND_NO"];
                        txtOcashVendNo.CodeName = dr["OCASH_VEND_NO_NM"];
                        datOcashDt.EditValue = dr["OCASH_DT"];
                        lupOcashTpy.EditValue = dr["OCASH_TPY"];
                        lupOcashCls.EditValue = dr["OCASH_CLS"];
                        txtBankCd.CodeId = dr["BANK_CD"];
                        txtBankCd.CodeName = dr["BANK_CD_NM"];
                        txtBacctNo.EditValue = dr["BACCT_NO"];
                        //txtBankBrnm.EditValue = dr["BANK_BRNM"];
                        txtBillNo.CodeId = dr["BILL_NO"];
                        txtBillNo.CodeName = dr["BILL_NO"];
                        spnOcashAmt.EditValue = dr["OCASH_AMT"];
                        txtDrawer.EditValue = dr["DRAWER"];
                        datEnDt.EditValue = dr["EN_DT"];
                        txtRtOcashNo.CodeId = dr["RT_OCASH_NO"];
                        txtRtOcashNo.CodeName = dr["RT_OCASH_NO_NM"];
                        txtRemk.EditValue = dr["REMK"];

                        txtDataRegdt.EditValue = dr["DATA_REGDT"].ToString();
                        txtDataRegnt.EditValue = dr["DATA_REGNT"].ToString();

                        this.EditMode = Enums.EditModeEnum.Modify;
                        if (!res.IsError)
                        {
                            if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                            {
                                //controls.CallMethod("SetEnable");
                                lupOcashTpy.EditValueChanged += lupOcashTpy_EditValueChanged;
                                lupOcashCls.EditValueChanged += lupOcashCls_EditValueChanged;
                                lupOcashTpy.SetEnable(false);
                                lupOcashCls.SetEnable(false);
                            }
                        }
                        lupOcashTpy.Focus();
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
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {

                req = new DataRequest();

                string EnDt = "";
                if (lupOcashCls.EditValue.GetNullToEmpty() == "10" || lupOcashCls.EditValue.GetNullToEmpty() == "20")
                {
                    EnDt = "";
                }
                else
                {
                    EnDt = datEnDt.EditValue.GetNullToEmpty();
                }

                //선급금반제 시 validation
                if(lupOcashTpy.EditValue.GetNullToEmpty() == "60")
                {
                    int OcashAmt = spnOcashAmt.EditValue.GetIntNullToZero();

                    if(OcashAmt > RtOcashNo)
                    {
                        MessageBox.Show("선급금반제 금액이 선급금 금액 보다 더 클 수 없습니다.");
                        return;
                    }
                }

                DataTable dtPS3000M = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_DEL_YN", "N")
                    .DataTableColumnInputData("V_EN_DT", EnDt);


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PS110410E10_A10 = dtPS3000M;


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        //TODO : Young Edit 화면에서 SaveAndNew 시 일부 데이터가 남아있게 분기2
                        isSaveAndNew = false;
                        if (arg.GetNullToEmpty() == "ActSaveAndNew")
                        {
                            isSaveAndNew = true;
                        }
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
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPS3000M = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PS110410E10_A10 = dtPS3000M;


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        MessageBox.Show("삭제되었습니다");
                        callback(arg, null);
                    }
                    else
                    {
                        ShowErrBox(res.GetErrorMessage());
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


        #region // 버튼핸들링 //
        void lupOcashTpy_EditValueChanged(object sender, EventArgs e)
        {
            //지급타입이 지급, 선급금일경우 반제지급번호 false
            if (!string.IsNullOrEmpty(lupOcashTpy.EditValue.GetNullToEmpty()))
            {
                //반제지급금액 변수 초기화(전역변수를 썼기 때문에, clear 시 초기화 필요)
                RtOcashNo = 0;

                if (lupOcashTpy.EditValue.GetNullToEmpty() == "10" || lupOcashTpy.EditValue.GetNullToEmpty() == "50") //지급, 선급금
                {
                    txtRtOcashNo.SetEnable(false);
                    txtRtOcashNo.CodeId = "";
                    txtRtOcashNo.CodeName = "";
                    txtRtOcashNo.EditValue = "";
                    lcItemRtOcashNo.Tag = false;

                }
                else  // 선급금반제
                {
                    lcItemRtOcashNo.Tag = true;
                    txtRtOcashNo.SetEnable(true);
                }
            }
            //Tag 되기 위해 다시 메서드 호출
            SetFieldNames();

        }

        void btnCreateBill_Clicked(object arg,EventArgs e)
        {
            //Validation을 체크한다.
            //if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPS3000M = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I11" : "I11")
                    .DataTableColumnInputData("V_DEL_YN", "N");


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PS110410E10_A10 = dtPS3000M;


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        //TODO : Young Edit 화면에서 SaveAndNew 시 일부 데이터가 남아있게 분기2
                        isSaveAndNew = false;
                        if (arg.GetNullToEmpty() == "ActSaveAndNew")
                        {
                            isSaveAndNew = true;
                        }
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

        void lupOcashCls_EditValueChanged(object sender, EventArgs e)
        {
            //지급구분에 따른 disable 처리
            if (!string.IsNullOrEmpty(lupOcashCls.EditValue.GetNullToEmpty()))
            {
                if (lupOcashCls.EditValue.GetNullToEmpty() == "10") //현금
                {
                    txtBankCd.SetEnable(false);
                    txtBankBrnm.SetEnable(false);
                    txtBacctNo.SetEnable(false);
                    txtBillNo.SetEnable(false);
                    txtDrawer.SetEnable(false);
                    datEnDt.SetEnable(false);
                    //txtNewBillNo.SetEnable(false); //어음생성
                    spnOcashAmt.SetEnable(true);

                    txtBankCd.CodeId = "";
                    txtBankCd.CodeName = "";
                    txtBankCd.EditValue = "";

                    txtBankBrnm.EditValue = "";

                    txtBacctNo.EditValue = "";
                    txtBacctNo.EditValue = "";

                    txtBillNo.CodeId = "";
                    txtBillNo.CodeName = "";
                    txtDrawer.EditValue = "";
                    datEnDt.EditValue = "";
                    spnOcashAmt.EditValue = "";

                    lcItemBankCd.Tag = false;
                    //lcItemBankBrnm.Tag = false;
                    lcItemBacctNo.Tag = false;
                    lcItemBillNo.Tag = false;
                    lcItemDrawer2.Tag = false;
                    lcItemEnDt.Tag = false;

                }
                else if (lupOcashCls.EditValue.GetNullToEmpty() == "20")  // 입금
                {
                    //lcItemRtOcashNo.Tag = true;
                    //txtRtOcashNo.SetEnable(true);
                    txtBankCd.SetEnable(true); //은행코드
                    //txtBankBrnm.SetEnable(true); 
                    txtBacctNo.SetEnable(true);  //계좌번호
                    spnOcashAmt.SetEnable(true); //입금금액
                    txtBillNo.SetEnable(false);
                    txtDrawer.SetEnable(false);
                    datEnDt.SetEnable(false);
                    //txtNewBillNo.SetEnable(false); //어음생성

                    txtBillNo.CodeId = "";
                    txtBillNo.CodeName = "";
                    txtDrawer.EditValue = "";
                    datEnDt.EditValue = "";
                    spnOcashAmt.EditValue = "";

                    lcItemBankCd.Tag = true;
                    //lcItemBankBrnm.Tag = true;
                    lcItemBacctNo.Tag = true;
                    lcItemBillNo.Tag = false;
                    lcItemDrawer2.Tag = false;
                    lcItemEnDt.Tag = false;

                }
                else if (lupOcashCls.EditValue.GetNullToEmpty() == "40" || lupOcashCls.EditValue.GetNullToEmpty() == "60") //어음, 당좌어음
                {
                    txtBankCd.SetEnable(true);
                    //txtBankBrnm.SetEnable(true);
                    txtBacctNo.SetEnable(false); //계좌번호
                    //txtNewBillNo.SetEnable(true);
                    txtBillNo.SetEnable(true);
                    txtDrawer.SetEnable(true);
                    datEnDt.SetEnable(true);
                    spnOcashAmt.SetEnable(true);

                    txtBacctNo.EditValue = "";
                    txtBacctNo.EditValue = "";

                    lcItemBankCd.Tag = true;
                    //lcItemBankBrnm.Tag = true;
                    lcItemBacctNo.Tag = false;
                    lcItemBillNo.Tag = true;
                    lcItemDrawer2.Tag = true;
                    lcItemEnDt.Tag = true;
                }
                else //가계수표
                {
                    txtBankCd.SetEnable(true);
                    //txtBankBrnm.SetEnable(true)
                    //txtNewBillNo.SetEnable(false); //어음생성
                    txtBacctNo.SetEnable(false);
                    txtBillNo.SetEnable(false);
                    txtDrawer.SetEnable(true);
                    datEnDt.SetEnable(true);
                    spnOcashAmt.SetEnable(true);

                    txtBacctNo.EditValue = "";
                    txtBacctNo.EditValue = "";
                    txtDrawer.EditValue = "";
                    txtBillNo.CodeId = "";
                    txtBillNo.CodeName = "";
                    spnOcashAmt.EditValue = "";

                    lcItemBankCd.Tag = true;
                    //lcItemBankBrnm.Tag = true;
                    lcItemBacctNo.Tag = false;
                    lcItemBillNo.Tag = false;
                    lcItemDrawer2.Tag = true;
                    lcItemEnDt.Tag = true;
                }
            }
            //Tag 되기 위해 다시 메서드 호출
            SetFieldNames();
        }

        #endregion
    }
    //개체 인스턴스 해결
          
}