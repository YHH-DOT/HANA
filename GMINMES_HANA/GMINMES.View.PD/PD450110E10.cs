#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD450110E10
// Description  : 패킹등록(가혜림)
// Create By    : 2020-08-25
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using GMINMES.View.Controls;

using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Enums;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.View.Controls;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using DevExpress.XtraEditors.Controls;
using DevExpress.Data;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;

namespace GMINMES.View.PD
{
    public partial class PD450110E10 : BaseForm
    {
        #region Member
       //private List<ModifyPack> listPack = new List<ModifyPack>();
        private DataTable dtMainMst = new DataTable();
        private DataTable dtLeftMst = new DataTable();

        private DataTable dtRightMst = new DataTable();
        private int mFocusedRow = -1;
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        
        Control[] controls = null;
        #endregion

        #region Constructor
        public PD450110E10()
        {
            InitializeComponent();

            gridEdirList.RowClick += gridEdirList_RowClick;
            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = true,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = true,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Print = true,
                Preview = false,
                New = false
            });
        }

        protected override void InitControls()
        {
            try
            {
                SetFieldNames();
                dteEdirDt.EditFrValue = DateTime.Now.AddDays(-7);
                dteEdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void InitGrid()
        {
            try
            {
                gridEdirList.Init();
                gridEdirList.MainView.SetMasterDetailOptionView();
                gridEdirList.AddColumn("EDIR_NO","출고지시번호");
                gridEdirList.AddColumn("EDIR_DT", "출고지시일자");
                gridEdirList.AddColumn("EDIR_TM_CLS", "출고시간코드",false);
                gridEdirList.AddColumn("EDIR_TM_CLS_NM", "출고시간");
                gridEdirList.AddColumn("WACD", "창고코드",false);
                gridEdirList.AddColumn("WACD_NM", "창고");
                gridEdirList.AddColumn("TRNS_EMP_NO", "출고담당자코드", false);
                gridEdirList.AddColumn("TRNS_EMP_NM", "출고담당자");
                gridEdirList.AddColumn("EDIR_VEND_NO", "출고업체코드", false);
                gridEdirList.AddColumn("EDIR_VEND_NM", "출고업체");
                gridEdirList.AddColumn("REGN_CLS", "지역구분코드",false);
                gridEdirList.AddColumn("REGN_CLS_NM", "지역구분");
                gridEdirList.AddColumn("EMET_CLS", "납품방법코드", false);
                gridEdirList.AddColumn("EMET_CLS_NM", "납품방법");
                gridEdirList.AddColumn("EMETSUB_CLS", "납품방법 상세구분코드", false);
                gridEdirList.AddColumn("EMETSUB_CLS_NM", "납품방법 상세구분");         
                gridEdirList.BestFitColumns();

                gridEdirItem.Init();
                gridEdirItem.MainView.SetMasterDetailOptionView();
                gridEdirItem.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridEdirItem.AddColumn("CORP_CD", false);
                gridEdirItem.AddColumn("EDIR_NO", "출고지시번호", false);
                gridEdirItem.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                gridEdirItem.AddColumn("ITEM_CD", "품목코드");
                gridEdirItem.AddColumn("ITEM_NM", "품명");
                gridEdirItem.AddColumn("ITEM_RV", "리비전");
                gridEdirItem.AddColumn("LOT_INFO", "LOT정보");                
                gridEdirItem.AddColumn("EDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridEdirItem.AddColumn("EDIR_EXC_QTY", "지시환산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridEdirItem.AddColumn("EOUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridEdirItem.AddColumn("PACK_NO", "패킹번호", false);
                gridEdirItem.AddColumn("PACK_SQ", "순번", false);
                gridEdirItem.AddColumn("PACK_QTY", "패킹수량",false);
                //gridEdirItem.AddColumn("UNIT_NM", "패킹단위", false);


                gridEdirItem.BestFitColumns();

                gridEdirItem.SetRepositoryItemCheckEdit("CHK");
                gridEdirItem.SetRepositoryItemButtonEdit("LOT_INFO", true, "LOT정보");
                gridEdirItem.SetEditable("CHK","LOT_INFO");


                gridPack.Init();
                gridPack.MainView.SetMasterDetailOptionView();
                gridPack.ShowFooter = true;

                //gridPack.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridPack.AddColumn("PACK_NO", "패킹번호");
                gridPack.AddColumn("PACK_SQ", "순번");
                gridPack.AddColumn("ITEM_CD", "품목코드");
                gridPack.AddColumn("ITEM_NM", "품명");
                gridPack.AddColumn("ITEM_RV", "리비전");
                gridPack.AddColumn("LOT_INFO", "LOT정보");                
                gridPack.AddColumn("EDIR_NO", "출고지시번호", false);
                gridPack.AddColumn("EDIR_SQ", "순번", false);
                gridPack.AddColumn("PACK_QTY", "패킹수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridPack.AddColumn("UNIT_NM", "패킹단위");
                gridPack.AddColumn("EDIR_QTY", "지시수량",false);
                gridPack.AddColumn("EDIR_EXC_QTY", "지시환산수량", false);
                gridPack.AddColumn("EOUT_QTY", "출고수량", false);                                         
                //gridPack.SetRepositoryItemCheckEdit("CHK");
                

                //BOM리비전 버튼
                //gridPack.SetRepositoryItem("UNIT_NM", new RepositoryItemButtonEdit());
                //gridPack.Columns["UNIT_NM"].ColumnEdit.KeyDown += gridPackUnitNm_KeyDown;
                //gridPack.Columns["UNIT_NM"].ColumnEdit.EditValueChanged += gridPackUnitNm_EditValueChanged;
                //((RepositoryItemButtonEdit)gridPack.Columns["UNIT_NM"].ColumnEdit).ButtonClick += gridPackUnitNm_ButtonClick;

                //gridPack.SetEditable("CHK","UNIT_NM");
                //gridPack.SetEditable("UNIT_NM");

                gridPack.EmptyDataTableBinding(true);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
        #region // 데이터핸들링 //
        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridPack.MainGrid.MainView.PostEditor();
            gridPack.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DataValidate(gridPack) == false) return;

            DataRequest req = null;
            DataResult res = null;

            ShowWait();

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                int totqty = 0;
                totqty = gridPack.MainView.Columns["PACK_QTY"].SummaryItem.SummaryValue.GetIntNullToZero();

                DataTable dtDtl = gridPack.DataTable.GetStateAddToDataTable().SetParaRename()
                                                            .DataTableColumnInputData("R_CRUD", "I10")
                                                            .DataTableColumnInputData("V_TOT_QTY", totqty)
                                                            .DataTableColumnInputData("V_UNIT_NM", "BOX");

                sendValue.USP_PD450110E10_A10 = dtDtl;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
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
                CloseWait();
            }
        }
        
        protected override void DataLoad(object param)
        {
            ShowWait();

           // listPack.Clear();
            DataRequest req = null;
            DataResult res = null;

            gridEdirItem.DataSource = null;            

            try
            {
                req = new DataRequest();
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10");
                                        

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD450110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    dtMainMst = res.GetData(0).Copy();

                    DataSet dsLeft = new DataSet();
                    dsLeft.Tables.Add(dtMainMst);

                    gridEdirList.DataSource = dsLeft.Tables[0];
                    gridEdirList.BestFitColumns();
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

        void gridEdirList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;
            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                AsDtldata();
            }
        }

        #region // 하단 출고상세 데이터 불러오기 //
        private void AsDtldata()
        {
            ShowWait();
            DataRequest req2 = null;
            DataResult res2 = null;

            try
            {

                this.EditMode = EditModeEnum.Modify;

                ((RepositoryItemButtonEdit)this.gridEdirItem.Columns["LOT_INFO"].ColumnEdit).ButtonClick -= LotInfoRequestControl_ButtonClick;
                ((RepositoryItemButtonEdit)this.gridEdirItem.Columns["LOT_INFO"].ColumnEdit).ButtonClick += LotInfoRequestControl_ButtonClick;

                req2 = new DataRequest();

                object EdirNo = gridEdirList.GetValue(gridEdirList.FocusedRowHandle, "EDIR_NO");
                if (EdirNo == null)
                    return;

                DataTable dtParams = (new DataParam() { { "EDIR_NO", EdirNo } }).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("R_CRUD", "R11");

                dynamic sendValue2 = new ExpandoObject();
                sendValue2.USP_PD450110E10_A10 = dtParams;
                req2.ProcParam.sendValue = sendValue2;

                res2 = ServerProcRequest(req2);
                if (res2.Data != null && res2.GetData(0) != null && res2.GetData(0).Rows.Count > 0)
                {
                    DataRow dv = res2.GetData(0).Rows[0];
                    dtLeftMst = res2.GetData(0).Copy();
                    gridEdirItem.DataSource = res2.GetData(0);
                    gridEdirItem.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req2 != null) { req2.Dispose(); req2 = null; }
                if (res2 != null) { res2.Dispose(); res2 = null; }
                CloseWait();
            }
        }

        #endregion

        #region //LOT 정보 가져오기//
        private bool isLot()
        {
            DataTable dt = ((DataView)gridEdirItem.MainGrid.MainView.DataSource).Table;
            DataRow dx = dt.Rows[gridEdirItem.FocusedRowHandle];

            object lotYn = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000mLot, new List<object> { GlobalVar.CorpCd, dx["ITEM_CD"].GetNullToEmpty(), dx["ITEM_RV"].GetNullToEmpty() });
            bool islot;
            if (((DataParam)lotYn).GetValue("LOT_YN").Equals("Y"))
            {
                islot = true;
            }
            else
            {
                islot = false;
            }

            return islot;
        }
        private void LotInfoRequestControl_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            bool isLot;

            isLot = this.isLot();
            if (isLot == false)
            {
                MsgBox.Show("Lot사용 불가항목입니다.");
                return;
            }

            DataParam data = new DataParam();

            data.Add("EDIR_NO", gridEdirItem.GetValue(gridEdirItem.MainView.FocusedRowHandle, "EDIR_NO"));
            data.Add("EDIR_SQ", gridEdirItem.GetValue(gridEdirItem.MainView.FocusedRowHandle, "EDIR_SQ"));
            data.Add("ITEM_CD", gridEdirItem.GetValue(gridEdirItem.MainView.FocusedRowHandle, "ITEM_CD"));
            data.Add("ITEM_RV", gridEdirItem.GetValue(gridEdirItem.MainView.FocusedRowHandle, "ITEM_RV"));
            data.Add("EOUT_QTY", gridEdirItem.GetValue(gridEdirItem.MainView.FocusedRowHandle, "EDIR_EXC_QTY"));
            data.Add("R_CRUD", "R10");
            PD450150L10 Lotform = new PD450150L10();
            Lotform.SetOpenFormSub(this, false, EditModeEnum.New, data);
            Lotform.ShowDialog();

            if (Lotform.DialogResult == DialogResult.OK)
            {
                if (Lotform.lotinfo != 0)
                {
                    gridEdirItem.SetValue(gridEdirItem.MainView.FocusedRowHandle, "LOT_INFO", Lotform.lotinfo);
                    //gridEdirItem.SetValue(gridEdirItem.MainView.FocusedRowHandle, "QTY", Lotform.)
                }

            }
        }
        #endregion
        

        //TODO : Young 2개의 Grid로 이루어진 RO
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                List<DataRow> dataRows = gridEdirItem.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").ToList();
                gridPack.DataTable.AddRowsEx(dataRows);
                foreach (DataRow row in dataRows)
                {
                    if (row["CHK"].ToString() == "Y")
                    {
                        row.Delete();
                    }
                }                   
                gridEdirItem.DataTable.AcceptChanges();                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                List<DataRow> dataRows = gridPack.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").ToList();
                gridEdirItem.DataTable.AddRowsEx(dataRows);
                foreach (DataRow row in dataRows)
                {
                    if (row["CHK"].ToString() == "Y")
                    {
                        row.Delete();
                    }
                }
                gridPack.DataTable.AcceptChanges();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #region BOM리비전 버튼 이벤트
        private void gridPackUnitNm_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridPackUnitNmFind();
            }
        }
        private void gridPackUnitNm_EditValueChanged(object sender, EventArgs e)
        {
            gridPack.PostEditor();
        }

        private void gridPackUnitNm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridPackUnitNmFind();
            }
        }

        private void gridPackUnitNmFind()
        {
            try
            {
                gridPack.PostEditor();
                int rowHandle = gridPack.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCJ1210_UNITNM,
                       new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridPack.SetValue(rowHandle, "UNIT_NM", ((DataParam)data).GetValue("UNIT_NM").GetNullToEmpty());
                    
                    gridPack.MainView.UpdateCurrentRow();
                    gridPack.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
    }

    //class ModifyPack
    //{
    //    public string EDIR_NO { get; set; }
    //    public int EDIR_SQ { get; set; }
    //    public string PACK_NO { get; set; }
    //    public int PACK_SQ { get; set; }
    //}

}