#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM150110E20
// Description  : 외주가공 발주등록폼
// Create By    : 2017.12.19 안경은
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

namespace GMINMES.View.PM
{
	public partial class PM150110E20 : BaseForm
	{
        #region Member
        Control[] controls = null;
        #endregion

        public PM150110E20()
		{
			InitializeComponent();
            lupDireCls.EditValueChanged += lupDireCls_EditValueChanged;

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            // 상세그리드 추가
            editdtlGrid.ActAddClicked += editPrdtGrid_ActAddClicked;
            // 상세그리드 삭제
            editdtlGrid.ActDeleteClicked += editPrdtGrid_ActDeleteClicked;

        }

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
		{
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = false,
                SaveAndClose = true,
                SaveAndNew = false,
                Delete = false,
                Confirm = false,
                Cancel = false,
                Next = false,
                Previous = false,
                Download = false,
                Copy = false,
                Refresh = false,
                Export = false,
                Print = false,
                Preview = false
            });
            // 자재발주서에서 참조할 때 처리
            if (this.MainParent.Contains("RM210150L10"))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Confirm = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    New = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Delete = false,
                    Export = true,
                    Print = true,
                    Preview = true
                });
            }
        }

        protected override void InitControls()
		{
            // 필수처리
            lcItemPordEmpNo.Tag = true;
            lcItemPordNo.Tag = false;
            lcItemPordDt.Tag = true;
            lcItemPordCls.Tag = true;
            lcItemPordOrgNo.Tag = true;
            lcItemPordVendNo.Tag = true;
            //lcItemDireCls.Tag = true;

            // 라벨처리
            SetFieldNames();

            // 입력금지
            txtPordNo.SetEnable(false);

            // 팝업
            txtPordEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, txtPordEmpNo.CodeName });
            // 다른 콘트롤에 동일값 할당
            txtPordEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtPordEmpNo.CodeId = param["EMP_NO"].ToString();
                    txtPordEmpNo.CodeName = param["EMP_NAME"].ToString();
                    txtPordOrgNo.CodeId = param["ORG_NO"].ToString();
                    txtPordOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            // 다른 콘트롤에 동일값 삭제
            txtPordEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtPordEmpNo.CodeId = "";
                txtPordEmpNo.CodeName = "";
                txtPordOrgNo.CodeId = "";
                txtPordOrgNo.CodeName = "";
            };
            //업체코드검색
            txtPordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, new List<object> { GlobalVar.CorpCd, txtPordVendNo.CodeName });

            //직납업체코드
            txtDireVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, new List<object> { GlobalVar.CorpCd, txtPordVendNo.CodeName });

            txtPordOrgNo.txtCodeNm.Properties.Buttons.Clear();
            txtPordOrgNo.txtCodeNm.SetEnable(false);
            spnVat.SetEnable(false);
            spnAmt.SetEnable(false);
            spnToAmt.SetEnable(false);
            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;

            // 자재발주서에서 참조할 때 처리
            if (this.MainParent.Contains("RM210150L10"))
            {
                controls.CallMethod("SetEnable");
            }

            spnVat.SetFormat("n0");
            spnAmt.SetFormat("n0");
            spnToAmt.SetFormat("n0");

            datPordDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            lupPordCls.EditValue = "30";
            txtPordNm.Clear();
            txtPordEmpNo.CodeId = GlobalVar.EmpNo;
            txtPordEmpNo.CodeName = GlobalVar.EmpNm;
            txtPordOrgNo.CodeId = GlobalVar.OrgNo;
            txtPordOrgNo.CodeName = GlobalVar.OrgNm;
            lupDireCls.EditValue = "10";
            spnVat.EditValue = 0;
            spnAmt.EditValue = 0;
            spnToAmt.EditValue = 0;
            this.Text = "발주서등록 Edit";
        }


        protected override void InitCombo()
		{
            lupPordCls.SetDefault();
            lupPordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv3, "PD1180", GlobalVar.CorpCd, "2");
                         
            //직납구분
            lupDireCls.SetDefault();
            lupDireCls.SetNullText("선택");
            lupDireCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1390", GlobalVar.CorpCd);
            if (lupDireCls.RowCount > 0) lupDireCls.SelectedIndex = 0;
        }
        protected override void InitGrid()
		{
            try
            {
                editdtlGrid.MainGrid.Init();
                editdtlGrid.MainGrid.AddColumn("PDIR_NO", "지시번호", false);
                editdtlGrid.MainGrid.AddColumn("PDIR_SQ", "지시순번", false);
                editdtlGrid.MainGrid.AddColumn("PORD_NO", "발주번호", false);
                editdtlGrid.MainGrid.AddColumn("PORD_SQ", "발주순번", HorzAlignment.Center);
                editdtlGrid.MainGrid.AddColumn("ITEM_NM", "품목명");
                editdtlGrid.MainGrid.AddColumn("ITEM_CD", "품목코드");
                editdtlGrid.MainGrid.AddColumn("ITEM_RV", "품목리비전");
                editdtlGrid.MainGrid.AddColumn("ITEM_SIZE", "규격");
                editdtlGrid.MainGrid.AddColumn("SUB_SIZE", "하위규격");
                editdtlGrid.MainGrid.AddColumn("UNIT_CLS_NM", "단위");
                editdtlGrid.MainGrid.AddColumn("WGT", "이론중량", HorzAlignment.Far, FormatType.Numeric, "n0");
                editdtlGrid.MainGrid.AddColumn("REAL_WGT", "실중량", HorzAlignment.Far, FormatType.Numeric, "n0");
                editdtlGrid.MainGrid.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editdtlGrid.MainGrid.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                editdtlGrid.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0");
                editdtlGrid.MainGrid.AddColumn("PSAG_CLS", "발주사급");
                editdtlGrid.MainGrid.AddColumn("PSAG_WACD", "사급창고");
                editdtlGrid.MainGrid.AddColumn("REQ_DT", "납품요구일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editdtlGrid.MainGrid.AddColumn("REQ_POSI", "납품장소");
                editdtlGrid.MainGrid.AddColumn("REMK", "비고");
                
                editdtlGrid.MainGrid.CellValueChanged += editdtlGrid_CellValueChanged;

                editdtlGrid.MainGrid.Columns["AMT"].ColumnEdit.EditValueChanged += gridExAmt_EditValueChanged;
                editdtlGrid.MainGrid.Columns["AMT"].ColumnEdit.KeyDown += gridExAmt_KeyDown;

                editdtlGrid.MainGrid.Columns["QTY"].ColumnEdit.EditValueChanged += gridExAmt_EditValueChanged;
                editdtlGrid.MainGrid.Columns["QTY"].ColumnEdit.KeyDown += gridExAmt_KeyDown;

                editdtlGrid.MainGrid.Columns["UPR"].ColumnEdit.EditValueChanged += gridExAmt_EditValueChanged;
                editdtlGrid.MainGrid.Columns["UPR"].ColumnEdit.KeyDown += gridExAmt_KeyDown;

                //품목명, 품목코드
                editdtlGrid.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                editdtlGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExPart_KeyDown;
                editdtlGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExPart_EditValueChanged;
                ((RepositoryItemButtonEdit)editdtlGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExPart_ButtonClick;

                //발주사급구분
                editdtlGrid.MainGrid.SetRepositoryItemLookUpEdit("PSAG_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD1450", GlobalVar.CorpCd});

                //발주사급구분이 바뀌었을때 선택으로 초기화 해주는 함수
                editdtlGrid.MainGrid.Columns["PSAG_CLS"].RealColumnEdit.EditValueChanged += (object sender, EventArgs e) =>
                {
                    editdtlGrid.MainGrid.MainView.SetRowCellValue(editdtlGrid.MainGrid.FocusedRowHandle, "PSAG_WACD", "");
                };

                //사급창고가 바뀌게 되면 알럿을 띄우고, 발주업체코드를 변경함
                //editdtlGrid.MainGrid.Columns["PSAG_WACD"].RealColumnEdit.EditValueChanged += (object sender, EventArgs e) =>
                //{
                //    txtPordVendNo.EditValue = "";
                //    ShowMsgBox("사급창고가 변경되었습니다. 발주업체를 다시 선택해주세요.");
                //};



                //공통코드에서 사급창고를 불러오는 틀만 정한다
                editdtlGrid.MainGrid.SetRepositoryItemLookUpEdit("PSAG_WACD", "ID", "NM", CodeHelpTypeEnum.None, new List<object> { "PD1200", GlobalVar.CorpCd });

                //사급창고 데이터를 실질적으로 불러오는 함수
                DataTable dtWaCdAll = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1200", GlobalVar.CorpCd });

                //사급창고 데이트를 둘로 복사한다.
                DataTable dtWaCd10 = dtWaCdAll.Clone();
                DataTable dtWaCd20 = dtWaCdAll.Clone();

                //CD_V1값에 따라 데이터를 나눈다.
                if (dtWaCdAll.AsEnumerable().Any(row => row["CD_V1"].GetNullToEmpty() == "1"))
                {
                    dtWaCd10 = dtWaCdAll.AsEnumerable().Where(row => row["CD_V1"].GetNullToEmpty() == "1")
                        .CopyToDataTable();
                }

                if (dtWaCdAll.AsEnumerable().Any(row => row["CD_V1"].GetNullToEmpty() == "2"))
                {
                    dtWaCd20 = dtWaCdAll.AsEnumerable().Where(row => row["CD_V1"].GetNullToEmpty() == "2")
                        .CopyToDataTable();
                }

                dtWaCd10 = dtWaCd10.SetEmptyRowAdd();
                dtWaCd20 = dtWaCd20.SetEmptyRowAdd();

                //발주사급에 따라 사급창고를 나누어 보여준다.
                editdtlGrid.MainGrid.MainView.CustomRowCellEdit += (object sender, CustomRowCellEditEventArgs e) =>
                {

                    string pSagCls = editdtlGrid.MainGrid.GetValue(e.RowHandle, "PSAG_CLS").GetNullToEmpty();

                    if (e.Column.FieldName == "PSAG_WACD")
                    {
                        if (pSagCls == "10")
                        {
                            (e.RepositoryItem as RepositoryItemLookUpEdit).DataSource = dtWaCd10;
                        }
                        else if (pSagCls == "20")
                        {
                            (e.RepositoryItem as RepositoryItemLookUpEdit).DataSource = dtWaCd20;
                        }
                    }
                };

                //사급창고 선택 시 납품장소 자동 불러오기
                editdtlGrid.MainGrid.Columns["PSAG_WACD"].RealColumnEdit.EditValueChanged += (object sender, EventArgs e) =>
                {
                    DataTable WacdPosi = dtWaCdAll.AsEnumerable().Where(row => row["CD_V1"].GetNullToEmpty() == "2" && row["ID"].GetNullToEmpty() == editdtlGrid.MainGrid.GetValue(editdtlGrid.MainGrid.FocusedRowHandle, "PSAG_WACD").GetNullToEmpty()).CopyToDataTable();
                    editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.FocusedRowHandle, "REQ_POSI", WacdPosi.Rows[0]["NM"].GetNullToEmpty());
                    txtPordVendNo.CodeName = WacdPosi.Rows[0]["NM"].GetNullToEmpty();
                    txtPordVendNo.CodeId = WacdPosi.Rows[0]["CD_V2"].GetNullToEmpty();
                    ShowMsgBox("사급창고가 변경되었습니다. 발주업체를 확인해주세요.");
                };
                //날짜             
                //editdtlGrid.MainGrid.SetRepositoryItemDateEdit("REQ_DT", "yyyy-MM-dd");

                editdtlGrid.MainGrid.BestFitColumns();
                editdtlGrid.MainGrid.Editable = true;
                editdtlGrid.ButtonLinkVisible = false;
                editdtlGrid.ButtonUnlinkVisible = false;
                editdtlGrid.ButtonAddEnabled = false;
                editdtlGrid.ButtonDeleteEnabled = false;
                editdtlGrid.ButtonExportVisible = false;

                // 수정가능한 필드 정의
                editdtlGrid.MainGrid.SetEditable(new List<string>
                {
                    "QTY", "REQ_DT", "REQ_POSI", "REMK", "UPR", "REAL_WGT", "PSAG_WACD"
                });

                editdtlGrid.MainGrid.SetWidth("ITEM_CD", 80);
                editdtlGrid.MainGrid.SetWidth("ITEM_NM", 140);
                editdtlGrid.MainGrid.SetWidth("ITEM_SIZE", 170);
                editdtlGrid.MainGrid.SetWidth("QTY", 80);
                editdtlGrid.MainGrid.SetWidth("REQ_DT", 100);
                editdtlGrid.MainGrid.SetWidth("REQ_POSI", 310);
                editdtlGrid.MainGrid.SetWidth("PSAG_CLS", 100);
                editdtlGrid.MainGrid.SetWidth("PSAG_WACD", 100);
                editdtlGrid.MainGrid.SetWidth("REMK", 160);

                editdtlGrid.MainGrid.MainView.Columns["QTY"].Tag = true;

                editdtlGrid.MainGrid.Columns["PORD_SQ"].Fixed = FixedStyle.Left;
                editdtlGrid.MainGrid.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
                editdtlGrid.MainGrid.Columns["ITEM_RV"].Fixed = FixedStyle.Left;
                editdtlGrid.MainGrid.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        protected override void DataInit()
		{
			txtPordNo.EditValue = null;

            txtPordNo.Clear();
            datPordDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            lupPordCls.EditValue = "20";
            txtPordNm.Clear();
            txtPordEmpNo.CodeId = GlobalVar.EmpNo;
            txtPordEmpNo.CodeName = GlobalVar.EmpNm;
            txtPordOrgNo.CodeId = GlobalVar.OrgNo;
            txtPordOrgNo.CodeName = GlobalVar.OrgNm;
            txtPordVendNo.Clear();
            txtVendRepr.Clear();
            lupDireCls.EditValue = "10";
            txtDireVendNo.Clear();
            txtDireAddr.Clear();
            txtDireRepr.Clear();

            spnVat.EditValue = 0;
            spnAmt.EditValue = 0;
            spnToAmt.EditValue = 0;
            txtRemk.Clear();

            editdtlGrid.MainGrid.DataSource = null;
            editdtlGrid.MainGrid.EmptyDataTableBinding(true);

            this.EditMode = Enums.EditModeEnum.New;
            spnToAmt.SetEnable(false);
            lupPordCls.SetEnable(false);
            datPordDt.Focus();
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

            // 작업지시서-> 발주처리
            try
            {
                req = new DataRequest();

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM150110E20_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);
                        spnToAmt.EditValue = spnAmt.EditValue.GetIntNullToZero() - spnVat.EditValue.GetIntNullToZero();
                        editdtlGrid.DataSource = res.GetData(0);
                        editdtlGrid.BestFitColumns();
                        if (this.EditMode == EditModeEnum.Modify)
                        {
                            editdtlGrid.MainGrid.Editable = false;
                            datPordDt.SetEnable(false);
                        }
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
            editdtlGrid.MainGrid.MainView.PostEditor();
            editdtlGrid.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc)==false) return;
            if (DataValidateEditDtlGrid() == false) return;

            DataRequest req = null;
			DataResult res = null;

			try
			{
                req = new DataRequest();
                DataTable dtPordMst = null;

                DataTable dtPordDt2 = editdtlGrid.MainGrid.DataTable;
                int V_AMT = 0;
                for (var i = 0; i < dtPordDt2.Rows.Count; i++)
                {
                    V_AMT += dtPordDt2.Rows[i]["AMT"].GetIntNullToZero();
                }
                dtPordMst = editdtlGrid.MainGrid.DataTable.SetParaRename()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_AMT", V_AMT)
                        .DataTableColumnInputData("V_VAT", V_AMT * 0.1)
                        .DataTableColumnInputData("V_PORD_NO", txtPordNo.EditValue)
                        .DataTableColumnInputData("V_PORD_DT", datPordDt.EditValue)
                        .DataTableColumnInputData("V_PORD_CLS", lupPordCls.EditValue)
                        .DataTableColumnInputData("V_PORD_NM", txtPordNm.EditValue)
                        .DataTableColumnInputData("V_PORD_EMP_NO", txtPordEmpNo.CodeId)
                        .DataTableColumnInputData("V_PORD_ORG_NO", txtPordOrgNo.CodeId)
                        .DataTableColumnInputData("V_PORD_VEND_NO", txtPordVendNo.CodeId)
                        .DataTableColumnInputData("V_VEND_REPR", txtVendRepr.EditValue)
                        .DataTableColumnInputData("V_REMK", txtRemk.EditValue)
                        .DataTableColumnInputData("V_DIRE_CLS", "10");
                
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM150110E20_A10 = dtPordMst;
                
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, null);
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
				if (res != null) { res.Dispose(); res = null; }
				if (req != null) { req.Dispose(); req = null; }
			}			
		}
		protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
		{
			if (txtPordNo.EditValue == null)
				return;

			DataRequest req = null;
			DataResult res = null;
			try
			{
                req = new DataRequest();

                DataTable dtPordMst = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");
                DataTable dtPordDtl = editdtlGrid.MainGrid.DataTable.SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "D10")
                    .DataTableColumnInputData("V_PORD_NO", txtPordNo.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM150110E20_A10 = new object[] { dtPordMst, "V_PORD_NO" };
                sendValue.USP_PM150110E20_A20 = dtPordDtl;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);
                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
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
				if (res != null) { res.Dispose(); res = null; }
				if (req != null) { req.Dispose(); req = null; }
			}	
		}
        #endregion

        #region // 상품명, 상품코드 //
        void gridExPart_EditValueChanged(object sender, EventArgs e)
        {
            editdtlGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }

        void gridExPart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExItemNmFind();
            }
        }
        void gridExPart_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExItemNmFind();
            }
        }

        void gridExItemNmFind()
        {
            try
            {
                editdtlGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editdtlGrid.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetVendItemUpr, new List<object> { GlobalVar.CorpCd, GlobalVar.EmpNo, txtPordVendNo.CodeId, editdtlGrid.MainGrid.GetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM") });

                if (data != null)
                {
                    if (data.GetType() == typeof(DataParam))
                    {
                        editdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_SIZE", ((DataParam)data).GetValue("ITEM_SIZE"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "SUB_SIZE", ((DataParam)data).GetValue("SUB_SIZE"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "UNIT_CLS_NM", ((DataParam)data).GetValue("UNIT_CLS_NM"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "UPR", Convert.ToDecimal(((DataParam)data).GetValue("UPR").GetDecimalNullToZero()));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "PSAG_CLS", "10");
                        editdtlGrid.MainGrid.SetValue(rowHandle, "PSAG_WACD", "10");
                        editdtlGrid.MainGrid.SetValue(rowHandle, "QTY", 0);
                        editdtlGrid.MainGrid.SetValue(rowHandle, "REQ_DT", DateTime.Now.ToString("yyyy-MM-dd"));

                        editdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                        editdtlGrid.MainGrid.Focus();
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;
                        editdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_SIZE", listDataParam.First().GetValue("ITEM_SIZE"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "SUB_SIZE", listDataParam.First().GetValue("SUB_SIZE"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "UNIT_CLS_NM", listDataParam.First().GetValue("UNIT_CLS_NM"));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "UPR", Convert.ToDecimal(listDataParam.First().GetValue("UPR").GetDecimalNullToZero()));
                        editdtlGrid.MainGrid.SetValue(rowHandle, "PSAG_CLS", "10");
                        editdtlGrid.MainGrid.SetValue(rowHandle, "PSAG_WACD", "10");
                        editdtlGrid.MainGrid.SetValue(rowHandle, "QTY", 0);
                        editdtlGrid.MainGrid.SetValue(rowHandle, "REQ_DT", DateTime.Now.ToString("yyyy-MM-dd"));

                        editdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                        editdtlGrid.MainGrid.Focus();

                        if (listDataParam.Count > 1)
                        {
                            foreach (var item in listDataParam.Skip(1))
                            {
                                editdtlGrid.MainGrid.MainView.PostEditor();
                                editdtlGrid.MainGrid.MainView.AddNewRow();
                                editdtlGrid.MainGrid.MainView.Focus();
                                editdtlGrid.MainGrid.MainView.UpdateCurrentRow();
                                editdtlGrid.MainGrid.MainView.FocusedRowHandle = editdtlGrid.MainGrid.MainView.RowCount - 1;

                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", item.GetValue("ITEM_CD"));
                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", item.GetValue("ITEM_NM"));
                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", item.GetValue("ITEM_SIZE"));
                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", item.GetValue("SUB_SIZE"));
                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "UNIT_CLS_NM", item.GetValue("UNIT_CLS_NM"));
                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "UPR", Convert.ToDecimal(item.GetValue("UPR").GetDecimalNullToZero()));
                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "REQ_DT", DateTime.Now.ToString("yyyy-MM-dd"));
                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "PSAG_CLS", "10");
                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "PSAG_WACD", "10");
                                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
                                editdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                                editdtlGrid.MainGrid.Focus();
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

        #region // 그리드 추가,삭제 //
        void editPrdtGrid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }
        void editPrdtGrid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editdtlGrid.MainGrid.FocusedRowHandle < 0)
                return;

            editdtlGrid.MainGrid.MainView.DeleteRow(editdtlGrid.MainGrid.FocusedRowHandle);

        }
        private void AddNewRow()
        {
            string VendNo = null;
            VendNo = txtPordVendNo.EditValue.GetNullToEmpty();
            if (VendNo == "")
            {
                MsgBox.Show("먼저 발주업체코드를 선택 해주세요.");
                return;
            }
            editdtlGrid.MainGrid.MainView.AddNewRow();
            editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "PSAG_CLS", "10");
            editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "PSAG_WACD", "10");
            editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "QTY", 0);
            editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "REQ_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editdtlGrid.MainGrid.MainView.PostEditor();
            editdtlGrid.MainGrid.MainView.UpdateCurrentRow();
            editdtlGrid.MainGrid.MainView.Focus();
        }
        #endregion

        #region // 그리드 필수체크 //
        private bool DataValidateEditDtlGrid()
        {
            try
            {
                if (editdtlGrid.MainGrid.RecordCount > 0)
                {
                    
                    for (int i = 0; i < editdtlGrid.MainGrid.MainView.DataRowCount; i++)
                    {
                        string PART_CD = editdtlGrid.MainGrid.GetValue(i, "ITEM_CD").ToString();
                        int QTY = editdtlGrid.MainGrid.GetValue(i, "QTY").GetIntNullToZero();
                        string UPR = editdtlGrid.MainGrid.GetValue(i, "UPR").ToString();
                        string AMT = editdtlGrid.MainGrid.GetValue(i, "AMT").ToString();
                        string REQ_DT = editdtlGrid.MainGrid.GetValue(i, "REQ_DT").ToString();
                        string PSAG_WACD = editdtlGrid.MainGrid.GetValue(i, "PSAG_WACD").ToString();


                        if (PART_CD == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 상품명을 입력하세요: ", i + 1));
                            return false;
                        }
                        if (QTY < 0)
                        {
                            MsgBox.Show(string.Format("-수량은 기입할 수 없습니다.: ", i + 1));
                            return false;
                        }
                        if (QTY == 0)
                        {
                            MsgBox.Show(string.Format("{0}행의 수량를 입력하세요.: ", i + 1));
                            return false;
                        }
                        if (AMT == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 금액을 입력하세요.: ", i + 1));
                            return false;
                        }
                        if (UPR == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 단가를 입력하세요.: ", i + 1));
                            return false;
                        }
                        if (REQ_DT == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 납품요구일자를 입력하세요.: ", i + 1));
                            return false;
                        }
                        if (PSAG_WACD == "")
                        {
                            MsgBox.Show(string.Format("사급창고를 선택하세요.: ", i + 1));
                            return false;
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

        #region // 금액 자동계산 //
        void gridExAmt_KeyDown(object sender, EventArgs e)
        {
            editdtlGrid.MainGrid.MainView.PostEditor();
            gridExAmtSum();
        }
        void gridExAmt_EditValueChanged(object sender, EventArgs e)
        {
            editdtlGrid.MainGrid.MainView.PostEditor();
            gridExAmtSum();
        }
        void gridExUpr_EditValueChanged(object sender, EventArgs e)
        {
            editdtlGrid.MainGrid.MainView.PostEditor();
            gridExCompute();
        }
        void gridExQty_EditValueChanged(object sender, EventArgs e)
        {
            editdtlGrid.MainGrid.MainView.PostEditor();
            gridExCompute();
        }
        void editdtlGrid_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            GridView view = (GridView)sender;
            int rowHandle = editdtlGrid.MainGrid.FocusedRowHandle;

            if (e.Column.FieldName == "QTY" || e.Column.FieldName == "UPR")
            {

                editdtlGrid.MainGrid.MainView.PostEditor();
                gridExCompute();
            }
        }

        void gridExCompute()
        {
            try
            {
                int rowHandle = editdtlGrid.MainGrid.FocusedRowHandle;
                int decQty = Convert.ToInt32(editdtlGrid.MainGrid.GetValue(rowHandle, "QTY").GetIntNullToZero());
                decimal decUpr = Math.Round(Convert.ToDecimal(editdtlGrid.MainGrid.GetValue(rowHandle, "UPR").GetDecimalNullToZero()),2);
                decimal decAmt = Math.Round(Convert.ToDecimal(editdtlGrid.MainGrid.GetValue(rowHandle, "AMT").GetDecimalNullToZero()),2);
                int decVat = 0;

                editdtlGrid.MainGrid.SetValue(rowHandle, "AMT", decQty * decUpr);
                for (int i = 0; i < editdtlGrid.MainGrid.MainView.DataRowCount-1; i++)
                {
                    decAmt = decAmt + editdtlGrid.MainGrid.GetValue(i, "AMT").GetIntNullToZero();
                }

                spnVat.EditValue = decAmt *  Convert.ToDecimal(0.1);
                decVat = spnVat.EditValue.GetIntNullToZero();
                spnToAmt.EditValue = decAmt;
                spnAmt.EditValue = decAmt + decVat;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        void gridExAmtSum()
        {
            try
            {
                decimal decAmt = 0;
                decimal decVat = 0;

                for (int i = 0; i <= editdtlGrid.MainGrid.MainView.DataRowCount - 1; i++)
                {
                    decAmt = decAmt + Convert.ToDecimal(editdtlGrid.MainGrid.GetValue(i, "AMT").GetDecimalNullToZero());
                }

                spnVat.EditValue = (decAmt * Convert.ToDecimal(0.1));
                decVat = spnVat.EditValue.GetIntNullToZero();
                spnToAmt.EditValue = decAmt;
                spnAmt.EditValue = decAmt + decVat;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        #endregion

        void lupDireCls_EditValueChanged(object sender, EventArgs e)
        {
            //TODO : Young WinForm 선택값에 따라 able/Enable 이벤트
            if (!string.IsNullOrEmpty(lupDireCls.EditValue.GetNullToEmpty()))
            {
                //20번이라면 당사라면 Enable
                if (lupDireCls.EditValue.GetNullToEmpty() == "20")
                {
                    txtDireVendNo.SetEnable(true);
                    txtDireAddr.SetEnable(true);
                    txtDireRepr.SetEnable(true);

                }
                //아니라면 able 시켜주면서 초기화
                else
                {
                    txtDireVendNo.SetEnable(false);
                    txtDireVendNo.CodeId = "";
                    txtDireVendNo.CodeName = "";
                    txtDireVendNo.EditValue = "";

                    txtDireAddr.SetEnable(false);
                    txtDireAddr.EditValue = "";
                    txtDireRepr.SetEnable(false);
                    txtDireRepr.EditValue = "";
                }
            }
            //Tag 되기 위해 다시 메서드 호출
            SetFieldNames();
        }

        private void PSAG_CLS_EditValueChanged(object sender, EventArgs e)
        {
            editdtlGrid.MainGrid.MainView.BeginUpdate();
            //발주사급이 사급용일시(PSAG_CLS = 20일때)
            if (editdtlGrid.MainGrid.GetValue(editdtlGrid.MainGrid.FocusedRowHandle, "PSAG_CLS").GetNullToEmpty() == "20")
            {
                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "PSAG_WACD", "20");
            }
            else
            {
                editdtlGrid.MainGrid.SetValue(editdtlGrid.MainGrid.MainView.FocusedRowHandle, "PSAG_WACD", "");
            }

            editdtlGrid.MainGrid.MainView.EndUpdate();
            editdtlGrid.MainGrid.PostEditor();
            editdtlGrid.MainGrid.MainView.UpdateCurrentRow();
        }

    }
}