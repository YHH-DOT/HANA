#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD120140L10
// Description  : 로트분할관리
//
//---------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////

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
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors.Controls;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.Util.Handler;
using GMINMES.View;
using GMINMES.View.Handler;


#endregion

namespace GMINMES.View.PD
{
    public partial class PD120140L10 : BaseForm
    {
        #region // Constructor ////////////////////////////////////////////////

        public PD120140L10()
        {
            InitializeComponent();

            gridM01.MainGrid.RowClick += gridLotList_RowClick;
            gridM10.MainGrid.RowClick += gridLotDivList_RowClick;
            gridM01.MainGrid.CellValueChanged += gridM01_CellValueChanged;
            btnItemSearch.Click += btnItemSearch_Click;
        }

        #endregion

        #region // Events /////////////////////////////////////////////////////

        void gridLotList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (this.NavMenuItemData.IsEdt == false)
                return;

            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                SetLotInfoData(gridM01);
            }
        }

        void gridLotDivList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (this.NavMenuItemData.IsEdt == false)
                return;

            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                SetLotInfoData(gridM10);
            }
        }

        void btnItemSearch_Click(object sender, EventArgs e)
        {
            ItemListRefresh();
        }

        private void gridM01_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName.Equals("CHK"))
            {
                if (gridM01.MainGrid.GetValue(e.RowHandle, "CHK").ToString() == "Y")
                {
                    gridM01.MainGrid.FocusedRowHandle = e.RowHandle;
                    SetLotInfoData(gridM01);
                }
                else
                {
                   
                }
            }
        }

        #endregion

        #region // Init ///////////////////////////////////////////////////////

        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = true,
                Next = false,
                Previous = false,
                Download = false,
                Copy = false,
                Export = false,
                Print = false,
                Preview = false
            });

        }

        protected override void InitControls()
        {
            SetFieldNames();

            txtCode.SetInit(CodeHelpTypeEnum.GetPd1000mv4, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtCode.CodeName });
            txtCode.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtRv.EditValue = param["ITEM_RV"].GetNullToEmpty();
                }
                else
                {
                    txtRv.EditValue = null;
                }
            };
        }

        protected override void InitCombo()
        {
        }

        protected override void InitGrid()
        {
            #region LOT리스트
            gridM01.MainGrid.Init();
            gridM01.MainGrid.AddColumn("CHK", true);
            gridM01.MainGrid.AddColumn("LOT_NO", "로트번호");
            gridM01.MainGrid.AddColumn("ITEM_CD", "품목코드");
            gridM01.MainGrid.AddColumn("ITEM_NM", "품목명");
            gridM01.MainGrid.AddColumn("ITEM_RV", "리비전", HorzAlignment.Center);
            gridM01.MainGrid.AddColumn("ITEM_SIZE", "품목규격", false);
            gridM01.MainGrid.AddColumn("QTY", "수량", HorzAlignment.Center);
            gridM01.MainGrid.AddColumn("LOT_STDT", "생성일자", HorzAlignment.Center);
            gridM01.MainGrid.AddColumn("LOT_SIZE", "로트사이즈", HorzAlignment.Center);

            gridM01.MainGrid.SetRepositoryItemCheckEdit("CHK");
            gridM01.MainGrid.SetEditable("CHK");

            gridM01.MainGrid.BestFitColumns();
            #endregion

            #region 생성정보
            gridM10.ButtonLinkVisible = false;
            gridM10.ButtonUnlinkVisible = false;
            gridM10.ButtonExportVisible = false;
            gridM10.ButtonDeleteVisible = true;
            gridM10.ToolBar.Visible = false;

            gridM10.MainGrid.Init();
            gridM10.MainGrid.ShowFooter = true;
            gridM10.MainGrid.AddColumn("LOT_NO", "로트번호");
            gridM10.MainGrid.AddColumn("ITEM_CD", "품목코드");
            gridM10.MainGrid.AddColumn("ITEM_NM", "품목명");
            gridM10.MainGrid.AddColumn("ITEM_RV", "품목");
            gridM10.MainGrid.AddColumn("QTY", "수량");
            gridM10.MainGrid.AddColumn("LOT_STDT", "생성일자");
            gridM10.MainGrid.AddColumn("LOT_SIZE", "로트사이즈");

            gridM10.MainGrid.EmptyDataTableBinding();
            gridM10.MainGrid.BestFitColumns();
            #endregion
        }

        #endregion

        protected override void DataLoad(object param)
        {
            ItemListRefresh();
        }

        protected override void DataInit()
        {
            txtLotNo.EditValue = "";

            txtCode.Clear();

            gridM10.DataSource = null;
            gridM10.MainGrid.EmptyDataTableBinding();

            txtItemCd.SetEnable(true);
            txtItemCd.Focus();
        }

        #region // Lot List Data Handling ////////////////////////////////////////

        private void ItemListRefresh()
        {
            if (string.IsNullOrEmpty(txtCode.CodeId.GetNullToEmpty()))
            {
                MsgBox.Show("품목을 선택하여 주십시오.");
                return;
            }
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                DataTable dtParams = (new DataParam() {
                                        { "R_CORP_CD", GlobalVar.CorpCd }
                                       ,{ "R_CRUD", "R10" }
                                       ,{ "V_ITEM_CD", txtCode.CodeId }
                                       ,{ "V_ITEM_RV", txtRv.Text }
                                    }).GetDictionaryToDataTable();

                sendValue.USP_PD120140L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    gridM01.DataSource = res.GetData(0);
                    gridM01.BestFitColumns();
                    SetRecords(gridM01.MainGrid.RecordCount);
                    int rowHandle = gridM01.MainGrid.FocusedRowHandle;

                    if (rowHandle > -1)
                    {
                        gridM01.MainGrid.FocusedRowHandle = rowHandle;
                        SetLotInfoData(gridM01);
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }

        #endregion

        #region // Selected Lot Data Handling ////////////////////////////////////////

        private void SetLotInfoData(UserControls.EditListView grid)
        {
            try
            {
                int rowHandle = grid.MainGrid.FocusedRowHandle;

                //LOT정보에 들어있는 품목 정보 표시
                txtItemCd.EditValue = grid.MainGrid.GetValue(rowHandle, "ITEM_CD");
                txtItemRv.EditValue = grid.MainGrid.GetValue(rowHandle, "ITEM_RV");
                txtItemSize.EditValue = grid.MainGrid.GetValue(rowHandle, "ITEM_SIZE");
                txtLotNo.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_NO");
                txtItemNm.EditValue = grid.MainGrid.GetValue(rowHandle, "ITEM_NM");
                txtLotSize.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_SIZE");
                txtLotQty.EditValue = grid.MainGrid.GetValue(rowHandle, "QTY");

                txtLot_Info0.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_INFO0");
                txtLot_Info1.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_INFO1");
                txtLot_Info2.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_INFO2");
                rdoLot_Info3.EditValue = (grid.MainGrid.GetValue(rowHandle, "LOT_INFO3").GetNullToEmpty() == "Y") ? "Y" : "N";
                rdoLot_Info4.EditValue = (grid.MainGrid.GetValue(rowHandle, "LOT_INFO4").GetNullToEmpty() == "Y") ? "Y" : "N";
                txtLot_Info5.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_INFO5");
                txtLot_Info6.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_INFO6");
                txtLot_Info7.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_INFO7");
                txtLot_Info8.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_INFO8");
                txtLot_Info9.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_INFO9");
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        #endregion

        #region // Act Confirm ///////////////////////////////////////////////////

        protected override void ActConfirm()
        {
            List<string> Lots = new List<string>();
            int total_Qty = ChkLotQty();
            
            if (total_Qty == 0)
            {
                MsgBox.Show("로트사이즈보다 큰수로 병합할 수 없습니다.");
                return;
            }

            var lotList = string.Join(";", setLotList(Lots));
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                List<SendDataV2> sendlist = new List<SendDataV2>();
                DataTable dtInfo = new DataTable();

                dtInfo = FuncEx.lcGroupToDataTable(lcGroupCreateLotInfo)
                                .DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                                .DataTableColumnInputData("R_CRUD", "I10")
                                .DataTableColumnInputData("V_ITEM_CD", txtItemCd.EditValue)
                                .DataTableColumnInputData("V_ITEM_RV", txtItemRv.EditValue)
                                .DataTableColumnInputData("V_LOT_LIST", lotList)
                                .DataTableColumnInputData("V_QTY", total_Qty)
                                .DataTableColumnInputData("V_PRE_LOT_NO", txtLotNo.EditValue)
                                .DataTableColumnInputData("V_LOT_SIZE", txtLotSize.EditValue)
                                .DataTableColumnInputData("V_LOTINFO0", txtLot_Info0.EditValue)
                                .DataTableColumnInputData("V_LOTINFO1", txtLot_Info1.EditValue)
                                .DataTableColumnInputData("V_LOTINFO2", txtLot_Info2.EditValue)
                                .DataTableColumnInputData("V_LOTINFO3", rdoLot_Info3.EditValue)
                                .DataTableColumnInputData("V_LOTINFO4", rdoLot_Info4.EditValue)
                                .DataTableColumnInputData("V_LOTINFO5", txtLot_Info5.EditValue)
                                .DataTableColumnInputData("V_LOTINFO6", txtLot_Info6.EditValue)
                                .DataTableColumnInputData("V_LOTINFO7", txtLot_Info7.EditValue)
                                .DataTableColumnInputData("V_LOTINFO8", txtLot_Info8.EditValue)
                                .DataTableColumnInputData("V_LOTINFO9", txtLot_Info9.EditValue)
                                .DataTableColumnInputData("V_GEN_ID", Guid.NewGuid());

                sendlist.Add(new SendDataV2("USP_PD120140L10_A10", dtInfo));
                ReturnData rtn = ProcCall(sendlist);

                if (rtn.success)
                {
                    gridM10.DataSource = rtn.data.GetData(2);
                    gridM10.BestFitColumns();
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }

        #endregion

        #region // Check Lot Size/////////////////////////////////////////////////
        private int ChkLotQty()
        {
            int total_qty = 0;
            int row_qty = 0;
            int lot_size = 0;
            var checkedRows = gridM01.MainGrid.DataTable.Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            foreach (DataRow row in checkedRows)
            {
                row_qty = row["QTY"].GetIntNullToZero();
                if (row_qty > 0)
                {
                    total_qty = total_qty + row_qty;
                }
            }

            lot_size = txtLotSize.EditValue.GetIntNullToZero();

            if (total_qty <= lot_size)
                return total_qty;
            else
                return 0;
        }
        #endregion

        #region // SET LOT LIST///////////////////////////////////////////////////
        private List<string> setLotList(List<string> Lots)
        {
            Lots.Clear();

            var checkedRows = gridM01.MainGrid.DataTable.Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            foreach (DataRow row in checkedRows)
            {
                Lots.Add(row["LOT_NO"].GetNullToEmpty());
            }

            return Lots;
        }
        #endregion
    }
}