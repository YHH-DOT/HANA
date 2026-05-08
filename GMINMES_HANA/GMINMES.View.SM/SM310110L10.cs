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
using System.IO;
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
using DevExpress.Spreadsheet;
using DevExpress.Spreadsheet.Export;


using GMINMES.CL;
using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.View.Controls;
using GMINMES.Win.Reports;
using GMINMES.View.GridControls;
using GMINMES.View.Handler;

#endregion

namespace GMINMES.View.SM
{
    public partial class SM310110L10 : BaseForm
    {
        #region Member
        
        Control[] controls = null;
        DataTable ds;
        
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public SM310110L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridEx.RowClick += gridEx_RowClick;
            gridEx.PagingChanged += gridEx_PagingChanged;
            gridEx1.RowClick += gridEx_RowClick;
            gridEx1.PagingChanged += gridEx_PagingChanged;
            btnEclup.Click += BtnEclup_Click;
        }

        

        #endregion

        //---------------------------------------------------------------------
        // 초기화
        //---------------------------------------------------------------------
        #region InitButtons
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
                txtRordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtRordVendNo.CodeName });
                txtRordOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, txtRordOrgNo.CodeName });
                txtRordEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", new List<object> { GlobalVar.CorpCd, txtRordEmpNo.CodeName });
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

            //수주일괄등록 안보이게 설정(대경테크만 적용)
            if (CL_SM310110L10.SetDefaultVisible(CorpCdInfo.CorpCd) == "01")
            {
                tabbedControlGroup1.TabPages[1].Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
            else
            {
                tabbedControlGroup1.TabPages[1].Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                lupRordCls.SetDefault();
                lupRordCls.SetNullText("All");
                lupRordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1010", GlobalVar.CorpCd);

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
            controls.CallMethod("Clear");
            dteReqDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-3);
            dteReqDt.DateToEdit.DateTime = DateTime.Now.AddDays(+3);
            dteRordDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
            dteRordDt.DateToEdit.DateTime = DateTime.Now;
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.ShowPaging = true;
            gridEx.SetPageSize(100);


            //FuncEx.DEVGridColumnToDebugWriteLine("gridEx", "USP_SM310110L10_R10", 0, true);

            gridEx.AddColumn("CORP_CD", false);
            gridEx.AddColumn("RORD_NO","수주번호");
            gridEx.AddColumn("EORD_CLS_NM", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_CD", false);
            gridEx.AddColumn("ITEM_NM");
            gridEx.AddColumn("RORD_DT", HorzAlignment.Center, FormatType.DateTime, "d");
            gridEx.AddColumn("RORD_CLS", false);
            gridEx.AddColumn("RORD_CLS_NM");
            gridEx.AddColumn("RORD_ORG_NO", false);
            gridEx.AddColumn("RORD_ORG_NM");
            gridEx.AddColumn("RORD_EMP_NO", false);
            gridEx.AddColumn("RORD_EMP_NM");
            gridEx.AddColumn("RORD_VEND_NO", false);
            gridEx.AddColumn("RORD_VEND_NM");
            gridEx.AddColumn("VEND_REPR"); 
            gridEx.AddColumn("REQ_DT", HorzAlignment.Center, FormatType.DateTime, "d");
            gridEx.AddColumn("REQ_POSI");
            gridEx.AddColumn("REGN_CLS", false);
            gridEx.AddColumn("REGN_CLS_NM");
            gridEx.AddColumn("RCV_REPR");
            gridEx.AddColumn("REMK");
            gridEx.AddColumn("BUTTON", "수주명세서", HorzAlignment.Center);

            //수주명세서 버튼
            gridEx.SetRepositoryItemButtonEdit("BUTTON", true, "수주명세서", DevExpress.Images.ImageResourceCache.Default.GetImage("images/business%20objects/boreport_16x16.png"));
            gridEx.SetEditable("BUTTON");

            //수주명세서 버튼 이벤트
            ((RepositoryItemButtonEdit)gridEx.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;

            gridEx.BestFitColumns();

            //------------------------------------------------------------------------------------------------------------
            //gridex1 설정
            gridEx1.Init();
            gridEx1.ShowPaging = true;
            gridEx1.SetPageSize(100);


            //FuncEx.DEVGridColumnToDebugWriteLine("gridEx", "USP_SM310110L10_R10", 0, true);

            gridEx1.AddColumn("CORP_CD", false);
            gridEx1.AddColumn("RORD_NO", "수주번호");
            gridEx1.AddColumn("ITEM_NM", "품목명");
            gridEx1.AddColumn("EORD_CLS_NM", HorzAlignment.Center);
            gridEx1.AddColumn("ITEM_CD", false);
            gridEx1.AddColumn("RORD_DT", HorzAlignment.Center, FormatType.DateTime, "d");
            gridEx1.AddColumn("RORD_CLS", false);
            gridEx1.AddColumn("RORD_CLS_NM");
            gridEx1.AddColumn("RORD_ORG_NO", false);
            gridEx1.AddColumn("RORD_ORG_NM");
            gridEx1.AddColumn("RORD_EMP_NO", false);
            gridEx1.AddColumn("RORD_EMP_NM");
            gridEx1.AddColumn("RORD_VEND_NO", false);
            gridEx1.AddColumn("RORD_VEND_NM");
            gridEx1.AddColumn("VEND_REPR");
            gridEx1.AddColumn("REQ_DT", HorzAlignment.Center, FormatType.DateTime, "d");
            gridEx1.AddColumn("REQ_POSI");
            gridEx1.AddColumn("REGN_CLS", false);
            gridEx1.AddColumn("REGN_CLS_NM");
            gridEx1.AddColumn("RCV_REPR");
            gridEx1.AddColumn("REMK");
            gridEx1.AddColumn("BUTTON", "수주명세서", HorzAlignment.Center);

            //수주명세서 버튼
            gridEx1.SetRepositoryItemButtonEdit("BUTTON", true, "수주명세서", DevExpress.Images.ImageResourceCache.Default.GetImage("images/business%20objects/boreport_16x16.png"));
            gridEx1.SetEditable("BUTTON");

            //수주명세서 버튼 이벤트
            ((RepositoryItemButtonEdit)gridEx1.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;

            gridEx1.BestFitColumns();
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

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (tabbedControlGroup1.SelectedTabPageIndex == 0)
                {
                    object cd = gridEx.GetValue(e.RowHandle, "RORD_NO");
                    if (cd != null)
                    {
                        ShowEdit(cd);
                    }
                }
                else
                {
                    object cd = gridEx1.GetValue(e.RowHandle, "RORD_NO");
                    if (cd != null)
                    {
                        ShowEdit(cd);
                    }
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
        #region 엑셀등록 버튼 클릭 이벤트
        private void BtnEclup_Click(object sender, EventArgs e)
        {
            if(btnfile.Text.Trim() != "")
            {
                #region #exportdatatable
                Workbook workbook = new Workbook();
                
                
                workbook.BeginUpdate();
                try
                {                    // Load a workbook from the stream.
                    using (FileStream stream = new FileStream(btnfile.Text.Trim(), FileMode.Open))
                    {
                        workbook.LoadDocument(stream, DocumentFormat.Xlsx);
                    }
                    Worksheet ws = workbook.Worksheets[0];

                    Range Rn = ws.GetDataRange();
                    
                    DataTable dataTable  = ws.CreateDataTable(Rn, true);
                    //dataTable.Columns["As Of"].DataType = System.Type.GetType("System.String");

                    DataTableExporter exporter = ws.CreateDataTableExporter(Rn, dataTable, true);
                    exporter.CellValueConversionError += exporter_CellValueConversionError;
                    Converter myconverter = new Converter();
                    //exporter.Options.CustomConverters.Add("As Of", myconverter);
                    // Set the export value for empty cell.
                    myconverter.EmptyCellValue = "N/A";
                    exporter.Options.ConvertEmptyCells = true;

                    exporter.Options.DefaultCellValueToColumnTypeConverter.SkipErrorValues = false;

                    exporter.Export();
                    #endregion #exportdatatable
                    ds = dataTable;
                    DataRow dg = ds.Rows[0];
                    DataSave1(dg);
                    foreach (DataRow dr in ds.Rows)
                    {
                        DataSave2(dr);
                    }                    
                    gridEx1.DataSource = ds;
                    ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                }  
            
                catch (Exception ex)
                {
                    ShowErrBox(ex);
                    
                }
                finally
                {
                    workbook.EndUpdate();
                }

            }
            else
            {
                ShowMsgBox("파일선택을 먼저 하신 후 엑셀등록버튼을 클릭해주세요.", "알림");
            }
        }
        #endregion

        #region #일괄DataSave
        void DataSave1(DataRow dr)
        {
            DataRequest req = null;
            DataResult res = null;
            DataTable dtMsst = new DataTable();
            
            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                dtMsst = dtMsst.DataTableColumnInputData2("R_CRUD", "I10")
                    .DataTableColumnInputData2("V_RORD_NO", dr["RORD_NO"].ToString())
                    .DataTableColumnInputData2("V_RORD_DT", dr["RORD_DT"].ToString())
                    .DataTableColumnInputData2("V_RORD_ORG_NO", GlobalVar.OrgNo)
                    .DataTableColumnInputData2("V_RORD_EMP_NO", GlobalVar.EmpNo)
                    .DataTableColumnInputData2("V_RORD_VEND_NO", dr["RORD_VEND_NO"].ToString())
                    .DataTableColumnInputData2("V_REQ_DT", dr["REQ_DT"].ToString())
                    .DataTableColumnInputData2("V_REMK", dr["REMK"].ToString())
                    .DataTableColumnInputData2("V_DEL_YN", "N");                

                sendValue.USP_SM310110E10_A30 = new object[] { dtMsst, "V_RORD_NO" };

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        //ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        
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

            }
        }

        void DataSave2(DataRow dr)
        {
            DataRequest req = null;
            DataResult res = null;
            DataTable dtDdtl = new DataTable();
            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();
                
                dtDdtl = dtDdtl.DataTableColumnInputData2("R_CRUD", "I10")
                    .DataTableColumnInputData2("V_RORD_NO", dr["RORD_NO"].ToString())
                    .DataTableColumnInputData2("V_ITEM_CD", dr["ITEM_CD"].ToString())
                    .DataTableColumnInputData2("V_ITEM_RV", "00")
                    .DataTableColumnInputData2("V_PROV_CLS", "10")
                    .DataTableColumnInputData2("V_BOM_RV", "99")
                    .DataTableColumnInputData2("V_REQ_DT", dr["REQ_DT"].ToString())
                    .DataTableColumnInputData2("V_REQ_TM_CLS", "50")
                    .DataTableColumnInputData2("V_QTY", dr["QTY"].ToString());
                
                sendValue.USP_SM310110E10_A20 = new object[] { dtDdtl, "V_RORD_NO" };

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        //ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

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

            }
        }
        #endregion

        #region #CellValueConversionError
        void exporter_CellValueConversionError(object sender, CellValueConversionErrorEventArgs e)
        {
            MessageBox.Show("Error in cell " + e.Cell.GetReferenceA1());
            e.DataTableValue = null;
            e.Action = DataTableExporterAction.Continue;
        }
        #endregion #CellValueConversionError

        #region Button_ButtonClick 명세서 BUTTON 이벤트
        private void Button_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            string Rord_no = gridEx.GetValue(gridEx.FocusedRowHandle, "RORD_NO").GetNullToEmpty();
            new CM110110P10(new DataParam() { { "V_AIOB_NO", Rord_no }, { "R_CRUD", "R10" } }); 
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
                    .DataTableColumnInputData("V_PAGE_NO", gridEx.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridEx.PageSize);


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM310110L10_R10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridEx.DataSource = res.GetData(0);
                    gridEx.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridEx.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridEx.SetPaging();
                    gridEx.BestFitColumns();
                    SetRecords(gridEx.TotalRecords, gridEx.CurrentRecords);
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