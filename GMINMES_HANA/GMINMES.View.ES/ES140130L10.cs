#region DocumentInfomation
/*
 * File			: ES140130L10.cs
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo ByoungNam
 * Description  : 품목 통합집계표
 * Version		: 1.0.0.0
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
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

using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.View.Functions;
using GMINMES.Win.Utils;
using GMINMES.Util;
using DevExpress.XtraGrid.Columns;
using GMINMES.View.Controls;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.Handler;
using GMINMES.View;
using GMINMES.View.UserControls;  
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraCharts;

namespace GMINMES.View.ES
{
    public partial class ES140130L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;

        Series totalSeries = null;
        Series selectedSeries = null;
        Series TestSeries = null;

        #endregion

        #region Constructor
        public ES140130L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            lcTab.SelectedTabPageIndex = 0;

            // 전일잔액 색상표시
            gridM10.MainView.CustomDrawCell += (object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e) =>
            {
                if (this.gridM10.GetValue(e.RowHandle, "ITEM_NM").GetNullToEmpty() == "일계")
                {
                    e.Appearance.ForeColor = Color.Red;
                    e.Appearance.BackColor = Color.Yellow;
                }
                if (this.gridM10.GetValue(e.RowHandle, "EIOB_DT").GetNullToEmpty() == "합계")
                {
                    e.Appearance.ForeColor = Color.Red;
                    e.Appearance.BackColor = Color.YellowGreen;
                }
            };
            // 전일잔액 색상표시
            gridM20.MainView.CustomDrawCell += (object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e) =>
            {
                if (this.gridM20.GetValue(e.RowHandle, "EIOB_DT").GetNullToEmpty() == "합계")
                {
                    e.Appearance.ForeColor = Color.Red;
                    e.Appearance.BackColor = Color.Yellow;
                }
            };

            gridM10.RowClick += GridM10_RowClick;
        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            //가용버튼 설정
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
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                // Tab10
                //품목구분
                lupItemmClst10.SetDefault();
                lupItemmClst10.SetNullText("ALL");
                lupItemmClst10.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                if (lupItemmClst10.RowCount > 0) lupItemmClst10.SelectedIndex = 0;
                //수불업체
                txtEiobVendNot10.SetInit(CodeHelpTypeEnum.GetCd1600mv1, new List<object> { GlobalVar.CorpCd, txtEiobVendNot10.CodeName });

                // Tab20
                //품목구분
                lupItemmClst20.SetDefault();
                lupItemmClst20.SetNullText("ALL");
                lupItemmClst20.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                if (lupItemmClst20.RowCount > 0) lupItemmClst20.SelectedIndex = 0;
                //수불업체
                txtEiobVendNot20.SetInit(CodeHelpTypeEnum.GetCd1600mv1, new List<object> { GlobalVar.CorpCd, txtEiobVendNot20.CodeName });

                // Tab30

                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            // Tab10
            // 매입상세내역
            gridM10.Init();
            gridM10.ShowFooter = true;

            gridM10.AddColumn("VEND_NO", "수불업체코드", false);
            gridM10.AddColumn("VEND_NM", "고객명");
            gridM10.AddColumn("A01", "01월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B01", "01월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A02", "02월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B02", "02월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A03", "03월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B03", "03월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A04", "04월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B04", "04월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A05", "05월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B05", "05월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A06", "06월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B06", "06월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A07", "07월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B07", "07월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A08", "08월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B08", "08월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A09", "09월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B09", "09월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A10", "10월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B10", "10월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A11", "11월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B11", "11월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A12", "12월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B12", "12월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("A13", "합계수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("B13", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM10.Columns["VEND_NM"].Fixed = FixedStyle.Left;

            gridM10.EmptyDataTableBinding();
            gridM10.BestFitColumns();

            gridM10.SetWidth("A01", 80);
            gridM10.SetWidth("B01", 120);
            gridM10.SetWidth("A02", 80);
            gridM10.SetWidth("B02", 120);
            gridM10.SetWidth("A03", 80);
            gridM10.SetWidth("B03", 120);
            gridM10.SetWidth("A04", 80);
            gridM10.SetWidth("B04", 120);
            gridM10.SetWidth("A05", 80);
            gridM10.SetWidth("B05", 120);
            gridM10.SetWidth("A06", 80);
            gridM10.SetWidth("B06", 120);
            gridM10.SetWidth("A07", 80);
            gridM10.SetWidth("B07", 120);
            gridM10.SetWidth("A08", 80);
            gridM10.SetWidth("B08", 120);
            gridM10.SetWidth("A09", 80);
            gridM10.SetWidth("B09", 120);
            gridM10.SetWidth("A10", 80);
            gridM10.SetWidth("B10", 120);
            gridM10.SetWidth("A11", 80);
            gridM10.SetWidth("B11", 120);
            gridM10.SetWidth("A12", 80);
            gridM10.SetWidth("B12", 120);
            gridM10.SetWidth("A13", 100);
            gridM10.SetWidth("B13", 140);

            // Tab10
            // 매출상세내역
            gridM11.Init();
            gridM11.ShowFooter = true;

            gridM11.AddColumn("VEND_NO", "수불업체코드", false);
            gridM11.AddColumn("VEND_NM", "고객명");
            gridM11.AddColumn("A01", "01월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B01", "01월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A02", "02월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B02", "02월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A03", "03월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B03", "03월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A04", "04월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B04", "04월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A05", "05월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B05", "05월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A06", "06월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B06", "06월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A07", "07월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B07", "07월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A08", "08월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B08", "08월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A09", "09월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B09", "09월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A10", "10월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B10", "10월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A11", "11월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B11", "11월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A12", "12월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B12", "12월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("A13", "합계수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM11.AddColumn("B13", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM11.Columns["VEND_NM"].Fixed = FixedStyle.Left;

            gridM11.EmptyDataTableBinding();
            gridM11.BestFitColumns();

            gridM11.SetWidth("A01", 80);
            gridM11.SetWidth("B01", 120);
            gridM11.SetWidth("A02", 80);
            gridM11.SetWidth("B02", 120);
            gridM11.SetWidth("A03", 80);
            gridM11.SetWidth("B03", 120);
            gridM11.SetWidth("A04", 80);
            gridM11.SetWidth("B04", 120);
            gridM11.SetWidth("A05", 80);
            gridM11.SetWidth("B05", 120);
            gridM11.SetWidth("A06", 80);
            gridM11.SetWidth("B06", 120);
            gridM11.SetWidth("A07", 80);
            gridM11.SetWidth("B07", 120);
            gridM11.SetWidth("A08", 80);
            gridM11.SetWidth("B08", 120);
            gridM11.SetWidth("A09", 80);
            gridM11.SetWidth("B09", 120);
            gridM11.SetWidth("A10", 80);
            gridM11.SetWidth("B10", 120);
            gridM11.SetWidth("A11", 80);
            gridM11.SetWidth("B11", 120);
            gridM11.SetWidth("A12", 80);
            gridM11.SetWidth("B12", 120);
            gridM11.SetWidth("A13", 100);
            gridM11.SetWidth("B13", 140);
            

            // Tab20
            // 품목별매입집계
            gridM20.Init();
            gridM20.ShowFooter = true;
            gridM20.AddColumn("ITEM_CD", "품목코드", false);
            gridM20.AddColumn("ITEM_NM", "품목명");
            //gridM20.AddColumn("ITEM_RV", "리비전",false);
            gridM20.AddColumn("A01", "01월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B01", "01월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A02", "02월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B02", "02월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A03", "03월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B03", "03월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A04", "04월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B04", "04월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A05", "05월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B05", "05월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A06", "06월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B06", "06월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A07", "07월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B07", "07월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A08", "08월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B08", "08월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A09", "09월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B09", "09월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A10", "10월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B10", "10월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A11", "11월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B11", "11월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A12", "12월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B12", "12월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("A13", "합계수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("B13", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM20.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
            //gridM20.Columns["ITEM_RV"].Fixed = FixedStyle.Left;

            gridM20.EmptyDataTableBinding();
            gridM20.BestFitColumns();

            gridM20.SetWidth("A01", 80);
            gridM20.SetWidth("B01", 120);
            gridM20.SetWidth("A02", 80);
            gridM20.SetWidth("B02", 120);
            gridM20.SetWidth("A03", 80);
            gridM20.SetWidth("B03", 120);
            gridM20.SetWidth("A04", 80);
            gridM20.SetWidth("B04", 120);
            gridM20.SetWidth("A05", 80);
            gridM20.SetWidth("B05", 120);
            gridM20.SetWidth("A06", 80);
            gridM20.SetWidth("B06", 120);
            gridM20.SetWidth("A07", 80);
            gridM20.SetWidth("B07", 120);
            gridM20.SetWidth("A08", 80);
            gridM20.SetWidth("B08", 120);
            gridM20.SetWidth("A09", 80);
            gridM20.SetWidth("B09", 120);
            gridM20.SetWidth("A10", 80);
            gridM20.SetWidth("B10", 120);
            gridM20.SetWidth("A11", 80);
            gridM20.SetWidth("B11", 120);
            gridM20.SetWidth("A12", 80);
            gridM20.SetWidth("B12", 120);
            gridM20.SetWidth("A13", 100);
            gridM20.SetWidth("B13", 140);

            // 품목별매출집계
            gridM21.Init();
            gridM21.ShowFooter = true;
            gridM21.AddColumn("ITEM_CD", "품목코드", false);
            gridM21.AddColumn("ITEM_NM", "품목명");
            //gridM20.AddColumn("ITEM_RV", "리비전",false);
            gridM21.AddColumn("A01", "01월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B01", "01월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A02", "02월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B02", "02월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A03", "03월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B03", "03월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A04", "04월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B04", "04월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A05", "05월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B05", "05월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A06", "06월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B06", "06월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A07", "07월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B07", "07월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A08", "08월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B08", "08월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A09", "09월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B09", "09월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A10", "10월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B10", "10월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A11", "11월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B11", "11월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A12", "12월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B12", "12월금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("A13", "합계수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM21.AddColumn("B13", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM21.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
            //gridM20.Columns["ITEM_RV"].Fixed = FixedStyle.Left;

            gridM21.EmptyDataTableBinding();
            gridM21.BestFitColumns();

            gridM21.SetWidth("A01", 80);
            gridM21.SetWidth("B01", 120);
            gridM21.SetWidth("A02", 80);
            gridM21.SetWidth("B02", 120);
            gridM21.SetWidth("A03", 80);
            gridM21.SetWidth("B03", 120);
            gridM21.SetWidth("A04", 80);
            gridM21.SetWidth("B04", 120);
            gridM21.SetWidth("A05", 80);
            gridM21.SetWidth("B05", 120);
            gridM21.SetWidth("A06", 80);
            gridM21.SetWidth("B06", 120);
            gridM21.SetWidth("A07", 80);
            gridM21.SetWidth("B07", 120);
            gridM21.SetWidth("A08", 80);
            gridM21.SetWidth("B08", 120);
            gridM21.SetWidth("A09", 80);
            gridM21.SetWidth("B09", 120);
            gridM21.SetWidth("A10", 80);
            gridM21.SetWidth("B10", 120);
            gridM21.SetWidth("A11", 80);
            gridM21.SetWidth("B11", 120);
            gridM21.SetWidth("A12", 80);
            gridM21.SetWidth("B12", 120);
            gridM21.SetWidth("A13", 100);
            gridM21.SetWidth("B13", 140);
        }

        #endregion

        #region DataInit
        protected override void DataInit()
        {
            try
            {
                // Tab10
                datQryYyt10.SetYearCalendar();
                datQryYyt10.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

                // Tab20
                datQryYyt20.SetYearCalendar();
                datQryYyt20.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //#region InitCombo
        //protected override void InitCombo()
        //{
        //    try
        //    {

        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex);
        //    }
        //}
        //#endregion

        //#region ShowEdit
        //protected override void ShowEdit(object data)
        //{
        //    try
        //    {
        //    }
        //    catch (Exception ex)
        //    {
        //        MsgBox.ErrorShow(ex);
        //    }
        //}
        //#endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            //if (DataValidate(lc) == false) return;
            //if (SearchDataValidate() == false) return;
            ShowWait();
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                ReturnData rtn = null;

                // 일계표
                if (lcTab.SelectedTabPageIndex == 0)
                {
                    list.Add(new SendDataV2("USP_ES110130L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchTab10)
                        .DataTableColumnInputData("R_CRUD", "R10")
                        ));
                    rtn = ProcCallAndBind(gridM10, list);

                    list.Clear();
                    rtn = null;

                    list.Add(new SendDataV2("USP_ES130130L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchTab10)
                        .DataTableColumnInputData("R_CRUD", "R10")
                        ));
                    rtn = ProcCallAndBind(gridM11, list);

                    list.Clear();

                    //합계목록 차트 표시
                    list.Add(new SendDataV2("USP_ES110135L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchTab10)
                            .DataTableColumnInputData("R_CRUD", "R10")
                            ));
                    list.Add(new SendDataV2("USP_ES130135L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchTab10)
                            .DataTableColumnInputData("R_CRUD", "R10")
                            ));
                    ReturnData chartrtn = CommonDataLoad.ProcCall(list);

                    if (totalSeries == null)
                    {
                        totalSeries = new Series("", ViewType.Line);
                    }
                    else
                    {
                        totalSeries.DataSource = null;
                    }

                    if (TestSeries == null)
                    {
                        TestSeries = new Series("", ViewType.Line);
                    }
                    else
                    {
                        TestSeries.DataSource = null;
                    }

                    if (chartrtn.success)
                    {
                        // 다국어 지원을 위해서 도메인 설정 필요
                        totalSeries.Name = "매출금액합계";
                        // 추후 수정 필요
                        totalSeries.DataSource = chartrtn.data.GetData(0);
                        totalSeries.ArgumentScaleType = ScaleType.Auto;
                        totalSeries.ArgumentDataMember = "A00";
                        totalSeries.ValueScaleType = ScaleType.Numerical;
                        totalSeries.CrosshairLabelPattern = "{S}:{V:#,##0}원";
                        totalSeries.ValueDataMembers.AddRange(new string[] { "A01" });

                        // 다국어 지원을 위해서 도메인 설정 필요
                        TestSeries.Name = "매입금액합계";
                        // 추후 수정 필요
                        TestSeries.DataSource = chartrtn.data.GetData(1);
                        TestSeries.ArgumentScaleType = ScaleType.Auto;
                        TestSeries.ArgumentDataMember = "A00";
                        TestSeries.ValueScaleType = ScaleType.Numerical;
                        TestSeries.CrosshairLabelPattern = "{S}:{V:#,##0}원";
                        TestSeries.ValueDataMembers.AddRange(new string[] { "A01" });
                    }

                    chartCon.Dock = System.Windows.Forms.DockStyle.Fill;

                    //차트 시리즈 데이터 추가
                    chartCon.Series.Clear();
                    chartCon.Series.Add(totalSeries);
                    chartCon.Series.Add(TestSeries);

                    //차트 Y축 라벨 포맷 변경
                    XYDiagram diagram = chartCon.Diagram as XYDiagram;
                    if (diagram == null) return;

                    diagram.AxisY.Label.TextPattern = "{V:#,##0}원";
                    (chartCon.Series["매출금액합계"].View as LineSeriesView).MarkerVisibility = DefaultBoolean.True;
                    (chartCon.Series["매입금액합계"].View as LineSeriesView).MarkerVisibility = DefaultBoolean.True;
                }
                // 사급집계표
                else if (lcTab.SelectedTabPageIndex == 1)
                {
                    list.Add(new SendDataV2("USP_ES130130L10_R20", FuncEx.lcGroupToDataTable(lcGroupSearchTab20)
                        .DataTableColumnInputData("R_CRUD", "R10")
                        ));
                    rtn = ProcCallAndBind(gridM20, list);

                    list.Clear();
                    rtn = null;

                    list.Add(new SendDataV2("USP_ES110130L10_R20", FuncEx.lcGroupToDataTable(lcGroupSearchTab20)
                        .DataTableColumnInputData("R_CRUD", "R10")
                        ));
                    rtn = ProcCallAndBind(gridM21, list);
                }

                // 결과정리
                if (rtn != null && rtn.success)
                {
                    // 데이터조회
                }
                else if (rtn == null)
                {
                    // 해당사항 없으면 SKIP
                }
                else
                {
                    MsgBox.ErrorShow(rtn.errorMessage);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                CloseWait();
            }
        }
        //private bool SearchDataValidate()
        //{
        //    try
        //    {
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }

        //}
        #endregion

        //#region gridEx_PagingChanged
        //void gridEx_PagingChanged(object sender, EventArgs e)
        //{
        //    if (this.IsLoaded)
        //    {
        //        DataLoad(null);
        //    }
        //}

        //#endregion

        #region grid Event
        private void GridM10_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                ReturnData chartrtn = null;

                if (selectedSeries == null)
                {
                    selectedSeries = new Series("", ViewType.Bar);
                }
                else
                {
                    selectedSeries.DataSource = null;
                }

                if (lcTab.SelectedTabPageIndex == 0)
                {
                    //선택목록 차트 표시
                    list.Add(new SendDataV2("USP_ES130135L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchTab10)
                            .DataTableColumnInputData("R_CRUD", "R10")
                            .DataTableColumnInputData("V_EIOB_VEND_NOT10", gridM10.GetValue(gridM10.FocusedRowHandle, "VEND_NO"))
                            ));
                    chartrtn = CommonDataLoad.ProcCall(list);

                    if (chartrtn.success)
                    {
                        selectedSeries.Name = gridM10.GetValue(gridM10.FocusedRowHandle, "VEND_NM").GetNullToEmpty();
                        selectedSeries.DataSource = chartrtn.data.GetData(0);
                        selectedSeries.ArgumentScaleType = ScaleType.Auto;
                        selectedSeries.ArgumentDataMember = "A00";
                        selectedSeries.ValueScaleType = ScaleType.Numerical;
                        selectedSeries.ValueDataMembers.AddRange(new string[] { "A01" });
                    }

                    //차트 시리즈 데이터 추가
                    if (chartCon.Series.Count == 1)
                    {
                        chartCon.Series.Add(selectedSeries);
                    }

                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }

        }
        #endregion
    }
}