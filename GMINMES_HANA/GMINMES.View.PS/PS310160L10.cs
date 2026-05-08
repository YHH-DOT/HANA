#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PS310160L10
// Description  : 매출마감현황표
// Create By    : 2020.07.24 Lee jae ro
// Modify By    : 2020.07.24 이재로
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

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraEditors.Controls;

using GMINMES.View.Bases;
using GMINMES.View.SM;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;
using GMINMES.View.Controls;
using GMINMES.Win.Reports;
using GMINMES.View.Handler;
using DevExpress.XtraGrid.Views.Grid;

#endregion

namespace GMINMES.View.PS
{
    public partial class PS310160L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public PS310160L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            // 상세화면등 처리
            gridM10.RowClick += gridEx_RowClick;
            // 페이징
            gridM10.PagingChanged += gridEx_PagingChanged;
            //작업지시서 출력 이벤트
            btnMrp.Click += (sender, args) =>
            {
                if (gridM10.GetValue(gridM10.FocusedRowHandle, "ITEM_CD").GetNullToEmpty() != "")
                {
                    DataParam dtParams = new DataParam();
                    dtParams.Add("PDIR_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO").GetNullToEmpty());
                    dtParams.Add("DISP_CLS", "1");
                    dtParams.Add("ITEM_CD", gridM10.GetValue(gridM10.FocusedRowHandle, "ITEM_CD").GetNullToEmpty());
                    dtParams.Add("ITEM_RV", gridM10.GetValue(gridM10.FocusedRowHandle, "ITEM_RV").GetNullToEmpty());
                    dtParams.Add("PQTY", gridM10.GetValue(gridM10.FocusedRowHandle, "PQTY").GetNullToZero());
                    dtParams.Add("BOM_RV", gridM10.GetValue(gridM10.FocusedRowHandle, "BOM_RV").GetNullToEmpty());
                    dtParams.Add("BOM_CD", gridM10.GetValue(gridM10.FocusedRowHandle, "BOM_CD").GetNullToEmpty());
                    dtParams.Add("BOM_YN", "Y");
                    ReportLib.PM150110P10(dtParams);
                }
                else
                {
                    MsgBox.Show("작업지시서를 선택해주세요.");
                }
            };
        }
        #endregion

        //---------------------------------------------------------------------
        // 초기화
        //---------------------------------------------------------------------
        #region InitButtons
        protected override void InitButtons()
        {
            //가용버튼 설정
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = true,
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
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            try
            {
                //레이블 명칭 설정
                SetFieldNames();
                //거래처 찾기
                txtRordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtRordVendNo.CodeName });
                //부서찾기
                txtRordOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, txtRordOrgNo.CodeName });
                //담당자찾기
                txtRordEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", new List<object> { GlobalVar.CorpCd, txtRordEmpNo.CodeName });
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
            gridM10.MainGrid.MainView.PostEditor();
            gridExCompute();
        }

        void gridExUpr_EditValueChanged(object sender, EventArgs e)
        {
            gridM10.MainGrid.MainView.PostEditor();
            gridExUprCompute();
        }
        

        void gridExCompute()
        {
            try
            {

                int rowHandle = gridM10.FocusedRowHandle;
                decimal decQty = gridM10.GetValue(rowHandle, "QTY").GetDecimalNullToZero();
                decimal decErQty = gridM10.GetValue(rowHandle, "EDIR_QTY").GetDecimalNullToZero();
                decimal decOutQty = gridM10.GetValue(rowHandle, "OUT_QTY").GetDecimalNullToZero();
                decimal decUpr = gridM10.GetValue(rowHandle, "UPR").GetDecimalNullToZero();

                if (decErQty != 0 && decErQty != null)
                {
                    if (decQty > decErQty - decOutQty)
                    {
                        MsgBox.Show("지시수량 중 출고가능한 수량이 초과됩니다.");
                        //editPrdtGrid.MainGrid.SetValue(rowHandle, "QTY", 0);
                        //return;
                    }
                }

                gridM10.SetValue(rowHandle, "AMT", decQty * decUpr);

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
                int rowHandle = gridM10.FocusedRowHandle;
                decimal decQty = gridM10.GetValue(rowHandle, "QTY").GetDecimalNullToZero();
                decimal decsqr = gridM10.GetValue(rowHandle, "SQUS").GetDecimalNullToZero();  //용적넓이
                decimal decUpr = gridM10.GetValue(rowHandle, "UPR").GetDecimalNullToZero();

                gridM10.SetValue(rowHandle, "AMT", decsqr * decUpr);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }
        #endregion       

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();
            //if (gridM10.GetValue(gridM10.FocusedRowHandle, "VIOB_CLS").GetIntNullToZero() == 20)
            //{
            //    ShowMsgBox("세금계산서 신고 후 수정을 할수 없습니다.");
            //    return;
            //}


            //for (int i = 0; i < gridScloVendNoDetail.MainGrid.MainView.RowCount; i++)
            //{
            //    if (gridScloVendNoDetail.MainGrid.MainView.GetDetailView(i, 0) != null)
            //    {
            //        gridScloVendNoDetail.MainGrid.MainView.GetDetailView(i, 0).PostEditor();
            //        gridScloVendNoDetail.MainGrid.MainView.GetDetailView(i, 0).UpdateCurrentRow();
            //    }
            //}



            //dtDtlSave.AcceptChanges();
            int RowHandle = gridM10.FocusedRowHandle;

            DataTable dtMstSave = new DataTable().RowAdd()
                                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                                    .DataTableColumnInputData("V_UPR", gridM10.GetValue(RowHandle, "UPR"))
                                    .DataTableColumnInputData("V_AMT", gridM10.GetValue(RowHandle, "AMT"))
                                    .DataTableColumnInputData("R_CRUD", "U10");

            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_PD310110E10_A20", dtMstSave));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                ShowMsgBox("처리 되었습니다.");
                DataLoad(null);
            }
            else
            {
                ShowErrBox(rtn.errorMessage);
            }
        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //수주구분 초기화
                lupRordCls.SetDefault();
                lupRordCls.SetNullText("All");
                lupRordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1010", GlobalVar.CorpCd);

                //지역구분초기화
                lupRegnCls.SetDefault();
                lupRegnCls.SetNullText("All");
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
            // 컨트롤 초기화
            controls.CallMethod("Clear");
            // 수주날자 초기화
            dteRordDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
            dteRordDt.DateToEdit.DateTime = DateTime.Now;
            // 납기일자 초기화
            dteReqDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-3);
            dteReqDt.DateToEdit.DateTime = DateTime.Now.AddDays(+3);
            //완료여부 초기화
            chkComYn.EditValue = "";
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridM10.Init();
            gridM10.ShowPaging = true;
            gridM10.SetPageSize(100);

            gridM10.ShowFooter = true;            
                     
            gridM10.AddColumn("CHK", "선택");
            gridM10.AddColumn("CORP_CD",false);
            gridM10.AddColumn("RORD_NO");
            gridM10.AddColumn("RORD_SQ", HorzAlignment.Center);
            gridM10.AddColumn("ITEM_CD");
            gridM10.AddColumn("ITEM_NM");
            gridM10.AddColumn("ITEM_RV");
            gridM10.AddColumn("ITEM_SIZE");
            gridM10.AddColumn("SUB_SIZE");
            gridM10.AddColumn("TEAM_CLS_NM");
            gridM10.AddColumn("RORD_DT", HorzAlignment.Center, FormatType.DateTime, "d");
            gridM10.AddColumn("RORD_CLS");
            gridM10.AddColumn("RORD_CLS_NM", HorzAlignment.Center);
            gridM10.AddColumn("CAU_RORD_NO", "원인수주번호", HorzAlignment.Center);
            gridM10.AddColumn("EIOB_NO", "수불전표", HorzAlignment.Center);
            gridM10.AddColumn("CAU_RORD_SQ", "순번");
            gridM10.AddColumn("PROV_CLS_NM", "사급구분", HorzAlignment.Center);
            gridM10.AddColumn("RORD_ORG_NO");
            gridM10.AddColumn("RORD_ORG_NM");
            gridM10.AddColumn("RORD_EMP_NO");
            gridM10.AddColumn("RORD_EMP_NM");
            gridM10.AddColumn("RORD_VEND_NO");
            gridM10.AddColumn("RORD_VEND_NM");
            gridM10.AddColumn("VEND_REPR");
            gridM10.AddColumn("RCV_REPR"); 
            gridM10.AddColumn("PDIR_NO", "지시번호", HorzAlignment.Center);
            gridM10.AddColumn("PQTY"); //작업지시수량
            gridM10.AddColumn("QTY", "수주수량", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("CBM_H", "용적가로", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("CBM_V", "용적세로", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("SQUS", "용적넓이", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("LTHA", "길이A", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("LTHB", "길이B", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("SQUI", "안목넓이", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("OUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("JQTY", "잔량", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("UPR", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("AMT", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("REQ_DT", "납품요구일자", HorzAlignment.Center, FormatType.DateTime, "d");
            gridM10.AddColumn("REQ_POSI");
            gridM10.AddColumn("REGN_CLS");
            gridM10.AddColumn("REGN_CLS_NM");
            gridM10.AddColumn("COM_NM","완료", HorzAlignment.Center);
            gridM10.AddColumn("EDIR_YN", HorzAlignment.Center);
            gridM10.AddColumn("REMK");
                        
            gridM10.SetRepositoryItemCheckEdit("CHK");
            gridM10.SetEditable("CHK");
            gridM10.SetEditable("UPR");

            gridM10.Columns["QTY"].ColumnEdit.EditValueChanged += gridExQty_EditValueChanged;
            gridM10.Columns["UPR"].ColumnEdit.EditValueChanged += gridExUpr_EditValueChanged;

            // 보임숨김처리
            gridM10.SetVisible(false
                , "CORP_CD"                
                , "RORD_CLS"
                , "RORD_ORG_NO"
                , "RORD_EMP_NO"
                , "RORD_VEND_NO"
                , "REGN_CLS"
                , "RORD_EMP_NM"
                , "DUZN_RORD_NO"
               ///////////////////////
                , "EDIR_YN"
                , "REGN_CLS_NM"
                , "REGN_CLS"
                , "REQ_POSI"
                , "REQ_POSI"
                , "JQTY"
                , "RCV_REPR"
                , "VEND_REPR"
                , "RORD_VEND_NO"
                , "RORD_EMP_NM"
                , "RORD_EMP_NO"
                , "RORD_ORG_NM"
                , "RORD_ORG_NO"
                , "PROV_CLS_NM"
                , "CAU_RORD_SQ"
                , "RORD_CLS_NM"
                , "RORD_CLS"
                , "TEAM_CLS_NM"
                , "SUB_SIZE"
                , "ITEM_SIZE"
                , "ITEM_RV"
                , "PQTY"
                );
            gridM10.BestFitColumns();

            //컬럼 고정길이 값
            gridM10.SetWidth("QTY", 80);
            gridM10.SetWidth("JQTY", 80);
            gridM10.SetWidth("UPR", 100);
            gridM10.SetWidth("AMT", 100);

            gridM10.EmptyDataTableBinding();
            //gridM10.DataTable.Columns["JQTY"].Expression = "QTY - OUT_QTY";
        }
        #endregion


        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        #region gridEx_RowClick
        void gridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            // 로우 더블클릭시 처리
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                object cd = gridM10.GetValue(e.RowHandle, "RORD_NO");
                if (cd != null)
                {
                    ShowEdit(cd);
                }
            }
        }
        #endregion

        #region gridEx_PagingChanged
        void gridEx_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                SM310110E10 form = new SM310110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 툴바버튼 핸들링
        //---------------------------------------------------------------------
        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        //---------------------------------------------------------------------
        // 데이터 핸들링
        //---------------------------------------------------------------------
        #region DataLoad
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PAGE_NO", gridM10.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridM10.PageSize)
                    .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue);


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PS310160L10_R10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    //TODO : Young Expression을 Dataload시에 사용하기(데이터테이블을 만든 후, 컬럼 add 하면서 Expression 후 데이터 소스에 적용)
                    DataTable dt = res.GetData(0);
                    dt.Columns.Add("JQTY", typeof(int), "QTY - OUT_QTY");
                    gridM10.DataSource = dt;
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM10.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridM10.SetPaging();
                    gridM10.BestFitColumns();

                    SetRecords(gridM10.TotalRecords, gridM10.CurrentRecords);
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
                CloseWait();
            }
        }
        #endregion

        

        
    }
}