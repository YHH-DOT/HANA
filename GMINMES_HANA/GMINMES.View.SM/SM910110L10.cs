#region Header
//---------------------------------------------------------------------------
//
// Class Name   : SM910110L10
// Description  : 영업집계표
// Create By    : 2017-11-15 김영회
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
using GMINMES.Win.Utils;
using GMINMES.Util;
using DevExpress.XtraGrid.Columns;
using GMINMES.View.Controls;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.Handler;
using GMINMES.View;
using GMINMES.View.UserControls;  
using DevExpress.XtraEditors.Controls;


namespace GMINMES.View.SM
{
    public partial class SM910110L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;
        DateTime dtFirstDayOfThisWeek;
        DateTime dtLastDayOfThisWeek;
        #endregion

        #region Constructor
        public SM910110L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += SM910110L10_Shown;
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
            //거래처코드
            //txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtVendNo.CodeName });

            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                //조회년월
                datQryDt10.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
                datQryDt20.EditFrValue = DateTime.Now.ToString("yyy-MM-01");
                datQryDt20.EditToValue = DateTime.Now.AddMonths(1).AddDays(0 - DateTime.Now.Day);
                //조회구분
                rdoGubun.EditValue = "10";
                //거래처코드
                txtVendNo20.SetInit(CodeHelpTypeEnum.GetCd1600m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtVendNo20.CodeName });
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
            getchangedDateOfThisWeek(DateTime.Now);

            gridM10.Init();
            gridM10.ShowFooter = true;

            //메인 Grid
            gridM10.AddColumn("TC", "사업부코드", false);
            gridM10.AddColumn("TN", "사업부명", HorzAlignment.Center);
            gridM10.AddColumn("VN1", dtFirstDayOfThisWeek.ToString("yyyy-MM-dd") + "(일)");
            gridM10.AddColumn("VN2", dtFirstDayOfThisWeek.AddDays(1).ToString("yyyy-MM-dd") + "(월)");
            gridM10.AddColumn("VN3", dtFirstDayOfThisWeek.AddDays(2).ToString("yyyy-MM-dd") + "(화)");
            gridM10.AddColumn("VN4", dtFirstDayOfThisWeek.AddDays(3).ToString("yyyy-MM-dd") + "(수)");
            gridM10.AddColumn("VN5", dtFirstDayOfThisWeek.AddDays(4).ToString("yyyy-MM-dd") + "(목)");
            gridM10.AddColumn("VN6", dtFirstDayOfThisWeek.AddDays(5).ToString("yyyy-MM-dd") + "(금)");
            gridM10.AddColumn("VN7", dtFirstDayOfThisWeek.AddDays(6).ToString("yyyy-MM-dd") + "(토)");

            gridM10.MainView.OptionsFind.AllowFindPanel = false;
            gridM10.MainView.OptionsFind.AlwaysVisible = false;
            gridM10.EmptyDataTableBinding();

            gridM10.BestFitColumns();
            gridM10.SetWidth("TC", 120);
            gridM10.SetMerge(new List<string> { "TN" });

            gridM20.Init();
            gridM20.ShowFooter = true;

            //수주현황집계표 Grid
            gridM20.AddColumn("VEND_NO", "거래처코드", false);
            gridM20.AddColumn("VEND_NM", "거래처");
            gridM20.AddColumn("ITEM_CD", "제품코드");
            gridM20.AddColumn("ITEM_RV", "제품리비전",false);
            gridM20.AddColumn("ITEM_NM", "제품명");
            gridM20.AddColumn("ITEM_SIZE", "규격");
            gridM20.AddColumn("SUB_SIZE", "하위규격");
            gridM20.AddColumn("QTY10", "수주수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("AMT10", "수주금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("QTY11", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("AMT11", "출고금액", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM20.MainView.OptionsFind.AllowFindPanel = false;
            gridM20.MainView.OptionsFind.AlwaysVisible = false;
            gridM20.EmptyDataTableBinding();

            gridM20.BestFitColumns();
            gridM20.SetWidth("VEND_NM", 120);
            gridM20.SetWidth("ITEM_NM", 180);
            gridM20.SetWidth("SUB_SIZE", 180);
            gridM20.SetWidth("AMT10", 140);
            gridM20.SetWidth("AMT11", 140);
            gridM20.SetMerge(new List<string> { "VEND_NO", "VEND_NM" });
        }

        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_SM910110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                      .DataTableColumnInputData("R_CRUD", "R10")
                                      .DataTableColumnInputData("V_CLS", rdoGubun.EditValue)
                                    ));
                ReturnData rtn = ProcCallAndBind(gridM10, list);

                if (rtn.success)
                {   
                    DataTable dtMst = rtn.data.GetData(0).Copy();
                    dtMst.AcceptChanges();
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dtMst);  
                    gridM10.DataSource = ds.Tables[0];
                    gridM10.MainView.ExpandAllRows();
                    gridM10.BestFitColumns();
                }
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

        #region Shown
        private void SM910110L10_Shown(object sender, EventArgs e)
        {
            ShowEdit(null);
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (SearchDataValidate() == false) return;
            try
            {
                setChangedDateToGrid();
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_SM910110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                  .DataTableColumnInputData("V_CLS", rdoGubun.EditValue)
                                ));
                ReturnData rtn = ProcCallAndBind(gridM10, list);
                if (rtn.success)
                {
                    DataTable dtMst = rtn.data.GetData(0).Copy();
                    dtMst.AcceptChanges();
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dtMst);
                    gridM10.DataSource = ds.Tables[0];
                    gridM10.MainView.ExpandAllRows();
                    gridM10.MainView.ExpandAllGroups();
                    gridM10.BestFitColumns();
                }

                List<SendDataV2> list2 = new List<SendDataV2>();

                list2.Add(new SendDataV2("USP_SM910110L10_R20", FuncEx.lcGroupToDataTable(lcGroupSearch2)
                                      .DataTableColumnInputData("R_CRUD", "R10")));
                ReturnData rtn2 = ProcCallAndBind(gridM20, list2);
                if (rtn2.success)
                {
                    DataTable dtMst = rtn2.data.GetData(0).Copy();
                    dtMst.AcceptChanges();
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dtMst);
                    gridM20.DataSource = ds.Tables[0];
                    gridM20.MainView.ExpandAllRows();
                    gridM20.MainView.ExpandAllGroups();
                    gridM20.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }

        }
        private bool SearchDataValidate()
        {
            try
            {
                return true;
            }
            catch
            {
                return false;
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

        #region EditValueChanged
        private void setChangedDateToGrid()
        {
            dtFirstDayOfThisWeek = getchangedDateOfThisWeek(Convert.ToDateTime(datQryDt10.EditValue));

            gridM10.Columns[2].Caption = dtFirstDayOfThisWeek.ToString("yyyy-MM-dd") + "(일)";
            gridM10.Columns[3].Caption = dtFirstDayOfThisWeek.AddDays(1).ToString("yyyy-MM-dd") + "(월)";
            gridM10.Columns[4].Caption = dtFirstDayOfThisWeek.AddDays(2).ToString("yyyy-MM-dd") + "(화)";
            gridM10.Columns[5].Caption = dtFirstDayOfThisWeek.AddDays(3).ToString("yyyy-MM-dd") + "(수)";
            gridM10.Columns[6].Caption = dtFirstDayOfThisWeek.AddDays(4).ToString("yyyy-MM-dd") + "(목)";
            gridM10.Columns[7].Caption = dtFirstDayOfThisWeek.AddDays(5).ToString("yyyy-MM-dd") + "(금)";
            gridM10.Columns[8].Caption = dtFirstDayOfThisWeek.AddDays(6).ToString("yyyy-MM-dd") + "(토)";
        }
        #endregion

        #region 요일구하기
        private DateTime getchangedDateOfThisWeek(DateTime selectedTime)
        {
            // 주차요일구하기
            DateTime dtToday = selectedTime;
            System.Globalization.CultureInfo ciCurrent = System.Threading.Thread.CurrentThread.CurrentCulture;
            DayOfWeek dwFirst = ciCurrent.DateTimeFormat.FirstDayOfWeek;
            DayOfWeek dwToday = ciCurrent.Calendar.GetDayOfWeek(dtToday);
            int iDiff = dwToday - dwFirst;
            dtFirstDayOfThisWeek = dtToday.AddDays(-iDiff);

            return dtFirstDayOfThisWeek;
        }
        #endregion
    }
}