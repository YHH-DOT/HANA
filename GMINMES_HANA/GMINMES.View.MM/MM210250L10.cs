#region Header
//---------------------------------------------------------------------------
//
// Class Name   : MM210250L10
// Description  : A/S접수 배정처리
// Create By    : 2016.11.28 안경은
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

namespace GMINMES.View.MM
{
    public partial class MM210250L10 : BaseForm
    {

        #region Constructor
        public MM210250L10()
        {
            InitializeComponent();

            btnMenuSelectAll.Click += btnMenuSelectAll_Click;
            btnMenuCancelAll.Click += btnMenuCancelAll_Click;
            btnMenuSave.Click += btnMenuSave_Click;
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
                New = false
            });
        }

        protected override void InitControls()
        {
            //권한구분
            lupRoleCls.SetDefault();
            lupRoleCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "MM1010", GlobalVar.CorpCd);

            lupRoleCls.EditValue = "1000";

            try
            {

                SetFieldNames();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void InitGrid()
        {
            try
            {
                
                MnuTreeList.Initialize();
                MnuTreeList.AddColumn("MNU_ID", "메뉴아이디", HorzAlignment.Center);
                MnuTreeList.AddColumn("PARENT_MNU_NM", "상위메뉴");
                MnuTreeList.AddColumn("MNU_NM", "메뉴명");
                MnuTreeList.AddColumn("VIEW_NM", "화면명");
                MnuTreeList.AddColumn("ROLE_CLS", false);
                MnuTreeList.AddColumn("ROLE_CLS_NM", false);
                MnuTreeList.AddColumn("SEL_YN", "권한여부", HorzAlignment.Center);

                MnuTreeList.Columns["SEL_YN"].OptionsColumn.ReadOnly = false;
                MnuTreeList.Columns["SEL_YN"].OptionsColumn.AllowEdit = true;
                MnuTreeList.Columns["SEL_YN"].OptionsColumn.AllowFocus = true;
                MnuTreeList.SetRepositoryItem("SEL_YN", new RepositoryItemCheckEdit() { ValueChecked ="Y", ValueUnchecked = "N"});

                MnuTreeList.BestFitColumns();

                MnuTreeList.SetWidth("MNU_NM", 130);
                MnuTreeList.SetWidth("PARENT_MNU_NM", 130);
                MnuTreeList.SetWidth("VIEW_NM", 160);

                MnuTreeList.KeyFieldName = "MNU_ID";
                MnuTreeList.ParentFieldName = "PARENT_MNU_ID";
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 버튼핸들링 //
        
   
        void btnMenuCancelAll_Click(object sender, EventArgs e)
        {
            MnuTreeList.BeginUpdate();
            (MnuTreeList.DataSource as DataTable).Select("SEL_YN='Y'").ToList<DataRow>().ForEach(r => r["SEL_YN"] = "N");
            MnuTreeList.EndUpdate();
            
        }
        void btnMenuSelectAll_Click(object sender, EventArgs e)
        {

            MnuTreeList.BeginUpdate();
            (MnuTreeList.DataSource as DataTable).Select("SEL_YN='N'").ToList<DataRow>().ForEach(r => r["SEL_YN"] = "Y");
            MnuTreeList.EndUpdate();

        }
        void btnMenuSave_Click(object sender, EventArgs e)
        {
            DataASSave();
        }

        protected override void ActNew()
        {
            ShowEdit(null);
        }
  
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            ShowWait();

            if (lupRoleCls.EditValue == null)
            {
                MsgBox.Show("부여할 권한을 상단에서 선택해주세요.");
                return;
            }

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM210250L10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    MnuTreeList.DataSource = res.GetData(0);
                    MnuTreeList.BestFitColumns();
                    MnuTreeList.ExpandAll();
                   
                    (MnuTreeList.DataSource as DataTable).AcceptChanges();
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

        private void DataASSave()
        {

            if (lupRoleCls.EditValue == null)
            {
                MsgBox.Show("부여할 권한을 상단에서 선택해주세요.");
                return;
            }

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtMenus = (MnuTreeList.DataSource as DataTable).GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("V_ROLE_CLS", lupRoleCls.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM210250E10 = dtMenus; 
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
                    }
                    else
                    {
                        ShowMsgBox(res.GetErrorMessage());
                    }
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
            }
        }
        #endregion
    }
}