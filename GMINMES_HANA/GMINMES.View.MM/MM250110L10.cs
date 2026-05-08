#region Header
//---------------------------------------------------------------------------
//
// Class Name   : MM250110L10
// Description  : 도메인등록
// Create By    : 2017.01.01 유병남
//
//---------------------------------------------------------------------------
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
    public partial class MM250110L10 : BaseForm
    {
        /// <summary>
        /// 생성자
        /// </summary>
		public MM250110L10()
        {
            InitializeComponent();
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
            gridEx.AddColumn("DOMAIN_ID");
			gridEx.AddColumn("DOMAIN_TYPE", false);
			gridEx.AddColumn("DOMAIN_TYPE_NM");
			gridEx.AddColumn("CULTURE_ID", false);
			gridEx.AddColumn("CULTURE_NM");
            gridEx.AddColumn("DOMAIN_FIELD");
            gridEx.AddColumn("DOMAIN_VALUE");
            gridEx.AddColumn("DESCRIPTION");

            // 그리드 클릭 이벤트 처리    
            gridEx.RowCellClick += gridEx_RowCellClick;
        }

        /// <summary>
        /// 콤보 초기화
        /// </summary>
		protected override void InitCombo()
		{
            // 도메인 구분
            lupDomainType.SetDefault();
            lupDomainType.SetNullText("");
            lupDomainType.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "MM1020", GlobalVar.CorpCd);
            if (lupDomainType.RowCount > 0)
                lupDomainType.SelectedIndex = 0;

            // 언어 구분
            lupCultureId.SetDefault();
            lupCultureId.SetNullText("");
            lupCultureId.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "MM1030", GlobalVar.CorpCd);
            if (lupCultureId.RowCount > 0)
                lupCultureId.SelectedIndex = 0;

            //lupDomainType.SetDefault();
            //lupDomainType.SetNullText("");
            //lupDomainType.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetDomainType);
            //if (lupDomainType.RowCount > 0)
            //    lupDomainType.SelectedIndex = 0;

            //lupCultureId.SetDefault();
            //lupCultureId.SetNullText("");
            //lupCultureId.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCodeMst, "CULTURE");
            //if (lupCultureId.RowCount > 0)
            //    lupCultureId.SelectedIndex = 0;
        }

		void editCultureId_EditValueChanged(object sender, EventArgs e)
		{
			BeginInvoke(new MethodInvoker(delegate
			{
				gridEx.MainView.PostEditor();
				//gridEx.MainView.EndCurrentEdit();
			}));
		}

		void editDomainType_EditValueChanged(object sender, EventArgs e)
		{
			BeginInvoke(new MethodInvoker(delegate
			{
				gridEx.MainView.PostEditor();
				//gridEx.MainView.EndCurrentEdit();
			}));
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

                ShowEdit(gridEx.GetValue(e.RowHandle, "DOMAIN_ID"));
            }
        }

        //---------------------------------------------------------------------
        // 폼 로딩 핸들링
        //---------------------------------------------------------------------
        protected override void ShowEdit(object data)
        {
            try
            {
                MM250110E10 form = new MM250110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //---------------------------------------------------------------------
        // 툴바버튼 처리 메소드(신규)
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
                sendValue.USP_MM250110L10 = dtParams;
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