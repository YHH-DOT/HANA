#region DocumentInfomation
/*
 * File			: 
 * Created		: 2021.02.15
 * Last Updated : 2021.02.15
 * Author		: GHR
 * Description  : 세척기현황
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
    public partial class EM310410L10 : BaseForm
    {
        /// <summary>
        /// 생성자
        /// </summary>
		public EM310410L10()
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

                datTimePoint.EditFrValue = DateTime.Now.AddDays(-7);
                datTimePoint.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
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
            gridEx.AddColumn("EQUI_MD", "모델명");
            gridEx.AddColumn("EQUI_STATUS", "기기상태");
            gridEx.AddColumn("ITEM_CD", "제품코드");
            gridEx.AddColumn("ITEM_CLS", "중분류");
            gridEx.AddColumn("TIME_POINT", "측정시각");
            gridEx.AddColumn("EQUI_TYPE", "단수구분");
            gridEx.AddColumn("WATER_INIT", "초기세척수량[L]",HorzAlignment.Far,FormatType.Numeric,"n4");
            gridEx.AddColumn("WATER_SUP", "분당가수량[L/min]",HorzAlignment.Far, FormatType.Numeric, "n4");
            gridEx.AddColumn("TOT_WATER_SUP", "급수총량[L]", HorzAlignment.Far, FormatType.Numeric, "n4");
            gridEx.AddColumn("TIME_WASH", "세척시간", HorzAlignment.Far, FormatType.Numeric, "n4");            
            gridEx.AddColumn("TOT_TIME_WASH", "누적세척시간", HorzAlignment.Far, FormatType.Numeric, "n4");
            gridEx.AddColumn("WASH_UNIT", "세척시간 단위");
            gridEx.AddColumn("RESET_YN", "급수총량리셋");
            gridEx.AddColumn("TIME_START", "세척시작시간", false);
            gridEx.AddColumn("TIME_END", "세척종료시간", false);
            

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
                //EM310410E10 form = new EM310410E10();
                //form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                //form.Show();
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
                                       .DataTableColumnInputData("FIND_TEXT", txtFindText.EditValue)
                                       .DataTableColumnInputData("FIND_TEXT2", txtFindText2.EditValue)
                                       .DataTableColumnInputData("FIND_TEXT3", txtFindText3.EditValue);

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM310410L10_R10 = dtParams;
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