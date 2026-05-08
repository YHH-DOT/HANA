#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD450110L10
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

namespace GMINMES.View.PD
{
    public partial class PD450110L10 : BaseForm
    {
        #region Member
        
        Control[] controls = null;
        //DataTable ds;
        
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public PD450110L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridEx.RowClick += gridEx_RowClick;
            gridEx.PagingChanged += gridEx_PagingChanged;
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
                Export = false,
                Print = false,
                Preview = false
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
                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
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

        #region DataInit
        protected override void DataInit()
        {
            controls.CallMethod("Clear");
            dtePackDt.EditFrValue = DateTime.Now.AddDays(-7);
            dtePackDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.ShowPaging = true;
            gridEx.SetPageSize(100);

            FuncEx.DEVGridColumnToDebugWriteLine("gridEx", "USP_PD450110E10_A20", 0, true);

            gridEx.AddColumn("PACK_NO", "패킹번호");
            gridEx.AddColumn("PACK_SQ", "순번");
            gridEx.AddColumn("ITEM_CD", "품목코드");
            gridEx.AddColumn("ITEM_NM", "품명");
            gridEx.AddColumn("ITEM_RV", "리비전");
            gridEx.AddColumn("LOT_INFO", "LOT정보");                
            gridEx.AddColumn("EDIR_NO", "출고지시번호", false);
            gridEx.AddColumn("EDIR_SQ", "순번", false);
            gridEx.AddColumn("PACK_QTY", "패킹수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("UNIT_NM", "패킹단위");

            gridEx.BestFitColumns();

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
                object cd = gridEx.GetValue(e.RowHandle, "PACK_NO");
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
                PD450120E10 form = new PD450120E10();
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
                    .DataTableColumnInputData("R_CRUD", "R11")                    
                    .DataTableColumnInputData("V_PAGE_NO", gridEx.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridEx.PageSize);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD450120E10_A10 = dtMst;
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