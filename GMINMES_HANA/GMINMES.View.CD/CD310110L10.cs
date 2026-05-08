#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CD310110L10
// Description  : 공지사항리스트
// Create By    : 2017.11.23  안경은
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

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.TreeControls;
using GMINMES.View.Enums;
using DevExpress.XtraRichEdit;

namespace GMINMES.View.CD
{
    public partial class CD310110L10 : BaseForm
    {
        #region Constructor
        public CD310110L10()
        {
            InitializeComponent();
            gridM10.PagingChanged += gridM10_PagingChanged;
            gridM10.RowCellClick += gridEx_RowCellClick;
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
                New = true,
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

        protected override void InitControls()
        {
            SetFieldNames();
            dteNotiDt.EditFrValue = DateTime.Now.AddDays(-7);
            dteNotiDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
        }

        protected override void InitCombo()
        {
            
        }

        protected override void InitGrid()
        {
            gridM10.Init();
            gridM10.ShowPaging = true;
            gridM10.SetPageSize(100);
            gridM10.AddColumn("NOTI_SQ", "순번", HorzAlignment.Center);
            gridM10.AddColumn("NOTI_TITLE", "제목");
            gridM10.AddColumn("NOTI_STDT", "게시시작일자", HorzAlignment.Center);
            gridM10.AddColumn("NOTI_ENDT", "게시종료일자", HorzAlignment.Center);
            gridM10.AddColumn("NOTI_EMP_NO", "등록자코드", false);
            gridM10.AddColumn("NOTI_EMP_NM", "등록자", HorzAlignment.Center);

            gridM10.SetWidth("NOTI_TITLE", 300);
            gridM10.BestFitColumns();
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                CD310110E10 form = new CD310110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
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
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PAGE_NO", gridM10.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridM10.PageSize);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD310110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM10.DataSource = res.GetData(0);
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
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion

        #region // 그리드 로우클릭 //
        void gridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (e.RowHandle < 0)
                    return;

                ShowEdit(gridM10.GetValue(e.RowHandle, "NOTI_SQ"));
            }
        }
        #endregion

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        #region //  페이징  //
        void gridM10_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion
    }
}