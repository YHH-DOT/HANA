#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD130111L10
// Description  : 도면관리
// Create By    : 정동식
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Enums;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using DevExpress.XtraEditors.Controls;
using DevExpress.Data;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;

namespace GMINMES.View.PD
{
    public partial class PD130111L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
		public PD130111L10()
        {
            InitializeComponent();
            //위 그리드에서 클릭하면 아래그리드 상세 표시
			gridM10.RowClick += gridList_RowClick;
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
                SetFieldNames();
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
			try
            {
                gridM10.Init();
				gridM10.AddColumn("CORP_CD", "회사코드",false);
                gridM10.AddColumn("DRW_NO", "도면번호");
                gridM10.AddColumn("DRW_NM", "품명");
                gridM10.AddColumn("APL_MODEL", "적용",false);
                gridM10.AddColumn("APL_MODEL_NM", "사업부");
                gridM10.AddColumn("DRW_SIZE", "규격");
                gridM10.AddColumn("METERIAL", "재질");
                gridM10.AddColumn("WGT_CLS", "중량단위",false);
                gridM10.AddColumn("WGT_CLS_NM", "중량단위명");
                gridM10.AddColumn("WGT", "중량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("REMK", "비고");
                gridM10.AddColumn("DEL_YN", "삭제여부",false);
                gridM10.AddColumn("DEL_NM", "삭제여부명",false);

                gridM10.BestFitColumns();

                gridM11.Init();
                gridM11.AddColumn("CORP_CD", "회사코드",false);
                gridM11.AddColumn("DRW_NO", "도면번호");
                gridM11.AddColumn("DRW_NM", "도면번호명");
                gridM11.AddColumn("DRW_SQ", "도번순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM11.AddColumn("ASS_CLS", "등록구분",false);
                gridM11.AddColumn("ASS_CLS_NM", "등록구분명");
                gridM11.AddColumn("DRAW_EMP", "제도자");
                gridM11.AddColumn("DESN_EMP", "설계자");
                gridM11.AddColumn("CHEK_EMP", "검도자");
                gridM11.AddColumn("ASSI_EMP", "승인자");
                gridM11.AddColumn("ASSI_DT", "승인일자");
                gridM11.AddColumn("CHNG_CONT", "변경내용");
                gridM11.AddColumn("REMK", "비고");

                gridM11.EmptyDataTableBinding();
                gridM11.BestFitColumns();

            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        //위 그리드에서 클릭하면 아래그리드 상세 표시
        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
				return;

			this.mFocusedRow = e.RowHandle;

            DataParam data = new DataParam();
            data.Add("DRW_NO", gridM10.GetValue(e.RowHandle, "DRW_NO"));

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
			{
                ShowEdit(data);   //수정
			}
            else if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                DataLoad_Detail(data);    //디테일 조회    
            }
            
        }

        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        //마스터 그리드에서 더블클릭후 수정폼
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                PD130111E10 form = new PD130111E10();
                form.SetOpenFormSub(this, false, EditModeEnum.Modify, data);
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region
        private void DataLoad_Detail(object data)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R11");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD130111L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataTable dt = new DataTable();
                    dt = res.GetData(0);

                    gridM11.DataSource = res.GetData(0);
                    gridM11.BestFitColumns();
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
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
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                           .DataTableColumnInputData("R_CRUD", "R10");


                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD130111L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM10.DataSource = res.GetData(0);

                    gridM10.MainView.ExpandAllGroups();
                    gridM10.BestFitColumns();

                    gridM11.Clear();
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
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