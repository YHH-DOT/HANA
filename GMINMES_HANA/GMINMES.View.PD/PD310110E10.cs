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

namespace GMINMES.View.PD
{
	public partial class PD310110E10 : BaseForm
	{
        #region Member
        Control[] controls = null;
        #endregion

        public PD310110E10()
		{
			InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            editPrdtGrid.ActAddClicked += editPrdtGrid_ActAddClicked;
            editPrdtGrid.ActDeleteClicked += editPrdtGrid_ActDeleteClicked;
            lueEiobCls.EditValueChanged += lueEiobCls_EditValueChanged;
            btnCom_Y.Click += btnComY_Click;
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
                sendValue.USP_PD310110E10_A40 = dtMenus;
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
                Delete = true,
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
                    Export = true,
                    Print = true,
                    Preview = true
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
                    SaveAndClose = true,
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
                editPrdtGrid.MainGrid.AddColumn("EIOB_NO", "수불번호",false);
                editPrdtGrid.MainGrid.AddColumn("EIOB_SQ", "수불순번", false);
                editPrdtGrid.MainGrid.AddColumn("EIOB_DT", "수불일자", false);
                editPrdtGrid.MainGrid.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("RORD_NO", "수주전표번호", false);
                editPrdtGrid.MainGrid.AddColumn("ITEM_NM", "품목명");
                editPrdtGrid.MainGrid.AddColumn("ITEM_CD", "품목코드");
                editPrdtGrid.MainGrid.AddColumn("ITEM_RV", "품목리비전",false);
                editPrdtGrid.MainGrid.AddColumn("WACD", "창고");
                editPrdtGrid.MainGrid.AddColumn("ITEM_SIZE", "규격");
                editPrdtGrid.MainGrid.AddColumn("SUB_SIZE", "하위규격");
                editPrdtGrid.MainGrid.AddColumn("PSAG_CLS_NM", "발급사급구분", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("EDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editPrdtGrid.MainGrid.AddColumn("PTY", "발주수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editPrdtGrid.MainGrid.AddColumn("OUT_QTY", "출고/입고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editPrdtGrid.MainGrid.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                editPrdtGrid.MainGrid.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                editPrdtGrid.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                editPrdtGrid.MainGrid.AddColumn("PROJ_CD", "프로젝트코드", false);
                editPrdtGrid.MainGrid.AddColumn("REMK", "비고");
                editPrdtGrid.MainGrid.AddColumn("STO_MG_YN", "재고반영여부");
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

                editPrdtGrid.MainGrid.SetRepositoryItemCheckEdit("COM_YN");
                editPrdtGrid.MainGrid.SetEditable("COM_YN");
                editPrdtGrid.MainGrid.SetRepositoryItemCheckEdit("CLO_YN");

                editPrdtGrid.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                editPrdtGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExPart_KeyDown;
                editPrdtGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExPart_EditValueChanged;
                ((RepositoryItemButtonEdit)editPrdtGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExPart_ButtonClick;

                //창고코드
                editPrdtGrid.MainGrid.SetRepositoryItemLookUpEdit("WACD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD1200", GlobalVar.CorpCd, editPrdtGrid.MainGrid.GetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD")}, "선택");
                //프로젝트코드
                editPrdtGrid.MainGrid.SetRepositoryItemLookUpEdit("PROJ_CD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD1440", GlobalVar.CorpCd, editPrdtGrid.MainGrid.GetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PROJ_CD")}, "선택");
                //출고지시서전표
                editPrdtGrid.MainGrid.SetRepositoryItem("EDIR_NO", new RepositoryItemButtonEdit());
                editPrdtGrid.MainGrid.Columns["EDIR_NO"].ColumnEdit.KeyDown += gridExEdir_KeyDown;
                editPrdtGrid.MainGrid.Columns["EDIR_NO"].ColumnEdit.EditValueChanged += gridExEdir_EditValueChanged;
                ((RepositoryItemButtonEdit)editPrdtGrid.MainGrid.Columns["EDIR_NO"].ColumnEdit).ButtonClick += gridExEdir_ButtonClick;
               
                editPrdtGrid.MainGrid.Editable = true;
                editPrdtGrid.ButtonLinkVisible = false;
                editPrdtGrid.ButtonUnlinkVisible = false;
                editPrdtGrid.ButtonExportVisible = false;

                editPrdtGrid.MainGrid.SetEditable(new List<string>
                    {
                        "QTY", "UPR", "AMT", "REMK", "WACD", "PROJ_CD" , "ITEM_NM"
                    });                
                
                editPrdtGrid.MainGrid.SetWidth("ITEM_NM", 150);
                editPrdtGrid.MainGrid.SetWidth("ITEM_CD", 80);
                editPrdtGrid.MainGrid.SetWidth("ITEM_SIZE", 170);
                editPrdtGrid.MainGrid.SetWidth("QTY", 80);
                editPrdtGrid.MainGrid.SetWidth("EDIR_NO", 120);
                editPrdtGrid.MainGrid.SetWidth("REMK", 150);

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
            if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.PS.PS210210L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS210110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110210L10"))
            {
                editPrdtGrid.SetToolbarVisible(false);
            }
            else
            {
                editPrdtGrid.SetToolbarVisible(true);
                editPrdtGrid.ButtonAddVisible = true;
                editPrdtGrid.ButtonAddEnabled = true;
                editPrdtGrid.ButtonDeleteVisible = true;
                editPrdtGrid.ButtonDeleteEnabled = true;
                editPrdtGrid.SetEnable(true);
            }

            lueEiobCls.SetEnable(true);
            dteEiobDt.SetEnable(true);
            txtEiobNm.SetEnable(true);
            txtEiobVendNo.SetEnable(true);
            fteEiobEmpNo.SetEnable(true);
            ftxEiobOrgNo.SetEnable(true);
            txtRemk.SetEnable(true);

            dteEiobDt.EditValue = System.DateTime.Now.ToShortDateString();
            dteEiobDt.SetEnable(true);
            dteEiobDt.Focus();
            this.EditMode = Enums.EditModeEnum.New;

            if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.PS.PS210210L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS210110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110210L10"))
            {
                DataParam param = (DataParam)this.ReferData;
                txtEiobNo.EditValue = param.GetValue("EIOB_NO");
                DataLoad(param);
            }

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
				sendValue.USP_PD310110E10_A10 = dtParams;
				req.ProcParam.sendValue = sendValue;

				res = ServerProcRequest(req);

                string Eiob_Cls = res.GetData(0).Rows[0]["EIOB_CLS"].GetNullToEmpty();

                if (!res.IsError)
				{
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);

                        this.EditMode = Enums.EditModeEnum.Modify;
                        dteEiobDt.Focus();
                        lueEiobCls.SetEnable();

                        DataRequest req2 = new DataRequest();

                        dynamic sendValue2 = new ExpandoObject();
                        sendValue2.USP_PD310110E10_A20 = dtParams;
                        req2.ProcParam.sendValue = sendValue2;

                        DataResult res2 = ServerProcRequest(req2);
                        if (!res2.IsError)
                        {
                            DataTable dt = res2.GetData(0);
                            string EiobCls = lueEiobCls.EditValue.ToString();
                            if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.PS.PS210210L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS210110L10" || this.Owner.GetType().FullName == "GMINMES.View.PS.PS110210L10"))
                            {
                                DataTable dtMst = res2.GetData(0).Copy();
                                dt = dtMst.AsEnumerable().Where(row => row["EIOB_SQ"].GetNullToEmpty().ToString() == param1.GetValue("EIOB_SQ").GetNullToEmpty()).CopyToDataTable();
                                dt.Columns.Add("OUT_QTY");
                                //입고일경우 출고/입고수량 칸에 입고수량
                                if (EiobCls == "30")
                                {
                                    foreach (DataRow row in dt.Rows)
                                    {
                                        row["OUT_QTY"] = row["IQTY"];
                                    }
                                }
                                //출고일경우 출고/입고수량 칸에 출고수량
                                else if (EiobCls == "50")
                                {
                                    foreach (DataRow row in dt.Rows)
                                    {
                                        row["OUT_QTY"] = row["OQTY"];
                                    }
                                }
                                editPrdtGrid.DataSource = dt;
                            }
                            else
                            {
                                //입고일경우 출고/입고수량 칸에 입고수량
                                dt.Columns.Add("OUT_QTY");
                                if (EiobCls == "30")
                                {
                                    foreach (DataRow row in dt.Rows)
                                    {
                                        row["OUT_QTY"] = row["IQTY"];
                                    }
                                }
                                //출고일경우 출고/입고수량 칸에 출고수량
                                else if (EiobCls == "50")
                                {
                                    foreach (DataRow row in dt.Rows)
                                    {
                                        row["OUT_QTY"] = row["OQTY"];
                                    }
                                }
                                editPrdtGrid.DataSource = dt;
                                editPrdtGrid.BestFitColumns();
                            }
                            //수정모드일 경우 수정X,삭제만 가능 
                            controls.CallMethod("SetEnable");
                            editPrdtGrid.ButtonAddEnabled = false;
                            editPrdtGrid.ButtonDeleteEnabled = false;

                            //납품출고일때만 단가,금액,비고 활성화 >>하나푸드 요구사항
                            if(Eiob_Cls == "50")
                            {
                                editPrdtGrid.MainGrid.SetEditable(
                                    false,  "EDIR_NO", "EDIR_SQ", "QTY", "WACD", "PROJ_CD" , "ITEM_NM", "AMT"
                                );


                                //controls.CallMethod("SetEnable"); 이후에 EDIT FALSE로 바뀜
                                if (this.Owner != null && (this.Owner.GetType().FullName == "GMINMES.View.PD.PD310150L10"))
                                {
                                    dteEiobDt.SetEnable(true);
                                }
                            }
                            else
                            {
                                editPrdtGrid.MainGrid.SetEditable(false);
                            }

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
                    .DataTableColumnInputData("R_CRUD", EditMode == EditModeEnum.Modify ? "U10" : "I10");


                if (EiobCls == "50" && EditMode == EditModeEnum.Modify)  //납품출고이면서 수정일 경우만 값을 설정값으로 넘김
                {
                    foreach (DataRow item in editPrdtGrid.MainGrid.DataTable.Rows)
                    {
                        item["EIOB_DT"] = dteEiobDt.EditValue.GetNullToEmpty();
                    }
                }


                    DataTable dtDet = editPrdtGrid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("V_EIOB_CLS", EiobCls)
                    .DataTableColumnInputData("V_PORD_NO", "")
                    .DataTableColumnInputData("V_PORD_SQ", 0)
                    .DataTableColumnInputData("V_EIOB_DT", dteEiobDt.EditValue.GetNullToEmpty());
                //구매입고일 경우 출고지시번호 -> 발주전표번호로 값을 가져감
                if(EiobCls == "30")
                {
                    foreach (DataRow row1 in dtDet.Rows)
                    {
                        row1["V_PORD_NO"] = row1["V_EDIR_NO"].GetNullToEmpty();
                        row1["V_PORD_SQ"] = row1["V_EDIR_SQ"].GetNullToEmpty();
                        row1["V_EDIR_NO"] = "";
                        row1["V_EDIR_SQ"] = 0;
                    }
                }
                if (EiobCls == "50" && EditMode == EditModeEnum.Modify)  //납품출고이면서 수정일 경우만 값을 설정값으로 넘김
                {
                    foreach (DataRow row1 in dtDet.Rows)
                    {
                        row1["V_EIOB_DT"] = dteEiobDt.EditValue.GetNullToEmpty(); //납품출고일 경우 
                    }
                }

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310110E10_A10 = new object[] { dtMst, "V_EIOB_NO" };
                sendValue.USP_PD310110E10_A20 = dtDet;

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

                        callback(arg, data);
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
                    
                        sendValue.USP_PD310110E10_A20 = dtMst;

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

        #region // 로우 추가, 삭제  // 
        void editPrdtGrid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }
        void editPrdtGrid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editPrdtGrid.MainGrid.FocusedRowHandle < 0)
                return;

            editPrdtGrid.MainGrid.MainView.DeleteRow(editPrdtGrid.MainGrid.FocusedRowHandle);

        }

        private void AddNewRow()
        {
            editPrdtGrid.MainGrid.AddNewRow();
            editPrdtGrid.MainGrid.MainView.FocusedRowHandle = editPrdtGrid.MainGrid.MainView.RowCount - 1;
            editPrdtGrid.MainGrid.MainView.PostEditor();
            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();
            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "CLO_YN", "N");
            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "COM_YN", "N");
            editPrdtGrid.MainGrid.MainView.Focus();
        }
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
                        string EDIR_NO = editPrdtGrid.MainGrid.GetValue(i, "EDIR_NO").ToString();

                        //출고면 출고지시서 필수
                        if (Eiob_Cls == "50") 
                        {
                            if (EDIR_NO == "")
                            {
                                MsgBox.Show(string.Format("{0}행의 출고지시서 번호를 입력하세요: ", i + 1));
                                return false;
                            }
                        }

                        if (ITEM_CD == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 품목을 입력하세요: ", i + 1));
                            return false;
                        }
                        if (QTY == 0)
                        {
                            MsgBox.Show(string.Format("{0}행의 수량을 입력하세요. ", i + 1));
                            return false;
                        }
                        //반품일경우 수량 -로 입력
                        if (Eiob_Cls == "31" || Eiob_Cls == "51")
                        {
                            if (QTY > 0)
                            {
                                MsgBox.Show(string.Format("{0}행의 수량을 음수(-)로 입력하세요. ", i + 1));
                                return false;
                            }
                        }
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
        #region// 품목코드 가져오기
        void gridExPart_EditValueChanged(object sender, EventArgs e)
        {
            editPrdtGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }

        void gridExPart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExPartNmFind();
            }
        }

        void gridExPart_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExPartNmFind();
            }
        }

        void gridExPartNmFind()
        {
            try
            {
                editPrdtGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editPrdtGrid.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetVendItemUpr, new List<object> { GlobalVar.CorpCd, txtEiobVendNo.CodeId, editPrdtGrid.MainGrid.GetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM") });
            
                if (data != null)
                {
                    if (data.GetType() == typeof(DataParam))
                    {
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "WACD", ((DataParam)data).GetValue("WACD"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "ITEM_SIZE", ((DataParam)data).GetValue("ITEM_SIZE"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "SUB_SIZE", ((DataParam)data).GetValue("SUB_SIZE"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "UPR", ((DataParam)data).GetValue("UPR"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "PTY", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "EDIR_QTY", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "QTY", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "OUT_QTY", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "QTY_OLD", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "UPR_OLD", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "STO_MG_YN", ((DataParam)data).GetValue("STO_MG_YN"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "CLO_YN", "N");
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "COM_YN", "N");

                        editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                        editPrdtGrid.MainGrid.Focus();
                        editPrdtGrid.MainGrid.SetFocus(rowHandle, "QTY");
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "WACD", listDataParam.First().GetValue("WACD"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "ITEM_RV", listDataParam.First().GetValue("ITEM_RV"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "ITEM_SIZE", listDataParam.First().GetValue("ITEM_SIZE"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "SUB_SIZE", listDataParam.First().GetValue("SUB_SIZE"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "UPR", listDataParam.First().GetValue("UPR"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "EDIR_QTY", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "PTY", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "QTY", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "OUT_QTY", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "QTY_OLD", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "UPR_OLD", 0);
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "STO_MG_YN", listDataParam.First().GetValue("STO_MG_YN"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "CLO_YN", "N");
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "COM_YN", "N");

                        editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                        editPrdtGrid.MainGrid.Focus();

                        if (listDataParam.Count > 1)
                        {
                            foreach (var item in listDataParam.Skip(1))
                            {
                                editPrdtGrid.MainGrid.MainView.PostEditor();
                                editPrdtGrid.MainGrid.MainView.AddNewRow();
                                editPrdtGrid.MainGrid.MainView.Focus();
                                editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();
                                editPrdtGrid.MainGrid.MainView.FocusedRowHandle = editPrdtGrid.MainGrid.MainView.RowCount - 1;

                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", item.GetValue("WACD"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", item.GetValue("ITEM_CD"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", item.GetValue("ITEM_NM"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", item.GetValue("ITEM_RV"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", item.GetValue("ITEM_SIZE"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", item.GetValue("SUB_SIZE"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR", item.GetValue("UPR"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_QTY", 0);
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PTY", 0);
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "OUT_QTY", 0);
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY_OLD", 0);
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR_OLD", 0);
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "STO_MG_YN", item.GetValue("STO_MG_YN"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "CLO_YN", "N");
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "COM_YN", "N");

                                editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                                editPrdtGrid.MainGrid.Focus();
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
        #region// 출고지시서전표, 발주전표 가져오기
        void gridExEdir_EditValueChanged(object sender, EventArgs e)
        {
            gridExEdirNoFind();
        }

        void gridExEdir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExEdirNoFind();
            }
        }

        void gridExEdir_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExEdirNoFind();
            }
        }

        void gridExEdirNoFind()
        {
            try
            {
                int rowHandle = editPrdtGrid.MainGrid.FocusedRowHandle;
                editPrdtGrid.MainGrid.MainView.PostEditor();
                List<DataParam> returnValues = null;

                string Eiob_Cls = lueEiobCls.EditValue.GetNullToEmpty();
                string Vend_no = txtEiobVendNo.CodeId.GetNullToEmpty();
                if (Eiob_Cls == "")
                {
                    MsgBox.Show("수불구분을 선택해주세요.");
                    lueEiobCls.Focus();
                    return;
                }
                if (Vend_no == "")
                {
                    MsgBox.Show("업체를 선택해주세요.");
                    txtEiobVendNo.Focus();
                    return;
                }

                if (Eiob_Cls == "30")   // 구매입고
                {
                    DataParam dataList = new DataParam();
                    dataList.Add("PORD_VEND_NO", txtEiobVendNo.CodeId.GetNullToEmpty());
                    dataList.Add("PORD_VEND_NM", txtEiobVendNo.CodeName.GetNullToEmpty());
                    PD310110P30 form = new PD310110P30();
                    form.SetOpenFormSub(this, true, EditModeEnum.List, dataList);
                    form.ShowDialog();

                    if (form.DialogResult == DialogResult.OK)
                    {

                        if (form.ReturnDatas != null && form.ReturnDatas.Count > 0)
                        {
                            returnValues = form.ReturnDatas;
                        }

                        if (returnValues.GetType() == typeof(DataParam))
                        {
                            List<DataParam> listDataParam = returnValues as List<DataParam>;
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PORD_NO", listDataParam.First().GetValue("PORD_NO"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PORD_SQ", listDataParam.First().GetValue("PORD_SQ"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", listDataParam.First().GetValue("ITEM_RV"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", listDataParam.First().GetValue("ITEM_SIZE"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", listDataParam.First().GetValue("SUB_SIZE"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PSAG_CLS_NM", listDataParam.First().GetValue("PSAG_CLS_NM")); 
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", listDataParam.First().GetValue("WACD"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PTY", listDataParam.First().GetValue("EXC_QTY"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "OUT_QTY", listDataParam.First().GetValue("IQTY"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR", listDataParam.First().GetValue("UPR"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "AMT", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY_OLD", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR_OLD", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "CLO_YN", "N");
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "COM_YN", "N");
                            txtEiobVendNo.CodeId = returnValues.First().GetValue("PORD_VEND_NO");
                            txtEiobVendNo.CodeName = returnValues.First().GetValue("PORD_VEND_NM");

                            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                            editPrdtGrid.MainGrid.Focus();
                            editPrdtGrid.MainGrid.SetFocus(rowHandle, "QTY");
                        }
                        else if (returnValues.GetType() == typeof(List<DataParam>))
                        {
                            List<DataParam> listDataParam = returnValues as List<DataParam>;
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PORD_NO", listDataParam.First().GetValue("PORD_NO"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PORD_SQ", listDataParam.First().GetValue("PORD_SQ"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", listDataParam.First().GetValue("ITEM_RV"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", listDataParam.First().GetValue("ITEM_SIZE"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", listDataParam.First().GetValue("SUB_SIZE"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PSAG_CLS_NM", listDataParam.First().GetValue("PSAG_CLS_NM"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", listDataParam.First().GetValue("WACD"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PTY", listDataParam.First().GetValue("EXC_QTY"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "OUT_QTY", listDataParam.First().GetValue("IQTY"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR", listDataParam.First().GetValue("UPR"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "AMT", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY_OLD", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR_OLD", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "CLO_YN", "N");
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "COM_YN", "N");
                            txtEiobVendNo.CodeId = returnValues.First().GetValue("PORD_VEND_NO");
                            txtEiobVendNo.CodeName = returnValues.First().GetValue("PORD_VEND_NM");

                            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                            editPrdtGrid.MainGrid.Focus();

                            if (listDataParam.Count > 1)
                            {

                                foreach (var item in returnValues.Skip(1))
                                {
                                    editPrdtGrid.MainGrid.MainView.PostEditor();
                                    editPrdtGrid.MainGrid.MainView.AddNewRow();
                                    editPrdtGrid.MainGrid.MainView.Focus();
                                    editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();
                                    editPrdtGrid.MainGrid.MainView.FocusedRowHandle = editPrdtGrid.MainGrid.MainView.RowCount - 1;

                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PORD_NO", item.GetValue("PORD_NO"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PORD_SQ", item.GetValue("PORD_SQ"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", item.GetValue("ITEM_CD"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", item.GetValue("ITEM_NM"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", item.GetValue("ITEM_RV"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", item.GetValue("ITEM_SIZE"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", item.GetValue("SUB_SIZE"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PSAG_CLS_NM", item.GetValue("PSAG_CLS_NM"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", item.GetValue("WACD"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PTY", item.GetValue("EXC_QTY"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "OUT_QTY", item.GetValue("IQTY"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR", item.GetValue("UPR"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "AMT", 0);
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY_OLD", 0);
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR_OLD", 0);
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "CLO_YN", "N");
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "COM_YN", "N");
                                    txtEiobVendNo.CodeId = returnValues.First().GetValue("PORD_VEND_NO");
                                    txtEiobVendNo.CodeName = returnValues.First().GetValue("PORD_VEND_NM");

                                    editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                                    editPrdtGrid.MainGrid.Focus();
                                }
                            }
                        }
                        txtEiobVendNo.SetEnable(false);
                    }
                }
                else if (Eiob_Cls == "50" || Eiob_Cls == "51")  // 납품출고, 납품입고
                {
                    DataParam dataList = new DataParam();
                    dataList.Add("EDIR_VEND_NO", txtEiobVendNo.CodeId.GetNullToEmpty());
                    dataList.Add("EDIR_VEND_NM", txtEiobVendNo.CodeName.GetNullToEmpty());
                    PD310110P20 form = new PD310110P20();
                    form.SetOpenFormSub(this, true, EditModeEnum.List, dataList);
                    form.ShowDialog();

                    if (form.DialogResult == DialogResult.OK)
                    {

                        if (form.ReturnDatas != null && form.ReturnDatas.Count > 0)
                        {
                            returnValues = form.ReturnDatas;
                        }

                        if (returnValues.GetType() == typeof(DataParam))
                        {
                            List<DataParam> listDataParam = returnValues as List<DataParam>;
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_NO", listDataParam.First().GetValue("EDIR_NO"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_SQ", listDataParam.First().GetValue("EDIR_SQ"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", listDataParam.First().GetValue("ITEM_RV"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", listDataParam.First().GetValue("ITEM_SIZE"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", listDataParam.First().GetValue("SUB_SIZE"));
                            //editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", listDataParam.First().GetValue("WACD"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", "50");
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "REMK", listDataParam.First().GetValue("SM_REMK"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_QTY", listDataParam.First().GetValue("QTY"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PTY", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "OUT_QTY", listDataParam.First().GetValue("EOUT_QTY"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR", listDataParam.First().GetValue("UPR"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "AMT", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY_OLD", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR_OLD", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "CLO_YN", "N");
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "COM_YN", "N");
                            txtEiobVendNo.CodeId = returnValues.First().GetValue("EDIR_VEND_NO");
                            txtEiobVendNo.CodeName = returnValues.First().GetValue("EDIR_VEND_NM");

                            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                            editPrdtGrid.MainGrid.Focus();
                            editPrdtGrid.MainGrid.SetFocus(rowHandle, "QTY");
                        }
                        else if (returnValues.GetType() == typeof(List<DataParam>))
                        {
                            List<DataParam> listDataParam = returnValues as List<DataParam>;
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_NO", listDataParam.First().GetValue("EDIR_NO"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_SQ", listDataParam.First().GetValue("EDIR_SQ"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", listDataParam.First().GetValue("ITEM_RV"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", listDataParam.First().GetValue("ITEM_SIZE"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", listDataParam.First().GetValue("SUB_SIZE"));
                            //editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", listDataParam.First().GetValue("WACD"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", "50");
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "REMK", listDataParam.First().GetValue("SM_REMK"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_QTY", listDataParam.First().GetValue("QTY"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PTY", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "OUT_QTY", listDataParam.First().GetValue("EOUT_QTY"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR", listDataParam.First().GetValue("UPR"));
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "AMT", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY_OLD", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR_OLD", 0);
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "CLO_YN", "N");
                            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "COM_YN", "N");
                            txtEiobVendNo.CodeId = returnValues.First().GetValue("EDIR_VEND_NO");
                            txtEiobVendNo.CodeName = returnValues.First().GetValue("EDIR_VEND_NM");

                            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                            editPrdtGrid.MainGrid.Focus();

                            if (listDataParam.Count > 1)
                            {

                                foreach (var item in returnValues.Skip(1))
                                {
                                    editPrdtGrid.MainGrid.MainView.PostEditor();
                                    editPrdtGrid.MainGrid.MainView.AddNewRow();
                                    editPrdtGrid.MainGrid.MainView.Focus();
                                    editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();
                                    editPrdtGrid.MainGrid.MainView.FocusedRowHandle = editPrdtGrid.MainGrid.MainView.RowCount - 1;

                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_NO", item.GetValue("EDIR_NO"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_SQ", item.GetValue("EDIR_SQ"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", item.GetValue("ITEM_CD"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", item.GetValue("ITEM_NM"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", item.GetValue("ITEM_RV"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", item.GetValue("ITEM_SIZE"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", item.GetValue("SUB_SIZE"));
                                    //editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", item.GetValue("WACD"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "WACD", "50");
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "REMK", item.GetValue("SM_REMK"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PTY", 0);
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "EDIR_QTY", item.GetValue("QTY"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "OUT_QTY", item.GetValue("EOUT_QTY"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR", item.GetValue("UPR"));
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "AMT", 0);
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "QTY_OLD", 0);
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "UPR_OLD", 0);
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "CLO_YN", "N");
                                    editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "COM_YN", "N");
                                    txtEiobVendNo.CodeId = returnValues.First().GetValue("EDIR_VEND_NO");
                                    txtEiobVendNo.CodeName = returnValues.First().GetValue("EDIR_VEND_NM");

                                    editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                                    editPrdtGrid.MainGrid.Focus();
                                }
                            }
                        }
                        txtEiobVendNo.SetEnable(false);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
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

                decAmt = decQty * decUpr;

                if (decErQty != 0 && decErQty != null)
                {
                    if (decQty > decErQty - decOutQty)
                    {
                        MsgBox.Show("지시수량 중 출고가능한 수량이 초과됩니다.");
                    }
                }
                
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
        #region// 수불구분 체크
        void lueEiobCls_EditValueChanged(object sender, EventArgs e)
        {
            editPrdtGrid.MainGrid.MainView.DeleteRow(editPrdtGrid.MainGrid.FocusedRowHandle);
            editPrdtGrid.MainGrid.DataTable.AcceptChanges();
            AddNewRow();
            string strEiobCls = lueEiobCls.EditValue.GetNullToEmpty();
            bool boolChk = false;      //기본으로 입고
            string FieldNm = "";
            string FieldSq = "";
            if (editPrdtGrid.MainGrid.MainView.DataRowCount != 0)
            {
                if(editPrdtGrid.MainGrid.GetValue(editPrdtGrid.MainGrid.FocusedRowHandle, "EDIR_NO").GetNullToEmpty() != "")
                {
                    MsgBox.Show("작성한 수불전표내역은 삭제됩니다.");
                }
            }
            if (strEiobCls == "") return;

            DataRequest req = null;
            DataResult res = null;

            DataTable dtParams = FuncEx.lcGroupToDataTable()
                                       .DataTableColumnInputData("V_CD_CLS", "PD1300")
                                       .DataTableColumnInputData("V_CODE", strEiobCls)
                                       .DataTableColumnInputData("R_CRUD", "");

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_CD210110L10_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;

            res = ServerProcRequest(req);
            if (!res.IsError)
            {

                if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                {
                    txtEiobVendNo.SetEnable(true);
                    DataRow dr = res.GetData(0).Rows[0];
                    string EiobCls = dr["CD"].GetNullToEmpty();
                    if (EiobCls == "50" || EiobCls == "51")    //"납품출고", "납품반입"일때 출고지시번호 선택할 수 있음 : 반품을 위해 납품반입 추가
                    {
                        foreach (GridColumn item in editPrdtGrid.MainGrid.Columns)
                        {

                            if (item.FieldName == "PORD_NO" || item.FieldName == "PDIR_NO")
                            {
                                item.Caption = "출고지시번호";
                                item.FieldName = "EDIR_NO";
                                item.Name = "EDIR_NO";
                            }
                            else if (item.FieldName == "PORD_SQ" || item.FieldName == "PSQ")
                            {
                                item.Caption = "순번";
                                item.FieldName = "EDIR_SQ";
                                item.Name = "EDIR_SQ";
                            }

                        }

                        for (int i = 0; i < editPrdtGrid.MainGrid.MainView.DataRowCount; i++)
                        {

                            for (int j = 0; j < editPrdtGrid.MainGrid.Columns.Count; j++)
                            {
                                string ColumnNm = null;
                                ColumnNm = DomainResourceHandler.GetFieldName(editPrdtGrid.MainGrid.Columns[j].Name);
                                editPrdtGrid.MainGrid.SetValue(i, ColumnNm.Replace("COL_", ""), "");

                            }
                        }

                        editPrdtGrid.MainGrid.SetEditable(false, "ITEM_NM");
                        FieldNm = "EDIR";
                        boolChk = true;
                        editPrdtGrid.MainGrid.SetEditable(boolChk, "" + FieldNm + "_NO");
                        editPrdtGrid.MainGrid.SetEditable(boolChk, "" + FieldNm + "_SQ");
                        
                    }
                    else if (EiobCls == "30") //"구매입고"일때 발주전표번호 선택할 수 있음
                    {
                        foreach (GridColumn item in editPrdtGrid.MainGrid.Columns)
                        {

                            if (item.FieldName == "EDIR_NO" || item.FieldName == "PDIR_NO")
                            {
                                item.Caption = "발주전표번호";
                                item.FieldName = "PORD_NO";
                                item.Name = "PORD_NO";
                            }
                            else if (item.FieldName == "EDIR_SQ" || item.FieldName == "PSQ")
                            {
                                item.Caption = "순번";
                                item.FieldName = "PORD_SQ";
                                item.Name = "PORD_SQ";
                            }

                        }
                        editPrdtGrid.MainGrid.SetEditable(false, "ITEM_NM");
                        FieldNm = "PORD";
                        boolChk = true;
                        editPrdtGrid.MainGrid.SetEditable(boolChk, "" + FieldNm + "_NO");
                        editPrdtGrid.MainGrid.SetEditable(boolChk, "" + FieldNm + "_SQ");
                    }
                    else if (EiobCls == "10") //"생산입고"일때 품목검색, 필드명 수정
                    {
                        foreach (GridColumn item in editPrdtGrid.MainGrid.Columns)
                        {
                            if (item.FieldName == "EDIR_NO" || item.FieldName == "PORD_NO")
                            {
                                item.Caption = "생산지시번호";
                                item.FieldName = "PDIR_NO";
                                item.Name = "PDIR_NO";
                            }
                            else if (item.FieldName == "EDIR_SQ" || item.FieldName == "PORD_SQ")
                            {
                                item.Caption = "순번";
                                item.FieldName = "PSQ";
                                item.Name = "PSQ";
                            }
                    
                        }
                        editPrdtGrid.MainGrid.SetEditable(true, "ITEM_NM");
                        FieldNm = "PDIR";
                        boolChk = false;
                        editPrdtGrid.MainGrid.SetEditable(boolChk, "" + FieldNm + "_NO");
                        editPrdtGrid.MainGrid.SetEditable(boolChk, "PSQ");
                        txtEiobVendNo.SetEnable(true);
                    }
                    else
                    {
                        FieldNm = editPrdtGrid.MainGrid.Columns[5].FieldName;
                        FieldSq = editPrdtGrid.MainGrid.Columns[6].FieldName;
                        for (int i = 0; i < editPrdtGrid.MainGrid.MainView.DataRowCount; i++)
                        {

                            for (int j = 0; j < editPrdtGrid.MainGrid.Columns.Count; j++)
                            {
                                string ColumnNm = null;
                                ColumnNm = DomainResourceHandler.GetFieldName(editPrdtGrid.MainGrid.Columns[j].Name);
                                editPrdtGrid.MainGrid.SetValue(i, ColumnNm.Replace("COL_", ""), "");

                            }
                        }
                        editPrdtGrid.MainGrid.SetEditable(true, "ITEM_NM");
                        boolChk = false;
                        editPrdtGrid.MainGrid.SetEditable(boolChk, "" + FieldNm + "");
                        editPrdtGrid.MainGrid.SetEditable(boolChk, "" + FieldSq + "");
                        txtEiobVendNo.SetEnable(true);
                    }
                    editPrdtGrid.MainGrid.MainView.PostEditor();
                    editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();
                }
            }

        }
        #endregion
        #endregion

    }
}
