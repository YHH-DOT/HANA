#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD110110L10
// Description  : 제품기본정보
// Create By    : 2014.02.11.
// Modify By    : 2017.08.10. (YoungHoi Kim)
//---------------------------------------------------------------------------
#endregion

using DevExpress.Spreadsheet;
using DevExpress.Spreadsheet.Export;
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Handler;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Windows.Forms;

namespace GMINMES.View.PD
{
    public partial class PD110110L10 : BaseForm
    {
        private bool isclicked = false;

        #region Constructor
        public PD110110L10()
        {
            InitializeComponent();

            //제품분류 동적콤보
            lupItemmCls.EditValueChanged += (object sender, EventArgs e) =>
            {
                lupItem1Cls.DataSource = null;

                if (lupItemmCls.EditValue.GetNullToEmpty() == "")
                {
                    if (lupItem1Cls.Tag != null)
                    {
                        lupItem1Cls.DataSource = lupItem1Cls.Tag;
                    }
                }
                else
                {
                    DataTable dt = lupItem1Cls.Tag as DataTable;
                    if (dt != null)
                    {
                        var rowFilter = dt.AsEnumerable()
                            .Where(row => row["CD_V1"].GetNullToEmpty() == lupItemmCls.EditValue.GetNullToEmpty());
                        if (rowFilter.Any())
                        {
                            lupItem1Cls.DataSource = rowFilter.CopyToDataTable();
                        }
                    }
                }
                lupItem1Cls.EditValue = "";
            };

            //대분류 동적콤보
            lupItem1Cls.EditValueChanged += (object sender, EventArgs e) =>
            {
                lupItem2Cls.DataSource = null;

                if (lupItem1Cls.EditValue.GetNullToEmpty() == "")
                {
                    if (lupItem2Cls.Tag != null)
                    {
                        lupItem2Cls.DataSource = lupItem2Cls.Tag;
                    }
                }
                else
                {
                    DataTable dt = lupItem2Cls.Tag as DataTable;
                    if (dt != null)
                    {
                        var rowFilter = dt.AsEnumerable()
                            .Where(row => row["CD_V1"].GetNullToEmpty() == lupItem1Cls.EditValue.GetNullToEmpty());
                        if (rowFilter.Any())
                        {
                            lupItem2Cls.DataSource = rowFilter.CopyToDataTable();
                        }
                    }
                }
                lupItem2Cls.EditValue = "";
            };

            gridEx.PagingChanged += gridEx_PagingChanged;
            //복사버튼 이벤트
            btnCopyItem.Click += BtnCopyItem_Click;


            sprdBatchReg.ActiveSheetChanged += SprdBatchReg_ActiveSheetChanged;
            barItemAutoFit.ItemClick += BarButtonItem_ItemClick;
            barItemLoad.ItemClick += BarButtonItem_ItemClick;
            barItemBatchReg.ItemClick += BarButtonItem_ItemClick;
        }

        private void SprdBatchReg_ActiveSheetChanged(object sender, ActiveSheetChangedEventArgs e)
        {
            isclicked = true;
        }

        private void BarButtonItem_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (e.Item.Name == "barItemAutoFit")
            {
                Worksheet worksheet = sprdBatchReg.Document.Worksheets[0];
                worksheet.Columns.AutoFit(0,75);
            }
            else if (e.Item.Name == "barItemLoad")
            {
                DataTable dtItem = new DataTable();
                dtItem.Columns.Add("C1");


                Worksheet worksheet = sprdBatchReg.Document.Worksheets[0];

                // Create a "Products" DataTable object with four columns.
                DataTable sourceTable = new DataTable("Products");
                /*-------------------------------------------------------------------------------------------------------*/
                //PD1000M
                sourceTable.Columns.Add("회사코드", typeof(string));
                sourceTable.Columns.Add("품목코드", typeof(string));
                sourceTable.Columns.Add("리비전", typeof(string));
                sourceTable.Columns.Add("품목구분", typeof(string));
                sourceTable.Columns.Add("대분류", typeof(string));
                sourceTable.Columns.Add("중분류", typeof(string));
                sourceTable.Columns.Add("소분류", typeof(string));
                sourceTable.Columns.Add("상위품목코드", typeof(string));
                sourceTable.Columns.Add("납품업체번호", typeof(string));
                sourceTable.Columns.Add("모델", typeof(string));
                sourceTable.Columns.Add("업체품목코드", typeof(string));
                sourceTable.Columns.Add("고객품목코드", typeof(string));
                sourceTable.Columns.Add("더존품목코드", typeof(string));
                sourceTable.Columns.Add("창고코드", typeof(string));
                sourceTable.Columns.Add("관리팀", typeof(string));
                sourceTable.Columns.Add("품명", typeof(string));
                sourceTable.Columns.Add("규격", typeof(string));
                sourceTable.Columns.Add("단가", typeof(decimal));
                sourceTable.Columns.Add("발주단가", typeof(decimal));
                sourceTable.Columns.Add("단위", typeof(string));
                sourceTable.Columns.Add("발주단위", typeof(string));
                sourceTable.Columns.Add("환산값", typeof(decimal));
 //               sourceTable.Columns.Add("포장단위", typeof(string));
                sourceTable.Columns.Add("포장갯수", typeof(decimal));
                sourceTable.Columns.Add("안전재고", typeof(decimal));
                sourceTable.Columns.Add("조달구분", typeof(string));
                sourceTable.Columns.Add("위치구분", typeof(string));
                sourceTable.Columns.Add("부품갯수", typeof(int));
                sourceTable.Columns.Add("단가그룹코드", typeof(string));
                sourceTable.Columns.Add("하위규격", typeof(string));
                sourceTable.Columns.Add("도면번호", typeof(string));
                sourceTable.Columns.Add("전용박스코드", typeof(string));
                sourceTable.Columns.Add("전용박스당수량", typeof(int));
                sourceTable.Columns.Add("보관위치", typeof(string));
                sourceTable.Columns.Add("프로젝트코드", typeof(string));
                sourceTable.Columns.Add("비고", typeof(string));
                sourceTable.Columns.Add("색상유무", typeof(string));
                sourceTable.Columns.Add("색상코드", typeof(string));
                sourceTable.Columns.Add("라우팅코드", typeof(string));
                sourceTable.Columns.Add("입고검사코드", typeof(string));
                sourceTable.Columns.Add("표준준비시간", typeof(decimal));
                sourceTable.Columns.Add("표준작업시간", typeof(decimal));
                sourceTable.Columns.Add("표준여유율", typeof(decimal));
                sourceTable.Columns.Add("표준발주수량", typeof(decimal));
                sourceTable.Columns.Add("최소발주수량", typeof(decimal));
                sourceTable.Columns.Add("재고관리여부", typeof(string));
                sourceTable.Columns.Add("SET여부", typeof(string));
                sourceTable.Columns.Add("LOT관리여부", typeof(string));
                sourceTable.Columns.Add("검사대상구분", typeof(string));
                sourceTable.Columns.Add("사용여부", typeof(string));
                sourceTable.Columns.Add("등록수정일시", typeof(DateTime));
                sourceTable.Columns.Add("등록수정자", typeof(string));
                sourceTable.Columns.Add("보관온도", typeof(string));
                sourceTable.Columns.Add("포장단위", typeof(decimal));
                /*-------------------------------------------------------------------------------------------------------*/
                //PD1010M
                sourceTable.Columns.Add("단가계산방식", typeof(string));
                sourceTable.Columns.Add("중량", typeof(decimal));
                sourceTable.Columns.Add("직경", typeof(decimal));
                sourceTable.Columns.Add("두께", typeof(decimal));
                sourceTable.Columns.Add("길이", typeof(decimal));
                sourceTable.Columns.Add("용적가로", typeof(decimal));
                sourceTable.Columns.Add("용적세로", typeof(decimal));
                sourceTable.Columns.Add("용적높이", typeof(decimal));
                sourceTable.Columns.Add("용적", typeof(decimal));
                sourceTable.Columns.Add("길이A", typeof(decimal));
                sourceTable.Columns.Add("길이B", typeof(decimal));
                sourceTable.Columns.Add("길이C", typeof(decimal));
                sourceTable.Columns.Add("각도A", typeof(decimal));
                sourceTable.Columns.Add("각도B", typeof(decimal));
                sourceTable.Columns.Add("각도C", typeof(decimal));
                sourceTable.Columns.Add("파이A", typeof(decimal));
                sourceTable.Columns.Add("파이B", typeof(decimal));
                sourceTable.Columns.Add("파이C", typeof(decimal));
                sourceTable.Columns.Add("파이D", typeof(decimal));
                sourceTable.Columns.Add("파이E", typeof(decimal));
                /*-------------------------------------------------------------------------------------------------------*/
                //PD2500M
                sourceTable.Columns.Add("단위코드", typeof(string));
                sourceTable.Columns.Add("단위명", typeof(string));
                sourceTable.Columns.Add("기준환산수량", typeof(decimal));
                /*-------------------------------------------------------------------------------------------------------*/
                
                
                // Import data from the data table into the worksheet and insert it, starting with the B2 cell.
                worksheet.Import(sourceTable, true, 0, 0);
                

                //btnBatchReg.Click += (object sender, EventArgs e) =>
                //{
                //    //sprdBatchReg
                //    //SpreadsheetControl

                //    Range oRng = sprdBatchReg.ActiveWorksheet.Columns[0];
                //    oRng.AutoFitColumns();

                //    Range oRng1 = sprdBatchReg.ActiveWorksheet.GetUsedRange();
                //    oRng1.AutoFitColumns();


                //};
            }
            else if (e.Item.Name == "barItemBatchReg")
            {
                if (!isclicked)
                {
                    isclicked = true;
                    sqlBulkCopy("EXCEL1", "PD1000M");
                    sqlBulkCopy("EXCEL2", "PD1010M");
                    sqlBulkCopy("EXCEL3", "PD2500M");
                }
                //엑셀파일을 선택 안한 경우
                else
                {
                    ShowMsgBox("이미 등록 클릭 된 상태입니다. 조금 기다려주세요.");
                    return;
                }
                isclicked = false;
                ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
            }
        }

        #region 엑셀 자료 정리 및 변형
        private void sqlBulkCopy(string publicCode, string destinationTableName)
        {
            
                Worksheet worksheet = sprdBatchReg.Document.Worksheets[0];
                Range range = worksheet.GetUsedRange();

                DataTable dtItem = worksheet.CreateDataTable(range, true);

                DataTable colDefaultData = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, publicCode, GlobalVar.CorpCd);

                DataTableExporter tableExporter = worksheet.CreateDataTableExporter(range, dtItem, true);
                tableExporter.Options.DefaultCellValueToColumnTypeConverter.SkipErrorValues = true;
                tableExporter.CellValueConversionError += exporter_CellValueConversionError;

                tableExporter.Export();

                //커넥션 스트링 현재 하드코딩 되어있으나 수정해야함. 현재 TEST 데이터 베이스로 연결되어있음. app.config 파일.
                string conn = ConfigurationManager.ConnectionStrings["Excel"].ConnectionString;

                if (dtItem.Rows.Count >= 1)
                if (dtItem.Rows.Count >= 1)
                {
                    insertDefaultColumn(dtItem, colDefaultData);

                    deleteInvalidColumn(dtItem, colDefaultData);

                    if (!insertDefaultValue(dtItem, colDefaultData))
                    {
                        return;
                    }

                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.KeepNulls))
                    {
                        //컬럼매핑
                        int colno = 0;
                        foreach (DataColumn col in dtItem.Columns)
                        {
                            string columnName = col.ColumnName;
                            string expression = "NM = '" + columnName + "'";
                            DataRow xxx = colDefaultData.Select(expression)[0];
                            string ccc = xxx[2].ToString();
                            if (ccc != "")
                            {

                            }
                            if (colDefaultData.Select(expression).Length >= 1)
                            {
                                sqlBulkCopy.ColumnMappings.Add(columnName, xxx[2].ToString());
                            }
                            colno++;
                        }

                        try
                        {
                            sqlBulkCopy.BulkCopyTimeout = 600;
                            sqlBulkCopy.DestinationTableName = destinationTableName;
                            sqlBulkCopy.WriteToServer(dtItem);
                        }
                        catch (Exception ex)
                        {
                            ShowErrBox(ex);
                        }
                        finally
                        {
                            sqlBulkCopy.Close();
                        }
                    }
                }
            
        }

        private void insertDefaultColumn(DataTable dtItem, DataTable colDefaultData)
        {
            foreach (DataRow row in colDefaultData.Rows)
            {
                string colName = row.ItemArray[1].GetNullToEmpty();

                if (!dtItem.Columns.Contains(colName))
                {
                    dtItem.Columns.Add(colName, DefaultType(row));
                }
            }
        }

        private void deleteInvalidColumn(DataTable dtItem, DataTable colDefaultData)
        {
            int colNo = 0;
            do
            {
                if (colDefaultData.Select("NM = '" + dtItem.Columns[colNo].ColumnName + "'").Length == 0)
                {
                    dtItem.Columns.RemoveAt(colNo);
                }
                else
                {
                    colNo++;
                }
            } while (colNo < dtItem.Columns.Count);
        }

        private bool insertDefaultValue(DataTable dtItem, DataTable colDefalutData)
        {
            string colHName;
            string colName;
            string defaultValue;
            for (int no = 0; no < dtItem.Rows.Count; no++)
            {
                foreach (DataRow row in colDefalutData.Rows)
                {
                    colName = row.ItemArray[1].GetNullToEmpty();
                    //colName = row.ItemArray[2].GetNullToEmpty();
                    defaultValue = row.ItemArray[3].GetNullToEmpty();

                    if (colName.Equals("회사코드"))
                    {
                        dtItem.Rows[no][colName] = GlobalVar.CorpCd;
                    }

                    if (colName.Equals("등록수정일시"))
                    {
                        dtItem.Rows[no][colName] = DateTime.Now.Date.ToString();
                    }

                    if (colName.Equals("등록수정자"))
                    {
                        dtItem.Rows[no][colName] = GlobalVar.EmpNo;
                    }

                    if (dtItem.Rows[no][colName].GetNullToEmpty().Length == 0)
                    {
                        if (defaultValue.Length > 0)
                        {
                            dtItem.Rows[no][colName] = defaultValue;
                        }
                        else if (defaultValue.Length == 0)
                        {
                            dtItem.Rows[no][colName] = string.Empty;
                            
                        }
                        else
                        {
                            switch (colName)
                            {
                                case "품목코드":
                                    ShowMsgBox("필수 데이터를 입력해야 합니다");
                                    return false;
                                case "품명":
                                    ShowMsgBox("필수 데이터를 입력해야 합니다");
                                    return false;
                                default:
                                    ShowMsgBox("필수 데이터를 입력해야 합니다");
                                    return false;
                            }
                        }
                    }
                }
            }
            return true;
        }

        private Type DefaultType(DataRow rowData)
        {
            string colType = rowData.ItemArray[3].GetNullToEmpty();

            switch (colType)
            {
                case "D":
                    return typeof(System.Decimal);
                case "I":
                    return typeof(System.Int32);
                case "T":
                    return typeof(System.DateTime);
                default:
                    return typeof(System.String);
            }
        }
        #endregion

        void exporter_CellValueConversionError(object sender, CellValueConversionErrorEventArgs e)
        {
            //익스포터 에러시 공백 삽입. 나중에 수정 필요.
            string fixedstr = e.DataTableValue.ToString().Replace(" ", "").Replace("\n", "");
            e.DataTableValue = fixedstr;
            e.Action = DataTableExporterAction.Continue;
        }

        #endregion

        #region InitControls
        protected override void InitControls()
        {
            SetFieldNames();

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

            //제품구분
            lupItemmCls.SetDefault();
            lupItemmCls.SetNullText("ALL");
            lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
            if (lupItemmCls.RowCount > 0) lupItemmCls.SelectedIndex = 0;

            //대분류
            lupItem1Cls.SetDefault();
            lupItem1Cls.SetNullText("선택");
            lupItem1Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1020", GlobalVar.CorpCd);
            lupItem1Cls.DataSource = (lupItem1Cls.Tag as DataTable).Copy();
            if (lupItem1Cls.RowCount > 0) lupItem1Cls.SelectedIndex = 0;

            //중분류
            lupItem2Cls.SetDefault();
            lupItem2Cls.SetNullText("선택");
            lupItem2Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1030", GlobalVar.CorpCd);
            lupItem2Cls.DataSource = (lupItem2Cls.Tag as DataTable).Copy();
            if (lupItem2Cls.RowCount > 0) lupItem2Cls.SelectedIndex = 0;

            //모델
            //txtModelCd.SetInit(CodeHelpTypeEnum.GetCd4000m, "ID", "NM", new List<object> { "PD1140", GlobalVar.CorpCd, txtModelCd.CodeName });

            //복사 제품
            txtCopyItem.SetInit(CodeHelpTypeEnum.GetPd1100m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtCopyItem.CodeName });

            tabbedControlGroup1.SelectedTabPage = layoutControlGroup1;
            
            //품목코드 자동채번을 하지 않으므로 엑셀 등록, 항목 복사 부분 숨김처리.
            layoutControlGroup2.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            lcItemCopyItemm.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            layoutControlItem3.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

            //제품코드 복사 버튼 숨김처리
            lcItemCopyItemm.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            layoutControlItem3.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            //20.09.28 PMJ 모델 필드 사용하지 않기 때문에 숨김처리
            lcItemModelCd.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.ShowPaging = true;
            gridEx.SetPageSize(100);
            gridEx.AddColumn("ITEM_CD", "품명코드");
            gridEx.AddColumn("ITEM_NM", "품명");
            //gridEx.AddColumn("ITEM_RV", "리비전", false);
            gridEx.AddColumn("ITEM_SIZE", "규격");
            gridEx.AddColumn("ITEM_TEMP", "보관온도");
            gridEx.AddColumn("MODEL_CD", "원산지");
            //gridEx.AddColumn("SUB_SIZE", "하위규격", false);
            //gridEx.AddColumn("MODEL_NM", "모델", false);
            gridEx.AddColumn("ITEMM_CLS_NM", "제품구분");
            gridEx.AddColumn("METAL_ITEM", "금속검출기품목명");
            gridEx.AddColumn("PACK_UNIT", "포장단위");
            gridEx.AddColumn("PROJ_NO", "유효기간(일)", HorzAlignment.Far);
            gridEx.AddColumn("ITEM1_CLS_NM", "대분류");
            gridEx.AddColumn("ITEM2_CLS_NM", "중분류");
            gridEx.AddColumn("ITEM3_CLS_NM", "소분류");
            //gridEx.AddColumn("UP_ITEM_NM", "하위제품명", false);
            //gridEx.AddColumn("OBT_CUST_NM", "납품업체명", false);
            //gridEx.AddColumn("PROJ_NO", "프로젝트코드", HorzAlignment.Center);
            //gridEx.AddColumn("INS_CD", "입고검사코드");
            gridEx.AddColumn("CUST_ITEM_CD", "업체제품코드", HorzAlignment.Center);
            //gridEx.AddColumn("PRIM_ITEM_CD", "고객제품코드", false);
            //gridEx.AddColumn("DUZN_ITEM_CD", "더존제품코드", false);
            //gridEx.AddColumn("WACD_NM", "창고", false);
            gridEx.AddColumn("ITEM_PRI", "표준단가", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridEx.AddColumn("UNIT_CLS", "단위");
            gridEx.AddColumn("UNIT_CLS_NM", "기본단위");
            //gridEx.AddColumn("PACK_CLS_NM", "포장단위");
            //gridEx.AddColumn("PACK_CNT", "포장갯수", false);
            //gridEx.AddColumn("REGN_CLS_NM", "지역구분", false);
            //gridEx.AddColumn("POSI_CLS_NM", "위치구분", false);
            //gridEx.AddColumn("PARTS_CNT", "부품갯수", false);
            //gridEx.AddColumn("ITEM_CLS", "제품종류", false);
            gridEx.AddColumn("DRW_NO", "레시피번호", HorzAlignment.Center); //기존 도면번호
            //gridEx.AddColumn("BOX_NM", "전용박스", false);
            //gridEx.AddColumn("BOXP_CNT", "전용박스당수량", false);
            gridEx.AddColumn("LOCA_NO", "보관위치");
            //gridEx.AddColumn("ROUTE_CD", "라우팅코드", false);
            gridEx.AddColumn("ROUTE_NM", "라우팅명", HorzAlignment.Center);
            gridEx.AddColumn("INS_YN", "검사여부", HorzAlignment.Center);
            gridEx.AddColumn("STO_MG_YN", "재고관리여부", HorzAlignment.Center);
            gridEx.AddColumn("SET_YN", "HACCP여부", HorzAlignment.Center);
            gridEx.AddColumn("LOT_YN", "LOT여부", HorzAlignment.Center);
            //gridEx.AddColumn("COLOR_NM", "색상코드", false);
            gridEx.AddColumn("SAFE_QTY", "안전재고", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridEx.AddColumn("SET_SEC", "표준준비시간(초)", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridEx.AddColumn("STD_SEC", "표준작업시간(초)", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridEx.AddColumn("STD_RATE", "표준여유율(%)", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridEx.AddColumn("MOQ_ORD_QTY", "표준발주수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridEx.AddColumn("MIN_ORD_QTY", "최소발주수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("REMK", "바코드품명");

            gridEx.AddColumn("USE_YN_NM", "사용여부", HorzAlignment.Center);

            //Grid 버튼 컬럼 추가
            gridEx.AddColumn("BUTTON", "이미지", HorzAlignment.Center);
            //Grid 버튼 만들기
            gridEx.SetRepositoryItemButtonEdit("BUTTON", true, "이미지보기");
            gridEx.SetEditable("BUTTON");
            //Grid 버튼 이벤트
            ((RepositoryItemButtonEdit)gridEx.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;

            gridEx.SetWidth("ITEM_CD", 80);
            gridEx.SetWidth("ITEM_NM", 150);

            gridEx.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
            gridEx.Columns["ITEM_NM"].Fixed = FixedStyle.Left;

            gridEx.BestFitColumns();

            gridEx.RowCellClick += gridEx_RowCellClick;

        }

        #endregion

        #region gridEx_RowCellClick
        void gridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                if (e.RowHandle < 0)
                    return;
                txtCopyItem.CodeId = gridEx.GetValue(e.RowHandle, "ITEM_CD").ToString();
                txtCopyItem.CodeName = gridEx.GetValue(e.RowHandle, "ITEM_NM").ToString();
            }
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (e.RowHandle < 0)
                    return;
                DataParam data = new DataParam();
                data.Add("ITEM_CD", gridEx.GetValue(e.RowHandle, "ITEM_CD"));
                data.Add("ITEM_RV", gridEx.GetValue(e.RowHandle, "ITEM_RV"));
                ShowEdit(data);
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

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                PD110110E10 form = new PD110110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_PAGE_NO", gridEx.PageNo)
                                        .DataTableColumnInputData("V_PAGE_SIZE", gridEx.PageSize);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110110L10_R10 = dtParams;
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
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion

        #region Event
        private void Button_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            PD110110P10 form = new PD110110P10();
            DataParam data = new DataParam();
            data.Add("ITEM_CD",gridEx.GetValue(gridEx.MainView.FocusedRowHandle, "ITEM_CD"));
            data.Add("ITEM_RV", gridEx.GetValue(gridEx.MainView.FocusedRowHandle, "ITEM_RV"));
            form.SetOpenFormSub(this, false, EditModeEnum.List, data);
            form.Show();
        }
        #endregion

        #region 제품복사
        // 아래의 기능은 사용하지 않기로 결정. 프로시저 주석처리함.

        private void BtnCopyItem_Click(object sender, EventArgs e)
        {
            //체크된 데이터 확인
            string Item_Cd = txtCopyItem.CodeId.GetNullToEmpty();
            if (Item_Cd != "")
            {
                if (MsgBox.Show("선택한 제품을 복사하시겠습니까?", "Confirm", MessageBoxButtons.OKCancel) != DialogResult.OK)
                {
                    return;
                }
                else
                {
                    //제품코드 보내기
                    List<SendDataV2> list = new List<SendDataV2>();

                    list.Add(new SendDataV2("USP_PD110110L10_R10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "C10")
                        .DataTableColumnInputData("V_ITEM_CD", txtCopyItem.CodeId.GetNullToEmpty())
                    ));
                    ReturnData rtn = ProcCall(list);

                    if (rtn.success)
                    {
                        ShowMsgBox("처리 되었습니다.");
                        txtCopyItem.CodeId = "";
                        txtCopyItem.CodeName = "";
                        DataLoad(null);
                    }
                    else
                    {
                        ShowErrBox(rtn.errorMessage);
                    }
                }
            }
            else
            {
                ShowMsgBox("선택된 제품이 없습니다.");
            }
        }
        #endregion
    }
}