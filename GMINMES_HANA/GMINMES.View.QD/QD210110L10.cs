#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QD210110L10
// Description  : 문서등록 리스트
// Create By    : 2018.08.17 김영회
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

namespace GMINMES.View.QD
{
    public partial class QD210110L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
        public QD210110L10()
        {
            InitializeComponent();

            gridList.RowClick += gridList_RowClick;

        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
		{
            if (this.MainParent != null && (this.MainParent.Contains("QD210110L10") || this.MainParent.Contains("QD210110L10")))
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
                    New = false,
                    Export = true,
                    Print = true,
                    Preview = true
                });
            }
            else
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
			
		}

        protected override void InitCombo()
        {
            try
            {
                //문서종류
                lupQdcCls.SetDefault();
                lupQdcCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QD1000", GlobalVar.CorpCd);

                //문서형식
                lupQdcTyp.SetDefault();
                lupQdcTyp.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QD1010", GlobalVar.CorpCd);

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {

        }
		
		protected override void InitGrid()
        {
			try
			{
				gridList.Init();
                gridList.AddColumn("QDC_NO_UP_NM", "상위문서명", HorzAlignment.Center);
				gridList.AddColumn("QDC_NO", "문서번호", HorzAlignment.Center);
                gridList.AddColumn("QDC_NM", "문서명");
                gridList.AddColumn("QDC_DAT_NM", "파일명");
				gridList.AddColumn("QDC_CLS_NM", "문서종류", HorzAlignment.Center);
                gridList.AddColumn("QDC_VER", "문서버전", HorzAlignment.Center);
                gridList.AddColumn("WRT_DT", "작성일자",HorzAlignment.Far);
                gridList.AddColumn("WRT_EMP_NM", "작성자", HorzAlignment.Center);
                gridList.AddColumn("CNF_DT", "승인일자", HorzAlignment.Center);
                gridList.AddColumn("CNF_EMP_NM", "승인자", HorzAlignment.Center);
                gridList.AddColumn("QDC_TYP_NM", "문서형식");
                gridList.AddColumn("EFF_STDT", "유효시작일", HorzAlignment.Center);
                gridList.AddColumn("EFF_ENDT", "유효종료일", HorzAlignment.Center);
                gridList.AddColumn("DSP_SEQ", "표시순서", HorzAlignment.Center);
                gridList.AddColumn("REMK", "비고");

                gridList.BestFitColumns();
                gridList.EmptyDataTableBinding(true);
            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        #region // 로우클릭 //
        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
            if (e.RowHandle < 0)
                return;

            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                ShowEdit(gridList.GetValue(e.RowHandle, "QDC_NO"));
            }
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                QD210110E10 form = new QD210110E10();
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
                                        .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD210110L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);
                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridList.BestFitColumns();
                    SetRecords(gridList.TotalRecords, gridList.CurrentRecords);
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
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

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

    }
}