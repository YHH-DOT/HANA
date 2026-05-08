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
	public partial class PD310160E10 : BaseForm
	{
        #region Member
        Control[] controls = null;
        #endregion

        public PD310160E10()
		{
			InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
        
            editPrdtGrid.MainGrid.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
            {
                string org = (editPrdtGrid.MainGrid.MainView.DataSource as DataView).Table.Rows[editPrdtGrid.MainGrid.MainView.FocusedRowHandle]["CLO_YN"].GetNullToEmpty();

                if (org == "Y" && (
                    editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "QTY"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "UPR"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "AMT"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "EDIR_NO"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "ITEM_NM"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "COM_YN"
                    ))
                {
                    e.Cancel = true;
                }

            };
        }

        #region // 완료처리 //
        void btnComY_Click(object sender, EventArgs e)  //완료처리
        {
            string EiobCls = lueEiobCls.EditValue.GetNullToEmpty(); 
            if (EiobCls != "50" && EiobCls != "30") // 수불구분:납품출고, 발주전표 경우에만 완료처리가능
            {
                MsgBox.Show("출고전표 또는 발주전표가 존재하지않아요.");
                return;
            }
            if(this.EditMode == EditModeEnum.New)
            {
                MsgBox.Show("저장 후 완료처리가 가능합니다.");
                return;
            }

            if (editPrdtGrid.MainGrid.FocusedRowHandle < 0)
                return;

            editPrdtGrid.MainGrid.MainView.PostEditor();
            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtMenus = editPrdtGrid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "U10")
                    .DataTableColumnInputData("V_COM_YN", "Y");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310160E10_A40 = dtMenus;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (res.GetData(0).Rows.Count == 0)
                {
                    MsgBox.Show("완료할 리스트를 체크해주세요.");
                    return;
                }

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        txtEiobNo.EditValue = res.GetReturnValue();

                        DataParam data = new DataParam();
                        data.Add("EIOB_NO", res.GetData(0).Rows[0]["RTN_KEY"].ToString());

                        this.EditMode = Enums.EditModeEnum.Modify;

                        DataLoad(data);
                    }
                    else
                    {
                        ShowMsgBox(res.GetErrorMessage());
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion

        #region // 컨트롤 셋팅 //
        protected override void InitButtons()
		{
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = true,
                SaveAndClose = true,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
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
            if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.PS.PS210210L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS210110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110210L10"))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    New = false,
                    Save = false,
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
                    Export = false,
                    Print = false,
                    Preview = false
                });
            }
            if (this.MainParent.Contains("PD310150L10"))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Confirm = false,
                    Refresh = false,
                    Cancel = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Export = false,
                    Preview = false,
                    Print = false,
                    New = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Delete = false

                });
            }
        }
        protected override void InitControls()
		{

            lcItemEiobDt.Tag = true;
            lcItemEiobTyp.Tag = true;
            lcItemEiobCls.Tag = true;
            lcItemEiobOrgNo.Tag = true;
            lcItemEiobEmpNo.Tag = true;

            SetFieldNames();

            txtEiobNo.SetEnable(false);

            if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.PS.PS210210L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS210110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110210L10"))
                
            {
                dteEiobDt.SetEnable();
                txtEiobNm.SetEnable();
                fteEiobEmpNo.SetEnable();
                txtRemk.SetEnable();

            }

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
        }
        protected override void InitCombo()
		{

            //전표종류
            lueEiobTyp.SetDefault();
            lueEiobTyp.SetNullText("선택");
            lueEiobTyp.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1120", GlobalVar.CorpCd);
            if (lueEiobTyp.RowCount > 0) lueEiobTyp.SelectedIndex = 0;
            lueEiobTyp.SetEnable();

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
                editPrdtGrid.MainGrid.AddColumn("EDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editPrdtGrid.MainGrid.AddColumn("PTY", "발주수량",  false);
                editPrdtGrid.MainGrid.AddColumn("OUT_QTY", "출고/입고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editPrdtGrid.MainGrid.AddColumn("JUR_CLS", "조치방안");
                editPrdtGrid.MainGrid.AddColumn("QTY", "반품수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                editPrdtGrid.MainGrid.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                editPrdtGrid.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                //editPrdtGrid.MainGrid.AddColumn("PROJ_CD", "프로젝트코드", false);
                editPrdtGrid.MainGrid.AddColumn("WACD", "창고");                
                editPrdtGrid.MainGrid.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("REMK", "비고");
                editPrdtGrid.MainGrid.AddColumn("STO_MG_YN", "재고반영여부", false);
                editPrdtGrid.MainGrid.AddColumn("COM_YN", "선택",false);
                editPrdtGrid.MainGrid.AddColumn("CLO_YN", "마감여부", false);
                editPrdtGrid.MainGrid.AddColumn("QTY_OLD", "이전수량", false);
                editPrdtGrid.MainGrid.AddColumn("UPR_OLD", "이전단가", false);
                editPrdtGrid.MainGrid.AddColumn("ISEDIT", "ISEDIT", false);

                editPrdtGrid.MainGrid.SetRepositoryItemSpinEdit("QTY_OLD", "n2", null, false);
                editPrdtGrid.MainGrid.SetRepositoryItemSpinEdit("UPR_OLD", "n0", null, false);
                editPrdtGrid.MainGrid.SetRepositoryItemSpinEdit("QTY", "n2", null, true);
                editPrdtGrid.MainGrid.SetRepositoryItemSpinEdit("UPR", "n0", null, true);
                editPrdtGrid.MainGrid.SetRepositoryItemSpinEdit("AMT", "n0", null, true);

                editPrdtGrid.MainGrid.Columns["QTY"].ColumnEdit.EditValueChanged += gridExQty_EditValueChanged;
                editPrdtGrid.MainGrid.Columns["UPR"].ColumnEdit.EditValueChanged += gridExUpr_EditValueChanged;
                //editPrdtGrid.MainGrid.CellValueChanged += editPrdtGrid_CellValueChanged;

                //editPrdtGrid.MainGrid.SetRepositoryItemCheckEdit("COM_YN");
                //editPrdtGrid.MainGrid.SetEditable("COM_YN");
                //editPrdtGrid.MainGrid.SetRepositoryItemCheckEdit("CLO_YN");
                //조치방안
                editPrdtGrid.MainGrid.SetRepositoryItemLookUpEdit("JUR_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "RM1200", GlobalVar.CorpCd, editPrdtGrid.MainGrid.GetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "JUR_CLS") }, "선택");

                editPrdtGrid.MainGrid.Editable = true;
                editPrdtGrid.ButtonLinkVisible = false;
                editPrdtGrid.ButtonUnlinkVisible = false;
                editPrdtGrid.ButtonExportVisible = false;

                editPrdtGrid.MainGrid.SetEditable(new List<string>
                    {
                        "QTY", "UPR", "AMT" , "JUR_CLS"
                    });
                editPrdtGrid.MainGrid.MainView.Columns["JUR_CLS"].Tag = ValiType.Require;
                editPrdtGrid.MainGrid.SetWidth("ITEM_NM", 150);
                editPrdtGrid.MainGrid.SetWidth("ITEM_CD", 80);
                editPrdtGrid.MainGrid.SetWidth("ITEM_SIZE", 170);
                editPrdtGrid.MainGrid.SetWidth("QTY", 80);
                editPrdtGrid.MainGrid.SetWidth("EDIR_NO", 120);
                //editPrdtGrid.MainGrid.SetWidth("REMK", 150);

                editPrdtGrid.MainGrid.MainView.Columns["ITEM_NM"].Tag = true;
                editPrdtGrid.MainGrid.MainView.Columns["QTY"].Tag = true;

                editPrdtGrid.MainGrid.ShowFooter = true;
                editPrdtGrid.MainGrid.EmptyDataTableBinding(true);
                editPrdtGrid.MainGrid.BestFitColumns();

                editPrdtGrid.MainGrid.Columns["EDIR_NO"].Fixed = FixedStyle.Left;
                editPrdtGrid.MainGrid.Columns["EDIR_SQ"].Fixed = FixedStyle.Left;

                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        protected override void DataInit()
		{
            txtEiobNo.EditValue = null;
            dteEiobDt.EditValue = null;
            lueEiobTyp.EditValue = "10";
            lueEiobCls.EditValue = null;
            txtEiobNm.EditValue = null;
            txtRemk.EditValue = null;
            ftxEiobOrgNo.CodeName = GlobalVar.OrgNm;
            ftxEiobOrgNo.CodeId = GlobalVar.OrgNo;
            fteEiobEmpNo.CodeId = GlobalVar.EmpNo;
            fteEiobEmpNo.CodeName = GlobalVar.EmpNm;
            txtEiobVendNo.CodeId = null;
            txtEiobVendNo.CodeName = null;
            editPrdtGrid.MainGrid.DataSource = null;
            editPrdtGrid.MainGrid.EmptyDataTableBinding();
           
            editPrdtGrid.SetToolbarVisible(true);
            editPrdtGrid.ButtonAddVisible = true;
            editPrdtGrid.ButtonAddEnabled = true;
            editPrdtGrid.ButtonDeleteVisible = true;
            editPrdtGrid.ButtonDeleteEnabled = true;
            editPrdtGrid.SetEnable(true);
       
            //lueEiobCls.SetEnable(true);
            dteEiobDt.SetEnable(true);
            //txtEiobNm.SetEnable(true);
            txtEiobVendNo.SetEnable(true);
            fteEiobEmpNo.SetEnable(true);
            ftxEiobOrgNo.SetEnable(true);
            txtRemk.SetEnable(true);

            dteEiobDt.EditValue = System.DateTime.Now.ToShortDateString();
            dteEiobDt.SetEnable(true);
            dteEiobDt.Focus();
            this.EditMode = Enums.EditModeEnum.New;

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

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
				sendValue.USP_PD310160E10_A10 = dtParams;
				req.ProcParam.sendValue = sendValue;

				res = ServerProcRequest(req);

                string Eiob_Cls = res.GetData(0).Rows[0]["EIOB_CLS"].GetNullToEmpty();

                if (!res.IsError)
				{
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);
                        ftxEiobOrgNo.CodeName = GlobalVar.OrgNm;
                        ftxEiobOrgNo.CodeId = GlobalVar.OrgNo;
                        fteEiobEmpNo.CodeId = GlobalVar.EmpNo;
                        fteEiobEmpNo.CodeName = GlobalVar.EmpNm;

                        this.EditMode = Enums.EditModeEnum.New;
                        dteEiobDt.Focus();
                        //lueEiobCls.SetEnable();

                        DataRequest req2 = new DataRequest();

                        dynamic sendValue2 = new ExpandoObject();
                        sendValue2.USP_PD310160E10_A20 = dtParams;
                        req2.ProcParam.sendValue = sendValue2;

                        DataResult res2 = ServerProcRequest(req2);
                        if (!res2.IsError)
                        {
                            DataTable dt = res2.GetData(0).Copy();

                            dt.Columns.Add("OUT_QTY");
                             
                            foreach (DataRow row in dt.Rows)
                            {
                                row["OUT_QTY"] = row["OQTY"];
                                row["QTY"] = 0;
                                row["AMT"] = 0;
                            }
                              
                            editPrdtGrid.DataSource = dt;
                            editPrdtGrid.BestFitColumns();
                     
                            //수정모드일 경우 수정X,삭제만 가능 
                            controls.CallMethod("SetEnable");
                            editPrdtGrid.ButtonAddEnabled = false;
                            editPrdtGrid.ButtonDeleteEnabled = false;

                            editPrdtGrid.MainGrid.SetEditable(new List<string>
                            {
                                "QTY", "UPR", "AMT", "JUR_CLS"
                            });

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
		protected override void DataSave(object arg, BaseForm.SaveCallback callback)
		{
            //그리드 상태 업데이트
            editPrdtGrid.MainGrid.MainView.PostEditor();
            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

            ShowWait();
            //Validation을 체크한다.
            if (DataValidate(lc)==false) return;
            if (DataValidateEditPrdtGrid() == false) return;
            //반품일 경우 업체코드 필수체크
            string EiobCls = lueEiobCls.EditValue.GetNullToEmpty();
            if (EiobCls == "31" || EiobCls == "51")
            {
                string VEND_NO = txtEiobVendNo.CodeId.GetNullToEmpty();
                if (VEND_NO == "")
                {
                    MsgBox.Show("업체명을 선택해주세요. ");
                    return;
                }
            }

            DataRequest req = null;
			DataResult res = null;

			try
			{
                req = new DataRequest();

                string strFlag = "I";

                DataTable dtTemp = editPrdtGrid.MainGrid.DataTable;
                DataTable dtMst = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "I10");
                DataTable dtDet = editPrdtGrid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "I10")
                    .DataTableColumnInputData("V_EIOB_CLS", EiobCls)
                    .DataTableColumnInputData("V_PORD_NO", "")
                    .DataTableColumnInputData("V_PORD_SQ", 0)
                    .DataTableColumnInputData("V_EIOB_DT", dteEiobDt.EditValue.GetNullToEmpty())
                    .DataTableColumnInputData("V_REMK", "납품반입 자동분개");
                //구매입고일 경우 출고지시번호 -> 발주전표번호로 값을 가져감
                //if(EiobCls == "30")
                //{
                foreach (DataRow row1 in dtDet.Rows)
                {
                    row1["V_CEIOB_NO"] = row1["V_EIOB_NO"].GetNullToEmpty();
                    row1["V_CEIOB_SQ"] = row1["V_EIOB_SQ"].GetNullToEmpty();
                    row1["V_EIOB_NO"] = "";
                    row1["V_EIOB_SQ"] = 0;
                    //row1["V_PORD_NO"] = row1["V_EDIR_NO"].GetNullToEmpty();
                    //row1["V_PORD_SQ"] = row1["V_EDIR_SQ"].GetNullToEmpty();
                    //row1["V_EDIR_NO"] = "";
                    //row1["V_EDIR_SQ"] = 0;
                }
                //}
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310160E10_A10 = new object[] { dtMst, "V_EIOB_NO" };
                sendValue.USP_PD310160E10_A20 = dtDet;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        txtEiobNo.EditValue = res.GetReturnValue();

                        DataParam data = new DataParam();
                        data.Add("CORP_CD", GlobalVar.CorpCd);
                        data.Add("EIOB_NO", res.GetData(0).Rows[0]["RTN_KEY"].ToString());

                        this.EditMode = Enums.EditModeEnum.Modify;
                        //callback(arg, data);
                        //자식폼 닫기, 반품요청화면 콜백
                        Form form = FormHelper.GetParentForm(this.MainParent);
                        if (form != null)
                            ((IBaseForm)form).CallChildCallback(this.ReturnData);
                        Close();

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
				if (res != null) { res.Dispose(); res = null; }
				if (req != null) { req.Dispose(); req = null; }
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
                //dt = dtMst.AsEnumerable().Where(row => row["EIOB_SQ"].GetNullToEmpty().ToString() == param1.GetValue("EIOB_SQ").GetNullToEmpty()).CopyToDataTable();
                if (EiobTyp == "10")
                {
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
                else
                {
                    MsgBox.Show("자동전표는 삭제할 수 없습니다. ");
                    return;
                    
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

        #region // 그리드 체크(DataValidate) //
        private bool DataValidateEditPrdtGrid()
        {
            try
            {
                
                if (editPrdtGrid.MainGrid.RecordCount > 0)
                {
                    string Eiob_Cls = lueEiobCls.EditValue.ToString();

                    for (int i = 0; i < editPrdtGrid.MainGrid.MainView.DataRowCount; i++)
                    {

                        string ITEM_CD = editPrdtGrid.MainGrid.GetValue(i, "ITEM_CD").ToString();
                        decimal QTY = editPrdtGrid.MainGrid.GetValue(i, "QTY").GetDecimalNullToZero();
                        string UPR = editPrdtGrid.MainGrid.GetValue(i, "UPR").ToString();
                        string AMT = editPrdtGrid.MainGrid.GetValue(i, "AMT").ToString();
                        string JUR_CLS = editPrdtGrid.MainGrid.GetValue(i, "JUR_CLS").ToString();


                        if (ITEM_CD == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 품목을 입력하세요: ", i + 1));
                            return false;
                        }
                        if (JUR_CLS == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 조치방안을 선택해주세요. ", i + 1));
                            return false;
                        }
                        if (QTY == 0)
                        {
                            MsgBox.Show(string.Format("{0}행의 수량을 입력하세요. ", i + 1));
                            return false;
                        }
                        
                        //반품일경우 수량 -로 입력
                        //if (Eiob_Cls == "31" || Eiob_Cls == "51")
                        //{
                        //    if (QTY > 0)
                        //    {
                        //        MsgBox.Show(string.Format("{0}행의 수량을 음수(-)로 입력하세요. ", i + 1));
                        //        return false;
                        //    }
                        //}

                    }
                }
               
                return true;
            }
            catch
            {

                return false;
            }
        }

        #endregion

        #region // 버튼 체크  //


        #region// 수량에 따른 금액 자동 계산
        void gridExQty_EditValueChanged(object sender, EventArgs e)
        {
            editPrdtGrid.MainGrid.MainView.PostEditor();
            gridExCompute();
        }

        void gridExUpr_EditValueChanged(object sender, EventArgs e)
        {
            editPrdtGrid.MainGrid.MainView.PostEditor();
            gridExUprCompute();
        }

        void editPrdtGrid_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            GridView view = (GridView)sender;
            int rowHandle = editPrdtGrid.MainGrid.FocusedRowHandle;

            if (e.Column.FieldName == "QTY" || e.Column.FieldName == "UPR")
            {

                editPrdtGrid.MainGrid.MainView.PostEditor();
                gridExCompute();
            }
        }

        void gridExCompute()
        {
            try
            {
                
                int rowHandle = editPrdtGrid.MainGrid.FocusedRowHandle;
                decimal decQty = editPrdtGrid.MainGrid.GetValue(rowHandle, "QTY").GetDecimalNullToZero();
                decimal decErQty = editPrdtGrid.MainGrid.GetValue(rowHandle, "EDIR_QTY").GetDecimalNullToZero();
                decimal decOutQty = editPrdtGrid.MainGrid.GetValue(rowHandle, "OUT_QTY").GetDecimalNullToZero();
                decimal decUpr = editPrdtGrid.MainGrid.GetValue(rowHandle, "UPR").GetDecimalNullToZero();
                decimal decAmt = editPrdtGrid.MainGrid.GetValue(rowHandle, "AMT").GetDecimalNullToZero();

                

                if (decOutQty != 0)
                {
                    //반품수량이 음수로 입력되었을경우 양수로 변환 
                    if (decQty < 0)
                    {
                        decQty = decQty * -1;
                    }

                    //양수로 변환된 값으로 반품가능 수량 확인
                    if (decQty > decOutQty)
                    {
                        MsgBox.Show("반품가능한 수량이 초과됩니다.");
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "QTY", 0);
                        return;
                    }
                    else
                    {
                        decQty = decQty * -1;   //반품화면에선 다시 음수로 표시되도록 값 전달
                        decAmt = decQty * decUpr;
                    }
                    
                }
                editPrdtGrid.MainGrid.SetValue(rowHandle, "QTY", decQty);
                editPrdtGrid.MainGrid.SetValue(rowHandle, "AMT", Math.Round(decAmt));

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }
        void gridExUprCompute()
        {
            try
            {
                int rowHandle = editPrdtGrid.MainGrid.FocusedRowHandle;
                decimal decQty = editPrdtGrid.MainGrid.GetValue(rowHandle, "QTY").GetDecimalNullToZero();
                decimal decUpr = editPrdtGrid.MainGrid.GetValue(rowHandle, "UPR").GetDecimalNullToZero();
                decimal decAmt = editPrdtGrid.MainGrid.GetValue(rowHandle, "AMT").GetDecimalNullToZero();

                decAmt = decQty * decUpr;

                editPrdtGrid.MainGrid.SetValue(rowHandle, "AMT", Math.Round(decAmt));
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }
        #endregion        
     
        #endregion

    }
}
