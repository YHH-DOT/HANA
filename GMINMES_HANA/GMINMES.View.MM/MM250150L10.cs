#region DocumentInfomation
/*
 * File			: 
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 도메인등록
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Dynamic;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.Data;

using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.View.Handler;
using GMINMES.View.Enums;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;

using GMINMES.Util;
using GMINMES.Util.Resources;
using GMINMES.Win.Utils;



namespace GMINMES.View.MM
{
    public partial class MM250150L10 : BaseForm
    {
        /// <summary>
        /// 생성자
        /// </summary>
		public MM250150L10()
        {
            InitializeComponent();

            // 버튼 인벤트 등록
        }

        /// <summary>
        /// 버튼 초기화
        /// </summary>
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
				Download = false
			});
		}

        /// <summary>
        /// 컨트롤 초기화 (콤보, 도우미 등등)
        /// </summary>
        protected override void InitControls()
		{
            // 콤보처리 등

            // 라벨명을 도메인에서 찾아서 매핑
            try
            {
                SetFieldNames();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        /// <summary>
        /// 그리드 초기화
        /// </summary>
        protected override void InitGrid()
        {
            gridEx.Init();			
            gridEx.AddColumn("CODE_HELP_ID");
			gridEx.AddColumn("CODE_HELP_NM");
			gridEx.AddColumn("SQL_ID");
			gridEx.AddColumn("SP_NAME");
			gridEx.AddColumn("SQL_PARAMS");
            gridEx.AddColumn("FORM_TITLE");
			gridEx.AddColumn("FORM_WIDTH", HorzAlignment.Far);
			gridEx.AddColumn("FORM_HEIGHT", HorzAlignment.Far);
			gridEx.AddColumn("IS_FIND_TEXT", HorzAlignment.Center);
			gridEx.AddColumn("IS_USE_YN", HorzAlignment.Center);
			gridEx.AddColumn("IS_PAGING", HorzAlignment.Center);
			gridEx.AddColumn("IS_TREE", HorzAlignment.Center);
			gridEx.AddColumn("KEY_FIELD");
			gridEx.AddColumn("PID_FIELD");
			gridEx.AddColumn("ROOT_VALUE");
            gridEx.AddColumn("DESCRIPTION");

            // 그리드 체크박스    
			gridEx.SetRepositoryItem("IS_FIND_TEXT", new RepositoryItemCheckEdit() { ValueChecked = "Y", ValueUnchecked = "N" });
			gridEx.SetRepositoryItem("IS_USE_YN", new RepositoryItemCheckEdit() { ValueChecked = "Y", ValueUnchecked = "N" });
			gridEx.SetRepositoryItem("IS_PAGING", new RepositoryItemCheckEdit() { ValueChecked = "Y", ValueUnchecked = "N" });
			gridEx.SetRepositoryItem("IS_TREE", new RepositoryItemCheckEdit() { ValueChecked = "Y", ValueUnchecked = "N" });
			
            // 확인할것
			gridEx.BestFitColumns();

            // 그리드 클릭 이벤트 처리    (생성자에도 있는데 확인바람)
            gridEx.RowCellClick += gridEx_RowCellClick;
        }

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        void gridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (e.RowHandle < 0)
                    return;
                ShowEdit(gridEx.GetValue(e.RowHandle, "CODE_HELP_ID"));
            }
        }

        //---------------------------------------------------------------------
        // 폼 로딩 핸들링
        //---------------------------------------------------------------------
        protected override void ShowEdit(object data)
        {
            try
            {
                MM250150E10 form = new MM250150E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //---------------------------------------------------------------------
        // 툴바버튼 처리 메소드
        //---------------------------------------------------------------------
        protected override void ActNew()
        {
            ShowEdit(null);
        }

        //---------------------------------------------------------------------
        // 데이터 처리 메소드
        //---------------------------------------------------------------------
        protected override void DataLoad(object param)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                       .DataTableColumnInputData("R_CRUD", "R10");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM250150L10 = dtParams;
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

        #region Export & Print
        protected override void ActExport()
        {
            gridEx.ExportToXlsx();
        }
        protected override void ActPreview()
        {
            gridEx.PrintPreview();
        }
        protected override void ActPrint()
        {
            gridEx.MainGrid.Print();
        }

        #endregion
    }
}