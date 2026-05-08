#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD110250E20
// Description  : BOM등록 V2(멀티, 개선)
// Create By    : 2017-08-18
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
    public partial class PD110250E10 : BaseForm
    {

        #region Member
        #endregion

        #region Constructor
        public PD110250E10()
        {
            InitializeComponent();

            //controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            //gridEx.ActAddClicked += gridEx_ActAddClicked;
            //gridEx.ActDeleteClicked += gridEx_ActDeleteClicked;

            //treeList.MouseDoubleClick += treeEx_MouseDoubleClick;
            editBom.ActLinkDeleteClicked += EditBom_ActLinkDeleteClicked;

            lupPart1Cls.EditValueChanged += (object sender, EventArgs e) =>
            {
                lupPart2Cls.DataSource = null;

                if (lupPart1Cls.EditValue.GetNullToEmpty() == "")
                {
                    if (lupPart2Cls.Tag != null)
                    {
                        lupPart2Cls.DataSource = lupPart2Cls.Tag;
                    }
                }
                else
                {
                    DataTable dt = lupPart2Cls.Tag as DataTable;
                    if (dt != null)
                    {
                        var rowFilter = dt.AsEnumerable()
                            .Where(row => row["CD_V1"].GetNullToEmpty() == lupPart1Cls.EditValue.GetNullToEmpty());
                        if (rowFilter.Any())
                        {
                            lupPart2Cls.DataSource = rowFilter.CopyToDataTable();
                        }
                    }


                }
            };
        }

        private void EditBom_ActLinkDeleteClicked(object sender, ItemClickEventArgs e)
        {
            if (editBom.MainGrid.FocusedNode != null)
            {
                editBom.MainGrid.DeleteNode(editBom.MainGrid.FocusedNode);
            }
        }

        #endregion

        #region InitButtons
        protected override void InitButtons()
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
                Preview = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            txtItemCd.Tag = true;
            txtItemNm.Tag = true;
            txtItemSize.Tag = true;

            SetFieldNames();

            //품목구분
            lupPartmCls.SetDefault();
            lupPartmCls.SetNullText("선택");
            lupPartmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "RM1010", GlobalVar.CorpCd);
            if (lupPartmCls.RowCount > 0) lupPartmCls.SelectedIndex = 0;


            //대분류
            lupPart1Cls.SetDefault();
            lupPart1Cls.SetNullText("선택");
            lupPart1Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "RM1020", GlobalVar.CorpCd);
            if (lupPart1Cls.RowCount > 0) lupPart1Cls.SelectedIndex = 0;

            //중분류
            lupPart2Cls.SetDefault();
            lupPart2Cls.SetNullText("선택");
            lupPart2Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "RM1030", GlobalVar.CorpCd);
            lupPart2Cls.DataSource = (lupPart2Cls.Tag as DataTable).Copy();
            if (lupPart2Cls.RowCount > 0) lupPart2Cls.SelectedIndex = 0;

            //자재관리팀
            lupMownCls.SetDefault();
            lupMownCls.SetNullText("선택");
            lupMownCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "RM1011", GlobalVar.CorpCd);
            if (lupMownCls.RowCount > 0) lupMownCls.SelectedIndex = 0;


            txtItemNm.SetEnable();
            txtItemCd.SetEnable();
            txtItemSize.SetEnable();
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
                gridPart.Init();
                gridPart.MainView.OptionsFind.AllowFindPanel = true;
                gridPart.MainView.OptionsFind.AlwaysVisible = true;

                gridPart.AddColumn("PART_CD", "품목코드", HorzAlignment.Center);
                gridPart.AddColumn("PART_NM", "품목명");
                gridPart.AddColumn("PARTM_CLS_NM", "품목구분");
                gridPart.AddColumn("PART1_CLS_NM", "대분류");
                gridPart.AddColumn("PART2_CLS_NM", "중분류");
                gridPart.AddColumn("PART3_CLS_NM", "소분류");
                gridPart.AddColumn("CUST_PART_CD", "업체품목코드");
                gridPart.AddColumn("PRIM_PART_CD", "고객품목코드");
                gridPart.AddColumn("DUZN_PART_CD", "더존품목코드");
                gridPart.AddColumn("WACD_NM", "창고");
                gridPart.AddColumn("PART_SIZE", "규격");
                gridPart.AddColumn("PART_PRI", "단가", HorzAlignment.Far, FormatType.Numeric, "n4");
                gridPart.AddColumn("PART_LRI", "최종단가", HorzAlignment.Far, FormatType.Numeric, "n4");
                gridPart.AddColumn("UNIT_CLS_NM", "단위");
                gridPart.AddColumn("OUNIT_CLS_NM", "발주단위");
                gridPart.AddColumn("CUNIT_CLS_NM", "환산단위");
                gridPart.AddColumn("CONV_VAL", "환산값", HorzAlignment.Far, FormatType.Numeric, "n4");
                gridPart.AddColumn("PACK_CLS_NM", "포장단위", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridPart.AddColumn("PACK_CNT", "포장갯수", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridPart.AddColumn("SAFE_QTY", "안전재고", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridPart.AddColumn("BOUN_CLS_NM", "조달구분", HorzAlignment.Center);
                gridPart.AddColumn("MOWN_CLS_NM", "자재관리팀", HorzAlignment.Center);
                gridPart.AddColumn("WARE_POSI", "창고위치", HorzAlignment.Center);
                gridPart.AddColumn("INS_CLS_NM", "검사대상구분");
                gridPart.AddColumn("ROUTE_NM", "라우팅명");
                gridPart.AddColumn("PARTS_CNT", "부품갯수", HorzAlignment.Far, FormatType.Numeric, "n0");

                //gridPart.SetWidth("PART_CD", 80);
                //gridPart.SetWidth("PART_NM", 150);

                gridPart.Columns["PART_CD"].Fixed = FixedStyle.Left;
                gridPart.Columns["PART_NM"].Fixed = FixedStyle.Left;

                gridPart.MainView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.RowSelect;
                gridPart.MainView.OptionsSelection.MultiSelect = true;
                gridPart.MainView.OptionsSelection.UseIndicatorForSelection = true;

                gridPart.MainView.MouseMove += new System.Windows.Forms.MouseEventHandler(view_MouseMove);
                gridPart.MainView.MouseDown += new System.Windows.Forms.MouseEventHandler(view_MouseDown);

                gridPart.DragOver += GridPart_DragOver;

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

                editBom.MainGrid.AddColumn("CORP_CD");
                editBom.MainGrid.AddColumn("ITEM_CD", "제품코드");
                editBom.MainGrid.AddColumn("ITEM_NM", "품목명");
                editBom.MainGrid.AddColumn("PART_SQ", "품목순번");
                editBom.MainGrid.AddColumn("UP_PART_SQ", "상위품목순번");
                editBom.MainGrid.AddColumn("PART_NM", "품목명");
                editBom.MainGrid.AddColumn("PART_CD", "품목코드");
                editBom.MainGrid.AddColumn("BOMCD_CLS", "구성구분");
                editBom.MainGrid.AddColumn("DEF_CLS", "BOM자재구분");
                editBom.MainGrid.AddColumn("REQ_QTY", "대당소요량", HorzAlignment.Far, FormatType.Numeric, "n12");
                editBom.MainGrid.AddColumn("WORK_CLS", "자작구분");
                editBom.MainGrid.AddColumn("PROV_CLS", "사급구분");
                editBom.MainGrid.AddColumn("OUT_PROC_CD_NM", "출고공정");
                editBom.MainGrid.AddColumn("OUT_PROC_CD", "출고공정코드");
                editBom.MainGrid.AddColumn("OUT_ORG_NO_NM", "출고부서");
                editBom.MainGrid.AddColumn("OUT_ORG_NO", "출고부서코드");
                editBom.MainGrid.AddColumn("OUT_VEND_NO_NM", "출고외주업체명");
                editBom.MainGrid.AddColumn("OUT_VEND_NO", "출고외주업체");
                editBom.MainGrid.AddColumn("SUB_PROC_NM", "세부공정");
                editBom.MainGrid.AddColumn("EFF_STDT", "시작일자", HorzAlignment.Center, FormatType.DateTime, "d");
                editBom.MainGrid.AddColumn("EFF_ENDT", "종료일자", HorzAlignment.Center, FormatType.DateTime, "d");
                editBom.MainGrid.AddColumn("DSP_SEQ", "표시순서", HorzAlignment.Far, FormatType.Numeric, "n0");

                editBom.MainGrid.KeyFieldName = "PART_SQ";
                editBom.MainGrid.ParentFieldName = "UP_PART_SQ";


                editBom.MainGrid.SetVisible(false
                    , "CORP_CD"
                    , "ITEM_CD"
                    , "ITEM_NM"
                    , "PART_SQ"
                    , "UP_PART_SQ"
                    //, "WORK_CLS"
                    //, "PROV_CLS"
                    //, "OUT_PROC_CD_NM"
                    //, "OUT_PROC_CD"
                    //, "OUT_ORG_NO_NM"
                    //, "OUT_ORG_NO"
                    //, "OUT_VEND_NO_NM"
                    //, "OUT_VEND_NO"
                    , "SUB_PROC_NM"
                    //, "OUT_ORG_NO"
                    , "DSP_SEQ"
                    );


                editBom.MainGrid.SetEditable(true
                    , "BOMCD_CLS"
                    , "REQ_QTY"
                    , "WORK_CLS"
                    , "PROV_CLS"
                    , "OUT_PROC_CD_NM"
                    //, "OUT_PROC_CD"
                    , "OUT_ORG_NO_NM"
                    //, "OUT_ORG_NO"
                    , "OUT_VEND_NO_NM"
                    //, "OUT_VEND_NO"
                    , "SUB_PROC_NM"
                    , "EFF_STDT"
                    , "EFF_ENDT"
                    , "DEF_CLS"
                //, "DSP_SEQ"
                );

                #region SetRepositoryItem
                editBom.MainGrid.SetRepositoryItemDateEdit("EFF_STDT", "d");
                editBom.MainGrid.SetRepositoryItemDateEdit("EFF_ENDT", "d");

                editBom.MainGrid.SetRepositoryItemSpinEdit("REQ_QTY", "n6", null, true);
                editBom.MainGrid.SetRepositoryItemSpinEdit("DSP_SEQ", "n0");

                //출고공정
                //editBom.MainGrid.SetRepositoryItem("OUT_PROC_CD_NM", new RepositoryItemButtonEdit());
                editBom.MainGrid.SetRepositoryItemButtonEdit("OUT_PROC_CD_NM");
                editBom.MainGrid.Columns["OUT_PROC_CD_NM"].ColumnEdit.KeyDown += gridExProc_KeyDown;
                editBom.MainGrid.Columns["OUT_PROC_CD_NM"].ColumnEdit.EditValueChanged += gridExProc_EditValueChanged;
                ((RepositoryItemButtonEdit)editBom.MainGrid.Columns["OUT_PROC_CD_NM"].ColumnEdit).ButtonClick += gridExProc_ButtonClick;

                //출고부서
                editBom.MainGrid.SetRepositoryItem("OUT_ORG_NO_NM", new RepositoryItemButtonEdit());
                editBom.MainGrid.Columns["OUT_ORG_NO_NM"].ColumnEdit.KeyDown += gridExOrg_KeyDown;
                editBom.MainGrid.Columns["OUT_ORG_NO_NM"].ColumnEdit.EditValueChanged += gridExOrg_EditValueChanged;
                ((RepositoryItemButtonEdit)editBom.MainGrid.Columns["OUT_ORG_NO_NM"].ColumnEdit).ButtonClick += gridExOrg_ButtonClick;

                //출고외주업체
                editBom.MainGrid.SetRepositoryItem("OUT_VEND_NO_NM", new RepositoryItemButtonEdit());
                editBom.MainGrid.Columns["OUT_VEND_NO_NM"].ColumnEdit.KeyDown += gridExVend_KeyDown;
                editBom.MainGrid.Columns["OUT_VEND_NO_NM"].ColumnEdit.EditValueChanged += gridExVend_EditValueChanged;
                ((RepositoryItemButtonEdit)editBom.MainGrid.Columns["OUT_VEND_NO_NM"].ColumnEdit).ButtonClick += gridExVend_ButtonClick;

                //세부공정
                editBom.MainGrid.SetRepositoryItem("SUB_PROC_NM", new RepositoryItemButtonEdit());
                editBom.MainGrid.Columns["SUB_PROC_NM"].ColumnEdit.KeyDown += gridExSubProc_KeyDown;
                editBom.MainGrid.Columns["SUB_PROC_NM"].ColumnEdit.EditValueChanged += gridExSubProc_EditValueChanged;
                ((RepositoryItemButtonEdit)editBom.MainGrid.Columns["SUB_PROC_NM"].ColumnEdit).ButtonClick += gridExSubProc_ButtonClick;

                editBom.MainGrid.SetRepositoryItemLookUpEdit("BOMCD_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1130", GlobalVar.CorpCd });
                editBom.MainGrid.SetRepositoryItemLookUpEdit("DEF_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1380", GlobalVar.CorpCd });
                editBom.MainGrid.SetRepositoryItemLookUpEdit("WORK_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1080", GlobalVar.CorpCd });
                editBom.MainGrid.SetRepositoryItemLookUpEdit("PROV_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1090", GlobalVar.CorpCd });
                #endregion

                #region 주석
                //gridEx.MainGrid.SetRepositoryItemLookUpEdit("OUT_PROC_CD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PM1010", GlobalVar.CorpCd });
                //gridEx.MainGrid.SetRepositoryItemLookUpEdit("OUT_ORG_NO", "ID", "NM", CodeHelpTypeEnum.GetCd1200m, new List<object> { GlobalVar.CorpCd });

                //gridEx.MainGrid.Editable = true;

                //gridEx.MainGrid.SetEditable(new List<string>
                //{
                //    "PART_NM", "REQ_QTY", "WORK_CLS", "PROV_CLS", "OUT_PROC_CD_NM", "OUT_ORG_NO_NM",
                //    "OUT_VEND_NO_NM", "EFF_STDT", "EFF_ENDT", "DSP_SEQ", "BOMCD_CLS", "SUB_PROC_NM"
                //});

                //gridEx.MainGrid.SetWidth("PART_CD", 80);
                //gridEx.MainGrid.SetWidth("PART_NM", 150);
                //gridEx.MainGrid.SetWidth("OUT_PROC_CD_NM", 150);
                //gridEx.MainGrid.SetWidth("OUT_ORG_NO_NM", 150);
                //gridEx.MainGrid.SetWidth("OUT_VEND_NO_NM", 150);
                //gridEx.BestFitColumns();
                //gridEx.MainGrid.EmptyDataTableBinding(true);

                //gridEx.MainGrid.Columns["UP_PART_SQ"].Fixed = FixedStyle.Left;
                //gridEx.MainGrid.Columns["PART_CD"].Fixed = FixedStyle.Left;
                //gridEx.MainGrid.Columns["PART_NM"].Fixed = FixedStyle.Left; 

                //gridEx.BestFitColumns();
                #endregion

                editBom.MainGrid.Columns["REQ_QTY"].Tag = ValiType.NotZero;
                editBom.MainGrid.Columns["WORK_CLS"].Tag = ValiType.Require;
                editBom.MainGrid.Columns["PROV_CLS"].Tag = ValiType.Require;
                editBom.MainGrid.Columns["EFF_STDT"].Tag = ValiType.Require;
                editBom.MainGrid.Columns["EFF_ENDT"].Tag = ValiType.Require;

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
            pt = gridPart.MainGrid.PointToClient(pt);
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
                DataRow data = gridPart.MainView.GetDataRow(hitInfo.RowHandle);
                gridPart.DoDragDrop(data, DragDropEffects.Move);
                hitInfo = null;
                DevExpress.Utils.DXMouseEventArgs.GetMouseArgs(e).Handled = true;
            }
        }

        private void MainGrid_MouseDown(object sender, MouseEventArgs e)
        {
            hitInfo = gridPart.MainView.CalcHitInfo(new Point(e.X, e.Y));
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



            System.Diagnostics.Debug.Write(editBom.MainGrid.CalcHitInfo(pt).HitInfoType);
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

                            newRow["PART_CD"] = orgRow["PART_CD"];
                            newRow["PART_NM"] = orgRow["PART_NM"];

                            newRow["OUT_ORG_NO_NM"] = GlobalVar.OrgNm;
                            newRow["OUT_ORG_NO"] = GlobalVar.OrgNo;
                            newRow["WORK_CLS"] = "10";
                            newRow["PROV_CLS"] = "10";
                            newRow["EFF_STDT"] = DateTime.Now.ToString("yyyy-MM-dd");
                            newRow["EFF_ENDT"] = "9999-12-31";
                            newRow["BOMCD_CLS"] = "10";
                            newRow["DEF_CLS"] = "10";

                            TreeListNode curNode = editBom.MainGrid.AppendNode(newRow, null);
                            curNode.SetValue("DSP_SEQ", editBom.MainGrid.GetNodeIndex(curNode));
                        }

                        editBom.BestFitColumns();
                    }
                }
                else
                {
                    List<DataRow> dataRows = e.Data.GetData(typeof(List<DataRow>)) as List<DataRow>;

                    if (dataRows != null && dataRows.Any())
                    {
                        TreeListNode targetNode = editBom.MainGrid.CalcHitInfo(pt).Node;

                        foreach (DataRow orgRow in dataRows)
                        {
                            DataRow newRow = (editBom.MainGrid.DataSource as DataTable).Clone().NewRow();

                            newRow["PART_CD"] = orgRow["PART_CD"];
                            newRow["PART_NM"] = orgRow["PART_NM"];

                            newRow["OUT_ORG_NO_NM"] = GlobalVar.OrgNm;
                            newRow["OUT_ORG_NO"] = GlobalVar.OrgNo;
                            newRow["WORK_CLS"] = "10";
                            newRow["PROV_CLS"] = "10";
                            newRow["EFF_STDT"] = DateTime.Now.ToString("yyyy-MM-dd");
                            newRow["EFF_ENDT"] = "9999-12-31";
                            newRow["BOMCD_CLS"] = "10";
                            newRow["DEF_CLS"] = "10";

                            if (dragImageIndex == 0)
                            {
                                TreeListNode curNode = editBom.MainGrid.AppendNode(newRow, targetNode);
                                curNode.SetValue("DSP_SEQ", editBom.MainGrid.GetNodeIndex(curNode));
                            }
                            else if (dragImageIndex == 1)
                            {

                                int curIndex = editBom.MainGrid.GetNodeIndex(targetNode);
                                TreeListNode newNode = editBom.MainGrid.AppendNode(newRow, targetNode.ParentNode);

                                editBom.MainGrid.SetNodeIndex(newNode, curIndex);
                                newNode.SetValue("DSP_SEQ", curIndex);

                                SaveNewRecordPosition(newNode);

                            }
                        }

                        editBom.BestFitColumns();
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
            //gridEx.MainGrid.EmptyDataTableBinding();

            //gridEx.SetToolbarVisible(true);
            //gridEx.ButtonAddVisible = true;
            //gridEx.ButtonAddEnabled = true;
            //gridEx.ButtonDeleteVisible = true;
            //gridEx.ButtonDeleteEnabled = true;
            //gridEx.ButtonLinkVisible = false;
            //gridEx.ButtonUnlinkVisible = false;
            //gridEx.ButtonExportVisible = false;

            //gridEx.SetEnable(true);


            //txtItemCd.Clear();
            //txtItemNm.Clear();

        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                DataInit();
                return;
            }

            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "R40");
                data.Add("ITEM_CD", param);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110250E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;


                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataTable dtBom = res.GetData(0);

                    if (res.GetData(1) != null && res.GetData(1).Rows.Count > 0)
                    {
                        txtItemCd.EditValue = res.GetData(1).Rows[0]["ITEM_CD"].ToString();
                        txtItemNm.EditValue = res.GetData(1).Rows[0]["ITEM_NM"].ToString();
                        txtItemSize.EditValue = res.GetData(1).Rows[0]["ITEM_SIZE"].GetNullToEmpty(); 
                    }

                    if (dtBom != null && dtBom.Rows.Count > 0)
                    {
                        dtBom.Columns["PART_SQ"].AutoIncrementSeed = dtBom.AsEnumerable().Max(row => row["PART_SQ"].GetIntNullToZero()) + 1;
                    }
                    else
                    {
                        dtBom.Columns["PART_SQ"].AutoIncrementSeed = 1;
                    }

                    dtBom.Columns["PART_SQ"].AutoIncrement = true;

                    editBom.DataSource = dtBom;

                    editBom.MainGrid.BeginSort();
                    editBom.MainGrid.EndSort();
                    editBom.MainGrid.ExpandAll();
                    editBom.MainGrid.BestFitColumns();
                    SetRecords(editBom.MainGrid.AllNodesCount);

                    btnPartSearh.PerformClick();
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

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {

            //그리드 상태 업데이트
            editBom.MainGrid.PostEditor();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidate(editBom.MainGrid) == false) return;

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();


                DataTable dtBom = (editBom.MainGrid.DataSource as DataTable).GetDataTableDateToStringConvert("yyyy-MM-dd").SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "I10")
                    .DataTableColumnInputData("V_ITEM_CD", txtItemCd.Text)
                    ;


                DataRow delRow = dtBom.NewRow();
                delRow["R_CRUD"] = "D10";
                delRow["V_ITEM_CD"] = txtItemCd.Text;
                dtBom.Rows.InsertAt(delRow, 0);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110250E10_A10 = dtBom;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, txtItemCd.Text);
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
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
                sendValue.USP_PD110250E10_A10 = dtPD1000M;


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

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd4000m, new List<object> { "PM1010", GlobalVar.CorpCd, thisNode.GetValue("OUT_PROC_CD_NM") });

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

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1200m, new List<object> { GlobalVar.CorpCd, thisNode.GetValue("OUT_ORG_NO_NM") });

                if (data != null)
                {
                    thisNode.SetValue("OUT_ORG_NO", ((DataParam)data).GetValue("ID"));
                    thisNode.SetValue("OUT_ORG_NO_NM", ((DataParam)data).GetValue("NM"));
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

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1600mv2, new List<object> { GlobalVar.CorpCd, thisNode.GetValue("OUT_VEND_NO_NM") });

                if (data != null)
                {
                    thisNode.SetValue("OUT_VEND_NO", ((DataParam)data).GetValue("VEND_NO"));
                    thisNode.SetValue("OUT_VEND_NO_NM", ((DataParam)data).GetValue("VEND_NM"));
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

        void gridExSubProc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExSubProcNmFind();
            }
        }

        void gridExSubProc_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExSubProcNmFind();
            }
        }

        void gridExSubProcNmFind()
        {
            try
            {
                editBom.MainGrid.PostEditor();
                TreeListNode thisNode = editBom.MainGrid.FocusedNode;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd4000m, new List<object> { "PM1015", GlobalVar.CorpCd, thisNode.GetValue("SUB_PROC_NM") });

                if (data != null)
                {
                    thisNode.SetValue("SUB_PROC_CD", ((DataParam)data).GetValue("ID"));
                    thisNode.SetValue("SUB_PROC_NM", ((DataParam)data).GetValue("NM"));
                    editBom.MainGrid.EndCurrentEdit();
                    editBom.BestFitColumns();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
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
                        .DataTableColumnInputData("R_CRUD", "R10")
                    ;

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_RM110110L10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridPart.DataSource = res.GetData(0);
                    gridPart.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridPart.BestFitColumns();
                    SetRecords(gridPart.TotalRecords, gridPart.CurrentRecords);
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
    }
}