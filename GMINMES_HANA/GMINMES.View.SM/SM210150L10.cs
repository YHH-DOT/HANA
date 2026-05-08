#region Header
//---------------------------------------------------------------------------
//
// Class Name   : SM210150L10
// Description  : 회사등록
// Create By    : 2014.02.11.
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

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraEditors.Controls;

namespace GMINMES.View.SM
{
    public partial class SM210150L10 : BaseForm
    {
        #region Constructor
        public SM210150L10()
        {
            InitializeComponent();
        }
        #endregion

        #region InitControls
        protected override void InitControls()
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

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //영업계획구분
                lupSplnCls.SetDefault();
                lupSplnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1070", GlobalVar.CorpCd);

                //적용년도
                for (int i = 2015; i < 2041; i++)
                {
                    cboYy.Properties.Items.Add(i);
                }

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.AddColumn("YY", "적용년도", HorzAlignment.Center);
            gridEx.AddColumn("SQ", "관리번호", false);
            gridEx.AddColumn("SPLN_CLS_NM", "영업계획구분");
            gridEx.AddColumn("PLAN_YM", "계획년월", HorzAlignment.Center);
            gridEx.AddColumn("SALEMAN_CLS_NM", "영업담당자", HorzAlignment.Center);
            gridEx.AddColumn("VEND_NO_NM", "업체명");
            //gridEx.AddColumn("PROD_CD", "품목명", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_CD_NM", "품목명");
            gridEx.AddColumn("ITEM_RV", "품목리비전");
            gridEx.AddColumn("PQTY", "계획수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("PUPR", "계획단가", HorzAlignment.Far, FormatType.Numeric, "n4");
            gridEx.AddColumn("DEL_YN_NM", "삭제여부", HorzAlignment.Center);

            //gridEx.SetWidth("PROD_CD", 80);
            gridEx.SetWidth("ITEM_CD_NM", 150);
            

            gridEx.Columns["YY"].Fixed = FixedStyle.Left;
            gridEx.Columns["SPLN_CLS_NM"].Fixed = FixedStyle.Left;

            gridEx.BestFitColumns();

            gridEx.RowCellClick += gridEx_RowCellClick;
        }
        #endregion

        #region gridEx_RowCellClick
        void gridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (e.RowHandle < 0)
                    return;
                
                DataParam data = new DataParam();
                data.Add("YY", gridEx.GetValue(e.RowHandle, "YY"));
                data.Add("SQ", gridEx.GetValue(e.RowHandle, "SQ"));
                ShowEdit(data);
            }
        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                SM210110E10 form = new SM210110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            cboYy.EditValue = System.DateTime.Today.Year;
        }
        #endregion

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
                                        .DataTableColumnInputData("V_YY", cboYy.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM210110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridEx.DataSource = res.GetData(0);
                    gridEx.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;                              
                    gridEx.BestFitColumns();
                    SetRecords(gridEx.TotalRecords, gridEx.CurrentRecords);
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

        #region Export & Print
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion
    }
}