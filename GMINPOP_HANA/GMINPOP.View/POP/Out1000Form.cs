using DevExpress.XtraLayout;
using GMINPOP.View.Bases;
using GMINPOP.View.Controls;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMINPOP.Util;
using System.Dynamic;
using GMINPOP.Models;
using GMINPOP.View.Interfaces;
using GMINPOP.Util.Handler;

using DevExpress.Utils;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Base;

namespace GMINPOP.View.POP
{
    public partial class Out1000Form : BasePOPForm, IBaseForm
    {
        DataTable dtScan = new DataTable();

        public int lotinfo = 0;
        DataTable dtSerial = new DataTable();
        Dictionary<int, DataTable> dicSerial = new Dictionary<int, DataTable>();
        bool dataProc = false;

        /// <summary>
        /// 멤버변수
        /// 이동요청 To 창고코드
        /// </summary>
        public string mToWaCd = string.Empty;
        public bool isLot;

        public string PopupMessage
        {
            set
            {
                lblScan.Text = value;
            }
        }

        public Out1000Form()
        {
            InitializeComponent();
            GlobalVar.selectedPdirCls = "200";

            gridEx.RowCellClick += GridEx_RowCellClick;
            gridEx.CellValueChanged += GridEx_CellValueChanged;
            gridEx1.CellValueChanged += GridEx1_CellValueChanged;

            this.Shown += (object sender, EventArgs e) =>
            {
                mToWaCd = this.ParamData.GetNullToEmpty();
            };

        }

        #region // Grid Init //
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.Editable = true;
            //gridEx.ViewType = GridControls.GridEx.GridViewType.BandedGridView;
            gridEx.ShowGroupPanel = false;
            gridEx.AddColumn("SEL_YN", false);
            gridEx.AddColumn("EDIR_NO", "출고지시번호", false);
            gridEx.AddColumn("EDIR_SQ", "출고지시순번", false);
            gridEx.AddColumn("ITEM_CD", "제품코드");
            gridEx.AddColumn("ITEM_NM", "제품명");
            gridEx.AddColumn("QTY", "지시 수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridEx.AddColumn("OUT_QTY", "기출고 수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridEx.AddColumn("CUR_QTY", "출고 수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridEx.AddColumn("ITEM_RV", "제품리비전", false);
            gridEx.AddColumn("ITEM_SIZE", "규격");
            gridEx.AddColumn("SUB_SIZE", "하위규격");
            gridEx.AddColumn("EDIR_VEND_NM", "출고업체명", HorzAlignment.Near);
            gridEx.AddColumn("REQ_POSI", "납품장소", HorzAlignment.Near);
            gridEx.AddColumn("RCV_REPR", "납품정보", HorzAlignment.Far);
            gridEx.AddColumn("TRNS_EMP_NO", "출고담당자", false);
            gridEx.AddColumn("TRNS_EMP_NM", "출고담당자", false);
            gridEx.AddColumn("EDIR_VEND_NO", "출고업체코드", false);
            gridEx.AddColumn("REMK", "납품비고", HorzAlignment.Far);

            gridEx.SetRepositoryItemSpinEdit("QTY", "n2", null, true);
            gridEx.SetEditable(true,
                "CUR_QTY"
                );
            gridEx.SetRepositoryItemSpinEdit("CUR_QTY", "n2");
            gridEx.EmptyDataTableBinding(true);

            gridEx1.Init();
            gridEx1.Editable = true;
            gridEx1.ShowGroupPanel = false;
            gridEx1.AddColumn("CHK", true);
            gridEx1.AddColumn("LOT_NO", "로트No");
            gridEx1.AddColumn("EOUT_QTY", "선택수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridEx1.AddColumn("LOT_QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridEx1.AddColumn("LOT_SIZE", "로트사이즈", false);
            gridEx1.AddColumn("LOT_STDT", "로트생성일", HorzAlignment.Center);
            gridEx1.SetRepositoryItemCheckEdit("CHK");
            gridEx1.EmptyDataTableBinding(true);
            gridEx1.SetEditable(true,
                "CHK"
                );
            gridEx1.SetEditable("EOUT_QTY");
            gridEx1.BestFitColumns();
            IsGridLoad = true;
        }
        #endregion

        #region // 데이터 핸들링 //
        /// <summary>
        /// 좌측 그리드 조회
        /// </summary>
        protected override void DataInit()
        {
            List<SendDataV2> list = new List<SendDataV2>();

            // 출고지시서 상세
            list.Add(new SendDataV2("USP_PPU10010L10_R10", new DataTable().RowAdd()
                                  .DataTableColumnInputData("R_CRUD", "R30")
                                  .DataTableColumnInputData("V_EDIR_NO", mPdirNo)
                                  .DataTableColumnInputData("V_EDIR_SQ", mPdirSq)
                                ));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                DataTable dt = rtn.data.GetData(0);
                dt.Columns.Add("CUR_QTY", typeof(decimal));

                foreach (DataRow row in dt.Rows)
                {
                    row["CUR_QTY"] = row["QTY"].GetDecimalNullToZero() - row["OUT_QTY"].GetDecimalNullToZero();
                }

                if (!(bool)this.ParamData)
                {
                    gridEx1.Dispose();
                    lcItem_Put_Qty.Dispose();
                    lcItemReq_Qty.Dispose();
                    txtselQty.Dispose();
                    txtReq_Qty.Dispose();

                    gridEx.DataSource = dt;
                    gridEx.BestFitColumns();
                }

                else
                {

                    //dt.Columns.Add("CUR_UPR", typeof(decimal));
                    //dt.Columns.Add("CUR_AMT", typeof(decimal), "CUR_QTY * CUR_UPR");
                    dt.Columns.Add("Lot_Info", typeof(int));
                    
                    txtReq_Qty.EditValue = dt.Rows[0]["CUR_QTY"].ToString();

                    gridEx.DataSource = dt;
                    gridEx.BestFitColumns();

                    //우측 그리드 조회
                    DataInit2();
                }
            }
        }

        /// <summary>
        /// 우측 그리드 조회
        /// </summary>
        private void DataInit2()
        {
            ShowWait();
            DataRequest req2 = null;
            DataResult res2 = null;

            try
            {
                req2 = new DataRequest();

                object sitemcd = gridEx.GetValue(gridEx.FocusedRowHandle, "ITEM_CD");
                if (sitemcd == null)
                    return;

                List<SendDataV2> list = new List<SendDataV2>();

                // 출고지시서 상세
                list.Add(new SendDataV2("USP_PPU10010L10_R10", new DataTable().RowAdd()
                                      .DataTableColumnInputData("R_CRUD", "R40")
                                      .DataTableColumnInputData("V_ITEM_CD", sitemcd)
                                    ));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataTable dt = rtn.data.GetData(0);
                    gridEx1.DataSource = dt;

                    gridEx1.BestFitColumns();
                    txtselQty.EditValue = calcTotalQty();
                }
            }
            catch (Exception ex)
            {
                PopupMessage = LogMessage(FuncEx.LogType.ERROR, ex.ToString());
            }
            finally
            {
                if (req2 != null) { req2.Dispose(); req2 = null; }
                if (res2 != null) { res2.Dispose(); res2 = null; }
                CloseWait();
            }
        }

        /// <summary>
        /// 데이터 저장
        /// </summary>
        protected void DataSave()
        {
            try
            {
                if (txtselQty.Text == "")
                {
                    txtselQty.Text = "0";
                }
                if (txtReq_Qty.Text == "")
                {
                    txtReq_Qty.Text = "0";
                }

                //로트 관리 제품이면
                if ((bool)this.ParamData)
                {
                    //선택수량과 입력수량이 일치하면
                    if (Convert.ToDecimal(txtReq_Qty.Text) == Convert.ToDecimal(txtselQty.Text))
                    {
                        var chekedRows = gridEx1.DataTable.Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
                        //체크된 열이 있으면
                        if (chekedRows.Any())
                        {
                            ShowWait();

                            DataRequest req = null;
                            DataResult res = null;
                            DataTable dtMsst = new DataTable();
                            DataTable getdt = new DataTable();
                            try
                            {
                                req = new DataRequest();
                                //DataTable Lotinfo = CodeHelp.GetData(PD1200M_LOTINFO)    
                                dtMsst = dtMsst.DataTableColumnInputData2("R_CRUD", "R10");
                                List<SendDataV2> list1 = new List<SendDataV2>();
                                list1.Add(new SendDataV2("USP_PD450150L10_A09", dtMsst));
                                ReturnData rtn1 = ProcCall(list1);
                                int Lotinfo = 0;
                                if (rtn1.success)
                                {
                                    Lotinfo = Convert.ToInt32(rtn1.data.GetData(0).Rows[0]["LOT_INFO"]);
                                }

                                req = null;
                                res = null;
                                DataTable dtt = gridEx.DataTable.Copy();
                                DataRow dr = dtt.Rows[0];
                                DataTable gridCopyItem = chekedRows.CopyToDataTable().SetParaRename()
                                                            .DataTableColumnInputData("R_CRUD", "I10")
                                                            .DataTableColumnInputData("V_EDIR_NO", dr["EDIR_NO"].GetNullToEmpty())
                                                            .DataTableColumnInputData("V_EDIR_SQ", dr["EDIR_SQ"].GetNullToZero())
                                                            .DataTableColumnInputData("V_LOT_INFO", Lotinfo)
                                                            ;

                                //그리드값 저장
                                List<SendDataV2> list = new List<SendDataV2>();
                                list.Add(new SendDataV2("USP_PD450150L10_A10", gridCopyItem));

                                ReturnData rtn = ProcCall(list);
                                this.lotinfo = Lotinfo;
                                if (rtn.success)
                                {
                                    //출하등록
                                    if (CreateOut(lotinfo))
                                    {
                                        //수불전표생성
                                        if (CreateVoucher(gridCopyItem))
                                        {
                                            ShowMsgBox("처리 되었습니다.");
                                            this.DialogResult = DialogResult.OK;
                                            btnClear.PerformClick();

                                            Message = LogMessage(FuncEx.LogType.NORMAL, $"정상적으로 출고 처리 하였습니다.");

                                            DataInit();
                                            dataProc = true;

                                            //출고지시서 리스트 재조회
                                            WorkOrOut = "OUT";
                                            PRIRLoad(GlobalVar.selectedDepart, "");

                                            FormClose();
                                        }
                                        else
                                        {
                                            ShowMsgBox("수불전표 생성에 실패했습니다.");
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        ShowMsgBox("출하정보 생성에 실패했습니다.");
                                    }
                                }
                                else
                                {
                                    PopupMessage = LogMessage(FuncEx.LogType.ERROR, rtn.errorMessage.Substring(0, 23));
                                    return;
                                }

                            }
                            catch (Exception ex)
                            {
                                PopupMessage = LogMessage(FuncEx.LogType.ERROR, ex.ToString());
                            }
                            finally
                            {
                                if (req != null) { req.Dispose(); req = null; }
                                if (res != null) { res.Dispose(); res = null; }
                                CloseWait();
                            }
                        }

                        //체크된 열이 없으면
                        else
                        {
                            PopupMessage = LogMessage(FuncEx.LogType.ERROR, "Lot항목을 선택해주시기 바랍니다.");
                            return;
                        }
                    }
                    //선택수량과 입력수량이 일치하지 않으면
                    else
                    {
                        PopupMessage = LogMessage(FuncEx.LogType.ERROR, "선택수량과 입력수량이 일치하지 않습니다. 다시 선택해주세요.");
                        return;
                    }
                }
                //로트관리 제품이 아니면
                else
                {
                    List<SendDataV2> list = new List<SendDataV2>();

                    DataTable dt = gridEx.DataTable.Copy();

                    var groupItem = dt.AsEnumerable();
                    //.Where(row => row["CUR_QTY"].GetIntNullToZero() > 0);

                    if (groupItem.Any())
                    {
                        DataTable dtItem = groupItem.CopyToDataTable();

                        #region POP제품수불전표생성(수불구분 파라미터) - 제품수불전표

                        list.Add(new SendDataV2("USP_PPU20110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_EDIR_NO", mPdirNo)
                        .DataTableColumnInputData("V_WACD", GlobalVar.WaCd)
                        .DataTableColumnInputData("V_EIOB_ORG_NO", GlobalVar.selectedDepart)
                        .DataTableColumnInputData("V_EIOB_EMP_NO", mWorker)
                        .DataTableColumnInputData("V_EIOB_VEND_NO", dtItem.AsEnumerable().First()["EDIR_VEND_NO"].GetNullToEmpty())
                        .DataTableColumnInputData("V_EIOB_CLS", "50") //납품출고
                        , "RTN_KEY", "USP_PPU20110L10_A10", "V_EIOB_NO"
                        ));

                        list.Add(new SendDataV2("USP_PPU20110L10_A10", dtItem.SetParaRename()
                            .DataTableColumnInputData("R_CRUD", "I20")
                        ));
                    }
                    #endregion

                    ReturnData rtn = ProcCall(list);

                    if (rtn.success)
                    {
                        Message = LogMessage(FuncEx.LogType.NORMAL, $"정상적으로 출고 처리 하였습니다.");

                        btnClear.PerformClick();

                        DataInit();

                        dataProc = true;
                    }
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        #region // 바코드 스캔 //
        public void Port1Rcv3(string data)
        {
            Scan(data);
        }

        private void Scan(string data)
        {
            string reScanData = string.Empty;
            reScanData = data;
            GlobalVar.isscan = true;
            int rowcnt = 0;
            try
            {
                DataTable dt = gridEx1.DataSource as DataTable;

                int rowIndex = -1;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["LOT_NO"].ToString().Equals(data))
                    {
                        rowIndex = dt.Rows.IndexOf(row);
                        break;
                    }
                }
                if (rowIndex == -1)
                {
                    ShowMsgBox("해당 로트번호와 일치하는 제품이 존재하지 않습니다. 다른 제품을 스캔하여 주십시오.");
                    return;
                }

                if (gridEx1.GetValue(rowIndex, "CHK").GetNullToEmpty() == "false")
                {
                    gridEx1.SetValue(rowIndex, "CHK", "N");
                }

                if (gridEx1.GetValue(rowIndex, "CHK").GetNullToEmpty() == "N")
                {
                    gridEx1.SetValue(rowIndex, "CHK", "Y");
                    GlobalVar.isscan = false;
                }
                else
                {
                    gridEx1.SetValue(rowIndex, "CHK", "N");
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 이벤트 처리기 //
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            GlobalVar.selectedPdirCls = "30";
            WorkOrOut = "OUT";
            if (dataProc)
            {
                this.DialogResult = DialogResult.OK;
                PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
                
                PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
            }

        }

        private void GridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Column.FieldName != "DX$CheckboxSelectorColumn")
            {
                bool check = gridEx.GetValue(gridEx.FocusedRowHandle, "DX$CheckboxSelectorColumn").GetBoolNullToFalse();

                if (check)
                {
                    gridEx.MainView.UnselectRow(gridEx.FocusedRowHandle);
                }
                else
                {
                    gridEx.MainView.SelectRow(gridEx.FocusedRowHandle);
                }

                PopupMessage = "선택된 " + e.Column.Caption + Environment.NewLine + e.CellValue.GetNullToEmpty();
            }

            if ((bool)this.ParamData)
            {
                int rowHandle = gridEx.FocusedRowHandle;
                txtReq_Qty.EditValue = gridEx.DataTable.Rows[rowHandle]["CUR_QTY"].GetDecimalNullToZero();

                DataInit2();
            }
        }

        private void GridEx_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            try
            {
                int rowHandle = gridEx.FocusedRowHandle;
                decimal cur_qty = gridEx.DataTable.Rows[rowHandle]["CUR_QTY"].GetDecimalNullToZero();

                txtReq_Qty.EditValue = cur_qty;
                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void GridEx1_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            decimal sel_qty = 0;
            decimal lot_qty = 0;
            if (e.Column.FieldName.Equals("CHK"))
            {
                if (gridEx1.GetValue(e.RowHandle, "CHK").ToString() == "Y")
                {
                    sel_qty = txtselQty.EditValue.GetDecimalNullToZero();
                    lot_qty = setEoutQty(gridEx1.GetValue(e.RowHandle, "LOT_QTY").GetDecimalNullToZero());
                    gridEx1.SetValue(e.RowHandle, "EOUT_QTY", lot_qty);

                    sel_qty = sel_qty + lot_qty;
                    txtselQty.EditValue = sel_qty;
                }
                else
                {
                    sel_qty = txtselQty.EditValue.GetDecimalNullToZero();
                    lot_qty = gridEx1.GetValue(e.RowHandle, "EOUT_QTY").GetDecimalNullToZero();
                    gridEx1.SetValue(e.RowHandle, "EOUT_QTY", 0);

                    sel_qty = sel_qty - lot_qty;
                    txtselQty.EditValue = sel_qty;
                }
            }

            gridEx1.UpdateCurrentRow();
            txtselQty.EditValue = calcTotalQty();
            gridEx1.Update();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dtSerial = new DataTable();

            foreach (DataRow row in gridEx.DataTable.Rows)
            {
                row["CUR_QTY"] = 0;
            }

            dicSerial.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                //출고지시번호가 없으면
                if (mPdirNo == "")
                {
                    PopupMessage = LogMessage(FuncEx.LogType.ERROR, $"출고지시번호가 없습니다.");
                    return;
                }

                //TODO : 출하하려는 수량이 지시수량보다 많으면
                foreach (DataRow row in gridEx.DataTable.Rows)
                {
                    if (row["CUR_QTY"].GetDecimalNullToZero() > row["QTY"].GetDecimalNullToZero() - row["OUT_QTY"].GetDecimalNullToZero())
                    {
                        PopupMessage = LogMessage(FuncEx.LogType.ERROR, "지시수량보다 출고하려는 수량이 많습니다.");
                        return;
                    }
                }

                DataSave();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 수량계산 //
        private decimal setEoutQty(decimal lot_Qty)
        {
            decimal eout_qty = 0;
            decimal req_total = txtReq_Qty.EditValue.GetDecimalNullToZero();
            decimal sel_total = txtselQty.EditValue.GetDecimalNullToZero();

            if (lot_Qty >= req_total - sel_total)
            {
                eout_qty = req_total - sel_total;
            }
            else
            {
                eout_qty = lot_Qty;
            }
            return eout_qty;
        }


        private decimal calcTotalQty()
        {
            decimal total_qty = 0;
            decimal row_qty = 0;
            var rows = gridEx1.DataTable.Copy().AsEnumerable();

            gridEx1.MainGrid.BeginUpdate();
            foreach (DataRow row in rows)
            {
                row_qty = row["EOUT_QTY"].GetDecimalNullToZero();
                if (row_qty > 0)
                {
                    row["CHK"] = "Y";

                    total_qty = total_qty + row_qty;
                    row.AcceptChanges();
                }
            }
            gridEx1.MainGrid.EndUpdate();

            return total_qty;
        }
        #endregion

        private void FormClose()
        {
            Close();
            GlobalVar.selectedPdirCls = "30";
        }

        private bool CreateOut(int Lotinfo)
        {
            DataRequest req = null;
            DataResult res = null;
            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            decimal totqty = 0;
            totqty = Convert.ToDecimal(txtReq_Qty.Text);
            DataTable dtMst = new DataTable();
            DataTable dtDtl = new DataTable();

            DataRow drq = gridEx.DataTable.Copy().Rows[0];

            dtMst = dtMst.DataTableColumnInputData2("R_CRUD", "I10")
                                                     .DataTableColumnInputData("V_UNIT_NM", "BOX")
                                                     .DataTableColumnInputData("V_DEL_YN", "N")
                                                     .DataTableColumnInputData("V_EDIR_VEND_NO", drq["EDIR_VEND_NO"].ToString());

            dtDtl = dtDtl.DataTableColumnInputData2("R_CRUD", "I10")
                                                     .DataTableColumnInputData("V_TOT_QTY", totqty)
                                                     .DataTableColumnInputData("V_ITEM_CD", drq["ITEM_CD"].ToString())
                                                     .DataTableColumnInputData("V_ITEM_RV", drq["ITEM_RV"].ToString())
                                                     .DataTableColumnInputData("V_OUT_QTY", drq["CUR_QTY"].GetDecimalNullToZero())
                                                     .DataTableColumnInputData("V_LOT_INFO", Lotinfo)
                                                     .DataTableColumnInputData("V_EDIR_NO", drq["EDIR_NO"].ToString())
                                                     .DataTableColumnInputData("V_EDIR_SQ", drq["EDIR_SQ"].ToString())
                                                     .DataTableColumnInputData("V_REMK", drq["REMK"].ToString());


            sendValue.USP_PD460110E10_A10 = new object[] { dtMst, "V_PACK_NO" };
            sendValue.USP_PD460110E10_A20 = dtDtl;

            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);
            if (!res.IsError)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region // 출고전표 생성 //
        private bool CreateVoucher(DataTable lotDt)
        {
            List<SendDataV2> listm = new List<SendDataV2>();

            DataTable dt = gridEx.DataTable.Copy();

            var groupItem = dt.AsEnumerable();
            //.Where(row => row["CUR_QTY"].GetIntNullToZero() > 0);

            if (groupItem.Any())
            {
                DataTable dtItem = groupItem.CopyToDataTable();

                listm.Add(new SendDataV2("USP_PPU20110L10_A10", new DataTable().RowAdd()
                .DataTableColumnInputData("R_CRUD", "I10")
                .DataTableColumnInputData("V_EDIR_NO", mPdirNo)
                .DataTableColumnInputData("V_WACD", GlobalVar.WaCd)
                .DataTableColumnInputData("V_EIOB_ORG_NO", GlobalVar.selectedDepart)
                .DataTableColumnInputData("V_EIOB_EMP_NO", mWorker)
                .DataTableColumnInputData("V_EIOB_VEND_NO", dtItem.AsEnumerable().First()["EDIR_VEND_NO"].GetNullToEmpty())
                .DataTableColumnInputData("V_EIOB_CLS", "50") //납품출고
                , "RTN_KEY", "USP_PPU20110L10_A10", "V_EIOB_NO"
                ));

                listm.Add(new SendDataV2("USP_PPU20110L10_A10", dtItem.SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "I20")
                ));

                ReturnData rtnm = ProcCall(listm);
                if (rtnm.success)
                {
                    List<SendDataV2> listd = new List<SendDataV2>();


                    listd.Add(new SendDataV2("USP_POP_LOT_RNP", lotDt
                    .DataTableColumnInputData("R_CLS", "80")
                    .DataTableColumnInputData("V_EIOB_NO", rtnm.data.GetData(1).Rows[0]["RTN_KEY"].GetNullToEmpty())
                    .DataTableColumnInputData("V_EIOB_SQ", rtnm.data.GetData(1).Rows[0]["RTN_SQ"].GetNullToEmpty())
                    ));

                    ReturnData rtn = ProcCall(listd);
                    if (rtn.success)
                    {
                        return true;
                    }
                    else return false;
                }
            }

            return false;
        }

        #endregion
    }
}
