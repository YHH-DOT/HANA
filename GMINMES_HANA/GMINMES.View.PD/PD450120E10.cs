#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD450120E10
// Description  : 패킹등록
// Create By    : 
//
//-----------------------------------------------------------------------------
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
using System.Globalization;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid;
using DevExpress.XtraBars;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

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
using GMINMES.View.PD;

#endregion

namespace GMINMES.View.PD
{
    public partial class PD450120E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PD450120E10()
        {
            InitializeComponent();

            //controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            editListView.ActAddClicked += editListView_ActAddClicked;
            editListView.ActDeleteClicked += editListView_ActDeleteClicked;
            //editListView.ActLinkClicked += editListView_ActLinkClicked;
        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            // 부모폼에서 데이터를 전송받았는지 여부 (null이면 신규등록)
            if (this.ParamData == null)
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Confirm = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Export = false,
                    Preview = false,
                    Print = false,
                    Cancel = false,
                    Save = true,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Delete = false,
                    New = false
                });
            }
            else
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Confirm = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Export = false,
                    Preview = false,
                    Print = false,
                    Cancel = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Delete = true,
                    New = false
                });
            }
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            // 필수항목
            lcItemPackDt.Tag = true;
            lcItemEdirVendNo.Tag = true;

            //레이블 명칭 설정
            SetFieldNames();
            txtEdirVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtEdirVendNo.CodeId, txtEdirVendNo.CodeName });

            controls.CallMethod("SetEnable", new Dictionary<Type, object>() { { typeof(bool), true }, { typeof(Color?), null } });
        }

        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                editListView.MainGrid.Init();
                editListView.MainGrid.AddColumn("PACK_NO", "패킹번호", false);
                editListView.MainGrid.AddColumn("PACK_SQ", "패킹순번", false);
                editListView.MainGrid.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("EDIR_SQ", "순번");
                editListView.MainGrid.AddColumn("ITEM_NM", "품목명");
                editListView.MainGrid.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("ITEM_RV", "품목리비전");
                editListView.MainGrid.AddColumn("LOT_INFO", "LOT정보");
                editListView.MainGrid.AddColumn("LOT_INFO_1", "LOT정보", false);
                editListView.MainGrid.AddColumn("UNIT_NM", "단위");
                editListView.MainGrid.AddColumn("PACK_QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0");

                editListView.MainGrid.SetRepositoryItemSpinEdit("PACK_QTY", "n0", null, true);

                //출고지시번호
                editListView.MainGrid.SetRepositoryItem("EDIR_NO", new RepositoryItemButtonEdit());
                editListView.MainGrid.Columns["EDIR_NO"].ColumnEdit.KeyDown += gridExEdirNo_KeyDown;
                editListView.MainGrid.Columns["EDIR_NO"].ColumnEdit.EditValueChanged += gridExEdirNo_EditValueChanged;
                ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["EDIR_NO"].ColumnEdit).ButtonClick += gridExEdirNo_ButtonClick;
                
                //LOT정보
                editListView.MainGrid.SetRepositoryItemButtonEdit("LOT_INFO", true, "LOT정보");
                
                editListView.MainGrid.Editable = true;
                editListView.ButtonLinkVisible = false;
                editListView.ButtonDeleteVisible = false;
                editListView.ButtonAddVisible = true;
                editListView.ButtonUnlinkVisible = false;
                editListView.ButtonExportVisible = false;
                editListView.MainGrid.SetEditable(new List<string>
                {
                    "EDIR_NO", "LOT_INFO"
                });

                editListView.MainGrid.SetWidth("EDIR_NO", 160);
                editListView.MainGrid.SetWidth("ITEM_NM", 160);
                editListView.MainGrid.SetWidth("ITEM_CD", 120);
                editListView.MainGrid.SetWidth("PACK_QTY", 80);
                editListView.MainGrid.EmptyDataTableBinding(true);

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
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
                ShowErrBox(ex);
            }
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            controls.CallMethod("Clear");
            //controls.CallMethod("SetEnable", new Dictionary<Type, object>() { { typeof(bool), true }, { typeof(Color?), null } });

            dtePackDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

            editListView.MainGrid.DataSource = null;
            editListView.MainGrid.EmptyDataTableBinding();

            
            editListView.SetToolbarVisible(true);
            editListView.ButtonAddVisible = true;
            editListView.ButtonAddEnabled = true;
            editListView.ButtonDeleteVisible = true;
            editListView.ButtonDeleteEnabled = true;
            //editListView.SetEnable(true);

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

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PACK_NO", param.ToString());

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD450120E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];

                        dr.lcGroupBind(lc);

                        if (!string.IsNullOrEmpty(txtPackNo.Text))
                        {
                            this.EditMode = EditModeEnum.Modify;
                            controls.CallMethod("SetEnable", new Dictionary<Type, object>() { { typeof(bool), false }, { typeof(Color?), null } });
                            editListView.MainGrid.Columns["LOT_INFO"].Visible = false;
                            editListView.MainGrid.Columns["LOT_INFO_1"].Visible = true;
                            editListView.ButtonAddVisible = false;
                            editListView.ButtonDeleteVisible = false;

                        }
                        ListView_Load(param.ToString());
                    }
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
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
        void ListView_Load(string PackNo)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("PACK_NO", PackNo);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD450120E10_A20 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    editListView.DataSource = res.GetData(0);

                    editListView.BestFitColumns();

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
        #endregion

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.UpdateCurrentRow();
            if (DataValidate(lc) == false) return;
            if (editListViewtDataValidate() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
              
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                int totqty = 0;
                totqty = editListView.MainGrid.Columns["PACK_QTY"].SummaryItem.SummaryValue.GetIntNullToZero();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "I10")
                                                                .DataTableColumnInputData("V_UNIT_NM", "BOX")
                                                                .DataTableColumnInputData("V_DEL_YN", "N");

                DataTable dtDtl = editListView.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                                                            .DataTableColumnInputData("R_CRUD", "I10")
                                                            .DataTableColumnInputData("V_TOT_QTY", totqty);


                sendValue.USP_PD450120E10_A10 = new object[] { dtMst, "V_PACK_NO" };
                sendValue.USP_PD450120E10_A20 = dtDtl;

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
            }
        }
        #endregion


        #region DataDelete
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dt = ((DataView)editListView.MainGrid.MainGrid.MainView.DataSource).Table;

                foreach (DataRow dataRow in dt.Rows)
                { 
                    bool isEiob;                   
                                       
                    isEiob = this.isEiob(dataRow["EDIR_NO"].GetNullToEmpty());
                    if (isEiob == true)
                    {
                        MsgBox.Show("다음 단계(수불)로 진행되어 삭제할 수 없습니다.");
                        return;
                    }
                }
                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "D10");

                sendValue.USP_PD450120E10_A10 = dtMst;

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

        #region // 그리드 추가, 삭제 //
        void editListView_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }
        void editListView_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editListView.MainGrid.FocusedRowHandle < 0)
                return;

            editListView.MainGrid.MainView.DeleteRow(editListView.MainGrid.FocusedRowHandle);

        }
        private void AddNewRow()
        {
            editListView.MainGrid.MainView.PostEditor();

            string VendNo = null;
            int Rowcnt = 0;
            Rowcnt = editListView.MainGrid.MainView.RowCount;
            VendNo = txtEdirVendNo.EditValue.GetNullToEmpty();
            if (VendNo == "")
            {
                MsgBox.Show("먼저 출고업체를 선택해주세요.");
                return;
            }
            else
            {
                editListView.MainGrid.MainView.AddNewRow();
                editListView.MainGrid.MainView.Focus();
                editListView.MainGrid.MainView.UpdateCurrentRow();
                editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;

                ((RepositoryItemButtonEdit)this.editListView.MainGrid.Columns["LOT_INFO"].ColumnEdit).ButtonClick -= LotInfoRequestControl_ButtonClick;
                ((RepositoryItemButtonEdit)this.editListView.MainGrid.Columns["LOT_INFO"].ColumnEdit).ButtonClick += LotInfoRequestControl_ButtonClick;

            }

        }
        #endregion

        #region //삭제 시 출고 수불 진행 여부 가져오기 // 
        private bool isEiob(string strEiobNo)
        {
            object eiobYn = CodeHelp.FindData(CodeHelpTypeEnum.GetPD6100_EDIR_CHECK, new List<object> { GlobalVar.CorpCd, strEiobNo });
            bool isEiob;
            if (((DataParam)eiobYn).GetValue("EIOB_NO").GetNullToEmpty() != "")
            {
                isEiob = true;
            }
            else
            {
                isEiob = false;
            }

            return isEiob;
        }
        #endregion

        #region //LOT 정보 가져오기//
        private bool isLot()
        {
            DataTable dt = ((DataView)editListView.MainGrid.MainGrid.MainView.DataSource).Table;
            DataRow dx = dt.Rows[editListView.MainGrid.FocusedRowHandle];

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

            data.Add("EDIR_NO", editListView.MainGrid.GetValue(editListView.MainGrid.FocusedRowHandle, "EDIR_NO"));
            data.Add("EDIR_SQ", editListView.MainGrid.GetValue(editListView.MainGrid.FocusedRowHandle, "EDIR_SQ"));
            data.Add("ITEM_CD", editListView.MainGrid.GetValue(editListView.MainGrid.FocusedRowHandle, "ITEM_CD"));
            data.Add("ITEM_RV", editListView.MainGrid.GetValue(editListView.MainGrid.FocusedRowHandle, "ITEM_RV"));
            data.Add("EOUT_QTY", editListView.MainGrid.GetValue(editListView.MainGrid.FocusedRowHandle, "PACK_QTY"));
            data.Add("R_CRUD", "R10");
            PD450150L10 Lotform = new PD450150L10();
            Lotform.SetOpenFormSub(this, false, EditModeEnum.New, data);
            Lotform.ShowDialog();

            if (Lotform.DialogResult == DialogResult.OK)
            {
                if (Lotform.lotinfo != 0)
                {
                    editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "LOT_INFO", Lotform.lotinfo);
                    editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "LOT_INFO_1", Lotform.lotinfo);
                    editListView.MainGrid.Columns["LOT_INFO"].Visible = false;
                    editListView.MainGrid.Columns["LOT_INFO_1"].Visible = true;
                }

            }
        }
        #endregion

        #region // 제품/자재 검색창 //
        void editListView_ActLinkClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }

        #endregion


        #region // 출고지시번호, 순번 //
        void gridExEdirNo_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.PostEditor();
        }
        void gridExEdirNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExEdirNoFind();
            }
        }
        void gridExEdirNo_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExEdirNoFind();
            }
        }
        void gridExEdirNoFind()
        {
            try
            {
                editListView.MainGrid.MainView.PostEditor();
                int rowHandle = editListView.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetPD5220_VEND_ITEM, new List<object> { GlobalVar.CorpCd
                                                                                                    , txtEdirVendNo.CodeId
                });

                if (data != null)
                {

                    if (data.GetType() == typeof(DataParam))
                    {
                        editListView.MainGrid.SetValue(rowHandle, "EDIR_NO", ((DataParam)data).GetValue("EDIR_NO"));
                        editListView.MainGrid.SetValue(rowHandle, "EDIR_SQ", ((DataParam)data).GetValue("EDIR_SQ"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                        editListView.MainGrid.SetValue(rowHandle, "PACK_QTY", ((DataParam)data).GetValue("PACK_QTY"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", ((DataParam)data).GetValue("UNIT_NM"));

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;

                        editListView.MainGrid.SetValue(rowHandle, "EDIR_NO", listDataParam.First().GetValue("EDIR_NO"));
                        editListView.MainGrid.SetValue(rowHandle, "EDIR_SQ", listDataParam.First().GetValue("EDIR_SQ"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_RV", listDataParam.First().GetValue("ITEM_RV"));
                        editListView.MainGrid.SetValue(rowHandle, "PACK_QTY", listDataParam.First().GetValue("PACK_QTY"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", listDataParam.First().GetValue("UNIT_NM"));

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();

                        if (listDataParam.Count > 1)
                        {
                            foreach (var item in listDataParam.Skip(1))
                            {
                                editListView.MainGrid.MainView.PostEditor();
                                editListView.MainGrid.MainView.AddNewRow();
                                editListView.MainGrid.MainView.Focus();
                                editListView.MainGrid.MainView.UpdateCurrentRow();
                                editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "EDIR_NO", item.GetValue("EDIR_NO"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "EDIR_SQ", item.GetValue("EDIR_SQ"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", item.GetValue("ITEM_CD"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", item.GetValue("ITEM_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", item.GetValue("ITEM_RV"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PACK_QTY", item.GetValue("PACK_QTY"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_NM", item.GetValue("UNIT_NM"));

                                editListView.MainGrid.MainView.UpdateCurrentRow();

                                editListView.MainGrid.Focus();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 필수체크 //

        private bool editListViewtDataValidate()
        {
            if (editListView.MainGrid.RecordCount > 0)
            {
                for (int i = 0; i < editListView.MainGrid.MainView.DataRowCount; i++)
                {
                    string ITEM_CD = editListView.MainGrid.GetValue(i, "ITEM_CD").GetNullToEmpty();
                    int QTY = editListView.MainGrid.GetValue(i, "PACK_QTY").GetIntNullToZero();
                    string UNIT_NM = editListView.MainGrid.GetValue(i, "UNIT_NM").GetNullToEmpty();

                    if (ITEM_CD == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 제품코드를 선택해주세요.: ", i + 1));
                        return false;
                    }
                    if (QTY == 0)
                    {
                        MsgBox.Show(string.Format("{0}행의 수량을 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (UNIT_NM == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 단위를 선택해주세요.: ", i + 1));
                        return false;
                    }


                }
            }
            else
            {
                MsgBox.Show(string.Format("패킹품목을 추가해주세요."));
                return false;
            }
            return true;

        }
        #endregion

    }
}