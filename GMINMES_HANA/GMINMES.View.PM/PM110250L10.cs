#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PM110250L10
// Description  : 라우팅코드등록
// Create By    : 2017-10-26
// Modify By    : 2017-11-18 김영회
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
using GMINMES.View.UserControls;

namespace GMINMES.View.PM
{
    public partial class PM110250L10 : BaseForm
    {
        //TreeList 값변경, row추가에 대한 Count 전역변수
        int dropCount = 0;

        #region Member
        #endregion

        #region Constructor
        public PM110250L10()
        {
            InitializeComponent();

            this.Shown += (sender, args) =>
            {
                btnPartSearh_Click();
            };

            gridM01.RowClick += GridM01_RowClick;
            gridM10.ActLinkDeleteClicked += gridM10_ActLinkDeleteClicked;
            gridM01.PagingChanged += gridM01_PagingChanged;
            gridM02.PagingChanged += gridM01_PagingChanged;
            //셀값이 변경될경우 이벤트
            gridM10.MainGrid.CellValueChanged += MainGrid_CellValueChanged;
        }

        private void MainGrid_CellValueChanged(object sender, DevExpress.XtraTreeList.CellValueChangedEventArgs e)
        {
            //셀의 값이 변경되면 Count++
            dropCount++;
        }

        private void GridM01_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            //TODO : Young Confirm 알럿
            //저장을 하지 않고 페이지 벗어날경우 confirm 이벤트
            if (dropCount > 0)
            {
                if (MsgBox.Show("이 페이지를 벗어나면 마지막 저장 후 수정된 내용은 저장되지 않습니다.", "Confirm", MessageBoxButtons.OKCancel) != DialogResult.OK)
                {
                    return;
                }
            }
            SetRecords(gridM10.MainGrid.AllNodesCount);
            txtRouteCd.EditValue = gridM01.GetValue(gridM01.FocusedRowHandle, "ROUTE_CD");
            txtRouteNm.EditValue = gridM01.GetValue(gridM01.FocusedRowHandle, "ROUTE_NM");
            DataLoad(txtRouteCd.EditValue);
            dropCount = 0;
        }

        void gridM01_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                btnPartSearh_Click();
            }
        }

        private void gridM10_ActLinkDeleteClicked(object sender, ItemClickEventArgs e)
        {
            if (gridM10.MainGrid.FocusedNode != null)
            {
                gridM10.MainGrid.DeleteNode(gridM10.MainGrid.FocusedNode);
                dropCount++;
            }
            SaveNewRecordPosition(gridM10);
        }

        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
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
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            txtRouteCd.Tag = true;
            txtRouteNm.Tag = true;

            SetFieldNames();

            txtRouteNm.SetEnable();
            txtRouteCd.SetEnable();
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
                #region 라우팅코드
                gridM01.Init();
                gridM01.ShowPaging = true;
                gridM01.SetPageSize(100);
                gridM01.MainView.OptionsFind.AllowFindPanel = true;
                gridM01.MainView.OptionsFind.AlwaysVisible = true;

                gridM01.Init();
                gridM01.AddColumn("ROUTE_CD", "라우팅코드");
                gridM01.AddColumn("ROUTE_NM", "라우팅명");
                gridM01.AddColumn("ROUTE_DS", "라우팅설명");

                gridM01.SetWidth("ROUTE_CD", 80);
                gridM01.SetWidth("ROUTE_NM", 150);

                gridM01.BestFitColumns();
                #endregion

                #region 공정코드
                gridM02.Init();
                gridM02.ShowPaging = true;
                gridM02.SetPageSize(100);
                gridM02.MainView.OptionsFind.AllowFindPanel = true;
                gridM02.MainView.OptionsFind.AlwaysVisible = true;

                gridM02.Init();
                gridM02.AddColumn("PROC_CD", "공정코드");
                gridM02.AddColumn("PROC_NM", "공정명");
                gridM02.AddColumn("PROC_DS", "공정설명");

                gridM02.SetWidth("PROC_CD", 80);
                gridM02.SetWidth("PROC_NM", 150);

                gridM02.BestFitColumns();

                gridM02.MainView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.RowSelect;
                gridM02.MainView.OptionsSelection.MultiSelect = true;
                gridM02.MainView.OptionsSelection.UseIndicatorForSelection = true;

                gridM02.MainView.MouseMove += new System.Windows.Forms.MouseEventHandler(view_MouseMove);
                gridM02.MainView.MouseDown += new System.Windows.Forms.MouseEventHandler(view_MouseDown);

                gridM02.DragOver += GridPart_DragOver;
                #endregion

                #region 공정리스트
                gridM10.MainGrid.Initialize();

                gridM10.MainGrid.OptionsDragAndDrop.AcceptOuterNodes = true;
                gridM10.MainGrid.OptionsDragAndDrop.CanCloneNodesOnDrop = true;
                gridM10.MainGrid.OptionsDragAndDrop.DragNodesMode = DragNodesMode.Multiple;
                gridM10.MainGrid.OptionsDragAndDrop.DropNodesMode = DropNodesMode.Advanced;

                gridM10.ButtonDeselectAllEnabled = false;
                gridM10.ButtonDeselectAllVisible = false;
                gridM10.ButtonSaveVisible = false;
                gridM10.ButtonSelectAllVisible = false;
                gridM10.ButtonExportVisible = false;
                gridM10.ButtonNewVisible = false;

                gridM10.MainGrid.AddColumn("CORP_CD", "회사코드", false);
                gridM10.MainGrid.AddColumn("ROUTE_CD", "라우팅코드");
                gridM10.MainGrid.AddColumn("ROUTE_NM", "라우팅코드명");
                gridM10.MainGrid.AddColumn("SEQ", "순번", HorzAlignment.Center);
                gridM10.MainGrid.AddColumn("PROC_CD", "공정코드", false);
                gridM10.MainGrid.AddColumn("PROC_NM", "공정명", HorzAlignment.Center);
                gridM10.MainGrid.AddColumn("PROC_DESC", "공정설명");
                gridM10.MainGrid.AddColumn("EQUI_CD", "설비코드",false);
                gridM10.MainGrid.AddColumn("EQUI_NM", "설비");
                gridM10.MainGrid.AddColumn("MOLD_CD", "금형코드",false);
                gridM10.MainGrid.AddColumn("MOLD_NM", "금형", false);
                gridM10.MainGrid.AddColumn("WORK_CD", "자작구분", false);
                gridM10.MainGrid.AddColumn("WORK_NM", "자작구분", HorzAlignment.Center);
                gridM10.MainGrid.AddColumn("WORK_CLS", "작업구분", false);
                gridM10.MainGrid.AddColumn("WORK_CLS_NM", "작업구분", HorzAlignment.Center);
                gridM10.MainGrid.AddColumn("SHIFT_YN", "조근무여부");
                gridM10.MainGrid.AddColumn("DESCRIPTION", "비고");
                gridM10.MainGrid.AddColumn("LPR_YN", "최종공정구분");
                gridM10.MainGrid.AddColumn("USE_YN", "사용여부", false);
                gridM10.MainGrid.AddColumn("DSP_SEQ", "순서", false);

                gridM10.MainGrid.SetEditable(true
                    , "PROC_DESC"
                    , "DESCRIPTION"
                    , "SHIFT_YN"
                    , "LPR_YN"
                    , "EQUI_NM"
                    , "MOLD_NM"
                );
                gridM10.MainGrid.SetRespositoryItemTextEdit("PROC_DESC");
                gridM10.MainGrid.SetRespositoryItemTextEdit("DESCRIPTION");
                gridM10.MainGrid.SetRepositoryItemCheckEdit("SHIFT_YN");
                gridM10.MainGrid.SetRepositoryItemCheckEdit("LPR_YN");

                //설비
                gridM10.MainGrid.SetRepositoryItem("EQUI_NM", new RepositoryItemButtonEdit());
                gridM10.MainGrid.SetRepositoryItemButtonEdit("EQUI_NM");
                gridM10.MainGrid.Columns["EQUI_NM"].ColumnEdit.KeyDown += gridExEqui_KeyDown;
                gridM10.MainGrid.Columns["EQUI_NM"].ColumnEdit.EditValueChanged += gridExEqui_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM10.MainGrid.Columns["EQUI_NM"].ColumnEdit).ButtonClick += gridExEqui_ButtonClick;

                //금형
                gridM10.MainGrid.SetRepositoryItem("MOLD_NM", new RepositoryItemButtonEdit());
                gridM10.MainGrid.SetRepositoryItemButtonEdit("MOLD_NM");
                gridM10.MainGrid.Columns["MOLD_NM"].ColumnEdit.KeyDown += gridExMold_KeyDown;
                gridM10.MainGrid.Columns["MOLD_NM"].ColumnEdit.EditValueChanged += gridExMold_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM10.MainGrid.Columns["MOLD_NM"].ColumnEdit).ButtonClick += gridExMold_ButtonClick;

                gridM10.MainGrid.DragOver += MainGrid_DragOver;
                gridM10.MainGrid.DragDrop += MainGrid_DragDrop;
                gridM10.MainGrid.CalcNodeDragImageIndex += MainGrid_CalcNodeDragImageIndex;
                gridM10.MainGrid.AfterDragNode += MainGrid_AfterDragNode;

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

        private void GridPart_DragOver(object sender, DragEventArgs e)
        {
            Point pt = new Point(e.X, e.Y);
            pt = gridM02.MainGrid.PointToClient(pt);
            if (gridM10.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Empty)
                e.Effect = DragDropEffects.Move;
            else if (gridM10.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Row)
                e.Effect = DragDropEffects.Move;
            else
                e.Effect = DragDropEffects.Move;
        }

        private void MainGrid_AfterDragNode(object sender, AfterDragNodeEventArgs e)
        {
            SaveNewRecordPosition(gridM10);
        }

        private void SaveNewRecordPosition(EditTreeView treeview)
        {
            var nodes = treeview.MainGrid.Nodes;
            for (var i = 0; i < nodes.Count; i++)
            {
                nodes[i].SetValue("SEQ", (i + 1));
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
            if (txtRouteCd.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("공정라우팅을 먼저 선택해주세요.");
                return;
            }

            Point pt = new Point(e.X, e.Y);
            pt = gridM10.MainGrid.PointToClient(pt);
            if (gridM10.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Empty)
                e.Effect = DragDropEffects.Move;
            else if (gridM10.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Row)
                e.Effect = DragDropEffects.Move;
            else
                e.Effect = DragDropEffects.Move;
        }

        private void MainGrid_DragDrop(object sender, DragEventArgs e)
        {
            if (txtRouteCd.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("공정라우팅을 먼저 선택해주세요.");
                return;
            }
            try
            {
                Point pt = new Point(e.X, e.Y);
                pt = gridM10.MainGrid.PointToClient(pt);
                if (gridM10.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Empty
                )
                {
                    List<DataRow> dataRows = e.Data.GetData(typeof(List<DataRow>)) as List<DataRow>;
                    if (dataRows != null && dataRows.Any())
                    {
                        foreach (DataRow orgRow in dataRows)
                        {
                            DataRow newRow = (gridM10.MainGrid.DataSource as DataTable).Clone().NewRow();

                            newRow["ROUTE_CD"] = txtRouteCd.EditValue.GetNullToEmpty();
                            newRow["ROUTE_NM"] = txtRouteNm.EditValue.GetNullToEmpty();
                            newRow["PROC_CD"] = orgRow["PROC_CD"];
                            newRow["PROC_NM"] = orgRow["PROC_NM"];
                            newRow["EQUI_NM"] = "";
                            newRow["MOLD_NM"] = "";
                            newRow["PROC_DESC"] = "";
                            newRow["WORK_CLS"] = "10";
                            newRow["WORK_CLS_NM"] = "작업자";
                            newRow["SHIFT_YN"] = "N";
                            newRow["DESCRIPTION"] = "";
                            newRow["LPR_YN"] = "N";
                            newRow["USE_YN"] = "Y";
                            TreeListNode curNode = gridM10.MainGrid.AppendNode(newRow, null);
                            curNode.SetValue("DSP_SEQ", gridM10.MainGrid.GetNodeIndex(curNode));
                        }

                        gridM10.BestFitColumns();
                    }
                }
                else     // 중간에 삽입하는 경우
                {
                    List<DataRow> dataRows = e.Data.GetData(typeof(List<DataRow>)) as List<DataRow>;
                    if (dataRows != null && dataRows.Any())
                    {
                        TreeListNode targetNode = gridM10.MainGrid.CalcHitInfo(pt).Node;
                        foreach (DataRow orgRow in dataRows)
                        {
                            DataRow newRow = (gridM10.MainGrid.DataSource as DataTable).Clone().NewRow();

                            newRow["ROUTE_CD"] = txtRouteCd.EditValue.GetNullToEmpty();
                            newRow["ROUTE_NM"] = txtRouteNm.EditValue.GetNullToEmpty();
                            newRow["PROC_CD"] = orgRow["PROC_CD"];
                            newRow["PROC_NM"] = orgRow["PROC_NM"];
                            newRow["EQUI_NM"] = "";
                            newRow["MOLD_NM"] = "";
                            newRow["PROC_DESC"] = "";
                            newRow["WORK_CLS"] = "10";
                            newRow["WORK_CLS_NM"] = "작업자";
                            newRow["SHIFT_YN"] = "N";
                            newRow["DESCRIPTION"] = "";
                            newRow["LPR_YN"] = "N";
                            newRow["USE_YN"] = "Y";

                            if (dragImageIndex == 0)
                            {
                            }
                            else if (dragImageIndex == 1)
                            {
                                // 활성 노트 상단에 추가
                                int curIndex = gridM10.MainGrid.GetNodeIndex(targetNode);
                                TreeListNode newNode = gridM10.MainGrid.AppendNode(newRow, targetNode.ParentNode);
                                gridM10.MainGrid.SetNodeIndex(newNode, curIndex);
                                newNode.SetValue("DSP_SEQ", curIndex);
                                SaveNewRecordPosition(gridM10);

                            }
                            else if (dragImageIndex == 2)
                            {
                                // 활성 노트 하단에 추가
                                int curIndex = gridM10.MainGrid.GetNodeIndex(targetNode);
                                TreeListNode newNode = gridM10.MainGrid.AppendNode(newRow, targetNode.ParentNode);
                                gridM10.MainGrid.SetNodeIndex(newNode, curIndex + 1);
                                newNode.SetValue("DSP_SEQ", curIndex);
                                SaveNewRecordPosition(gridM10);
                            }
                        }

                        gridM10.BestFitColumns();
                    }

                    TreeListNode treeNode = e.Data.GetData(typeof(TreeListNode)) as TreeListNode;
                    if (treeNode != null)
                    {
                        TreeListNode targetNode = gridM10.MainGrid.CalcHitInfo(pt).Node;

                        if (dragImageIndex == 1)
                        {
                            // 활성 노트 상단에 추가
                            int curIndex = gridM10.MainGrid.GetNodeIndex(targetNode);
                            gridM10.MainGrid.SetNodeIndex(treeNode, curIndex);

                            SaveNewRecordPosition(gridM10);
                            e.Effect = DragDropEffects.None;

                        }
                        else if (dragImageIndex == 2)
                        {
                            // 활성 노트 하단에 추가
                            int curIndex = gridM10.MainGrid.GetNodeIndex(targetNode);
                            gridM10.MainGrid.SetNodeIndex(treeNode, curIndex + 1);

                            SaveNewRecordPosition(gridM10);
                            e.Effect = DragDropEffects.None;

                        }
                    }
                }

                //첫 드래그드랍시 순번 매기기
                SaveNewRecordPosition(gridM10);
                //드래그로 Count가 추가될경우 멤버변수의 값을 증가시킨다.(저장하지 않고 이동할경우 방지)
                dropCount++;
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
                data.Add("R_CRUD", "R10");
                data.Add("ROUTE_CD", param);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM110250L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    DataTable dtBom = res.GetData(0);

                    if (res.GetData(1) != null && res.GetData(1).Rows.Count > 0)
                    {
                        txtRouteCd.EditValue = res.GetData(1).Rows[0]["ROUTE_CD"].ToString();
                        txtRouteNm.EditValue = res.GetData(1).Rows[0]["ROUTE_NM"].ToString();
                    }

                    gridM10.DataSource = dtBom;

                    gridM10.MainGrid.BeginSort();
                    gridM10.MainGrid.EndSort();
                    gridM10.MainGrid.ExpandAll();
                    gridM10.MainGrid.BestFitColumns();
                    SetRecords(gridM10.MainGrid.AllNodesCount);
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
            gridM10.MainGrid.PostEditor();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidate(gridM10.MainGrid) == false) return;

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                //아래와 같이 copy()함수를 사용할 경우 SEQ의 번호가 이상해지는 현상이 있어 clone 후 반복문을 돌려 처리
                //DataTable dt = (gridM10.MainGrid.DataSource as DataTable).Copy().AcceptChangesEx().SetParaRename().DataTableColumnInputData("R_CRUD", "I10");
                DataTable dt = (gridM10.DataSource as DataTable).Clone();

                foreach (DataRow item in (gridM10.DataSource as DataTable).Rows)
                {
                    dt.Rows.Add(item.ItemArray);
                }

                dt = dt.SetParaRename().DataTableColumnInputData("R_CRUD", "I10");

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PM110250L10_A10", new DataTable().RowAdd()
                     .DataTableColumnInputData("V_ROUTE_CD", txtRouteCd.Text)
                     .DataTableColumnInputData("R_CRUD", "D10")
                ));

                list.Add(new SendDataV2("USP_PM110250L10_A10", dt
                ));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                    callback(arg, txtRouteCd.Text);

                    //저장이 되면 상태카운트 초기화
                    dropCount = 0;
                }
                else
                {
                    MsgBox.ErrorShow(rtn.errorMessage);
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
                sendValue.USP_PM120110L10_A10 = dtPD1000M;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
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
        private void btnPartSearh_Click()
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R01")
                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("V_PAGE_NO", gridM01.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridM01.PageSize);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM110250L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM01.DataSource = res.GetData(0);
                    gridM01.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM01.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridM01.SetPaging();
                    gridM01.BestFitColumns();
                    SetRecords(gridM01.TotalRecords, gridM01.CurrentRecords);
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }

                req = new DataRequest();

                dtParams = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R02")
                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("V_PAGE_NO", gridM02.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridM02.PageSize);

                sendValue = new ExpandoObject();
                sendValue.USP_PM110250L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM02.DataSource = res.GetData(0);
                    gridM02.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM02.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridM02.SetPaging();
                    gridM02.BestFitColumns();
                    SetRecords(gridM02.TotalRecords, gridM02.CurrentRecords);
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

        #region 설비선택 이벤트
        private void gridExEqui_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExEquiNmFind();
            }
        }

        private void gridExEquiNmFind()
        {
            try
            {
                gridM10.MainGrid.PostEditor();
                TreeListNode thisNode = gridM10.MainGrid.FocusedNode;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetEm1000m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    thisNode.SetValue("EQUI_CD", ((DataParam)data).GetValue("EQUI_CD"));
                    thisNode.SetValue("EQUI_NM", ((DataParam)data).GetValue("EQUI_NM"));
                    gridM10.MainGrid.EndCurrentEdit();
                    gridM10.BestFitColumns();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void gridExEqui_EditValueChanged(object sender, EventArgs e)
        {
            TreeListNode thisNode = gridM10.MainGrid.FocusedNode;
            gridM10.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                thisNode.SetValue("EQUI_NM", null);
                thisNode.SetValue("EQUI_CD", null);
            }
        }

        private void gridExEqui_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExEquiNmFind();
            }
        }
        #endregion
        #region 금형선택 이벤트
        private void gridExMold_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExMoldNmFind();
            }
        }

        private void gridExMoldNmFind()
        {
            try
            {
                gridM10.MainGrid.PostEditor();
                TreeListNode thisNode = gridM10.MainGrid.FocusedNode;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetEd1000m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    thisNode.SetValue("MOLD_CD", ((DataParam)data).GetValue("MOLD_CD"));
                    thisNode.SetValue("MOLD_NM", ((DataParam)data).GetValue("MOLD_NM"));
                    gridM10.MainGrid.EndCurrentEdit();
                    gridM10.BestFitColumns();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void gridExMold_EditValueChanged(object sender, EventArgs e)
        {
            TreeListNode thisNode = gridM10.MainGrid.FocusedNode;
            gridM10.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                thisNode.SetValue("MOLD_NM", null);
                thisNode.SetValue("MOLD_CD", null);
            }
        }

        private void gridExMold_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExMoldNmFind();
            }
        }
        #endregion
    }
}