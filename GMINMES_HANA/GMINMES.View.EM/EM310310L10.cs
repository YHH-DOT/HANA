#region DocumentInfomation
/*
 * File			: 
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 회사코드관리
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



namespace GMINMES.View.EM
{
    public partial class EM310310L10 : BaseForm
    {
        /// <summary>
        /// 생성자
        /// </summary>
		public EM310310L10()
        {
            InitializeComponent();

            // 버튼 인벤트 등록
            gridEx.RowCellClick += GridEx_RowCellClick;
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
            gridEx.AddColumn("LMT_CD", "한계기준코드");
            gridEx.AddColumn("LMT_NM", "한계기준명");
            gridEx.AddColumn("ROUTE_CD", "라우팅코드");
            gridEx.AddColumn("ROUTE_NM", "라우팅명");
            gridEx.AddColumn("SEQ", "라우팅순번");
            gridEx.AddColumn("EQUI_CD", "설비코드");
            gridEx.AddColumn("EQUI_NM", "설비명");
            gridEx.AddColumn("PROC_CD", "공정코드");
            gridEx.AddColumn("PROC_NM", "공정명");
            gridEx.AddColumn("LMT_UNIT_CD", "한계기준단위");
            gridEx.AddColumn("LMT_MIN", "범위최저값");
            gridEx.AddColumn("LMT_MAX", "범위최고값");
            gridEx.AddColumn("REMK", "비고");

            // 확인할것
            gridEx.BestFitColumns();
        }

        //---------------------------------------------------------------------
        // 폼 로딩 핸들링
        //---------------------------------------------------------------------
        protected override void ShowEdit(object data)
        {
            try
            {
                EM310310E10 form = new EM310310E10();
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
                                       .DataTableColumnInputData("R_CRUD", "R10")
                                       .DataTableColumnInputData("FIND_TEXT", txtFindText.EditValue);

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM310310L10_R10 = dtParams;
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

        #region 그리드 로우 클릭
        private void GridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (e.RowHandle < 0)
                    return;

                ShowEdit(gridEx.GetValue(e.RowHandle, "LMT_CD"));
            }
        }
        #endregion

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