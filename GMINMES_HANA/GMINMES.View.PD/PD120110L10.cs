#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD120110L10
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
    public partial class PD120110L10 : BaseForm
    {
        //나뉠 로트 수량(로트수량 분리때 사용)
        List<int> QtyList = new List<int>();

        #region // Constructor ////////////////////////////////////////////////

        public PD120110L10()
        {
            InitializeComponent();

            gridM01.MainGrid.RowClick += gridLotList_RowClick;
            gridM10.MainGrid.RowClick += gridLotDivList_RowClick;
            btnItemSearch.Click += btnItemSearch_Click;
            btnLotDiv.Click += BtnLotDiv_Click;
            btnQtyDiv.Click += BtnQtyDiv_Click;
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
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Copy = false,
                Export = false,
                Print = true,
                Preview = true
            });

        }
        protected override void InitControls()
        {
            SetFieldNames();
            txtItemCd.ReadOnly = true;
            txtItemNm.ReadOnly = true;
            txtItemRv.ReadOnly = true;
            txtItemSize.ReadOnly = true;
            txtLotNo.ReadOnly = true;
            txtLotSize.ReadOnly = true;
            txtLotQty.ReadOnly = true;
        }
        protected override void InitCombo()
        {
        }
        protected override void InitGrid()
        {
            #region LOT리스트
            gridM01.MainGrid.Init();
            gridM01.MainGrid.AddColumn("LOT_NO", "로트번호");
            gridM01.MainGrid.AddColumn("ITEM_CD", "품목코드");
            gridM01.MainGrid.AddColumn("ITEM_NM", "품목명");
            gridM01.MainGrid.AddColumn("ITEM_RV", "리비전", false);
            gridM01.MainGrid.AddColumn("ITEM_SIZE", "품목규격", false);
            gridM01.MainGrid.AddColumn("QTY", "수량", HorzAlignment.Center);
            gridM01.MainGrid.AddColumn("LOT_STDT", "생성일자", HorzAlignment.Center);
            gridM01.MainGrid.AddColumn("LOT_SIZE", "로트사이즈", HorzAlignment.Center);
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

        // 수량으로 분할
        private void BtnQtyDiv_Click(object sender, EventArgs e)
        {
            if (txtLotQty.EditValue.GetIntNullToZero() <= txtQtyDiv.EditValue.GetIntNullToZero())
            {
                MessageBox.Show("현재의 수량보다 더 큰수로 나눌 수 없습니다.");
                return;
            }

            if (txtQtyDiv.EditValue == null)
                return;

            int divNo = (int)Math.Ceiling((double)txtLotQty.EditValue.GetIntNullToZero() / txtQtyDiv.EditValue.GetIntNullToZero());

            string msg = string.Format("로트번호 {0} 의 수량을 {1} 사이즈로 {2} 분할합니다.\r\n{2} 개의 로트번호가 생성됩니다.", txtLotNo.Text, txtQtyDiv.EditValue, divNo);

            if (DialogResult.Cancel == MessageBox.Show(msg, "확인", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation))
            {
                return;
            }

            ShowWait();

            try
            {
                List<SendDataV2> sendlist = new List<SendDataV2>();
                DataTable dtInfo = new DataTable();
                dtInfo = FuncEx.lcGroupToDataTable(lcGroupCreateLotInfo)
                                .DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                                .DataTableColumnInputData("R_CLS", "10")
                                .DataTableColumnInputData("V_ITEM_CD", txtItemCd.EditValue)
                                .DataTableColumnInputData("V_ITEM_RV", txtItemRv.EditValue)
                                .DataTableColumnInputData("V_QTY", txtLotQty.EditValue)
                                .DataTableColumnInputData("V_PRE_LOT_NO", txtLotNo.EditValue)
                                .DataTableColumnInputData("V_LOT_SIZE", txtQtyDiv.EditValue)
                                .DataTableColumnInputData("V_LOTINFO0", txtLot_Info0.EditValue)
                                .DataTableColumnInputData("V_LOTINFO1", txtLot_Info1.EditValue)
                                .DataTableColumnInputData("V_LOTINFO2", txtLot_Info2.EditValue)
                                .DataTableColumnInputData("V_LOTINFO3", rdoLot_Info3.EditValue)
                                .DataTableColumnInputData("V_LOTINFO4", rdoLot_Info4.EditValue)
                                .DataTableColumnInputData("V_LOTINFO5", txtLot_Info5.EditValue)
                                .DataTableColumnInputData("V_LOTINFO6", txtLot_Info6.EditValue)
                                .DataTableColumnInputData("V_LOTINFO7", txtLot_Info7.EditValue)
                                .DataTableColumnInputData("V_LOTINFO8", txtLot_Info8.EditValue)
                                .DataTableColumnInputData("V_LOTINFO9", txtLot_Info9.EditValue);

                sendlist.Add(new SendDataV2("USP_PD120110L10_R10", dtInfo));
                ReturnData rtn = ProcCall(sendlist);

                if (rtn.success)
                {
                    gridM10.DataSource = rtn.data.GetData(2);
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
                CloseWait();
            }

            txtQtyDiv.Clear();
            txtLotDiv.Clear();

            ItemListRefresh();
        }

        // 로트수로 분할
        private void BtnLotDiv_Click(object sender, EventArgs e)
        {
            QtyList.Clear();

            if (txtLotQty.EditValue.GetIntNullToZero() <= txtLotDiv.EditValue.GetIntNullToZero())
            {
                MessageBox.Show("현재의 수량보다 더 큰수로 나눌 수 없습니다.");
                return;
            }

            if (txtLotDiv.EditValue == null)
                return;

            CalcLotQty(txtLotQty.EditValue.GetDoubleNullToZero(), txtLotDiv.EditValue.GetDoubleNullToZero());

            if (QtyList.Count <= 1)
            {
                MessageBox.Show("더 이상 나눌 수 없습니다.");
                return;
            }

            string msg = string.Format("로트번호 {0} 의 수량 {1} 개를 {2} 분할합니다.\r\n{2} 개의 로트번호가 생성됩니다.", txtLotNo.Text, txtLotQty.EditValue, QtyList.Count);

            if (DialogResult.Cancel == MessageBox.Show(msg, "확인", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation))
            {
                return;
            }

            ShowWait();

            try
            {
                var qtys = string.Join(";", QtyList);

                List<SendDataV2> sendlist = new List<SendDataV2>();
                DataTable dtInfo = new DataTable();

                dtInfo = FuncEx.lcGroupToDataTable(lcGroupCreateLotInfo)
                                .DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                                .DataTableColumnInputData("R_CLS", "20")
                                .DataTableColumnInputData("V_ITEM_CD", txtItemCd.EditValue)
                                .DataTableColumnInputData("V_ITEM_RV", txtItemRv.EditValue)
                                .DataTableColumnInputData("V_DIV_SPL", txtLotDiv.EditValue)
                                .DataTableColumnInputData("V_QTY_LIST", qtys)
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
                                .DataTableColumnInputData("V_LOTINFO9", txtLot_Info9.EditValue);

                sendlist.Add(new SendDataV2("USP_PD120110L10_R10", dtInfo));

                ReturnData rtn = ProcCall(sendlist);

                if (rtn.success)
                {
                    gridM10.DataSource = rtn.data.GetData(QtyList.Count + 1);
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
                CloseWait();
            }

            txtQtyDiv.Clear();
            txtLotDiv.Clear();

            ItemListRefresh();
        }

        protected override void DataInit()
        {
            txtItemCd.EditValue = "";
            txtItemRv.EditValue = "";
            txtLotNo.EditValue = "";

            gridM10.DataSource = null;
            gridM10.MainGrid.EmptyDataTableBinding();

            txtItemCd.SetEnable(true);
            txtItemCd.Focus();
        }

        #region // Lot List Data Handling ////////////////////////////////////////

        private void ItemListRefresh()
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                DataTable dtParams = (new DataParam() {
                                        { "R_CORP_CD", GlobalVar.CorpCd }
                                       ,{ "V_ITEM_NM", txtName.Text}
                                       ,{ "V_ITEM_CD", txtCode.Text}
                                       ,{ "V_LOT_NO", txtLot.Text}
                                    }).GetDictionaryToDataTable();

                sendValue.USP_PD120110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    gridM01.DataSource = res.GetData(0);
                    gridM01.BestFitColumns();
                    SetRecords(gridM01.MainGrid.RecordCount);
                    int rowHandle = gridM01.MainGrid.FocusedRowHandle;

                    //gridM10.DataSource = null;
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

                if (grid == gridM01)
                {
                    txtLot_Info1.EditValue = string.Format("기존로트번호 : {0}", gridM01.MainGrid.GetValue(rowHandle, "LOT_NO"));
                }
                else
                {
                    txtLot_Info1.EditValue = grid.MainGrid.GetValue(rowHandle, "LOT_INFO1");
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // Get Lot Qty For LotDiv ////////////////////////////////////////
        private void CalcLotQty(double totQty, double lotQty)
        {
            int qty = 0;

            if (lotQty == 0)
            {
                //계산종료
            }
            else
            {
                qty = (int)Math.Ceiling(totQty / lotQty);
                QtyList.Add(qty);

                CalcLotQty(totQty - qty, lotQty - 1);
            }
        }
        #endregion
    }
}