#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD910110L10
// Description  : 품목집계표
// Create By    : 2017-11-27 정동식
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


namespace GMINMES.View.PD
{
    public partial class PD910110L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PD910110L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += PD910110L10_Shown;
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

                // 주차요일구하기
                DateTime dtToday = DateTime.Now;
                System.Globalization.CultureInfo ciCurrent = System.Threading.Thread.CurrentThread.CurrentCulture;
                DayOfWeek dwFirst = ciCurrent.DateTimeFormat.FirstDayOfWeek;
                DayOfWeek dwToday = ciCurrent.Calendar.GetDayOfWeek(dtToday);
                int iDiff = dwToday - dwFirst;
                DateTime dtFirstDayOfThisWeek = dtToday.AddDays(-iDiff);
                DateTime dtLastDayOfThisWeek = dtFirstDayOfThisWeek.AddDays(4);

                //시작일자, 종료일자
                datQryDt.EditFrValue = dtFirstDayOfThisWeek;
                datQryDt.EditToValue = dtFirstDayOfThisWeek.AddDays(6);
                datQryDt.SetEnable(true);
                datQryDt10.EditFrValue = dtFirstDayOfThisWeek;
                datQryDt10.EditToValue = dtFirstDayOfThisWeek.AddDays(6);
                datQryDt10.SetEnable(true);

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
            gridM10.Init();
            gridM10.ShowFooter = true;

            //발주집계표
            gridM10.AddColumn("VEND_NO", "거래처코드", false);
            gridM10.AddColumn("VEND_NM", "거래처명");
            gridM10.AddColumn("PORD_CLS_NM", "발주구분", HorzAlignment.Center);
            gridM10.AddColumn("PSAG_CLS_NM", "발주사급", HorzAlignment.Center);
            gridM10.AddColumn("ITEM_CD", "품목코드");
            gridM10.AddColumn("ITEM_NM", "품목명");
            gridM10.AddColumn("ITEM_RV", "품목리비전",false);
            gridM10.AddColumn("ITEM_SIZE", "규격");
            gridM10.AddColumn("SUB_SIZE", "하위규격");
            gridM10.AddColumn("QTY10", "발주수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM10.AddColumn("AMT10", "발주금액", false);
            gridM10.AddColumn("QTY11", "입고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM10.AddColumn("AMT11", "입고금액", false);
            gridM10.AddColumn("QTY12", "미입고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridM10.AddColumn("AMT12", "미입고금액", false);

            gridM10.MainView.OptionsFind.AllowFindPanel = true;
            gridM10.MainView.OptionsFind.AlwaysVisible = true;

            gridM10.BestFitColumns();
            //width값 수동으로 정하기
            gridM10.SetWidth("VEND_NM", 120);
            gridM10.SetWidth("ITEM_NM", 120);
            gridM10.SetWidth("SUB_SIZE", 150);
            gridM10.SetWidth("QTY10", 100);
            //gridM10.SetWidth("AMT10", 100);
            gridM10.SetWidth("QTY11", 100);
            //gridM10.SetWidth("AMT11", 100);
            gridM10.SetWidth("QTY12", 100);
            //gridM10.SetWidth("AMT12", 100);

            gridM20.Init();
            gridM20.ShowFooter = true;

            //유상사급집계표 Grid
            gridM20.AddColumn("VEND_NO", "사급거래처코드", false);
            gridM20.AddColumn("VEND_SM", "사급거래처명");
            gridM20.AddColumn("PORD_VEND_NO", "구매거래처코드", false);
            gridM20.AddColumn("PORD_VEND_SM", "구매거래처명");
            gridM20.AddColumn("ITEM_CD", "제품코드");
            gridM20.AddColumn("ITEM_NM", "제품명");
            gridM20.AddColumn("ITEM_RV", "제품리비전");
            gridM20.AddColumn("ITEM_SIZE", "규격");
            gridM20.AddColumn("SUB_SIZE", "하위규격");
            gridM20.AddColumn("QTY10", "사급수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("AMT10", "사급금액", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM20.MainView.OptionsFind.AllowFindPanel = true;
            gridM20.MainView.OptionsFind.AlwaysVisible = true;

            gridM20.BestFitColumns();
            //width값 수동으로 정하기
            gridM20.SetWidth("VEND_SM", 120);
            gridM20.SetWidth("PORD_VEND_SM", 120);
            gridM20.SetWidth("ITEM_NM", 120);
            gridM20.SetWidth("SUB_SIZE", 150);
            gridM20.SetWidth("QTY10", 100);
            gridM20.SetWidth("AMT10", 100);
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
                //발주집계표
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PD910110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                ));
                //유상사급집계표 Grid
                //List<SendDataV2> list1 = new List<SendDataV2>();
                //list1.Add(new SendDataV2("USP_PD910110L10_R20", FuncEx.lcGroupToDataTable(lcGroupSearch1)
                //                  .DataTableColumnInputData("R_CRUD", "R10")
                                //));
                ReturnData rtn = ProcCallAndBind(gridM10, list);
                //ReturnData rtn2 = ProcCallAndBind(gridM20, list1);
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

        private void PD910110L10_Shown(object sender, EventArgs e)
        {
            ShowEdit(null);
        }

        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (SearchDataValidate() == false) return;
            try
            {
                //발주집계표
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PD910110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                ));
                //유상사급집계표 Grid
                //List<SendDataV2> list1 = new List<SendDataV2>();
                //list1.Add(new SendDataV2("USP_PD910110L10_R20", FuncEx.lcGroupToDataTable(lcGroupSearch1)
                //                  .DataTableColumnInputData("R_CRUD", "R10")
                //                ));
                ReturnData rtn = ProcCallAndBind(gridM10, list);
                //ReturnData rtn2 = ProcCallAndBind(gridM20, list1);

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
    }
}