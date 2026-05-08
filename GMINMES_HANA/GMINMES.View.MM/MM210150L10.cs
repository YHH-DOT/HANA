#region Header
//---------------------------------------------------------------------------
//
// Class Name   : MM210150L10
// Description  : 모듈 리스트
// Create By    : 2016.12.21 안 경 은
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Enums;
using System.Dynamic;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.Util;
using GMINMES.Win.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.Data;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;

namespace GMINMES.View.MM
{
    public partial class MM210150L10 : BaseForm
    {
        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public MM210150L10()
        {
            InitializeComponent();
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
				Next = false,
				Previous = false,
				Download = false
			});
		}
		#endregion

		#region InitControls
		protected override void InitControls()
        {
			SetFieldNames();

            gridEx.RowClick += gridEx_RowClick;
        }
        #endregion

        protected override void InitCombo()
        {
            try
            {

                
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
				gridEx.Init();
                gridEx.AddColumn("VIEW_ID", "화면아이디", HorzAlignment.Center);
                gridEx.AddColumn("VIEW_NM", "화면명");
                gridEx.AddColumn("MODULE_ID", "모듈아이디", HorzAlignment.Center);
                gridEx.AddColumn("MODULE_NM", "모듈명");
                gridEx.AddColumn("NM_SPACE", "네임스페이스", HorzAlignment.Center);
                gridEx.AddColumn("INSTANCE", "인스턴스");
                gridEx.AddColumn("SMALL_ICON", "아이콘소");
                gridEx.AddColumn("LARGE_ICON", "아이콘대");
                gridEx.AddColumn("PERMISSION", "허용값", HorzAlignment.Center);
                gridEx.AddColumn("DESCRIPTION", "설명");
                gridEx.AddColumn("INQ_YN_NM", "조회기능", HorzAlignment.Center);
                gridEx.AddColumn("EDT_YN_NM", "수정기능", HorzAlignment.Center);
                gridEx.AddColumn("DEL_YN_NM", "삭제기능", HorzAlignment.Center);
                gridEx.AddColumn("FIX_YN_NM", "확정기능", HorzAlignment.Center);
                gridEx.AddColumn("PRT_YN_NM", "인쇄기능", HorzAlignment.Center);
                gridEx.AddColumn("USE_YN_NM", "사용여부", HorzAlignment.Center);

                gridEx.BestFitColumns();

                gridEx.SetWidth("VIEW_NM", 130);
                gridEx.SetWidth("NM_SPACE", 160);
                gridEx.SetWidth("DESCRIPTION", 200);


            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        #region gridEx_RowClick
        void gridEx_RowClick(object sender, RowClickEventArgs e)
        {
            try
            {
                if (e.RowHandle == -1)
                    return;

                if (e.Button == MouseButtons.Left && e.Clicks == 2)
                {
                    if (gridEx.GetValue(e.RowHandle, "VIEW_ID") != null)
                        ShowEdit(gridEx.GetValue(e.RowHandle, "VIEW_ID"));
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 폼 로딩 핸들링
        //---------------------------------------------------------------------
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                MM210150E10 form = new MM210150E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 툴바버튼 처리 메소드
        //---------------------------------------------------------------------
        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        //---------------------------------------------------------------------
        // 데이터 처리 메소드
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
                
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                       .DataTableColumnInputData("R_CRUD", "R10")
                                       .DataTableColumnInputData("V_USE_YN", chkUseYn.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM210150L10 = dtParams;

                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    int rowHandle = gridEx.FocusedRowHandle;
                    gridEx.DataSource = res.GetData(0);
                    gridEx.BestFitColumns();
                    if (gridEx.RecordCount > 0)
                        gridEx.FocusedRowHandle = rowHandle;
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
        #endregion
    }
}