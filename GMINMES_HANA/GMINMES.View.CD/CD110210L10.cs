#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CD110210L10
// Description  : 구성원리스트
// Create By    : 2016.10.27  안경은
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

namespace GMINMES.View.CD
{
    public partial class CD110210L10 : BaseForm
    {
        #region Constructor
        public CD110210L10()
        {
            InitializeComponent();
            gridEx.RowCellClick += gridEx_RowCellClick;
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
            txtOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, txtOrgNo.CodeName });
            rdoIsout.EditValue = "0";
            SetFieldNames();
        }

        protected override void InitCombo()
        {
            lupWorkerCls.SetDefault();
            lupWorkerCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1300", GlobalVar.CorpCd);
        }

        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.AddColumn("EMP_NO");
            gridEx.AddColumn("ORG_NM");
            gridEx.AddColumn("EMP_NAME");
            gridEx.AddColumn("POSITION", "직급", HorzAlignment.Center);
            gridEx.AddColumn("WORKER_CLS_NM", "작업자여부");
            gridEx.AddColumn("EFF_STDT");
            gridEx.AddColumn("EFF_ENDT");

            gridEx.SetMerge(new List<string> { "ORG_NM" });
            RepositoryItemSpinEdit editor = new RepositoryItemSpinEdit();
            editor.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            editor.Mask.EditMask = "###-###";
            editor.Mask.UseMaskAsDisplayFormat = true;
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                CD110210E10 form = new CD110210E10();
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
                dynamic sendValue = new ExpandoObject();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10");

                sendValue.USP_CD110210L10_R10 = dtParams;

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

        #region // 그리드 로우클릭 //
        void gridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (e.RowHandle < 0)
                    return;

                ShowEdit(gridEx.GetValue(e.RowHandle, "EMP_NO"));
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