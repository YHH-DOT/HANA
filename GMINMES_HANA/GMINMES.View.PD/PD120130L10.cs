#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD120130L10
// Description  : 로트추적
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
    public partial class PD120130L10 : BaseForm
    {
        #region // Constructor ////////////////////////////////////////////////

        public PD120130L10()
        {
            InitializeComponent();

            gridM10.RowClick += gridHistoryList_RowClick;
            btnItemSearch.Click += btnItemSearch_Click;
        }

        #endregion

        #region // Events /////////////////////////////////////////////////////

        void gridHistoryList_RowClick(object sender, DevExpress.XtraTreeList.RowClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                HistoryDataLoad();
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
                HistoryDataLoad();
            }
        }

        void btnItemSearch_Click(object sender, EventArgs e)
        {
            LotHistoryLoad();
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
                Print = false,
                Preview = false
            });

        }
        protected override void InitControls()
        {
            SetFieldNames();
        }
        protected override void InitCombo()
        {
        }
        protected override void InitGrid()
        {
            #region 경로정보
            gridM10.Initialize();

            gridM10.AddColumn("CORP_CD", false);
            gridM10.AddColumn("LVL", "단계");
            gridM10.AddColumn("PROC_CAT", "프로세스종류", false);
            gridM10.AddColumn("PROC_NM", "구분명");
            gridM10.AddColumn("LOT_NO", "로트넘버");
            gridM10.AddColumn("PRE_LOT_NO", "전 로트넘버");
            gridM10.AddColumn("PDIR_NO", "작업지시번호");
            gridM10.AddColumn("PDIR_SQ", "작업지시순번", false);
            gridM10.AddColumn("PORD_NO", "발주번호",false);
            gridM10.AddColumn("PORD_SQ", "발주순번", false);
            gridM10.AddColumn("INP_NO", "입고번호");
            gridM10.AddColumn("INP_SQ", "입고순번", false);
            gridM10.AddColumn("EDIR_NO", "출고지시번호");
            gridM10.AddColumn("EDIR_SQ", "출고지시순번", false);
            gridM10.AddColumn("DATA_REGDT", "발생일시", HorzAlignment.Center, FormatType.DateTime, "{0:G}");

            gridM10.KeyFieldName = "ID";
            gridM10.ParentFieldName = "PRE_ID";

            gridM10.BestFitColumns();
            #endregion

            #region 입고정보
            gridD10.Init();
            gridD10.AddColumn("CORP_CD", false);
            gridD10.AddColumn("INP_NO", "입고번호", HorzAlignment.Center);
            gridD10.AddColumn("INP_SQ", "입고순번", HorzAlignment.Center);
            gridD10.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
            gridD10.AddColumn("PORD_SQ", "발주순번", HorzAlignment.Center);
            gridD10.AddColumn("PORD_DT", "발주일자", HorzAlignment.Center);
            gridD10.AddColumn("PORD_VEND_NO", "발주업체코드", false);
            gridD10.AddColumn("VEND_NM", "발주업체이름", HorzAlignment.Center);
            gridD10.AddColumn("LOT_QTY", "입고수량" , HorzAlignment.Far, FormatType.Numeric, "n2");
            gridD10.AddColumn("MIOB_DT", "입고일자", false);
            #endregion

            #region 생산정보
            gridD11.Init();
            gridD11.AddColumn("CORP_CD", "회사코드", false);
            gridD11.AddColumn("PDIR_NO", "작업지시번호", HorzAlignment.Center);
            gridD11.AddColumn("PDIR_SQ", "작업지시순번", false);
            gridD11.AddColumn("ITEM_CD", "품목코드");
            gridD11.AddColumn("ITEM_RV", "품목리비전",false);
            gridD11.AddColumn("ITEM_NM", "품목명");
            gridD11.AddColumn("PROC_CD", "공정코드", false);
            gridD11.AddColumn("PROC_NM", "공정명", HorzAlignment.Center);
            gridD11.AddColumn("PD_STDT", "생산시작일자", HorzAlignment.Center);
            gridD11.AddColumn("SPRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridD11.AddColumn("LOT_NO", "투입자재로트번호");
            gridD11.AddColumn("QTY", "투입수량", HorzAlignment.Center);
            gridD11.AddColumn("COM_YN", "완료여부", false);
            gridD11.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);
            #endregion

            #region 출고정보
            gridD12.Init();
            gridD12.AddColumn("CORP_CD", "회사코드", false);
            gridD12.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
            gridD12.AddColumn("EDIR_SQ", "출고지시순번", false);
            gridD12.AddColumn("ITEM_CD", "품목코드");
            gridD12.AddColumn("ITEM_RV", "품목리비전",false);
            gridD12.AddColumn("ITEM_NM", "품목명");
            gridD12.AddColumn("QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridD12.AddColumn("LOT_NO", "투입제품로트번호");
            gridD12.AddColumn("COM_YN", "완료여부", false);
            gridD12.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);
            #endregion
        }
        #endregion

        #region CRUD
        protected override void DataLoad(object param)
        {
            LotHistoryLoad();
        }

        protected override void DataInit()
        {
            gridM10.DataSource = null;

            txtLotNo.SetEnable(true);
            txtLotNo.Focus();
        }
        #endregion

        #region // Lot History Data Handling //////////////////////////////////

        private void LotHistoryLoad()
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            if (string.IsNullOrEmpty(txtLotNo.Text))
            {
                ShowMsgBox("로트번호를 입력해주세요.");
                return;
            }

            try
            {
                List<SendDataV2> sendlist = new List<SendDataV2>();
                DataTable dtInfo = new DataTable();
                dtInfo = FuncEx.lcGroupToDataTable(lcGroupParent)
                               .DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                               .DataTableColumnInputData("R_CRUD", "R10");

                sendlist.Add(new SendDataV2("USP_PD120130L10_R10", dtInfo));
                ReturnData rtn = ProcCall(sendlist);

                if (rtn.success)
                {
                    gridClear();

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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }
        #endregion

        #region // Selected History Data Handling /////////////////////////////
        private void HistoryDataLoad()
        {
            DevExpress.XtraTreeList.Nodes.TreeListNode treeListNode = gridM10.FocusedNode;

            ShowWait();

            var Lot_No = treeListNode.GetValue("LOT_NO");
            try
            {
                List<SendDataV2> sendlist = new List<SendDataV2>();
                DataTable dtInfo = new DataTable();
                dtInfo = dtInfo.RowAdd()
                               .DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                               .DataTableColumnInputData("V_LOT_NO", treeListNode.GetValue("LOT_NO").GetNullToEmpty())
                               .DataTableColumnInputData("R_CRUD", "R11");

                sendlist.Add(new SendDataV2("USP_PD120130L10_R10", dtInfo));
                ReturnData rtn = ProcCall(sendlist);

                if (rtn.success)
                {
                    DataTable dt = rtn.data.GetData(0);
                    txtItemCd.Text = dt.Rows[0].Field<string>("ITEM_CD");
                    txtItemNm.Text = dt.Rows[0].Field<string>("ITEM_NM");
                    txtItemRv.Text = dt.Rows[0].Field<string>("ITEM_RV");

                    gridD10.DataSource = rtn.data.GetData(1);
                    gridD10.BestFitColumns();

                    gridD11.DataSource = rtn.data.GetData(2);
                    gridD11.BestFitColumns();

                    gridD12.DataSource = rtn.data.GetData(3);
                    gridD12.BestFitColumns();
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

        #region // Grid Clear /////////////////////////////////////////////////
        private void gridClear()
        {
            gridD10.DataSource = null;
            gridD11.DataSource = null;
            gridD12.DataSource = null;
        }
        #endregion
    }
}