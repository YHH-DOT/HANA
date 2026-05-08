#region Header
//---------------------------------------------------------------------------
//
// Class Name   : MM210210L10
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
    public partial class MM210210L10 : BaseForm
    {
        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public MM210210L10()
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
            //상위메뉴아이디
            txtParentMnuId.SetInit(CodeHelpTypeEnum.GetMm3400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtParentMnuId.CodeName });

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
                gridEx.AddColumn("PARENT_MNU_NM", "상위메뉴");
                gridEx.AddColumn("MNU_ID", "메뉴아이디", HorzAlignment.Center);
                gridEx.AddColumn("MNU_NM", "메뉴명");
                gridEx.AddColumn("SORT_SEQ", "순서", HorzAlignment.Center);
                gridEx.AddColumn("VIEW_ID", "화면아이디", HorzAlignment.Center);
                gridEx.AddColumn("VIEW_NM", "화면명");
                gridEx.AddColumn("INSTANCE", "인스턴스");
                gridEx.AddColumn("REF_DATA", "참조데이터");
                gridEx.AddColumn("MENU_PATH", "메뉴경로");
                gridEx.AddColumn("DESCRIPTION", "설명");
                gridEx.AddColumn("USE_YN_NM", "사용여부", HorzAlignment.Center);

                gridEx.BestFitColumns();

                gridEx.SetWidth("MNU_NM", 130);
                gridEx.SetWidth("PARENT_MNU_NM", 130);
                gridEx.SetWidth("REF_DATA", 160);
                gridEx.SetWidth("MENU_PATH", 160);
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
                    if (gridEx.GetValue(e.RowHandle, "MNU_ID") != null)
                        ShowEdit(gridEx.GetValue(e.RowHandle, "MNU_ID"));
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
                MM210210E10 form = new MM210210E10();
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
                sendValue.USP_MM210210L10 = dtParams;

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