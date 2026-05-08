#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD110150L10
// Description  : 외주가공 발주등록폼
// Create By    : 2017.12.19 안경은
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
using System.Text.RegularExpressions;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;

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

namespace GMINMES.View.PD
{
    public partial class PD110150L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        DataParam datas = null;
        public int lotinfo = 0;
        #endregion

        public PD110150L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridEx.RowClick += GridEx_RowClick;
            gridEx.CellValueChanged += GridEx_CellValueChanged;
            btnAutoinput.Click += btnAutoinput_Click;

            lcItemAutoClick.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        }

        #region 이벤트처리기
        private void GridEx_RowClick(object sender, RowClickEventArgs e)
        {
            if (this.NavMenuItemData.IsEdt == false)
                return;

            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                SetLotInfoData();
            }
        }

        private void btnAutoinput_Click(object sender, EventArgs e)
        {
            int rowcnt = 0;

            int lotcnt = 0;
            //rowcnt = gridEx.DataTable.Rows;
            for (int i = 1; i < rowcnt; ++i)
            {
                if (Convert.ToInt32(txtMtrq_Qty.Text) < lotcnt)
                {
                    return;
                }
                else
                {
                    gridEx.SetValue(i - 1, 0, true);
                    lotcnt += Convert.ToInt32(gridEx.DataTable.Rows[i]["LOT_CNT"]);
                }
            }
        }

        private void GridEx_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            decimal sel_qty = 0;
            decimal lot_qty = 0;
            if (e.Column.FieldName.Equals("CHK"))
            {
                if (gridEx.GetValue(e.RowHandle, "CHK").ToString() == "Y")
                {
                    sel_qty = txtSel_Qty.EditValue.GetDecimalNullToZero();
                    lot_qty = setPutQty(gridEx.GetValue(e.RowHandle, "LOT_QTY").GetDecimalNullToZero());
                    gridEx.SetValue(e.RowHandle, "PUT_QTY", lot_qty);

                    sel_qty = sel_qty + lot_qty;
                    txtSel_Qty.EditValue = sel_qty;
                }
                else
                {
                    sel_qty = txtSel_Qty.EditValue.GetDecimalNullToZero();
                    lot_qty = gridEx.GetValue(e.RowHandle, "PUT_QTY").GetDecimalNullToZero();
                    gridEx.SetValue(e.RowHandle, "PUT_QTY", 0);

                    sel_qty = sel_qty - lot_qty;
                    txtSel_Qty.EditValue = sel_qty;
                }
            }

            gridEx.UpdateCurrentRow();
            txtSel_Qty.EditValue = calcTotalQty();
            gridEx.Update();
            //if(e.Column.FieldName.Equals("PUT_QTY"))
            //{
            //    gridEx.UpdateCurrentRow();
            //    txtSel_Qty.EditValue = calcTotalQty();
            //}
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = false,
                SaveAndClose = true,
                SaveAndNew = false,
                Delete = true,
                Confirm = true,
                Cancel = false,
                Next = false,
                Previous = false,
                Download = false,
                Copy = false,
                Refresh = false,
                Export = false,
                Print = false,
                Preview = false
            });

        }

        protected override void InitControls()
        {
            // 라벨처리
            SetFieldNames();

            // 입력금지
            lupItemCd.EditValue = "";
            lupItemRv.EditValue = "";
            lupItemSize.EditValue = "";
            lupItemCd.SetEnable(false);
            lupItemRv.SetEnable(false);
            lupItemSize.SetEnable(false);


            datPdStdt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

            txtLotInfo0.Clear();
            txtLotInfo1.Clear();
            txtLotInfo2.Clear();
            txtLotInfo3.Clear();
            txtLotInfo4.Clear();
            txtLotInfo5.Clear();
            txtLotInfo6.Clear();
            txtLotInfo7.Clear();
            txtLotInfo8.Clear();
            txtLotInfo9.Clear();
            txtSel_Qty.Clear();
            txtMtrq_Qty.Clear();

            datPdStdt.ReadOnly = true;
            txtLotInfo0.ReadOnly = true;
            txtLotInfo1.ReadOnly = true;
            txtLotInfo2.ReadOnly = true;
            txtLotInfo3.ReadOnly = true;
            txtLotInfo4.ReadOnly = true;
            txtLotInfo5.ReadOnly = true;
            txtLotInfo6.ReadOnly = true;
            txtLotInfo7.ReadOnly = true;
            txtLotInfo8.ReadOnly = true;
            txtLotInfo9.ReadOnly = true;
            txtSel_Qty.ReadOnly = true;
            txtMtrq_Qty.ReadOnly = true;

            this.Text = "LOT자재투입";
        }


        protected override void InitCombo()
        {
        }
        protected override void InitGrid()
        {
            try
            {
                gridEx.Init();
                gridEx.AddColumn("CHK", true);
                gridEx.AddColumn("LOT_NO", "로트번호", HorzAlignment.Center);
                gridEx.AddColumn("MTRQ_NO", false);
                gridEx.AddColumn("MTRQ_SQ", false);
                gridEx.AddColumn("LOT_INFO0", false);
                gridEx.AddColumn("LOT_INFO1", false);
                gridEx.AddColumn("LOT_INFO2", false);
                gridEx.AddColumn("LOT_INFO3", false);
                gridEx.AddColumn("LOT_INFO4", false);
                gridEx.AddColumn("LOT_INFO5", false);
                gridEx.AddColumn("LOT_INFO6", false);
                gridEx.AddColumn("LOT_INFO7", false);
                gridEx.AddColumn("LOT_INFO8", false);
                gridEx.AddColumn("LOT_INFO9", false);
                gridEx.AddColumn("PUT_QTY", "투입수량", HorzAlignment.Center , FormatType.Numeric,"n2");
                gridEx.AddColumn("LOT_QTY", "현재수량", HorzAlignment.Center, FormatType.Numeric, "n2");
                gridEx.AddColumn("LOT_SIZE", "로트사이즈", HorzAlignment.Center);
                gridEx.AddColumn("LOT_STDT", "로트생성일", HorzAlignment.Center);

                gridEx.SetRepositoryItemCheckEdit("CHK");
                gridEx.SetEditable("CHK");
                gridEx.SetEditable("PUT_QTY");

                gridEx.BestFitColumns();

                gridEx.SetVisible(false
                , "ITEM_RV"
                , "ITEM_SIZE"
                , "MTRQ_NO"
                , "MTRQ_SQ"
                , "LOT_INFO0"
                , "LOT_INFO1"
                , "LOT_INFO2"
                , "LOT_INFO3"
                , "LOT_INFO4"
                , "LOT_INFO5"
                , "LOT_INFO6"
                , "LOT_INFO7"
                , "LOT_INFO8"
                , "LOT_INFO9"
                );
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void DataInit()
        {
            
            btnAutoinput.Visible = false;

        }
        #endregion

        #region // 데이터핸들링 //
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

            // 작업지시서-> 발주처리
            try
            {
                req = new DataRequest();

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename();
                datas = param as DataParam;
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110150L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        this.EditMode = EditModeEnum.Modify;
                        //dr.lcGroupBind(lc);
                        lupItemCd.NullText = dtParams.Rows[0]["V_PART_CD"].ToString();
                        lupItemRv.NullText = dtParams.Rows[0]["V_PART_RV"].ToString();
                        //lupItemSize.NullText = dr["ITEM_SIZE"].ToString();
                        datPdStdt.Text = dr["LOT_STDT"].ToString();
                        txtLotInfo0.Text = dr["LOT_INFO0"].ToString();
                        txtLotInfo1.Text = dr["LOT_INFO1"].ToString();
                        txtLotInfo2.Text = dr["LOT_INFO2"].ToString();
                        txtLotInfo3.Text = dr["LOT_INFO3"].ToString();
                        txtLotInfo4.Text = dr["LOT_INFO4"].ToString();
                        txtLotInfo5.Text = dr["LOT_INFO5"].ToString();
                        txtLotInfo6.Text = dr["LOT_INFO6"].ToString();
                        txtLotInfo7.Text = dr["LOT_INFO7"].ToString();
                        txtLotInfo8.Text = dr["LOT_INFO8"].ToString();
                        txtLotInfo9.Text = dr["LOT_INFO9"].ToString();
                        txtMtrq_Qty.Text = dtParams.Rows[0]["V_TREQ_QTY"].ToString();
                        gridEx.DataSource = res.GetData(0);
                        gridEx.BestFitColumns();


                        txtSel_Qty.EditValue = calcTotalQty();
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
                CloseWait();
            }
        }

        protected override void ActConfirm()
        {
            try
            {
                if (txtSel_Qty.Text == "")
                {
                    txtSel_Qty.Text = "0";
                }
                if (txtMtrq_Qty.Text == "")
                {
                    txtMtrq_Qty.Text = "0";
                }
                if (Convert.ToDecimal(txtMtrq_Qty.Text) == Convert.ToDecimal(txtSel_Qty.Text))
                {
                    var chekedRows = gridEx.DataTable.Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
                    if (chekedRows.Any())
                    {
                        foreach (var row in chekedRows)
                        {
                            if (row["PUT_QTY"].GetDecimalNullToZero() > row["LOT_QTY"].GetDecimalNullToZero())
                            {
                                ShowErrBox("투입수량이 현재수량보다 많습니다.");
                                return;
                            }
                        }

                        ShowWait();

                        DataRequest req = null;
                        DataResult res = null;
                        DataTable dtMsst = new DataTable();
                        DataTable getdt = new DataTable();
                        try
                        {
                            req = new DataRequest();
                            //DataTable Lotinfo = CodeHelp.GetData(PD1200M_LOTINFO)    
                            dtMsst = gridEx.DataTable.Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").CopyToDataTable().SetParaRename();
                            dtMsst = dtMsst.DataTableColumnInputData("R_CRUD", "I10")
                                            .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd); 
                            List<SendDataV2> list1 = new List<SendDataV2>();
                            list1.Add(new SendDataV2("USP_PD110150L10_A09", dtMsst));
                            ReturnData rtn1 = ProcCall(list1);
                            int Lotinfo = 0;
                            if (rtn1.success)
                            {
                                Lotinfo = Convert.ToInt32(rtn1.data.GetData(0).Rows[0]["LOT_INFO"]);
                            }
                            else
                            {
                                ShowErrBox(rtn1.errorMessage);
                                return;
                            }

                            req = null;
                            res = null;

                            //if (datas.Count() > 0)
                            //{

                            //}
                            DataTable gridCopyItem = chekedRows.CopyToDataTable().SetParaRename()
                                                        .DataTableColumnInputData("R_CRUD", "I10")
                                                        .DataTableColumnInputData("V_MTRQ_NO", datas["MTRQ_NO"].GetNullToEmpty())
                                                        .DataTableColumnInputData("V_MTRQ_SQ",datas["MTRQ_SQ"].GetNullToZero())
                                                        .DataTableColumnInputData("V_LOT_INFO", Lotinfo)
                                                        ;

                            //그리드값 저장
                            List<SendDataV2> list = new List<SendDataV2>();
                            list.Add(new SendDataV2("USP_PD110150L10_A10", gridCopyItem));

                            ReturnData rtn = ProcCall(list);
                            this.lotinfo = Lotinfo;
                            if (rtn.success)
                            {
                                ShowMsgBox("처리 되었습니다.");
                                this.DialogResult = DialogResult.OK;
                                FormClose();
                            }
                            else
                            {
                                var message = rtn.errorMessage.Substring(0, 25);
                                MsgBox.ErrorShow(message);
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
                else
                {
                    MsgBox.Show("선택수량과 입력수량이 일치하지 않습니다. 다시 선택해주세요.");
                    return;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                throw;
            }
            
        }

        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();
                DataTable dtParams = new DataTable();
                dynamic sendValue = new ExpandoObject();

                DataParam para = new DataParam();      
                para.Add("R_CRUD", "D10");
                para.Add("R_CORP_CD", GlobalVar.CorpCd);
                para.Add("V_MTRQ_NO", datas["MTRQ_NO"].GetNullToEmpty());
                para.Add("V_MTRQ_SQ", datas["MTRQ_SQ"].GetNullToZero());

                dtParams = (para as DataParam).GetDictionaryToDataTable();                            
                sendValue.USP_PD110150L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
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
                this.FormClose();
            }
        }
        #endregion

        #region // Selected Lot Data Handling //
        private void SetLotInfoData()
        {
            try
            {
                int rowHandle = gridEx.FocusedRowHandle;

                //LOT정보에 들어있는 품목 정보 표시
                datPdStdt.EditValue = gridEx.GetValue(rowHandle, "LOT_STDT");
                txtLotInfo0.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO0");
                txtLotInfo1.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO1");
                txtLotInfo2.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO2");
                txtLotInfo3.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO3");
                txtLotInfo4.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO4");
                txtLotInfo5.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO5");
                txtLotInfo6.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO6");
                txtLotInfo7.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO7");
                txtLotInfo8.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO8");
                txtLotInfo9.EditValue = gridEx.GetValue(rowHandle, "LOT_INFO9");
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 수량계산 //
        private decimal setPutQty(decimal lot_Qty)
        {
            decimal put_qty = 0;
            decimal req_total = txtMtrq_Qty.EditValue.GetDecimalNullToZero();
            if (lot_Qty >= req_total)
            {
                put_qty = req_total;
            }
            else
            {
                put_qty = lot_Qty;
            }
            return put_qty;
        }

        private decimal calcTotalQty()
        {
            decimal total_qty = 0;
            decimal row_qty = 0;
            var rows = gridEx.DataTable.Copy().AsEnumerable();

            gridEx.MainGrid.BeginUpdate();
            foreach (DataRow row in rows)
            {

                row_qty = row["PUT_QTY"].GetDecimalNullToZero();
                if (row_qty > 0)
                {
                    row["CHK"] = "Y";

                    total_qty = total_qty + row_qty;
                    row.AcceptChanges();
                }
            }
            gridEx.MainGrid.EndUpdate();

            return total_qty;
        }
        #endregion
    }
}