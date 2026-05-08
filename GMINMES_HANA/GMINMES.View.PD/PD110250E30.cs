#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD110250E30
// Description  : BOM등록 V3(단일, 개선)
// Create By    : 2017-10-26
//
//-----------------------------------------------------------------------------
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
using System.Globalization;
using DevExpress.Data.Helpers;
using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid;
using DevExpress.XtraBars;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraLayout.Utils;
using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.View.Controls;
using GMINMES.View.ZipCode;
using GMINMES.View.Handler;
using GMINMES.View.GridControls;
using GMINMES.Util;
using GMINMES.Util.Resources;


namespace GMINMES.View.PD
{
    public partial class PD110250E30 : BaseForm
    {
        #region Member
        private string bomCd;
        private string bomDel="N"; // bom 자재 전체 삭제를 위한 변수 / 20-09-18 / GHR
        public DataParam ReturnDatas = new DataParam();
        #endregion

        #region Constructor
        public PD110250E30()
        {
            InitializeComponent();

            this.Shown += (sender, args) =>
            {
                btnPartSearh.PerformClick();

                //DataLoad(null);
            };

            

            gridM00.PagingChanged += gridEx_PagingChanged;
        }

        void gridEx_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                btnPartSearh.PerformClick();
            }
        }  

        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            if (this.Owner.Text == "수주등록 Edit")
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    New = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Confirm = true,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Export = true,
                    Print = true,
                    Preview = true,
                    Delete = false,
                    Cancel = false
                });
            }

            else if(this.MainParent.Contains("PD110250L20"))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    New = true,
                    Confirm = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Export = true,
                    Print = true,
                    Preview = true,
                    Delete = false,
                    Cancel = false
                });
            }

            else
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    New = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Confirm = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Export = true,
                    Print = true,
                    Preview = true,
                    Delete = false,
                    Cancel = false
                });
            }
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            if (this.MainParent.Contains("SM310110E10"))
            {
                layoutControlGroup4.Visibility = LayoutVisibility.Never;
            }

            lcItemItemCd.Tag = true;
            lcItemItemNm.Tag = true;
            lcItemItemRv.Tag = true;
            lcItemBomRv.Tag = true;

            SetFieldNames();

            //txtSearchItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtSearchItemCd.CodeName });

            //제품구분
            lupItemmCls.SetDefault();
            lupItemmCls.SetNullText("선택");
            lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
            if (lupItemmCls.RowCount > 0) lupItemmCls.SelectedIndex = 0;

            txtItemNm.SetEnable();
            txtItemCd.SetEnable();
            txtItemRv.SetEnable();
            txtBomCd.SetEnable();
            txtRouteCd.SetEnable();

            //유저컨트롤 Init
            BomItemList.Init();

            BomItemList.RowClicked += (DataParam data) =>
            {
                DataLoad(data);
            };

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
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        protected override void InitGrid()
        {
            try
            {
                #region 품목
                gridM00.Init();
                gridM00.ShowPaging = true;
                gridM00.SetPageSize(100);
                gridM00.MainView.OptionsFind.AllowFindPanel = true;
                gridM00.MainView.OptionsFind.AlwaysVisible = true;

                gridM00.Init();
                gridM00.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridM00.AddColumn("ITEM_NM", "품목명");
                gridM00.AddColumn("ITEM_RV", "품목리비전", false);
                gridM00.AddColumn("ITEM_SIZE", "규격", false);
                gridM00.AddColumn("SUB_SIZE", "하위규격", false);
                gridM00.AddColumn("TEAM_CLS_NM", "사업부", false);
                gridM00.AddColumn("ITEMM_CLS_NM", "제품구분");
                gridM00.AddColumn("ITEM1_CLS_NM", "대분류", false);
                gridM00.AddColumn("ITEM2_CLS_NM", "중분류", false);
                gridM00.AddColumn("ITEM3_CLS_NM", "소분류", false);
                gridM00.AddColumn("UP_ITEM_CD", "대표제품코드", false);
                gridM00.AddColumn("UP_ITEM_NM", "대표제품명", false);
                gridM00.AddColumn("OBT_CUST_NO", "납품업체번호", false);
                gridM00.AddColumn("ITEM_PRI", "단가", false);
                gridM00.AddColumn("UNIT_CLS_NM", "단위", false);
                gridM00.AddColumn("PACK_CLS_NM", "포장단위", false);
                gridM00.AddColumn("PACK_CNT", "포장갯수", false);
                gridM00.AddColumn("SAFE_QTY", "안전재고", false);
                gridM00.AddColumn("REGN_CLS_NM", "지역구분", false);
                gridM00.AddColumn("POSI_CLS_NM", "위치구분", false);
                gridM00.AddColumn("PARTS_CNT", "부품갯수", false);
                gridM00.AddColumn("USE_NM", "사용여부", false);
                gridM00.AddColumn("OUT_PROC_CD_NM", "출고공정", false);
                gridM00.AddColumn("OUT_PROC_CD", "출고공정코드", false);

                gridM00.SetWidth("ITEM_CD", 80);
                gridM00.SetWidth("ITEM_NM", 150);

                gridM00.BestFitColumns();

                gridM00.MainView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.RowSelect;
                gridM00.MainView.OptionsSelection.MultiSelect = true;
                gridM00.MainView.OptionsSelection.UseIndicatorForSelection = true;

                gridM00.MainView.MouseMove += new System.Windows.Forms.MouseEventHandler(view_MouseMove);
                gridM00.MainView.MouseDown += new System.Windows.Forms.MouseEventHandler(view_MouseDown);

                gridM00.DragOver += GridPart_DragOver;

                #endregion

                #region BOM
                editBom.MainGrid.Initialize();

                editBom.MainGrid.OptionsDragAndDrop.AcceptOuterNodes = true;
                editBom.MainGrid.OptionsDragAndDrop.CanCloneNodesOnDrop = true;
                editBom.MainGrid.OptionsDragAndDrop.DragNodesMode = DragNodesMode.Multiple;
                editBom.MainGrid.OptionsDragAndDrop.DropNodesMode = DropNodesMode.Advanced;

                editBom.ButtonDeselectAllEnabled = false;
                editBom.ButtonDeselectAllVisible = false;
                editBom.ButtonSaveVisible = false;
                editBom.ButtonSelectAllVisible = false;
                editBom.ButtonExportVisible = false;
                editBom.ButtonNewVisible = false;

                editBom.MainGrid.AddColumn("CORP_CD", false);
                editBom.MainGrid.AddColumn("BOM_CD", "BOM코드", false);
                editBom.MainGrid.AddColumn("BOM_RV", "BOM리비전", false);
                //editBom.MainGrid.AddColumn("ITEM_CD", "제품코드");
                //editBom.MainGrid.AddColumn("ITEM_NM", "품목명");
                editBom.MainGrid.AddColumn("PART_SQ", "품목순번", false);
                editBom.MainGrid.AddColumn("UP_PART_SQ", "상위품목순번", false);
                editBom.MainGrid.AddColumn("PART_NM", "자재명");
                editBom.MainGrid.AddColumn("PART_CD", "자재코드");
                editBom.MainGrid.AddColumn("PART_RV", "자재리비전", false);
                editBom.MainGrid.AddColumn("PART_CLS_NM", "품목구분");
                editBom.MainGrid.AddColumn("ITEM_SIZE", "규격");
                editBom.MainGrid.AddColumn("SUB_SIZE", "하위규격", false);
                editBom.MainGrid.AddColumn("BOMCD_CLS", "BOM자재구분", false);
                editBom.MainGrid.AddColumn("DEF_CLS", "구성구분", false);
                editBom.MainGrid.AddColumn("REQ_QTY", "대당소요량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editBom.MainGrid.AddColumn("UNIT_CD", "단위", false);
                editBom.MainGrid.AddColumn("LOSS", "로스율", false);
                editBom.MainGrid.AddColumn("WORK_CLS", "자작구분");
                editBom.MainGrid.AddColumn("PROV_CLS", "사급구분");
                editBom.MainGrid.AddColumn("OUT_PROC_CD_NM", "출고공정");
                editBom.MainGrid.AddColumn("OUT_PROC_CD", "출고공정코드");
                editBom.MainGrid.AddColumn("INS_CLS", "투입구분", false);
                editBom.MainGrid.AddColumn("OUT_ORG_NM", "출고부서");
                editBom.MainGrid.AddColumn("OUT_ORG_NO", "출고부서코드");
                editBom.MainGrid.AddColumn("OUT_VEND_NM", "출고외주업체명");
                editBom.MainGrid.AddColumn("OUT_VEND_NO", "출고외주업체");
                editBom.MainGrid.AddColumn("WACD", "창고");
                editBom.MainGrid.AddColumn("EFF_STDT", "시작일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editBom.MainGrid.AddColumn("EFF_ENDT", "종료일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editBom.MainGrid.AddColumn("DSP_SEQ", "표시순서", HorzAlignment.Far, FormatType.Numeric, "n0");

                editBom.MainGrid.KeyFieldName = "PART_SQ";
                editBom.MainGrid.ParentFieldName = "UP_PART_SQ";


                editBom.MainGrid.SetVisible(false
                    , "CORP_CD"
                    , "BOM_CD"
                    , "BOM_RV"
                    , "PART_SQ"
                    , "UP_PART_SQ"
                    , "DSP_SEQ"
                    , "DEF_CLS"
                    , "OUT_ORG_NM"
                    , "OUT_ORG_NO"
                    , "OUT_VEND_NM"
                    , "OUT_VEND_NO"
                    , "WACD"
                    , "BOMCD_CLS"
                    );


                editBom.MainGrid.SetEditable(true
                    , "REQ_QTY"
                    , "PROV_CLS"
                    , "WORK_CLS"
                    , "OUT_PROC_CD_NM"
                    , "EFF_STDT"
                    , "EFF_ENDT"
                    , "INS_CLS"
                );

                editBom.MainGrid.SetWidth("EFF_STDT", 80);
                editBom.MainGrid.SetWidth("EFF_ENDT", 80);

                #region SetRepositoryItem
                editBom.MainGrid.SetRepositoryItemSpinEdit("REQ_QTY", "n6", null, true);
                editBom.MainGrid.SetRepositoryItemSpinEdit("DSP_SEQ", "n0");

                //출고공정
                editBom.MainGrid.SetRepositoryItem("OUT_PROC_CD_NM", new RepositoryItemButtonEdit());
                editBom.MainGrid.SetRepositoryItemButtonEdit("OUT_PROC_CD_NM");
                editBom.MainGrid.Columns["OUT_PROC_CD_NM"].ColumnEdit.KeyDown += gridExProc_KeyDown;
                editBom.MainGrid.Columns["OUT_PROC_CD_NM"].ColumnEdit.EditValueChanged += gridExProc_EditValueChanged;
                ((RepositoryItemButtonEdit)editBom.MainGrid.Columns["OUT_PROC_CD_NM"].ColumnEdit).ButtonClick += gridExProc_ButtonClick;

                //출고부서
                editBom.MainGrid.SetRepositoryItem("OUT_ORG_NM", new RepositoryItemButtonEdit());
                editBom.MainGrid.Columns["OUT_ORG_NM"].ColumnEdit.KeyDown += gridExOrg_KeyDown;
                editBom.MainGrid.Columns["OUT_ORG_NM"].ColumnEdit.EditValueChanged += gridExOrg_EditValueChanged;
                ((RepositoryItemButtonEdit)editBom.MainGrid.Columns["OUT_ORG_NM"].ColumnEdit).ButtonClick += gridExOrg_ButtonClick;

                //출고외주업체
                editBom.MainGrid.SetRepositoryItem("OUT_VEND_NM", new RepositoryItemButtonEdit());
                editBom.MainGrid.Columns["OUT_VEND_NM"].ColumnEdit.KeyDown += gridExVend_KeyDown;
                editBom.MainGrid.Columns["OUT_VEND_NM"].ColumnEdit.EditValueChanged += gridExVend_EditValueChanged;
                ((RepositoryItemButtonEdit)editBom.MainGrid.Columns["OUT_VEND_NM"].ColumnEdit).ButtonClick += gridExVend_ButtonClick;

                editBom.MainGrid.SetRepositoryItemLookUpEdit("BOMCD_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1130", GlobalVar.CorpCd });
                editBom.MainGrid.SetRepositoryItemLookUpEdit("DEF_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1380", GlobalVar.CorpCd });
                editBom.MainGrid.SetRepositoryItemLookUpEdit("WORK_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1080", GlobalVar.CorpCd });
                editBom.MainGrid.SetRepositoryItemLookUpEdit("PROV_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1090", GlobalVar.CorpCd });
                editBom.MainGrid.SetRepositoryItemLookUpEdit("INS_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD2200", GlobalVar.CorpCd });
                editBom.MainGrid.SetRepositoryItemLookUpEdit("WACD", "ID", "NM", CodeHelpTypeEnum.None, new List<object> { "PD1200", GlobalVar.CorpCd });
                #endregion

                editBom.MainGrid.Columns["REQ_QTY"].Tag = ValiType.NotZero;
                editBom.MainGrid.Columns["WORK_CLS"].Tag = ValiType.Require;
                editBom.MainGrid.Columns["PROV_CLS"].Tag = ValiType.Require;
                editBom.MainGrid.Columns["EFF_STDT"].Tag = ValiType.Require;
                editBom.MainGrid.Columns["EFF_ENDT"].Tag = ValiType.Require;
                editBom.MainGrid.Columns["OUT_PROC_CD_NM"].Tag = ValiType.Require;
                editBom.MainGrid.Columns["WACD"].Tag = ValiType.Require;

                editBom.MainGrid.RowHeight = 30;
                editBom.MainGrid.TreeLevelWidth = 20;
                editBom.MainGrid.OptionsView.ShowTreeLines = DefaultBoolean.True;

                editBom.MainGrid.DragOver += MainGrid_DragOver;
                editBom.MainGrid.DragDrop += MainGrid_DragDrop;
                editBom.MainGrid.CalcNodeDragImageIndex += MainGrid_CalcNodeDragImageIndex;
                editBom.MainGrid.AfterDragNode += MainGrid_AfterDragNode;

                #endregion
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }


        GridHitInfo downHitInfo = null;
        private void view_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            GridView view = sender as GridView;
            downHitInfo = null;
            GridHitInfo hitInfo = view.CalcHitInfo(new Point(e.X, e.Y));
            if (Control.ModifierKeys != Keys.None) return;
            if (e.Button == MouseButtons.Left && hitInfo.RowHandle >= 0)
                downHitInfo = hitInfo;
        }

        private void view_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            GridView view = sender as GridView;

            if (e.Button == MouseButtons.Left && downHitInfo != null)
            {
                Size dragSize = SystemInformation.DragSize;
                Rectangle dragRect = new Rectangle(new Point(downHitInfo.HitPoint.X - dragSize.Width / 2,
                    downHitInfo.HitPoint.Y - dragSize.Height / 2), dragSize);
                if (!dragRect.Contains(new Point(e.X, e.Y)))
                {
                    view.GridControl.DoDragDrop(GetDragData(view), DragDropEffects.All);
                    downHitInfo = null;
                    DevExpress.Utils.DXMouseEventArgs.GetMouseArgs(e).Handled = true;
                }

            }
        }

        /// <summary>
        /// 선택한 데이터 리스트
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        List<DataRow> GetDragData(GridView view)
        {
            List<DataRow> list = new List<DataRow>();
            foreach (int index in view.GetSelectedRows())
            {
                list.Add(view.GetDataRow(index));
            }
            return list;
        }

        private void grid_DragOver(object sender, System.Windows.Forms.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(DataRow)))
                e.Effect = DragDropEffects.All;
            else
                e.Effect = DragDropEffects.None;
        }

        private void grid_DragDrop(object sender, System.Windows.Forms.DragEventArgs e)
        {
            GridControl grid = sender as GridControl;

            if (grid != null)
            {
                DataTable table = grid.DataSource as DataTable;
                DataRow row = e.Data.GetData(typeof(DataRow)) as DataRow;
                if (row != null && table != null && row.Table != table)
                {
                    table.ImportRow(row);
                    row.Delete();
                }
            }
        }


        private void GridPart_DragOver(object sender, DragEventArgs e)
        {
            Point pt = new Point(e.X, e.Y);
            pt = gridM00.MainGrid.PointToClient(pt);
            if (editBom.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Empty)
                e.Effect = DragDropEffects.Move;
            else if (editBom.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Row)
                e.Effect = DragDropEffects.Move;
            else
                e.Effect = DragDropEffects.Move;
        }

        GridHitInfo hitInfo = null;

        private void MainGrid_MouseMove(object sender, MouseEventArgs e)
        {
            if (hitInfo == null) return;
            if (e.Button != MouseButtons.Left) return;
            Rectangle dragRect = new Rectangle(new Point(
                hitInfo.HitPoint.X - SystemInformation.DragSize.Width / 2,
                hitInfo.HitPoint.Y - SystemInformation.DragSize.Height / 2), SystemInformation.DragSize);
            if (!(hitInfo.RowHandle == GridControl.InvalidRowHandle) && !dragRect.Contains(new Point(e.X, e.Y)))
            {
                DataRow data = gridM00.MainView.GetDataRow(hitInfo.RowHandle);
                gridM00.DoDragDrop(data, DragDropEffects.Move);
                hitInfo = null;
                DevExpress.Utils.DXMouseEventArgs.GetMouseArgs(e).Handled = true;
            }
        }

        private void MainGrid_MouseDown(object sender, MouseEventArgs e)
        {
            hitInfo = gridM00.MainView.CalcHitInfo(new Point(e.X, e.Y));
        }

        private void MainGrid_AfterDragNode(object sender, AfterDragNodeEventArgs e)
        {
            SaveNewRecordPosition(e.Node);
        }

        private void SaveNewRecordPosition(TreeListNode node)
        {
            var nodes = node.ParentNode == null ? node.TreeList.Nodes
                : node.ParentNode.Nodes;
            for (var i = 0; i < nodes.Count; i++)
            {
                nodes[i].SetValue("DSP_SEQ", i);
            }
        }

        private int dragImageIndex = -1;
        private void MainGrid_CalcNodeDragImageIndex(object sender, CalcNodeDragImageIndexEventArgs e)
        {
            if (e.ImageIndex != 1)
            {
                e.ImageIndex = 2;
            }

            dragImageIndex = e.ImageIndex;
        }

        private void MainGrid_DragOver(object sender, DragEventArgs e)
        {
            Point pt = new Point(e.X, e.Y);
            pt = editBom.MainGrid.PointToClient(pt);
            if (editBom.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Empty)
                e.Effect = DragDropEffects.Move;
            else if (editBom.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Row)
                e.Effect = DragDropEffects.Move;
            else
                e.Effect = DragDropEffects.Move;
        }

        private void MainGrid_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                Point pt = new Point(e.X, e.Y);
                pt = editBom.MainGrid.PointToClient(pt);
                if (editBom.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Empty
                )
                {
                    List<DataRow> dataRows = e.Data.GetData(typeof(List<DataRow>)) as List<DataRow>;
                    if (dataRows != null && dataRows.Any())
                    {
                        foreach (DataRow orgRow in dataRows)
                        {
                            DataRow newRow = (editBom.MainGrid.DataSource as DataTable).Clone().NewRow();

                            newRow["PART_CD"] = orgRow["ITEM_CD"];
                            newRow["PART_NM"] = orgRow["ITEM_NM"];
                            newRow["PART_RV"] = orgRow["ITEM_RV"];
                            newRow["PART_SIZE"] = orgRow["ITEM_SIZE"];
                            newRow["BOM_CD"] = this.bomCd;
                            newRow["OUT_ORG_NM"] = GlobalVar.OrgNm;
                            newRow["OUT_ORG_NO"] = GlobalVar.OrgNo;
                            newRow["OUT_PROC_CD"] = orgRow["OUT_PROC_CD"];
                            newRow["OUT_PROC_CD_NM"] = orgRow["OUT_PROC_CD_NM"];
                            newRow["WORK_CLS"] = "10";
                            newRow["PROV_CLS"] = "10";
                            newRow["EFF_STDT"] = DateTime.Now.ToString("yyyy-MM-dd");
                            newRow["EFF_ENDT"] = DateTime.Now.ToString("9999-12-31");
                            newRow["BOMCD_CLS"] = "10";
                            newRow["DEF_CLS"] = "10";
                            newRow["INS_CLS"] = "10";
                            newRow["WACD"] = "10";
                            newRow["PART_CLS_NM"] = orgRow["ITEMM_CLS_NM"];

                            TreeListNode curNode = editBom.MainGrid.AppendNode(newRow, null);
                            curNode.SetValue("DSP_SEQ", editBom.MainGrid.GetNodeIndex(curNode));
                        }

                        editBom.BestFitColumns();
                    }
                }
                else     // 중간에 삽입하는 경우
                {
                    List<DataRow> dataRows = e.Data.GetData(typeof(List<DataRow>)) as List<DataRow>;
                    if (dataRows != null && dataRows.Any())
                    {
                        TreeListNode targetNode = editBom.MainGrid.CalcHitInfo(pt).Node;
                        foreach (DataRow orgRow in dataRows)
                        {
                            DataRow newRow = (editBom.MainGrid.DataSource as DataTable).Clone().NewRow();

                            newRow["PART_CD"] = orgRow["ITEM_CD"];
                            newRow["PART_NM"] = orgRow["ITEM_NM"];
                            newRow["PART_RV"] = orgRow["ITEM_RV"];
                            newRow["PART_SIZE"] = orgRow["ITEM_SIZE"];
                            newRow["BOM_CD"] = this.bomCd;
                            newRow["OUT_ORG_NM"] = GlobalVar.OrgNm;
                            newRow["OUT_ORG_NO"] = GlobalVar.OrgNo;
                            newRow["OUT_PROC_CD"] = orgRow["OUT_PROC_CD"];
                            newRow["OUT_PROC_CD_NM"] = orgRow["OUT_PROC_CD_NM"];
                            newRow["WORK_CLS"] = "10";
                            newRow["PROV_CLS"] = "10";
                            newRow["EFF_STDT"] = DateTime.Now.ToString("yyyy-MM-dd");
                            newRow["EFF_ENDT"] = DateTime.Now.ToString("9999-12-31");
                            newRow["BOMCD_CLS"] = "10";
                            newRow["DEF_CLS"] = "10";
                            newRow["INS_CLS"] = "10";
                            newRow["WACD"] = "10";
                            newRow["PART_CLS_NM"] = orgRow["ITEMM_CLS_NM"];

                            if (dragImageIndex == 0)
                            {
                            }
                            else if (dragImageIndex == 1)
                            {
                                // 활성 노트 상단에 추가
                                int curIndex = editBom.MainGrid.GetNodeIndex(targetNode);
                                TreeListNode newNode = editBom.MainGrid.AppendNode(newRow, targetNode.ParentNode);
                                editBom.MainGrid.SetNodeIndex(newNode, curIndex);
                                newNode.SetValue("DSP_SEQ", curIndex);
                                SaveNewRecordPosition(newNode);

                            }
                            else if (dragImageIndex == 2)
                            {
                                // 활성 노트 하단에 추가
                                int curIndex = editBom.MainGrid.GetNodeIndex(targetNode);
                                TreeListNode newNode = editBom.MainGrid.AppendNode(newRow, targetNode.ParentNode);
                                editBom.MainGrid.SetNodeIndex(newNode, curIndex + 1);
                                newNode.SetValue("DSP_SEQ", curIndex);
                                SaveNewRecordPosition(newNode);
                            }
                        }

                        editBom.BestFitColumns();
                    }

                    TreeListNode treeNode = e.Data.GetData(typeof(TreeListNode)) as TreeListNode;
                    if (treeNode != null)
                    {
                        TreeListNode targetNode = editBom.MainGrid.CalcHitInfo(pt).Node;

                        if (dragImageIndex == 1)
                        {
                            // 활성 노트 상단에 추가
                            int curIndex = editBom.MainGrid.GetNodeIndex(targetNode);
                            editBom.MainGrid.SetNodeIndex(treeNode, curIndex);

                            SaveNewRecordPosition(treeNode);
                            e.Effect = DragDropEffects.None;

                        }
                        else if (dragImageIndex == 2)
                        {
                            // 활성 노트 하단에 추가
                            int curIndex = editBom.MainGrid.GetNodeIndex(targetNode);
                            editBom.MainGrid.SetNodeIndex(treeNode, curIndex + 1);

                            SaveNewRecordPosition(treeNode);
                            e.Effect = DragDropEffects.None;

                        }
                    }
                }
            }
            catch (Exception ex)
            {

                ShowErrBox(ex);
            }

        }

        #region DataInit
        protected override void DataInit()
        {

        }
        #endregion

        #region ActNew
        protected override void ActNew()
        {
            if (BomItemList.mFocusedRow == -1)
            {
                ShowMsgBox("BOM을 등록할 품목을 먼저 선택하여 주세요");

                return;
            }

            else
            {
                bomCd = string.Empty;
                bomDel = "N";
                txtBomCd.EditValue = string.Empty;
                txtBomRv.EditValue = string.Empty;
                txtBomRv.SetEnable(true);

                editBom.MainGrid.ClearNodes();
                ((DataTable)editBom.DataSource).Clear();
            }
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                return;
            }

            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            req = new DataRequest();
            DataParam data = new DataParam();

            if (this.MainParent.Contains("SM310110E10"))
            {
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "R11");
                data.Add("ITEM_CD", (param as DataParam)["ITEM_CD"]);
                data.Add("ITEM_RV", (param as DataParam)["ITEM_RV"]);
                data.Add("BOM_CD", (param as DataParam)["BOM_CD"]);
                data.Add("BOM_RV", (param as DataParam)["BOM_RV"]);
            }
            else
            {
                if (BomItemList.mainGrid.DataTable.Rows.Count == 0)
                {
                    BomItemList.DataLoad(ParamData);

                    (param as DataParam)["BOM_RV"] = BomItemList.mainGrid.GetValue(0, "BOM_RV");
                }

                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "R10");
                data.Add("ITEM_CD", (param as DataParam)["ITEM_CD"]);
                data.Add("ITEM_RV", (param as DataParam)["ITEM_RV"]);
                data.Add("BOM_RV", (param as DataParam)["BOM_RV"]);
            }

            try
            {
                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110250E30_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if(this.MainParent.Contains("SM310110E10"))
                    {
                        if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                        {
                            bomCd = res.GetData(0).Rows[0]["BOM_CD"].GetNullToEmpty();

                            txtBomCd.EditValue = bomCd;
                            txtBomRv.EditValue = res.GetData(0).Rows[0]["BOM_RV"].ToString();
                            txtBomRv.SetEnable();
                        }
                        else
                        {
                            bomCd = Guid.NewGuid().ToString();
                            txtBomCd.EditValue = bomCd;

                            txtBomRv.EditValue = "99";
                            txtBomRv.ReadOnly = true;

                            bomDel = "N";
                        }
                    }
                    else
                    {
                        if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                        {
                            bomCd = res.GetData(0).Rows[0]["BOM_CD"].GetNullToEmpty();

                            txtBomCd.EditValue = bomCd;
                            txtBomRv.EditValue = res.GetData(0).Rows[0]["BOM_RV"].ToString();
                            txtBomRv.SetEnable();
                        }
                        else
                        {
                            bomCd = string.Empty;
                            bomDel = "N";
                            txtBomCd.EditValue = string.Empty;
                            txtBomRv.EditValue = "00";
                        }
                    }

                    if (res.GetData(1) != null && res.GetData(1).Rows.Count > 0)
                    {
                        txtItemCd.EditValue = res.GetData(1).Rows[0]["ITEM_CD"].ToString();
                        txtItemNm.EditValue = res.GetData(1).Rows[0]["ITEM_NM"].ToString();
                        txtItemRv.EditValue = res.GetData(1).Rows[0]["ITEM_RV"].GetNullToEmpty();
                        txtRouteCd.EditValue = res.GetData(1).Rows[0]["ROUTE_CD"];
                    }

                    DataTable dtBom = res.GetData(0);

                    if (dtBom != null && dtBom.Rows.Count > 0)
                    {
                        dtBom.Columns["PART_SQ"].AutoIncrementSeed = dtBom.AsEnumerable().Max(row => row["PART_SQ"].GetIntNullToZero()) + 1;
                    }
                    else
                    {
                        dtBom.Columns["PART_SQ"].AutoIncrementSeed = 1;
                    }

                    dtBom.Columns["PART_SQ"].AutoIncrement = true;

                    editBom.DataSource = dtBom.GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("EFF_STDT", typeof(DateTime)), new KeyValuePair<string, Type>("EFF_ENDT", typeof(DateTime)) });

                    editBom.MainGrid.BeginSort();
                    editBom.MainGrid.EndSort();
                    editBom.MainGrid.ExpandAll();
                    editBom.MainGrid.BestFitColumns();
                    SetRecords(editBom.MainGrid.AllNodesCount);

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
            //#region 원본

            //if (BomItemList.mainGrid.DataTable.Rows.Count == 0 && !this.MainParent.Contains("SM310110E10"))
            //{
            //    BomItemList.DataLoad(ParamData);

            //    (param as DataParam)["BOM_RV"] = BomItemList.mainGrid.GetValue(0, "BOM_RV");
            //}

            //ShowWait();
            ////DataRequest req = null;
            ////DataResult res = null;

            //try
            //{
            //    req = new DataRequest();

            //    DataParam data = new DataParam();
            //    data.Add("CORP_CD", GlobalVar.CorpCd);
            //    data.Add("R_CRUD", "R10");
            //    data.Add("ITEM_CD", (param as DataParam)["ITEM_CD"]);
            //    data.Add("ITEM_RV", (param as DataParam)["ITEM_RV"]);
            //    data.Add("BOM_RV", (param as DataParam)["BOM_RV"]);

            //    DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();
            //    dynamic sendValue = new ExpandoObject();
            //    sendValue.USP_PD110250E30_A10 = dtParams;
            //    req.ProcParam.sendValue = sendValue;
            //    res = ServerProcRequest(req);
            //    if (!res.IsError)
            //    {
            //        DataTable dtBom = res.GetData(0);

            //        if (this.MainParent.Contains("SM310110E10"))
            //        {
            //            if (dtBom.Rows.Count == 0)
            //            {
            //                bomCd = Guid.NewGuid().ToString();
            //                txtBomCd.EditValue = bomCd;

            //                txtBomRv.EditValue = "99";
            //                txtBomRv.ReadOnly = true;
            //            }
            //        }
            //        else
            //        {
            //            if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
            //            {
            //                bomCd = res.GetData(0).Rows[0]["BOM_CD"].GetNullToEmpty();

            //                txtBomCd.EditValue = bomCd;
            //                txtBomRv.EditValue = res.GetData(0).Rows[0]["BOM_RV"].ToString();
            //                txtBomRv.SetEnable();
            //            }
            //            else
            //            {
            //                bomCd = string.Empty;
            //                txtBomCd.EditValue = string.Empty;
            //                txtBomRv.EditValue = "00";
            //            }
            //        }

            //        if (res.GetData(1) != null && res.GetData(1).Rows.Count > 0)
            //        {
            //            txtItemCd.EditValue = res.GetData(1).Rows[0]["ITEM_CD"].ToString();
            //            txtItemNm.EditValue = res.GetData(1).Rows[0]["ITEM_NM"].ToString();
            //            txtItemRv.EditValue = res.GetData(1).Rows[0]["ITEM_RV"].GetNullToEmpty();
            //            txtRouteCd.EditValue = res.GetData(1).Rows[0]["ROUTE_CD"];
            //        }
            //        else
            //        {
            //            txtItemCd.EditValue = string.Empty;
            //            txtItemNm.EditValue = string.Empty;
            //            txtItemRv.EditValue = string.Empty;
            //        }

            //        if (dtBom != null && dtBom.Rows.Count > 0)
            //        {
            //            dtBom.Columns["PART_SQ"].AutoIncrementSeed = dtBom.AsEnumerable().Max(row => row["PART_SQ"].GetIntNullToZero()) + 1;
            //        }
            //        else
            //        {
            //            dtBom.Columns["PART_SQ"].AutoIncrementSeed = 1;
            //        }

            //        dtBom.Columns["PART_SQ"].AutoIncrement = true;

            //        editBom.DataSource = dtBom.GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("EFF_STDT", typeof(DateTime)), new KeyValuePair<string, Type>("EFF_ENDT", typeof(DateTime)) });

            //        editBom.MainGrid.BeginSort();
            //        editBom.MainGrid.EndSort();
            //        editBom.MainGrid.ExpandAll();
            //        editBom.MainGrid.BestFitColumns();
            //        SetRecords(editBom.MainGrid.AllNodesCount);

            //        //유저컨트롤 
            //        //BomItemList.DataLoad(ParamData);
            //    }
            //    #endregion
            //    else
            //    {
            //        MsgBox.ErrorShow(res.Message, res.ErrorObject);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MsgBox.ErrorShow(ex);
            //}
            //finally
            //{
            //    if (req != null) { req.Dispose(); req = null; }
            //    if (res != null) { res.Dispose(); res = null; }
            //    CloseWait();
            //}
        }
        #endregion

        #region DataConfirm
        protected override void ActConfirm()
        {
            editBom.MainGrid.PostEditor();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidate(editBom.MainGrid) == false) return;

            DataTable dtSource = (DataTable)editBom.DataSource;
            if (dtSource.Rows.Count == 0)
            {
                MsgBox.Show("BOM등록 후 확정해주세요.");
                return;
            }

            fnRtnStr();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void fnRtnStr()
        {
            ReturnData rtn = new ReturnData();
            try
            {
                //저장
                List<SendDataV2> dlist = new List<SendDataV2>();

                DataTable dtDetail = (DataTable)editBom.DataSource;
                dtDetail.DataTableColumnInputData("R_CRUD", "I11");

                DataRow delRow = dtDetail.NewRow();
                delRow["R_CRUD"] = "D10";
                dtDetail.Rows.InsertAt(delRow, 0);

                dlist.Add(new SendDataV2("USP_PD110250E30_A10", dtDetail
                    .GetDataTableDateToStringConvert("yyyy-MM-dd")
                    .SetParaRename()
                    .DataTableColumnInputData("V_BOM_CD", bomCd)
                    .DataTableColumnInputData("V_BOM_RV", txtBomRv.Text)
                    .DataTableColumnInputData("R_EMP_NO", GlobalVar.EmpNo)
                    ));

                rtn = ProcCall(dlist);

                if (rtn.success)
                {
                    bomCd = rtn.data.GetData(1).Rows[0]["RTN_KEY"].ToString();
                    this.ReturnDatas.Add("BOM_CD", bomCd);
                    this.ReturnDatas.Add("BOM_RV", txtBomRv.Text);

                    Close();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {

            //그리드 상태 업데이트
            editBom.MainGrid.PostEditor();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidate(editBom.MainGrid) == false) return;
            //BOM 자재정보 전체 삭제할 경우 count 값이 0이 되어 삭제에 대한 저장이 필요하므로
            //아래 코드는 주석처리 함. (20-09-18 / GHR)
            //if (((DataTable)editBom.MainGrid.DataSource).Rows.Count == 0) return;

            ShowWait();

            ReturnData rtn = new ReturnData();

            try
            {
                //그리드값 저장
                List<SendDataV2> mlist = new List<SendDataV2>();
                List<SendDataV2> dlist = new List<SendDataV2>();



                DataParam data = new DataParam();
                //data.Add("R_CRUD", string.IsNullOrEmpty(txtBomCd.Text) == true ? "I10" : "U10");
                data.Add("R_CRUD", "I10");
                data.Add("V_ITEM_CD", txtItemCd.Text);
                data.Add("V_ITEM_RV", txtItemRv.Text);
                data.Add("R_EMP_NO", GlobalVar.EmpNo);
                data.Add("V_BOM_CD", bomCd);
                data.Add("V_BOM_RV", txtBomRv.Text);

                DataTable dtMaster = (data as DataParam).GetDictionaryToDataTable().GetDataTableDateToStringConvert("yyyy-MM-dd");

                //DataTable dtBom = (editBom.MainGrid.DataSource as DataTable).GetDataTableDateToStringConvert("yyyy-MM-dd").SetParaRename()
                //    .DataTableColumnInputData("R_CRUD", "I10")
                //    .DataTableColumnInputData("V_ITEM_CD", txtItemCd.Text);

                mlist.Add(new SendDataV2("USP_PD110250E30_A10", dtMaster));

                rtn = ProcCall(mlist);
                bomCd = rtn.data.GetData(0).Rows[0]["RTN_KEY"].ToString();

                if (!rtn.success)
                {
                    List<string> errorMessages = rtn.data.GetDataErrorMessage(null, true);
                    ShowErrBox(string.Join(Environment.NewLine, errorMessages));

                    return;
                }

                DataTable dtDetail = (DataTable)editBom.DataSource;
                dtDetail.DataTableColumnInputData("R_CRUD", "I11");

                DataRow delRow = dtDetail.NewRow();
                delRow["R_CRUD"] = "D10";
                dtDetail.Rows.InsertAt(delRow, 0);              

                dlist.Add(new SendDataV2("USP_PD110250E30_A10", dtDetail
                    .GetDataTableDateToStringConvert("yyyy-MM-dd")
                    .SetParaRename()
                    .DataTableColumnInputData("V_BOM_CD", bomCd)
                    .DataTableColumnInputData("V_BOM_RV", txtBomRv.Text)
                    .DataTableColumnInputData("R_EMP_NO", GlobalVar.EmpNo)
                    .DataTableColumnInputData("V_BOM_DEL", bomDel)  // bom 자재 전체 삭제를 위한 변수 / 20-09-18 / GHR
                    ));

                rtn = ProcCall(dlist);

                if (rtn.success)
                {
                    ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

                    DataParam param = new DataParam();

                    param.Add("ITEM_CD", txtItemCd.Text);
                    param.Add("ITEM_RV", txtItemRv.Text);
                    param.Add("BOM_RV", txtBomRv.Text);

                    BomItemList.mFocusedRow = BomItemList.mainGrid.DataTable.Rows.Count;
                    BomItemList.DataLoad(param);

                    callback(arg, param);
                }
                else
                {
                    List<string> errorMessages = rtn.data.GetDataErrorMessage(null, true);
                    ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (rtn != null) { rtn.Dispose(); rtn = null; }
                if (rtn != null) { rtn.Dispose(); rtn = null; }
                CloseWait();
            }
        }

        #endregion

        #region DataDelete        
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPD1000M = FuncEx.lcGroupToDataTable(lcGroupBase).DataTableColumnInputData("@R_CRUD", "D10").DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110250E30_A10 = dtPD1000M;


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                                                                                             //txtItem_Cd.EditValue = res.GetReturnValue();
                        callback(arg, res.GetReturnValue());
                    }
                    else
                    {
                        ShowErrBox(res.GetErrorMessage());
                    }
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
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion

        #region // 그리드 코드, 코드명 //

        //출고공정
        void gridExProc_EditValueChanged(object sender, EventArgs e)
        {
            TreeListNode thisNode = editBom.MainGrid.FocusedNode;
            editBom.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                thisNode.SetValue("OUT_PROC_CD", null);
            }
        }

        void gridExProc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExProcNmFind();
            }
        }

        void gridExProc_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExProcNmFind();
            }
        }

        void gridExProcNmFind()
        {
            try
            {
                editBom.MainGrid.PostEditor();
                TreeListNode thisNode = editBom.MainGrid.FocusedNode;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetOutProcCd, new List<object> { GlobalVar.CorpCd, txtRouteCd.EditValue.GetNullToEmpty(), thisNode.GetValue("OUT_PROC_CD_NM").GetNullToEmpty() });

                if (data != null)
                {
                    thisNode.SetValue("OUT_PROC_CD", ((DataParam)data).GetValue("ID"));
                    thisNode.SetValue("OUT_PROC_CD_NM", ((DataParam)data).GetValue("NM"));
                    editBom.MainGrid.EndCurrentEdit();
                    editBom.BestFitColumns();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        //출고부서
        void gridExOrg_EditValueChanged(object sender, EventArgs e)
        {
            TreeListNode thisNode = editBom.MainGrid.FocusedNode;
            editBom.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                thisNode.SetValue("OUT_ORG_NO", null);
            }
        }

        void gridExOrg_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExOrgNmFind();
            }
        }

        void gridExOrg_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExOrgNmFind();
            }
        }

        void gridExOrgNmFind()
        {
            try
            {
                editBom.MainGrid.PostEditor();
                TreeListNode thisNode = editBom.MainGrid.FocusedNode;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1200m, new List<object> { GlobalVar.CorpCd, thisNode.GetValue("OUT_ORG_NM") });

                if (data != null)
                {
                    thisNode.SetValue("OUT_ORG_NO", ((DataParam)data).GetValue("ID"));
                    thisNode.SetValue("OUT_ORG_NM", ((DataParam)data).GetValue("NM"));
                    editBom.MainGrid.EndCurrentEdit();
                    editBom.BestFitColumns();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        //출고외주업체
        void gridExVend_EditValueChanged(object sender, EventArgs e)
        {
            TreeListNode thisNode = editBom.MainGrid.FocusedNode;
            editBom.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                thisNode.SetValue("OUT_VEND_NO", null);
            }
        }

        void gridExVend_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExVendNmFind();
            }
        }

        void gridExVend_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExVendNmFind();
            }
        }

        void gridExVendNmFind()
        {
            try
            {
                editBom.MainGrid.PostEditor();
                TreeListNode thisNode = editBom.MainGrid.FocusedNode;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1600mv2, new List<object> { GlobalVar.CorpCd, thisNode.GetValue("OUT_VEND_NM") });

                if (data != null)
                {
                    thisNode.SetValue("OUT_VEND_NO", ((DataParam)data).GetValue("VEND_NO"));
                    thisNode.SetValue("OUT_VEND_NM", ((DataParam)data).GetValue("VEND_NM"));
                    editBom.MainGrid.EndCurrentEdit();
                    editBom.BestFitColumns();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        //세부공정
        void gridExSubProc_EditValueChanged(object sender, EventArgs e)
        {
            TreeListNode thisNode = editBom.MainGrid.FocusedNode;
            editBom.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                thisNode.SetValue("SUB_PROC_CD", null);
            }
        }

        #endregion

        private void btnPartSearh_Click(object sender, EventArgs e)

        {

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R01")
                    .DataTableColumnInputData("V_THIS_ITEM_CD", txtItemCd.Text)
                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("V_ITEMM_CLS", lupItemmCls.EditValue)
                    .DataTableColumnInputData("V_PAGE_NO", gridM00.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridM00.PageSize);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110250E30_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM00.DataSource = res.GetData(0);
                    gridM00.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM00.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridM00.SetPaging();
                    gridM00.BestFitColumns();
                    SetRecords(gridM00.TotalRecords, gridM00.CurrentRecords);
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
        // bom 자재 삭제 이벤트 / 20-09-18 / GHR
        private void EditBom_ActLinkDeleteClicked(object sender, ItemClickEventArgs e)
        {
            if (editBom.MainGrid.FocusedNode != null)
            {
                editBom.MainGrid.DeleteNode(editBom.MainGrid.FocusedNode);
                if (((DataTable)editBom.MainGrid.DataSource).Rows.Count == 0)
                {
                    bomDel = "Y";
                }
                else
                {
                    bomDel = "N";
                }
                return;
            }
        }
    }
}