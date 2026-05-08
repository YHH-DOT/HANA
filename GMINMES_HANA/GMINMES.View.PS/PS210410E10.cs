#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PS210410E10
// Description  : 수금등록 등록, 수정폼
// Create By    : 2017.07.21 김영회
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
	public partial class PS210410E10 : BaseForm
	{
        #region Member
        Control[] controls = null;
        bool isSaveAndNew = false;
        int RtIcashNo = 0;
        #endregion

        public PS210410E10()
		{
			InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            lupIcashTpy.EditValueChanged += lupIcashTpy_EditValueChanged;
            lupIcashCls.EditValueChanged += lupIcashCls_EditValueChanged;

            // 은행코드를 입력하면 은행 공통코드(CD1180)에서 계좌번호(값1)이 자동완성
            txtBankCd.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtBacctNo.EditValue = param["CD_V1"].GetNullToEmpty();
                }

                if (param == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
                {
                    txtBacctNo.EditValue = null;
                }
            };

            txtRtIcashNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    RtIcashNo = param["CH_ICASH_AMT"].GetIntNullToZero();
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

            if (this.MainParent.Contains("PS210410L10"))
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
                    New = false,
                    Save = true,
                    SaveAndClose = true,
                    SaveAndNew = true,
                    Delete = true

                });
            }
        }

        protected override void InitControls()
		{
            lcItemIcashDt.Tag = true;
            lcItemIcashTpy.Tag = true;
            lcItemIcashCls.Tag = true;
            lcItemIcashAmt.Tag = true;
            lcItemIcashVendNo.Tag = true;

            lcItemRtIcashNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            SetFieldNames();

            //지급번호 Disalbe Default
            txtIcashNo.SetEnable(false);

            //수금거래처
            txtIcashVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv6, "VEND_NO", "VEND_NM", new List<object> {GlobalVar.CorpCd, txtIcashVendNo.CodeName });
            
            //계좌번호
            //txtBacctNo.SetInit(CodeHelpTypeEnum.GetCd4000mv2, "ID", "NM", new List<object> { "PS1120", GlobalVar.CorpCd, txtBacctNo.CodeName });

            //은행코드
            txtBankCd.SetInit(CodeHelpTypeEnum.GetCd4000mv2, "ID", "NM", new List<object> { "CD1180", GlobalVar.CorpCd, txtBankCd.CodeName });

            //선급금반제코드
            txtRtIcashNo.SetInit(CodeHelpTypeEnum.GetPs5000m, "ICASH_NO", "ICASH_NO", new List<object> { GlobalVar.CorpCd, txtRtIcashNo.CodeName });

        }


        protected override void InitCombo()
		{

            //지급타입
            lupIcashTpy.SetDefault();
            lupIcashTpy.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PS1080", GlobalVar.CorpCd);

            //지급구분
            lupIcashCls.SetDefault();
            lupIcashCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PS1060", GlobalVar.CorpCd);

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
            if(isSaveAndNew)
            {
                txtIcashNo.Clear();
                txtBillNo.Clear();
                spnIcashAmt.Clear();
                txtDrawer.Clear();
                datEnDt.Clear();
                txtRtIcashNo.Clear();
                txtRemk.Clear();
            } else
            {
                controls.CallMethod("Clear");
                datIcashDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
                lupIcashTpy.EditValue = "10";
                lupIcashTpy.SetEnable(true);

                lupIcashCls.EditValue = "20";
                lupIcashCls.SetEnable(true);
            }

            this.EditMode = Enums.EditModeEnum.New;
            spnIcashAmt.Focus();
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
                data.Add("ICASH_NO", param);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PS210410E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
				if (!res.IsError)
				{
					if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
					{
						DataRow dr = res.GetData(0).Rows[0];

                        txtIcashNo.EditValue = dr["ICASH_NO"];

                        txtIcashVendNo.CodeId = dr["ICASH_VEND_NO"];
                        txtIcashVendNo.CodeName = dr["ICASH_VEND_NO_NM"];

                        datIcashDt.EditValue = dr["ICASH_DT"];
                        lupIcashTpy.EditValue = dr["ICASH_TPY"];
                        lupIcashCls.EditValue = dr["ICASH_CLS"];
                        txtBankCd.CodeId = dr["BANK_CD"];
                        txtBankCd.CodeName = dr["BANK_CD_NM"];
                        txtBacctNo.EditValue = dr["BACCT_NO"];
                        //txtBankBrnm.EditValue = dr["BANK_BRNM"];
                        txtBillNo.EditValue = dr["BILL_NO"];
                        spnIcashAmt.EditValue = dr["ICASH_AMT"];
                        txtDrawer.EditValue = dr["DRAWER"];
                        datEnDt.EditValue = dr["EN_DT"];
                        txtRemk.EditValue = dr["REMK"];
                        txtRtIcashNo.CodeId = dr["RT_ICASH_NO"];
                        txtRtIcashNo.CodeName = dr["RT_ICASH_NO_NM"];
                        

                        txtDataRegdt.EditValue = dr["DATA_REGDT"].ToString();
                        txtDataRegnt.EditValue = dr["DATA_REGNT"].ToString();

                        this.EditMode = Enums.EditModeEnum.Modify;
                        if (!res.IsError)
                        {
                            if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                            {
                                //controls.CallMethod("SetEnable");
                                lupIcashTpy.EditValueChanged += lupIcashTpy_EditValueChanged;
                                lupIcashCls.EditValueChanged += lupIcashCls_EditValueChanged;
                                lupIcashTpy.SetEnable(false);
                                lupIcashCls.SetEnable(false);
                            }
                        }

                        lupIcashTpy.Focus();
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
                if(lupIcashCls.EditValue.GetNullToEmpty() == "10" || lupIcashCls.EditValue.GetNullToEmpty() == "20")
                {
                    EnDt = "";
                }else
                {
                    EnDt = datEnDt.EditValue.GetNullToEmpty();
                }

                //선급금반제 시 validation
                if (lupIcashTpy.EditValue.GetNullToEmpty() == "60")
                {
                    int IcashAmt = spnIcashAmt.EditValue.GetIntNullToZero();

                    if (IcashAmt > RtIcashNo)
                    {
                        MessageBox.Show("선급금반제 금액이 선급금 금액 보다 더 클 수 없습니다.");
                        return;
                    }
                }

                DataTable dtPS5000M =FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_DEL_YN", "N")
                    .DataTableColumnInputData("V_EN_DT", EnDt);


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PS210410E10_A10 = dtPS5000M;


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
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
                sendValue.USP_PS210410E10_A10 = dtPS3000M;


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
        void lupIcashTpy_EditValueChanged(object sender, EventArgs e)
        {
            //지급타입이 지급, 선급금일경우 반제지급번호 false
            if (!string.IsNullOrEmpty(lupIcashTpy.EditValue.GetNullToEmpty()))
            {

                RtIcashNo = 0;
                if (lupIcashTpy.EditValue.GetNullToEmpty() == "10" || lupIcashTpy.EditValue.GetNullToEmpty() == "50") //지급, 선급금
                {
                    txtRtIcashNo.SetEnable(false);
                    txtRtIcashNo.CodeId = "";
                    txtRtIcashNo.CodeName = "";
                    txtRtIcashNo.EditValue = "";

                    lcItemRtIcashNo.Tag = false;

                }
                else  // 선급금반제
                {
                    lcItemRtIcashNo.Tag = true;
                    txtRtIcashNo.SetEnable(true);
                }
            }
            //Tag 되기 위해 다시 메서드 호출
            SetFieldNames();

        }

        void lupIcashCls_EditValueChanged(object sender, EventArgs e)
        {
            //지급구분에 따른 disable 처리
            if (!string.IsNullOrEmpty(lupIcashCls.EditValue.GetNullToEmpty()))
            {
                if (lupIcashCls.EditValue.GetNullToEmpty() == "10") //현금
                {
                    txtBankCd.SetEnable(false);
                    //txtBankBrnm.SetEnable(false);
                    txtBacctNo.SetEnable(false);
                    txtBillNo.SetEnable(false);
                    txtDrawer.SetEnable(false);
                    datEnDt.SetEnable(false);

                    txtBankCd.CodeId = "";
                    txtBankCd.CodeName = "";
                    txtBankCd.EditValue = "";

                    //txtBankBrnm.EditValue = "";

                    txtBacctNo.EditValue = "";
                    txtBacctNo.EditValue = "";

                    txtBillNo.EditValue = "";
                    txtDrawer.EditValue = "";
                    datEnDt.EditValue = "";

                    lcItemBankCd.Tag = false;
                    //lcItemBankBrnm.Tag = false;
                    lcItemBacctNo.Tag = false;
                    lcItemBillNo.Tag = false;
                    lcItemDrawer2.Tag = false;
                    lcItemEnDt.Tag = false;

                }
                else if (lupIcashCls.EditValue.GetNullToEmpty() == "20")  // 입금
                {
                    txtBankCd.SetEnable(true);
                    //txtBankBrnm.SetEnable(true);
                    txtBacctNo.SetEnable(true);
                    txtBillNo.SetEnable(false);
                    txtDrawer.SetEnable(false);
                    datEnDt.SetEnable(false);

                    txtBillNo.EditValue = "";
                    txtDrawer.EditValue = "";
                    datEnDt.EditValue = "";

                    lcItemBankCd.Tag = true;
                    //lcItemBankBrnm.Tag = true;
                    lcItemBacctNo.Tag = true;
                    lcItemBillNo.Tag = false;
                    lcItemDrawer2.Tag = false;
                    lcItemEnDt.Tag = false;

                }
                else if (lupIcashCls.EditValue.GetNullToEmpty() == "40" || lupIcashCls.EditValue.GetNullToEmpty() == "50") //어음, 가계수표
                {
                    txtBankCd.SetEnable(true);
                    //txtBankBrnm.SetEnable(true);
                    txtBacctNo.SetEnable(false);
                    txtBillNo.SetEnable(true);
                    txtDrawer.SetEnable(true);
                    datEnDt.SetEnable(true);

                    txtBacctNo.EditValue = "";
                    txtBacctNo.EditValue = "";

                    lcItemBankCd.Tag = true;
                    //lcItemBankBrnm.Tag = true;
                    lcItemBacctNo.Tag = false;
                    lcItemBillNo.Tag = true;
                    lcItemDrawer2.Tag = true;
                    lcItemEnDt.Tag = true;
                }
                else //당좌어음
                {
                    txtBankCd.SetEnable(true);
                    //txtBankBrnm.SetEnable(true);
                    txtBacctNo.SetEnable(false);
                    txtBillNo.SetEnable(true);
                    txtDrawer.SetEnable(false);
                    datEnDt.SetEnable(true);

                    txtBacctNo.EditValue = "";
                    txtBacctNo.EditValue = "";
                    txtDrawer.EditValue = "";

                    lcItemBankCd.Tag = true;
                    //lcItemBankBrnm.Tag = true;
                    lcItemBacctNo.Tag = false;
                    lcItemBillNo.Tag = true;
                    lcItemDrawer2.Tag = false;
                    lcItemEnDt.Tag = true;
                }
            }
            //Tag 되기 위해 다시 메서드 호출
            SetFieldNames();
        }

        #endregion
    }
}