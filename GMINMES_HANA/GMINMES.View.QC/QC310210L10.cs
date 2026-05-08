#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QC310210L10
// Description  : 작업이미지등록
// Create By    : 2018.08.23 김영회
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Enums;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using DevExpress.XtraEditors.Controls;
using DevExpress.Data;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;
using DevExpress.XtraBars;
using System.IO;

namespace GMINMES.View.QC
{
    public partial class QC310210L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
        public QC310210L10()
        {
            InitializeComponent();
            //차수리스트 그리드 이벤트
            gridM10.SelectionChanged += GridM10_SelectionChanged;

            //품질리스트 그리드 이벤트
            gridM11.MainGrid.SelectionChanged += MainGrid_SelectionChanged;
        }
        #endregion

        #region // 그리드 이벤트 //
        private void GridM10_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            //TXTBOX에 값 대입
            txtPdirNo.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO");
            txtPdirSq.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ");

            try
            {
                req = new DataRequest();
                DataTable dtParams = new DataTable().RowAdd().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PDIR_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO"))
                    .DataTableColumnInputData("V_PDIR_SQ", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ"));

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QC310210L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    //만약 불러온 데이터가 없다면, ActNew() 메서드 실행
                    if (res.GetData(0).Rows.Count <= 0)
                    {
                        ActNew();
                    }

                    //Grid11에 데이터 바인딩
                    gridM11.DataSource = res.GetData(0);
                    gridM11.BestFitColumns();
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
                CloseWait();
            }
        }

        private void MainGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            //TXTBOX에 값 대입
            txtPdirNo.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO");
            txtPdirSq.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ");

            try
            {
                req = new DataRequest();
                //저장된 이미지 리스트 불러오기
                DataTable dtParams = new DataTable().RowAdd().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PDIR_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO"))
                    .DataTableColumnInputData("V_PDIR_SQ", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ"))
                    .DataTableColumnInputData("V_SISP_SQ", gridM11.MainGrid.GetValue(gridM11.MainGrid.FocusedRowHandle, "SISP_SQ"));

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QC310210L10_A11 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    //Grid12에 데이터 바인딩
                    gridM12.DataSource = res.GetData(0).GetDataTableColumnConvert("DEAD_DT", typeof(DateTime)); 
                    DataRow dr = res.GetData(0).Rows[0];
                    txtWorkEmpNo.CodeId = dr["WORK_EMP_NO"].GetNullToEmpty();
                    txtWorkEmpNo.CodeName = dr["WORK_EMP_NM"].GetNullToEmpty();
                    datWorkDt.EditValue = dr["WORK_DT"].GetNullToEmpty();
                    dttWorkTt.EditValue = dr["WORK_TT"].GetNullToEmpty();
                    gridM12.BestFitColumns();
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
                CloseWait();
            }
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
		{
			SetToolbarButtons(new Models.ToolbarButtons()
			{
				Save = false,
				SaveAndClose = false,
				SaveAndNew = false,
				Cancel = false,
				Delete = false,
				Confirm = false,
				Next = false,
				Previous = false,
				Download = false,
                New = false,
                Export = true,
                Print = true,
                Preview = true
                
            });
		}

        protected override void InitCombo()
        {
            try
            {
                //지시구분
                lupPdirCls.SetDefault();
                lupPdirCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1020", GlobalVar.CorpCd);
                //제품구분
                lupItemmCls.SetDefault();
                lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                //등록자
                txtWorkEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtWorkEmpNo.CodeName });
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {
            try
			{
                SetFieldNames();
                lcItemWorkEmpNo.Tag = true;
                chkComYn.EditValue = "";
                datPdirDt.EditFrValue = DateTime.Now.AddDays(-7);
                datPdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                txtWorkEmpNo.CodeId = GlobalVar.EmpNo;
                txtWorkEmpNo.CodeName = GlobalVar.EmpNm;
                chkComYn.EditValue = "";
                txtPdirNo.SetEnable(false);
                txtPdirSq.SetEnable(false);
                lcItemWorkEmpNo.Tag = true;

                datWorkDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
                dttWorkTt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;
                //등록자
                txtWorkEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, txtWorkEmpNo.CodeName });
                txtWorkEmpNo.EditValueChanged += (object value) =>
                {
                    DataParam param = value as DataParam;
                    if (param != null)
                    {
                        txtWorkEmpNo.CodeId = param["ID"].GetNullToEmpty();
                        txtWorkEmpNo.CodeName = param["NM"].GetNullToEmpty();
                    }
                };
                txtWorkEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
                {
                    txtWorkEmpNo.CodeId = "";
                    txtWorkEmpNo.CodeName = "";
                };

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
		
		protected override void InitGrid()
        {
			try
			{
                gridM10.Init();
                gridM10.AddColumn("PDIR_NO", "지시번호", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("PDIR_CLS_NM", "지시구분명");
                gridM10.AddColumn("PDIR_DT", "지시일자", HorzAlignment.Center);
                gridM10.AddColumn("PROC_NM", "지시공정명");
                gridM10.AddColumn("ITEM_CD", "제품코드");
                gridM10.AddColumn("ITEM_NM", "제품코드명");
                gridM10.AddColumn("ITEM_RV", "리비전");
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("TEAM_CLS_NM", "관리팀명");
                gridM10.AddColumn("ITEMM_CLS_NM", "제품구분명", HorzAlignment.Center);
                gridM10.AddColumn("PD_STDT", "생산시작일자", HorzAlignment.Center);
                gridM10.AddColumn("PD_ENDT", "생산종료일자", HorzAlignment.Center);
                gridM10.AddColumn("ROUTE_CD", "라우팅코드명", HorzAlignment.Center);
                gridM10.AddColumn("WORK_CLS", "자작구분", false); 
                gridM10.AddColumn("JWRK_QTY", "가용수량", HorzAlignment.Far, FormatType.Numeric, "N0");
                gridM10.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("S_PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("S_GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("S_BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("REMK", "비고");
                gridM10.AddColumn("LPR_NM", "최종공정", HorzAlignment.Center);
                gridM10.AddColumn("COM_NM", "완료", HorzAlignment.Center);
                gridM10.AddColumn("SOUR_CLS_NM", "근거구분");
                gridM10.AddColumn("CPLAN_NO", "출하계획번호", HorzAlignment.Center);
                gridM10.AddColumn("PLAN_NO", "생산계획번호", HorzAlignment.Center);

                gridM10.SetWidth("PDIR_QTY", 80);
                gridM10.SetWidth("S_PRO_QTY", 80);
                gridM10.SetWidth("S_GOD_QTY", 80);
                gridM10.SetWidth("S_BAD_QTY", 80);
                gridM10.SetWidth("REMK", 160);

                gridM10.BestFitColumns();

                gridM10.Columns["PDIR_NO"].Fixed = FixedStyle.Left;
                gridM10.Columns["PDIR_SQ"].Fixed = FixedStyle.Left;

                //좌측 공정품질확인사항 리스트 영역
                gridM11.MainGrid.AddColumn("PDIR_NO", "지시번호", false);
                gridM11.MainGrid.AddColumn("PDIR_SQ", "순번", false);
                gridM11.MainGrid.AddColumn("SISP_SQ", "차수", HorzAlignment.Center, FormatType.Numeric, "0");
                gridM11.MainGrid.AddColumn("WORK_EMP_NM", "등록자", HorzAlignment.Center);
                gridM11.MainGrid.AddColumn("WORK_DT", "작업일시", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd HH:mm");
                gridM11.MainGrid.AddColumn("STUS_DT", "상태일자", HorzAlignment.Center);

                gridM11.MainGrid.SetWidth("WORK_DT", 150);
                gridM11.MainGrid.SetWidth("STUS_DT", 80);
                gridM11.MainGrid.SetWidth("WORK_EMP_NM", 80);

                //우측 공정확인항목 리스트
                gridM12.MainGrid.AddColumn("SISP_AQ", "항번", HorzAlignment.Center, FormatType.Numeric, "0");
                gridM12.MainGrid.AddColumn("SISP_CLS", "검사항목");
                gridM12.MainGrid.AddColumn("SISP_YN", "검사상태");
                gridM12.MainGrid.AddColumn("ACTI_CONT", "조치사항");
                gridM12.MainGrid.AddColumn("SISP_EMP_NM", "책임자");
                gridM12.MainGrid.AddColumn("SISP_EMP_NO", "책임자코드");
                gridM12.MainGrid.AddColumn("DEAD_DT", "기한", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");

                //gridM12.MainGrid.SetRepositoryItemDateEdit("DEAD_DT", "d");
                //gridM12 EditAble
                //gridM12.MainGrid.SetEditable(new List<string>
                //{
                //    "SISP_YN", "ACTI_CONT", "SISP_YN", "DEAD_DT", "SISP_EMP_NM"
                //});

                gridM12.MainGrid.SetRepositoryItemLookUpEdit("SISP_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "PM2590", GlobalVar.CorpCd, gridM12.MainGrid.GetValue(gridM12.MainGrid.MainView.FocusedRowHandle, "SISP_CLS") });

                gridM12.MainGrid.SetRepositoryItemLookUpEdit("SISP_YN", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "PM2580", GlobalVar.CorpCd, gridM12.MainGrid.GetValue(gridM12.MainGrid.MainView.FocusedRowHandle, "SISP_YN") });

                ////책임자명, 책임자코드
                //gridM12.MainGrid.SetRepositoryItem("SISP_EMP_NM", new RepositoryItemButtonEdit());
                //gridM12.MainGrid.Columns["SISP_EMP_NM"].ColumnEdit.KeyDown += gridM12Emp_KeyDown;
                //gridM12.MainGrid.Columns["SISP_EMP_NM"].ColumnEdit.EditValueChanged += gridM12Emp_EditValueChanged;
                //((RepositoryItemButtonEdit)gridM12.MainGrid.Columns["SISP_EMP_NM"].ColumnEdit).ButtonClick += gridM12Emp_ButtonClick;

                //gridM12.MainGrid.MainView.Columns["SISP_EMP_NO"].Tag = ValiType.Require;
                //gridM12.MainGrid.MainView.Columns["SISP_YN"].Tag = ValiType.Require;

                txtWorkEmpNo.SetEnable(false);
                datWorkDt.SetEnable(false);
                dttWorkTt.Enabled = false;

                gridM11.MainGrid.BestFitColumns();

                gridM11.SetToolbarVisible(false);
                gridM12.SetToolbarVisible(false);

            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R01")
                                        .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QC310210L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetData(0).Rows.Count <= 0)
                    {
                        ShowMsgBox("조회 결과가 없습니다.");
                        gridM11.Clear();
                        gridM12.Clear();
                        txtPdirNo.EditValue = "";
                        txtPdirSq.EditValue = "";
                        datWorkDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
                        txtWorkEmpNo.EditValue = "";
                    }
                    gridM10.DataSource = res.GetData(0);
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM10.BestFitColumns();
                    SetRecords(gridM10.TotalRecords, gridM10.CurrentRecords);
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
                CloseWait();
            }
        }
        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridM12.MainGrid.MainView.PostEditor();
            gridM12.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(gridM12.MainGrid) == false) return;
            if (DataValidate(lcTabPageItem1) == false) return;

            DataRequest req = null;
            DataResult res = null;

            //변경 내용이 있는지 확인
            if (gridM12.MainGrid.DataTable.GetStateAddToDataTable().Rows.Count < 1)
            {
                ShowMsgBox("변경된 내용이 없습니다.");
                return;
            }

            try
            {
                req = new DataRequest();

                DataTable dtMst = new DataTable().RowAdd().DataTableColumnInputData("PDIR_NO", txtPdirNo.EditValue.GetNullToEmpty())
                                                          .DataTableColumnInputData("PDIR_SQ", txtPdirSq.EditValue.GetNullToEmpty())
                                                          .DataTableColumnInputData("SISP_SQ", gridM11.MainGrid.GetValue(gridM11.MainGrid.FocusedRowHandle, "SISP_SQ"))
                                                          .DataTableColumnInputData("R_CRUD", "I10")
                                                          .DataTableColumnInputData("WORK_EMP_NO", txtWorkEmpNo.CodeId.GetNullToEmpty())
                                                          .DataTableColumnInputData("WORK_EMP_NM", txtWorkEmpNo.CodeName.GetNullToEmpty())
                                                          .DataTableColumnInputData("WORK_DT", datWorkDt.EditValue)
                                                          .DataTableColumnInputData("WORK_TT", dttWorkTt.EditValue)
                                                          .SetParaRename().Copy();

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_QC310210L10_A10", dtMst
                    , "RTN_AQ", "USP_QC310210L10_A11", "V_SISP_SQ"));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    try
                    {
                        //RTN_AQ 값을 가져와 변수에 저장
                        decimal rtnSq = rtn.data.GetData(0).Rows[0]["RTN_AQ"].GetNullToZero();
                        //I, U 구분자
                        var iuCls = "";

                        //CHEK_SQ 0=신규, ""=최초, 1<= 업데이트
                        if (gridM12.MainGrid.GetValue(gridM11.MainGrid.FocusedRowHandle, "SISP_SQ").GetNullToEmpty() == "0" || gridM12.MainGrid.GetValue(gridM11.MainGrid.FocusedRowHandle, "SISP_SQ").GetNullToEmpty() == "")
                        {
                            iuCls = "I10";

                        }
                        else
                        {
                            iuCls = "U10";
                            //업데이트 이므로 CHEK_SQ는 현재 FocusedRow값
                            rtnSq = gridM11.MainGrid.GetValue(gridM11.MainGrid.FocusedRowHandle, "SISP_SQ").GetNullToZero();
                        }

                        DataTable dtDst = gridM12.MainGrid.DataTable.DataTableColumnInputData("PDIR_NO", txtPdirNo.EditValue.GetNullToEmpty())
                                                                 .DataTableColumnInputData("PDIR_SQ", txtPdirSq.EditValue.GetNullToEmpty())
                                                                 .DataTableColumnInputData("WORK_DT", datWorkDt.EditValue)
                                                                 .DataTableColumnInputData("WORK_TT", dttWorkTt.EditValue)
                                                                 .DataTableColumnInputData("WORK_EMP_NO", txtWorkEmpNo.EditValue.GetNullToEmpty())
                                                                 .DataTableColumnInputData("SISP_SQ", rtnSq)
                                                                 .DataTableColumnInputData("R_CRUD", iuCls)
                                                                 .SetParaRename().Copy();

                        List<SendDataV2> list2 = new List<SendDataV2>();
                        list2.Add(new SendDataV2("USP_QC310210L10_A11", dtDst));
                        ReturnData rtn2 = ProcCall(list2);
                        GridM10_SelectionChanged(null, null);
                    }
                    catch (Exception ex)
                    {
                        ShowErrBox(ex);
                    }
                    ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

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

        }
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            if (gridM11.MainGrid.DataTable.Rows.Count < 1)
            {
                ShowMsgBox("선택된 항목이 없습니다.");
                return;
            }

            try
            {
                req = new DataRequest();

                DataTable dtDst = new DataTable().RowAdd().DataTableColumnInputData("PDIR_NO", txtPdirNo.EditValue.GetNullToEmpty())
                                         .DataTableColumnInputData("PDIR_SQ", txtPdirSq.EditValue.GetNullToEmpty())
                                         .DataTableColumnInputData("SISP_SQ", gridM11.MainGrid.GetValue(gridM11.MainGrid.FocusedRowHandle, "SISP_SQ").GetNullToZero())
                                         .DataTableColumnInputData("R_CRUD", "D10")
                                         .SetParaRename().Copy();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QC310210L10_A11 = dtDst;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        GridM10_SelectionChanged(null, null);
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
        protected override void ActNew()
        {
            gridM12.MainGrid.DataTable.Clear();
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            if (gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO").GetNullToEmpty() == "")
            {
                ShowMsgBox("조회된 생산실적이 없습니다.");
                return;
            }

            //TXTBOX에 값 초기화
            txtPdirNo.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO");
            txtPdirSq.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ");
            txtWorkEmpNo.CodeName = "";
            txtWorkEmpNo.CodeId = "";
            datWorkDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            dttWorkTt.EditValue = DateTime.Now.ToString("00:00");

            try
            {
                req = new DataRequest();
                //저장된 이미지 리스트 불러오기
                DataTable dtParams = new DataTable().RowAdd().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PDIR_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO"))
                    .DataTableColumnInputData("V_PDIR_SQ", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ"))
                    .DataTableColumnInputData("V_SISP_SQ", 0);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QC310210L10_A11 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    //Grid12에 데이터 바인딩
                    gridM12.DataSource = res.GetData(0).GetDataTableColumnConvert("DEAD_DT", typeof(DateTime));
                    DataRow dr = res.GetData(0).Rows[0];
                    txtWorkEmpNo.CodeId = dr["WORK_EMP_NO"].GetNullToEmpty();
                    txtWorkEmpNo.CodeName = dr["WORK_EMP_NM"].GetNullToEmpty();
                    datWorkDt.EditValue = dr["WORK_DT"].GetNullToEmpty();
                    dttWorkTt.EditValue = dr["WORK_TT"].GetNullToEmpty();
                    gridM12.BestFitColumns();
                    gridM12.MainGrid.DataTable.AcceptChanges();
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
                CloseWait();
            }
        }
        #endregion

        #region // 책임자, 책임자코드 //
        void gridM12Emp_EditValueChanged(object sender, EventArgs e)
        {
            gridM12.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM12.MainGrid.SetValue(gridM12.MainGrid.FocusedRowHandle, "SISP_EMP_NO", null);
            }
        }
        void gridM12Emp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridM12EmpNmFind();
            }
        }
        void gridM12Emp_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridM12EmpNmFind();
            }
        }
        void gridM12EmpNmFind()
        {
            try
            {
                gridM12.MainGrid.MainView.PostEditor();
                int rowHandle = gridM12.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400m, new List<object> { GlobalVar.CorpCd, gridM12.MainGrid.GetValue(gridM12.MainGrid.MainView.FocusedRowHandle, "SISP_EMP_NM") });
                if (data != null)
                {
                    gridM12.MainGrid.SetValue(rowHandle, "SISP_EMP_NO", ((DataParam)data).GetValue("ID"));
                    gridM12.MainGrid.SetValue(rowHandle, "SISP_EMP_NM", ((DataParam)data).GetValue("NM"));
                    gridM12.MainGrid.MainView.UpdateCurrentRow();
                    gridM12.MainGrid.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region //회수관리절차 버튼 이벤트//
        private void btn_click(object sender, EventArgs e)
        {
            new QC310210P10();
        }
        #endregion
    }
}