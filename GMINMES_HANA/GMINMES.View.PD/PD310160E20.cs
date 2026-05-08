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
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;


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
using DevExpress.XtraGrid.Views.Base;
using GMINMES.View.Interfaces;

namespace GMINMES.View.PD
{
	public partial class PD310160E20 : BaseForm
	{
        #region Member
        Control[] controls = null;
        #endregion

        public PD310160E20()
		{
			InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

        }

     
        #region // 컨트롤 셋팅 //
        protected override void InitButtons()
		{
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = true,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Copy = false,
                Refresh = false,
                Export = false,
                Print = false,
                Preview = false
            });
        
        }
        protected override void InitControls()
		{

            lcItemEiobDt.Tag = true;
            lcItemEiobTyp.Tag = true;
            lcItemEiobCls.Tag = true;
            lcItemEiobOrgNo.Tag = true;
            lcItemEiobEmpNo.Tag = true;

            SetFieldNames();
            
            // 담당자, 조직코드
            fteEiobEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, fteEiobEmpNo.CodeName });
            fteEiobEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    fteEiobEmpNo.CodeId = param["EMP_NO"].ToString();
                    fteEiobEmpNo.CodeName = param["EMP_NAME"].ToString();
                    ftxEiobOrgNo.CodeId = param["ORG_NO"].ToString();
                    ftxEiobOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            fteEiobEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                fteEiobEmpNo.CodeId = "";
                fteEiobEmpNo.CodeName = "";
                ftxEiobOrgNo.CodeId = "";
                ftxEiobOrgNo.CodeName = "";
            };
            ftxEiobOrgNo.txtCodeNm.Properties.Buttons.Clear();
            ftxEiobOrgNo.txtCodeNm.SetEnable(false);            

            dteEiobDt.EditValue = System.DateTime.Now.ToShortDateString();
            txtEiobVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv9, "VEND_NO", "VEND_NM", "EIOB_VEND_NO", "EIOB_VEND_NO_NM", new List<object> { GlobalVar.CorpCd, txtEiobVendNo.CodeName });

            controls.CallMethod("SetEnable", new Dictionary<Type, object>() { { typeof(bool), false }, { typeof(Color?), null } });
        }
        protected override void InitCombo()
		{

            //전표종류
            lueEiobTyp.SetDefault();
            lueEiobTyp.SetNullText("선택");
            lueEiobTyp.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1120", GlobalVar.CorpCd);
            if (lueEiobTyp.RowCount > 0) lueEiobTyp.SelectedIndex = 0;
          

            //수불구분
            lueEiobCls.SetDefault();
            lueEiobCls.SetNullText("선택");
            lueEiobCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1300", GlobalVar.CorpCd);
            if (lueEiobCls.RowCount > 0) lueEiobCls.SelectedIndex = 0;
        }
        protected override void InitGrid()
		{
            try
            {
                editPrdtGrid.MainGrid.Init();
                editPrdtGrid.MainGrid.AddColumn("CORP_CD", "회사코드", false);
                editPrdtGrid.MainGrid.AddColumn("CEIOB_NO", "원인수불번호",false);
                editPrdtGrid.MainGrid.AddColumn("CEIOB_SQ", "원인수불순번", false);
                editPrdtGrid.MainGrid.AddColumn("EIOB_DT", "수불일자", false);                
                editPrdtGrid.MainGrid.AddColumn("RORD_NO", "수주전표번호", false);
                editPrdtGrid.MainGrid.AddColumn("ITEM_NM", "품목명");
                editPrdtGrid.MainGrid.AddColumn("ITEM_CD", "품목코드");
                editPrdtGrid.MainGrid.AddColumn("ITEM_SIZE", "규격");
                editPrdtGrid.MainGrid.AddColumn("ITEM_RV", "품목리비전",false);                
                editPrdtGrid.MainGrid.AddColumn("SUB_SIZE", "하위규격",false);
                editPrdtGrid.MainGrid.AddColumn("PSAG_CLS_NM", "발급사급구분", false);
                editPrdtGrid.MainGrid.AddColumn("EDIR_QTY", "지시수량", false);
                editPrdtGrid.MainGrid.AddColumn("PTY", "발주수량",  false);
                editPrdtGrid.MainGrid.AddColumn("OUT_QTY", "출고/입고수량", false);
                editPrdtGrid.MainGrid.AddColumn("JUR_CLS", "조치방안",false);
                editPrdtGrid.MainGrid.AddColumn("QTY", "반품수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                editPrdtGrid.MainGrid.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                editPrdtGrid.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                //editPrdtGrid.MainGrid.AddColumn("PROJ_CD", "프로젝트코드", false);
                editPrdtGrid.MainGrid.AddColumn("WACD", "창고");                
                //editPrdtGrid.MainGrid.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                //editPrdtGrid.MainGrid.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("REMK", "비고");
                editPrdtGrid.MainGrid.AddColumn("STO_MG_YN", "재고반영여부", false);
                editPrdtGrid.MainGrid.AddColumn("COM_YN", "선택",false);
                editPrdtGrid.MainGrid.AddColumn("CLO_YN", "마감여부", false);
                editPrdtGrid.MainGrid.AddColumn("QTY_OLD", "이전수량", false);
                editPrdtGrid.MainGrid.AddColumn("UPR_OLD", "이전단가", false);
                editPrdtGrid.MainGrid.AddColumn("ISEDIT", "ISEDIT", false);

                //조치방안
                editPrdtGrid.MainGrid.SetRepositoryItemLookUpEdit("JUR_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "RM1200", GlobalVar.CorpCd, editPrdtGrid.MainGrid.GetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "JUR_CLS") }, "선택");

                //editPrdtGrid.ButtonLinkVisible = false;
                editPrdtGrid.ButtonUnlinkVisible = false;
                editPrdtGrid.ButtonExportVisible = false;

                //editPrdtGrid.MainGrid.SetEditable(new List<string>
                //    {
                //        "QTY", "UPR", "AMT" , "JUR_CLS"
                //    });
                editPrdtGrid.MainGrid.MainView.Columns["JUR_CLS"].Tag = ValiType.Require;
                editPrdtGrid.MainGrid.SetWidth("ITEM_NM", 150);
                editPrdtGrid.MainGrid.SetWidth("ITEM_CD", 80);             
                editPrdtGrid.MainGrid.SetWidth("QTY", 80);
                //editPrdtGrid.MainGrid.SetWidth("REMK", 150);

                //editPrdtGrid.MainGrid.MainView.Columns["ITEM_NM"].Tag = true;
                //editPrdtGrid.MainGrid.MainView.Columns["QTY"].Tag = true;

                //editPrdtGrid.MainGrid.ShowFooter = true;
                editPrdtGrid.MainGrid.EmptyDataTableBinding(true);
                editPrdtGrid.MainGrid.BestFitColumns();


                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        protected override void DataInit()
		{
            //txtEiobNo.EditValue = null;
            //dteEiobDt.EditValue = null;
            //lueEiobTyp.EditValue = "10";
            //lueEiobCls.EditValue = null;
            //txtEiobNm.EditValue = null;
            //txtRemk.EditValue = null;
            //ftxEiobOrgNo.CodeName = GlobalVar.OrgNm;
            //ftxEiobOrgNo.CodeId = GlobalVar.OrgNo;
            //fteEiobEmpNo.CodeId = GlobalVar.EmpNo;
            //fteEiobEmpNo.CodeName = GlobalVar.EmpNm;
            //txtEiobVendNo.CodeId = null;
            //txtEiobVendNo.CodeName = null;
            editPrdtGrid.MainGrid.DataSource = null;
            editPrdtGrid.MainGrid.EmptyDataTableBinding();
           
            //editPrdtGrid.SetToolbarVisible(false);
            //editPrdtGrid.ButtonAddVisible = false;
            //editPrdtGrid.ButtonAddEnabled = false;
            //editPrdtGrid.ButtonDeleteVisible = false;
            //editPrdtGrid.ButtonDeleteEnabled = false;
            //editPrdtGrid.SetEnable(false);
       
            ////lueEiobCls.SetEnable(true);
            //dteEiobDt.SetEnable(true);
            ////txtEiobNm.SetEnable(true);
            //txtEiobVendNo.SetEnable(true);
            //fteEiobEmpNo.SetEnable(true);
            //ftxEiobOrgNo.SetEnable(true);
            //txtRemk.SetEnable(true);

            //dteEiobDt.EditValue = System.DateTime.Now.ToShortDateString();
            //dteEiobDt.SetEnable(true);
            //dteEiobDt.Focus();
            //this.EditMode = Enums.EditModeEnum.New;

            //if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.PS.PS210210L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS210110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110210L10"))
            //{
                DataParam param = (DataParam)this.ReferData;
                //txtEiobNo.EditValue = param.GetValue("EIOB_NO");
                DataLoad(param);
            //}

        }
        #endregion

        #region // 데이터 핸들링 //
        protected override void DataLoad(object param)
		{
            if (param == null)
			{
				DataInit();
				return;
			}
            DataParam param1 = (DataParam)this.ReferData;
            ShowWait();

			DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R11");

                dynamic sendValue = new ExpandoObject();
				sendValue.USP_PD310160L20_R10 = dtParams;
				req.ProcParam.sendValue = sendValue;

				res = ServerProcRequest(req);

                string Eiob_Cls = res.GetData(0).Rows[0]["EIOB_CLS"].GetNullToEmpty();

                if (!res.IsError)
				{
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);
                        //ftxEiobOrgNo.CodeName = GlobalVar.OrgNm;
                        //ftxEiobOrgNo.CodeId = GlobalVar.OrgNo;
                        //fteEiobEmpNo.CodeId = GlobalVar.EmpNo;
                        //fteEiobEmpNo.CodeName = GlobalVar.EmpNm;

                        //this.EditMode = Enums.EditModeEnum.New;
                        //dteEiobDt.Focus();
                        //lueEiobCls.SetEnable();

                        DataRequest req2 = new DataRequest();
                        DataTable dtParams2 = (param as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R10");

                        dynamic sendValue2 = new ExpandoObject();
                        sendValue2.USP_PD310160L20_R10 = dtParams2;
                        req2.ProcParam.sendValue = sendValue2;

                        DataResult res2 = ServerProcRequest(req2);
                        if (!res2.IsError)
                        {
                           // DataTable dt = res2.GetData(0).Copy();

                            //dt.Columns.Add("OUT_QTY");
                             
                            //foreach (DataRow row in dt.Rows)
                            //{
                            //    row["OUT_QTY"] = row["OQTY"];
                            //    row["QTY"] = 0;
                            //    row["AMT"] = 0;
                            //}
                              
                            editPrdtGrid.DataSource = res2.GetData(0);
                            editPrdtGrid.BestFitColumns();
                     
                            //수정모드일 경우 수정X,삭제만 가능 
                            //controls.CallMethod("SetEnable");
                            editPrdtGrid.ButtonAddEnabled = false;
                            editPrdtGrid.ButtonDeleteEnabled = false;

                            //editPrdtGrid.MainGrid.SetEditable(new List<string>
                            //{
                            //    "QTY", "UPR", "AMT", "JUR_CLS"
                            //});

                        }
                        else
                        {
                            ShowErrBox(res2.Message, res2.ErrorObject);
                        }
                    }
                    else
                    {
                        Close();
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
	

        #region DataDelete
        //수불전표삭제 20.07.13 GHR 추가
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();
                
                string EiobTyp = lueEiobTyp.EditValue.GetNullToEmpty();
               
                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "D10")
                    .DataTableColumnInputData("V_EIOB_CLS", EiobTyp);
                    //.DataTableColumnInputData("V_DEL_YN","Y");
                    
                    sendValue.USP_PD310160E10_A20 = dtMst;

                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                if (errorMessages.Count == 0)
                {
                    ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                    //자식폼 닫기, 부모폼 콜백
                    Form form = FormHelper.GetParentForm(this.MainParent);
                    if (form != null)
                        ((IBaseForm)form).CallChildCallback(this.ReturnData);
                    Close();                    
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

        #endregion



    }
}
