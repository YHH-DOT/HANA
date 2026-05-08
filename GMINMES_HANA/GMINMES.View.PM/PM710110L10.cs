#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM710110L10
// Description  : 창고이동 조회
// Create By    : 2017-07-13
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
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.Handler;

namespace GMINMES.View.PM
{
    public partial class PM710110L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();

        #region Constructor
        public PM710110L10()
        {
            InitializeComponent();

            gridEx.RowCellClick += gridEx_RowCellClick;
            gridEx.PagingChanged += gridEx_PagingChanged;


            gridEx.MainGrid.ViewRegistered += (object sender, DevExpress.XtraGrid.ViewOperationEventArgs e) =>
            {
                GridView view = e.View as GridView;

                foreach (GridColumn item in view.Columns)
                {
                    if (item.ColumnType == typeof(Decimal))
                    {
                        item.SetFormat(HorzAlignment.Far, FormatType.Numeric, "n0");
                    }
                    if (mDomainDetail.ContainsKey(item.FieldName))
                    {
                        item.Caption = DomainResourceHandler.GetFieldName(mDomainDetail[item.FieldName]);
                    }
                    else
                    {
                        item.Caption = DomainResourceHandler.GetFieldName(item.FieldName.ToUpper()).Trim().Replace(" ", "");
                    }

                }

                gridEx.SetVisible(view, false,
                           "CORP_CD"
                           );

                view.SetWidth("REMK", 300);
                view.BestFitColumns();
            };
        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            //가용버튼 설정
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
                //레이블 명칭 설정
                SetFieldNames();
                txtItemPartCd.SetInit(CodeHelpTypeEnum.GetPd1000m_Rm1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemPartCd.CodeName });

                dteDataRegdt.EditFrValue = DateTime.Now.AddDays(-7);
                dteDataRegdt.EditToValue = DateTime.Now;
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
            gridEx.Init();
            gridEx.ShowPaging = true;
            gridEx.SetPageSize(100);
            gridEx.SetMasterDetailOption();

            gridEx.AddColumn("CORP_CD");
            gridEx.AddColumn("MOWA_NO");
            gridEx.AddColumn("REMK");
            gridEx.AddColumn("DEL_YN");
            gridEx.AddColumn("DEL_YN_NM");
            gridEx.AddColumn("DATA_REGDT", HorzAlignment.Center, FormatType.DateTime, "d");
            gridEx.AddColumn("DATA_REGNT");
            gridEx.AddColumn("DATA_REGNT_NM");

            //SetRepositoryItem
            gridEx.SetRepositoryItemCheckEdit("DEL_YN");

            //Etc
            gridEx.SetVisible(false
                , "CORP_CD"
                , "DATA_REGNT"
                , "DEL_YN"
                , "DEL_YN_NM"
                );

            gridEx.SetWidth("REMK", 300);

            gridEx.BestFitColumns();

            
        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
              
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                PM710110E10 form = new PM710110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            /*
            lupItemm_Cls.Clear();
            lupItem1_Cls.Clear();
            lupItem2_Cls.Clear();
            lupItem3_Cls.Clear();
            */
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PM710110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "")
                                  .DataTableColumnInputData("V_PAGE_NO", gridEx.PageNo)
                                  .DataTableColumnInputData("V_PAGE_SIZE", gridEx.PageSize)
                                ));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                DataTable dtMst = rtn.data.GetData(0).Copy();
                DataTable dtSub = rtn.data.GetData(1).Copy();

                DataSet ds = new DataSet();

                ds.Tables.Add(dtMst);
                ds.Tables.Add(dtSub);

                ds.Relations.Add(new DataRelation("상세조회"
                    , new DataColumn[] { ds.Tables[0].Columns["CORP_CD"], ds.Tables[0].Columns["MOWA_NO"] }
                    , new DataColumn[] { ds.Tables[1].Columns["CORP_CD"], ds.Tables[1].Columns["MOWA_NO"] }
                ));

                gridEx.DataSource = ds.Tables[0];
                gridEx.CurrentRecords = (rtn.data.GetData(0) == null) ? 0 : rtn.data.GetData(0).Rows.Count;
                gridEx.TotalRecords = Convert.ToInt32(rtn.data.GetData(0).Rows.Count == 0 ? 0 : rtn.data.GetData(0).Rows[0]["TOTAL_CNT"]);
                gridEx.SetPaging();
                gridEx.BestFitColumns();
                SetRecords(gridEx.TotalRecords, gridEx.CurrentRecords);

                gridEx.MainView.ExpandAllRows();
            }
        }

       
        #endregion

        #region gridEx_PagingChanged
        void gridEx_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion

        #region gridEx_RowCellClick
        void gridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            //if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            //{
            //    if (e.RowHandle < 0)
            //        return;

            //    ShowEdit(gridEx.GetValue(e.RowHandle, "ITEM_CD"));
            //}
        }
        #endregion
    }
}