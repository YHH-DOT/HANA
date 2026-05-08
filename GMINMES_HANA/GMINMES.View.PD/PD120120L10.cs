#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD120120L10
// Description  : 로트사용관리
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
    public partial class PD120120L10 : BaseForm
    {
        #region // Constructor ////////////////////////////////////////////////

        public PD120120L10()
        {
            InitializeComponent();

            gridM01.MainGrid.RowClick += gridLotList_RowClick;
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
                SetLotInfoData();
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
                SetLotInfoData();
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
                Save = true,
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
                Print = false,
                Preview = false
            });

        }
        protected override void InitControls()
        {
            chkUseYn.EditValue = "Y";
            txtItemCd.ReadOnly = true;
            txtItemNm.ReadOnly = true;
            txtItemSize.ReadOnly = true;
            txtLotNo.ReadOnly = true;
            txtLotSize.ReadOnly = true;
            txtLotQty.ReadOnly = true;
           
            SetFieldNames();
        }
        protected override void InitCombo()
        {
            // 로트 생성일 
            dteLotStdt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
            dteLotStdt.DateToEdit.DateTime = DateTime.Now;
        }
        protected override void InitGrid()
        {
            #region LOT리스트
            gridM01.MainGrid.Init();
            gridM01.MainGrid.AddColumn("LOT_NO", "로트번호");
            gridM01.MainGrid.AddColumn("ITEM_CD", "품목코드");
            gridM01.MainGrid.AddColumn("ITEM_NM", "품목명");
            gridM01.MainGrid.AddColumn("ITEM_RV", "품목",false);
            gridM01.MainGrid.AddColumn("ITEM_SIZE", "품목규격", false);
            gridM01.MainGrid.AddColumn("I_QTY", "최초수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridM01.MainGrid.AddColumn("QTY", "수량",HorzAlignment.Far, FormatType.Numeric, "n2");
            gridM01.MainGrid.AddColumn("LOT_STDT", "생성일자");
            gridM01.MainGrid.AddColumn("LOT_SIZE", "로트사이즈");
            gridM01.MainGrid.AddColumn("USE_YN", "사용여부", false);
            gridM01.MainGrid.AddColumn("USE_YN_NM", "사용여부");
            gridM01.MainGrid.BestFitColumns();
            #endregion

            #region 경로정보
            gridM10.Initialize();

            gridM10.AddColumn("CORP_CD", false);
            gridM10.AddColumn("ID", "일련번호");
            gridM10.AddColumn("PRE_ID", "전 일련번호");
            gridM10.AddColumn("PROC_CAT", "프로세스종류", false);
            gridM10.AddColumn("PROC_NM", "구분");
            gridM10.AddColumn("LOT_NO", "로트넘버", false);
            gridM10.AddColumn("PRE_LOT_NO", "전 로트넘버");
            gridM10.AddColumn("PDIR_NO", "작업지시번호");
            gridM10.AddColumn("PDIR_SQ", "작업지시순번", false);
            gridM10.AddColumn("PORD_NO", "발주번호");
            gridM10.AddColumn("PORD_SQ", "발주순번", false);
            gridM10.AddColumn("EDIR_NO", "출고지시번호");
            gridM10.AddColumn("EDIR_SQ", "출고지시순번", false);
            gridM10.AddColumn("DATA_REGDT", "발생일시", HorzAlignment.Center, FormatType.DateTime, "{0:G}");

            gridM10.KeyFieldName = "ID";
            gridM10.ParentFieldName = "PRE_ID";

            gridM10.BestFitColumns();
            #endregion
        }
        #endregion

        #region CRUD
        protected override void DataLoad(object param)
        {
            ItemListRefresh();
        }

        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            if (!CheckLotUseYn())
            {
                MessageBox.Show("사용중지된 로트정보는 수정할 수 없습니다.");
                return;
            }

            ShowWait();

            try
            {
                List<SendDataV2> sendlist = new List<SendDataV2>();
                DataTable dtInfo = new DataTable();
                dtInfo = FuncEx.lcGroupToDataTable(lcGroupCreateLotInfo)
                                .DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                                .DataTableColumnInputData("V_LOT_NO", txtLotNo.EditValue)
                                .DataTableColumnInputData("V_LOT_INFO0", txtLotInfo0.EditValue)
                                .DataTableColumnInputData("R_CRUD", "U10");

                sendlist.Add(new SendDataV2("USP_PD120120L10_A10", dtInfo));
                ReturnData rtn = ProcCall(sendlist);

                if (rtn.success)
                {
                    ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                    gridM10.DataSource = rtn.data.GetData(0);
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

            ItemListRefresh();
        }

        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            if (!CheckLotUseYn())
            {
                MessageBox.Show("사용중지된 로트정보는 수정할 수 없습니다.");
                return;
            }

            ShowWait();

            try
            {
                List<SendDataV2> sendlist = new List<SendDataV2>();
                DataTable dtInfo = new DataTable();
                dtInfo = FuncEx.lcGroupToDataTable(lcGroupCreateLotInfo)
                                .DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                                .DataTableColumnInputData("R_CRUD", "D10")
                                .DataTableColumnInputData("V_LOT_NO", txtLotNo.EditValue);

                sendlist.Add(new SendDataV2("USP_PD120120L10_A10", dtInfo));
                ReturnData rtn = ProcCall(sendlist);

                if (rtn.success)
                {
                    ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                    gridM10.DataSource = rtn.data.GetData(1);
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
            ItemListRefresh();
        }
        #endregion

        protected override void DataInit()
        {
            txtItemCd.EditValue = "";
            txtItemRv.EditValue = "";
            txtLotNo.EditValue = "";

            gridM10.DataSource = null;

            //txtItemCd.SetEnable(true);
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
                                       ,{ "R_CRUD", "R10" }
                                       ,{ "V_ITEM_NM", txtName.Text }
                                       ,{ "V_ITEM_CD", txtCode.Text }
                                       ,{ "V_LOT_NO", txtLot.Text }
                                       ,{ "V_USE_YN", chkUseYn.EditValue }
                                       ,{"V_LOT_STDT_ST",dteLotStdt.EditFrValue.GetDateTimeConvert("yyyy-MM-dd")}
                                       ,{"V_LOT_STDT_ED",dteLotStdt.EditToValue.GetDateTimeConvert("yyyy-MM-dd")}
                                    }).GetDictionaryToDataTable();

                sendValue.USP_PD120120L10_A10 = dtParams;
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
                        SetLotInfoData();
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
        private void SetLotInfoData()
        {
            int rowHandle = gridM01.MainGrid.FocusedRowHandle;

            //LOT정보에 들어있는 품목 정보 표시
            txtItemCd.EditValue = gridM01.MainGrid.GetValue(rowHandle, "ITEM_CD");
            txtItemRv.EditValue = gridM01.MainGrid.GetValue(rowHandle, "ITEM_RV");
            txtItemSize.EditValue = gridM01.MainGrid.GetValue(rowHandle, "ITEM_SIZE");
            txtLotNo.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_NO");
            txtItemNm.EditValue = gridM01.MainGrid.GetValue(rowHandle, "ITEM_NM");
            txtLotSize.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_SIZE");
            txtLotQty.EditValue = gridM01.MainGrid.GetValue(rowHandle, "QTY");

            txtLotInfo0.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO0");
            txtLotInfo1.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO1");
            txtLotInfo2.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO2");
            rdoLotInfo3.EditValue = (gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO3").GetNullToEmpty() == "Y") ? "Y" : "N";
            rdoLotInfo4.EditValue = (gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO4").GetNullToEmpty() == "Y") ? "Y" : "N";
            txtLotInfo5.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO5");
            txtLotInfo6.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO6");
            txtLotInfo7.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO7");
            txtLotInfo8.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO8");
            txtLotInfo9.EditValue = gridM01.MainGrid.GetValue(rowHandle, "LOT_INFO9");

            ShowWait();

            try
            {
                List<SendDataV2> sendlist = new List<SendDataV2>();
                DataTable dtInfo = new DataTable();
                dtInfo = FuncEx.lcGroupToDataTable(lcGroupDetailInfo)
                                .DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                                .DataTableColumnInputData("R_CRUD", "R11");

                sendlist.Add(new SendDataV2("USP_PD120120L10_A10", dtInfo));
                ReturnData rtn = ProcCall(sendlist);

                if (rtn.success)
                {
                    gridM10.DataSource = rtn.data.GetData(0);
                    gridM10.BeginSort();
                    gridM10.EndSort();
                    gridM10.ExpandAll();
                    gridM10.BestFitColumns();
                    SetRecords(gridM10.AllNodesCount);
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
        }
        #endregion

        #region // Functions ///////////////////////////////////////
        private bool CheckLotUseYn()
        {
            var useYn = gridM01.MainGrid.GetValue(gridM01.MainGrid.FocusedRowHandle, "USE_YN");
            if (useYn.Equals("N"))
            {
                return false;
            }
            return true;
        }
        #endregion

        private void labelControl1_Click(object sender, EventArgs e)
        {

        }

        private void dteLotStdt_Validated(object sender, EventArgs e)
        {
            dteLotStdt.Validation();
        }
    }
}