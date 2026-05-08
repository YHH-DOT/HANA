#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD210250E10
// Description  : 발주입고등록
// Create By    : 2016.11.07 Kang Sang Kyu
// Modified By  : 2017.11.09 김영회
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
using System.Text.RegularExpressions;

#endregion

namespace GMINMES.View.PD
{
    public partial class PD210250E10 : BaseForm
    {
        //private DataTable addMstRows = new DataTable();  
        private bool chkVendNo = false;
        #region Member
        Control[] controls = null;
       // List<BadCdQty> lBadCls = new List<BadCdQty>();
        List<BadCdQty> badCdList = new List<BadCdQty>();
        List<ButtonEx> btnBadCdList = new List<ButtonEx>();
        List<ButtonEx> btnBadCauList = new List<ButtonEx>();
        List<int> QtyList = new List<int>();
        #endregion

        #region Constructor
        public PD210250E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //상세그리드 추가
            editListView.ActAddClicked += editListView_ActAddClicked;
            //상세그리드 삭제
            editListView.ActDeleteClicked += editListView_ActDeleteClicked;
            //상세그리드에 수주번호를 넣어놨을 때, 마스터 업체를 바꿀 경우 이벤트
            txtVendNo.EditValueChanged += TxtVendNo_EditValueChanged;
        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
           // this.NavMenuItemData.IsDel = true;
           // this.NavMenuItemData.IsEdt = true;
           /* SetToolbarButtons(new Models.ToolbarButtons()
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
                Delete = true,
                New = true,
                Save = true,
                SaveAndNew = false,
            });
            */
            SetToolbarButtons(
             isNew: true,
             isSave: true,
             isDelete: true,
             isRefresh: false,
             isExport: false,
             isPreview: false,
             isPrevious: false,
             isPrint: false
             );
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            // 필수항목
            lcItemInpDt.Tag = true;
            lcItemInpWacd.Tag = true;
            lcItemInpEmpNo.Tag = true;
            lcItemInpEmpNo.Tag = true;
            lcItemVendNo.Tag = true;
            //lcItemInpTmCls.Tag = true;

            //레이블 명칭 설정
            SetFieldNames();                   
            //입고일자           
            dteInpDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            
            //품목검색
            txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });
            //구성원검색
            fteInpEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", new List<object> { GlobalVar.CorpCd, fteInpEmpNo.CodeName   });
            
            fteInpEmpNo.EditValueChanged += (object value) =>
            {
                 DataParam param = value as DataParam;
                 if (param != null)
                 {
                     fteInpEmpNo.CodeId = param["EMP_NO"].ToString();
                     fteInpEmpNo.CodeName = param["EMP_NAME"].ToString();
                 }
            };
            fteInpEmpNo.DeleteButtonClicked+= (object sender, ButtonPressedEventArgs e) =>
            {
                fteInpEmpNo.CodeId = "";
                fteInpEmpNo.CodeName = "";
            };
            
            //lueWacd.EditValue = 10;           
            //fteInpEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, fteInpEmpNo.CodeName });
            
            //txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, "VEND_NO", "VEND_NM", "PORD_VEND_NO", "PORD_VEND_NO", new List<object> { GlobalVar.CorpCd, txtVendNo.CodeName });
            //업체검색
            txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtVendNo.CodeName });

            txtVendNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null && chkVendNo == false)
                {
                    txtVendNo.CodeId = param["ID"].ToString();
                    txtVendNo.CodeName = param["NM"].ToString();
                }
            };
            txtVendNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            { 
                txtVendNo.CodeId = "";
                txtVendNo.CodeName = "";
            };
            txtInpTotAmt.SetFormat2("###,###,###,###");
            txtInpTotQty.SetFormat2("n2");
                       
            //spnQty.SetFormat("n0");
            //spnQty.ButtonHide();
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                editListView.MainGrid.Init();
                editListView.MainGrid.AddColumn("INP_DT", "입고일자", false);
                editListView.MainGrid.AddColumn("INP_NO", "입고순번", false);
                editListView.MainGrid.AddColumn("INP_SQ", "입고순번");
                editListView.MainGrid.AddColumn("PORD_NO", "발주지시번호");
                editListView.MainGrid.AddColumn("PORD_SQ", "발주지시순번");
                editListView.MainGrid.AddColumn("PORD_VEND_NO", "발주업체코드",false);
                editListView.MainGrid.AddColumn("PORD_VEND_NM", "발주업체명");
                editListView.MainGrid.AddColumn("INP_QTY", "입고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("OK_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("BUTTON", "불량등록");
                editListView.MainGrid.AddColumn("PBAD_CLS", "불량코드",false);
                editListView.MainGrid.AddColumn("TEMPERATURE", "온도", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("TRANS_CD", "운송구분");
                editListView.MainGrid.AddColumn("WACD2", "표시사항");
                editListView.MainGrid.AddColumn("ITEM_NM", "품목명");
                editListView.MainGrid.AddColumn("ITEM_CD", "품목코드");
                editListView.MainGrid.AddColumn("QTY", "발주수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("UNIT_CD", "단위코드", false);
                editListView.MainGrid.AddColumn("UNIT_NM", "단위명");
                //editListView.MainGrid.AddColumn("INP_AMT", "입고금액", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                editListView.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0");
                editListView.MainGrid.AddColumn("INP_AMT", "입고금액", HorzAlignment.Far, FormatType.Numeric, "n0");
                editListView.MainGrid.AddColumn("REMK", "비고");
                editListView.MainGrid.AddColumn("BTNGU", "버튼구분", false);
                editListView.MainGrid.AddColumn("VEND_NO", "입고업체코드", false);
                editListView.MainGrid.AddColumn("VEND_NM", "입고업체명", false);
                editListView.MainGrid.AddColumn("LOT_NO", "LOT_NO");


                editListView.MainGrid.SetRepositoryItemSpinEdit("OK_QTY", "n2", null, true);
                //editListView.MainGrid.SetRepositoryItemSpinEdit("BAD_QTY", "n0", null, true);
                //불량등록 버튼
                editListView.MainGrid.SetRepositoryItemButtonEdit("BUTTON", true, "불량등록", DevExpress.Images.ImageResourceCache.Default.GetImage("images/business%20objects/boreport_16x16.png"));
                //그리드 컬럼내 버튼 이벤트
                ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;

                //수량 자동계산
                editListView.MainGrid.Columns["OK_QTY"].ColumnEdit.EditValueChanged += gridExOkQty_EditValueChanged;
                //editListView.MainGrid.Columns["BAD_QTY"].ColumnEdit.EditValueChanged += gridExBadQty_EditValueChanged;

                //운송구분
                editListView.MainGrid.SetRepositoryItemLookUpEdit("TRANS_CD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD5120", GlobalVar.CorpCd });

                //표시사항
                editListView.MainGrid.SetRepositoryItemLookUpEdit("WACD2", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD2060", GlobalVar.CorpCd });

                //품목코드 그리드 버튼
                //editListView.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                //editListView.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExItem_KeyDown;
                //editListView.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExItem_EditValueChanged;
                //((RepositoryItemButtonEdit)editListView.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExItem_ButtonClick;

                //단위
                //editListView.MainGrid.SetRepositoryItem("UNIT_NM", new RepositoryItemButtonEdit());
                //editListView.MainGrid.Columns["UNIT_NM"].ColumnEdit.KeyDown += gridExUnit_KeyDown;
                //editListView.MainGrid.Columns["UNIT_NM"].ColumnEdit.EditValueChanged += gridExUnit_EditValueChanged;
                //((RepositoryItemButtonEdit)editListView.MainGrid.Columns["UNIT_NM"].ColumnEdit).ButtonClick += gridExUnit_ButtonClick;

                editListView.MainGrid.Editable = true;
                editListView.ButtonLinkVisible = false;
                editListView.ButtonUnlinkVisible = false;
                editListView.ButtonExportVisible = false;

                editListView.MainGrid.SetWidth("ITEM_CD", 150);
                editListView.MainGrid.SetWidth("ITEM_NM", 180);
                editListView.MainGrid.SetWidth("QTY", 80);
                editListView.MainGrid.SetWidth("TEMPERATURE", 80);
                editListView.MainGrid.SetWidth("UPR", 80);
                editListView.MainGrid.SetWidth("AMT", 140);

                editListView.MainGrid.SetEditable(new List<string>
                {
                    "OK_QTY", "BUTTON","TRANS_CD","TEMPERATURE","WACD2"
                });
                editListView.BestFitColumns();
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
                lueWacd.SetDefault();
                lueWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m_pd1200_2, GlobalVar.CorpCd);
                if (lueWacd.RowCount > 0) lueWacd.SelectedIndex = 0;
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

            dteInpDt.DateTime = DateTime.Now;
            
            fteInpEmpNo.CodeId = GlobalVar.EmpNo;
            fteInpEmpNo.CodeName = GlobalVar.EmpNm;
            //spnQty.EditValue = 0;
            lueWacd.EditValue = "10";
            this.EditMode = Enums.EditModeEnum.New;
            //rdoEdirTmCls.EditValue = "10";
            //지시구분 Default 설정 (대진브로아는 출고지시만 사용)
            //lupEdirCls.EditValue = "10";
            txtVendNo.SetEnable(true);
            dteInpDt.SetEnable(true);
            lueWacd.SetEnable(true);
            txtRemk.SetEnable(true);
            fteInpEmpNo.SetEnable(true);

            editListView.SetToolbarVisible(true);
            editListView.ButtonAddVisible = true;
            editListView.ButtonAddEnabled = true;
            editListView.ButtonDeleteVisible = true;
            editListView.ButtonDeleteEnabled = true;
            editListView.SetEnable(true);
            editListView.MainGrid.SetEditable(new List<string>
            {
                "OK_QTY","BUTTON","TRANS_CD","TEMPERATURE","WACD2"
            });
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

           // ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("INP_NO", param);
                data.Add("R_CRUD", "R10");
                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210250E10_A20 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);

                        this.EditMode = EditModeEnum.Modify;

                        editListView.DataSource = res.GetData(0);
                        editListView.BestFitColumns();
                        controls.CallMethod("SetEnable", new Dictionary<Type, object>() { { typeof(bool), false }, { typeof(Color?), null } });
                       
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion

        #region DataLoad with DataTable
        protected override void DataLoad(DataTable paramTable, object param)
        {
            if (param == null || paramTable == null)
            {
                DataInit();
                return;
            }

            try
            {
                txtVendNo.CodeId = paramTable.Rows[0]["PORD_VEND_NO"].GetNullToEmpty();
                txtVendNo.CodeName = paramTable.Rows[0]["PORD_VEND_NM"].GetNullToEmpty();
                fteInpEmpNo.CodeId = GlobalVar.EmpNo;
                fteInpEmpNo.CodeName = GlobalVar.EmpNm;

                editListView.MainGrid.Init();
                editListView.MainGrid.DataTable = ParamDataTable;
                editListView.MainGrid.Editable = true;
                editListView.ButtonLinkVisible = false;
                editListView.ButtonUnlinkVisible = false;
                editListView.ButtonExportVisible = false;
                //editListView.MainGrid.SetRepositoryItemSpinEdit("OK_QTY", "n0", null, true);
                //editListView.MainGrid.SetRepositoryItemSpinEdit("BAD_QTY", "n0", null, true);
                editListView.MainGrid.ReadOnly = false;

                //금액 자동계산
                //editListView.MainGrid.Columns["OK_QTY"].ColumnEdit.EditValueChanged += gridExOkQty_EditValueChanged;
                //editListView.MainGrid.Columns["BAD_QTY"].ColumnEdit.EditValueChanged += gridExBadQty_EditValueChanged;
              
                editListView.MainGrid.SetEditable(new List<string>
                {
                    "OK_QTY","BUTTON"
                });

                editListView.BestFitColumns();
                editListView.MainGrid.MainView.PostEditor();
                //gridExCompute();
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
        void ListView_Load(string EdirNo)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("EDIR_NO", EdirNo);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210250E10_A20 = dtParams;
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
            }
        }
        #endregion

        #region ActNew
        protected override void ActNew()
        {           
            if (MsgBox.Show("신규로 등록하겠습니까?", "New", MessageBoxButtons.OKCancel) != DialogResult.OK)
                return;

            else
            {
                DataInit();
                editListView.MainGrid.Columns.Clear();
                InitGrid();
            }           
        }
        #endregion


        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DataValidateEditDtlGrid() == false) return;

            DataRequest req = null;
            DataResult res = null;

            //ShowWait();

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();
                List<SendDataV2> list = new List<SendDataV2>();

                List<DataRow> dtOkData = editListView.MainGrid.DataTable.GetStateAddToDataTable().Copy().AsEnumerable()
                    .Where(row => row["OK_QTY"].GetDecimalNullToZero() != 0 && row["ROWSTATE"].GetNullToEmpty() != "DELETE").ToList();

                List<DataRow> datarow = editListView.MainGrid.DataTable.GetStateAddToDataTable().Copy().AsEnumerable()
                    .Where(row => row["BAD_QTY"].GetDecimalNullToZero() != 0 && row["ROWSTATE"].GetNullToEmpty() != "DELETE").ToList();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10");
                sendValue.USP_PD210250E10_A10 = new object[] { dtMst, "V_INP_NO" };
                DataTable dtDtl = editListView.MainGrid.DataTable.Clone();
                if (dtOkData.Count != 0)
                {

                    foreach (DataRow row in dtOkData)
                    {
                        dtDtl.ImportRow(row);
                    }
                    dtDtl = dtDtl.SetParaRename()
                            .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                            .DataTableColumnInputData("V_INP_DT", dteInpDt.Text)
                            .DataTableColumnInputData("V_WACD", lueWacd.EditValue)
                            .DataTableColumnInputData("V_VEND_NO", txtVendNo.EditValue);
                    if (dtDtl != null)
                    {
                        sendValue.USP_PD210250E10_A20 = dtDtl;
                    }
                }

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);
                    if (errorMessages.Count == 0)
                    {
                        if (datarow.Count != 0)
                        { 
                            foreach (DataRow row in datarow)
                            {
                                if (row["BAD_QTY"].GetIntNullToZero() != 0)
                                {
                                    foreach (var item in badCdList)
                                    {
                                        list.Add(new SendDataV2("USP_PD210250E10_A20", new DataTable().RowAdd()
                                            .DataTableColumnInputData("R_CRUD", "I20")
                                            .DataTableColumnInputData("V_PORD_NO", row["PORD_NO"].ToString())
                                            .DataTableColumnInputData("V_PORD_SQ", row["PORD_SQ"].ToString())
                                            .DataTableColumnInputData("V_BAD_QTY", item.badQty)
                                            .DataTableColumnInputData("V_PBAD_CLS", item.badCd)
                                            .DataTableColumnInputData("V_INS_EMP_NO", GlobalVar.EmpNo)
                                            .DataTableColumnInputData("V_INP_NO", res.GetData(0).Rows[0]["RTN_KEY"].ToString())
                                            ));
                                    }
                                }
                            }
                            if (list.Count != 0)
                            {
                                ReturnData rtn = ProcCall(list);

                                if (!rtn.success)
                                {
                                    ShowErrBox(rtn.errorMessage);
                                }
                            }
                        }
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
                CloseWait();
            }
        }
        #endregion

        #region DataDelete
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            ShowWait();

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dtMst = editListView.MainGrid.DataTable.SetParaRename().DataTableColumnInputData("R_CRUD", "D10")
                                                                                 .DataTableColumnInputData("V_INP_DT",dteInpDt.Text);

                sendValue.USP_PD210250E10_A20 = dtMst;

                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                        //삭제시 EditMode는 List로 바꿔준다. 
                        this.EditMode = EditModeEnum.List;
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
            //if(this.txtVendNo.EditValue.GetNullToEmpty()==string.Empty)
            //{
            //    ShowMsgBox("입고업체를 먼저 선택해주세요");

            //    return;
            //}

            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.AddNewRow();
            editListView.MainGrid.MainView.Focus();
            editListView.MainGrid.MainView.UpdateCurrentRow();
            editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU", "N");
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "RORD_NO", "");

            //발주번호 그리드 버튼 PD5010M_VENDNO
            editListView.MainGrid.SetRepositoryItem("PORD_NO", new RepositoryItemButtonEdit());
            editListView.MainGrid.Columns["PORD_NO"].ColumnEdit.KeyDown += gridExPordNo_KeyDown;
            editListView.MainGrid.Columns["PORD_NO"].ColumnEdit.EditValueChanged += gridExPordNo_EditValueChanged;
            ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["PORD_NO"].ColumnEdit).ButtonClick += gridExPordNo_ButtonClick;

            //운송구분
            editListView.MainGrid.SetRepositoryItemLookUpEdit("TRANS_CD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "PD5120", GlobalVar.CorpCd });
                       
            editListView.MainGrid.SetColumnEditable("PORD_NO", true);
            editListView.MainGrid.SetColumnEditable("TRANS_CD", true);

        }
        #endregion

        #region // 품목명, 품목코드 Grid Button 이벤트 //
        void gridExPordNo_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "PORD_NO", null);
            }
        }
        void gridExPordNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU").GetNullToEmpty() == "N")
                //{
                    gridExPordNoFind();
                //}
                //else
                //{
                //    MsgBox.Show("수정 불가합니다.");
                //    return;
                //}
            }
        }
        void gridExPordNo_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                //if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU").GetNullToEmpty() == "N")
                //{
                    gridExPordNoFind();
            //    }
            //    else
            //    {
            //        MsgBox.Show("수정 불가합니다.");
            //        return;
            //    }
            }
        }
        void gridExPordNoFind()
        {
            try
            {
                editListView.MainGrid.MainView.PostEditor();
                int rowHandle = editListView.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetPd5010m_Vendno, new List<object> { GlobalVar.CorpCd, txtVendNo.CodeId });
              
                if (data != null)
                {
                    if (data.GetType() == typeof(DataParam))
                    {
                        editListView.MainGrid.SetValue(rowHandle, "PORD_VEND_NO", ((DataParam)data).GetValue("PORD_VEND_NO"));
                        editListView.MainGrid.SetValue(rowHandle, "PORD_VEND_NM", ((DataParam)data).GetValue("PORD_VEND_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "PORD_NO", ((DataParam)data).GetValue("PORD_NO"));
                        editListView.MainGrid.SetValue(rowHandle, "PORD_SQ", ((DataParam)data).GetValue("PORD_SQ"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", ((DataParam)data).GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "QTY", ((DataParam)data).GetValue("QTY"));
                        editListView.MainGrid.SetValue(rowHandle, "UPR", ((DataParam)data).GetValue("UPR"));
                        editListView.MainGrid.SetValue(rowHandle, "AMT", ((DataParam)data).GetValue("AMT"));                        
                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;
                        editListView.MainGrid.SetValue(rowHandle, "PORD_VEND_NO", listDataParam.First().GetValue("PORD_VEND_NO"));
                        editListView.MainGrid.SetValue(rowHandle, "PORD_VEND_NM", listDataParam.First().GetValue("PORD_VEND_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "PORD_NO", listDataParam.First().GetValue("PORD_NO"));
                        editListView.MainGrid.SetValue(rowHandle, "PORD_SQ", listDataParam.First().GetValue("PORD_SQ"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", listDataParam.First().GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "QTY", listDataParam.First().GetValue("QTY"));
                        editListView.MainGrid.SetValue(rowHandle, "UPR", listDataParam.First().GetValue("UPR"));
                        editListView.MainGrid.SetValue(rowHandle, "AMT", listDataParam.First().GetValue("AMT"));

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

                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PORD_VEND_NO", item.GetValue("PORD_VEND_NO"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PORD_VEND_NM", item.GetValue("PORD_VEND_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PORD_NO", item.GetValue("PORD_NO"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PORD_SQ", item.GetValue("PORD_SQ"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", item.GetValue("ITEM_CD"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", item.GetValue("ITEM_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_NM", item.GetValue("UNIT_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "QTY", item.GetValue("QTY"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UPR", item.GetValue("UPR"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "AMT", item.GetValue("AMT"));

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

        #region // 수주전표, 수주코드 Button 이벤트 //
        void gridExRordNo_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "RORD_SQ", null);
            }
        }
        void gridExRordNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU").GetNullToEmpty() == "N")
                {
                    gridExRordNoFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        //Grid 내 수주번호 버튼
        void gridExRordNo_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU").GetNullToEmpty() == "N")
                {
                    gridExRordNoFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExRordNoFind()
        {
            //출고업체가 없다면 Return
            if (txtVendNo.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("출고업체를 먼저 선택해주세요.");
                return;
            }
            else
            {
                try
                {

                    //거래처코드와 명칭을 같이 보내주기 위해 parameter를 dataList로 보냄
                    DataParam dataList = new DataParam();
                    dataList.Add("EDIR_VEND_NO", txtVendNo.CodeId.GetNullToEmpty());
                    dataList.Add("EDIR_VEND_NM", txtVendNo.CodeName.GetNullToEmpty());

                    PD310110P10 form = new PD310110P10();

                    form.SetOpenFormSub(this, true, EditModeEnum.List, dataList);
                    form.ShowDialog();

                    int rowHandle = editListView.MainGrid.FocusedRowHandle;

                    if (form.DialogResult == DialogResult.OK)
                    {
                        //팝업창에서 더블클릭 한다면, type = DataParam
                        if (form.returnValue.GetType() == typeof(DataParam))
                        {
                            DataParam returnValue = form.returnValue as DataParam;

                            editListView.MainGrid.MainView.PostEditor();

                            editListView.MainGrid.SetValue(rowHandle, "JQTY", returnValue["JQTY"].GetNullToZero());
                            editListView.MainGrid.SetValue(rowHandle, "RORD_NO", returnValue["RORD_NO"].GetNullToEmpty());
                            editListView.MainGrid.SetValue(rowHandle, "RORD_SQ", returnValue["RORD_SQ"].GetNullToEmpty());
                            editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", returnValue["ITEM_NM"].GetNullToEmpty());
                            editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", returnValue["ITEM_CD"].GetNullToEmpty());
                            editListView.MainGrid.SetValue(rowHandle, "ITEM_RV", returnValue["ITEM_RV"].GetNullToEmpty());
                            editListView.MainGrid.SetValue(rowHandle, "ITEM_SIZE", returnValue["ITEM_SIZE"].GetNullToEmpty());
                            editListView.MainGrid.SetValue(rowHandle, "SUB_SIZE", returnValue["SUB_SIZE"].GetNullToEmpty());
                            editListView.MainGrid.SetValue(rowHandle, "QTY", returnValue["QTY"].GetNullToZero());
                            editListView.MainGrid.SetValue(rowHandle, "EXC_QTY", returnValue["EXC_QTY"].GetNullToZero());
                            editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", returnValue["UNIT_NM"].GetNullToEmpty());
                            editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", returnValue["UNIT_CD"].GetNullToZero());
                            editListView.MainGrid.SetValue(rowHandle, "UPR", returnValue["UPR"].GetNullToZero());
                            editListView.MainGrid.SetValue(rowHandle, "AMT", returnValue["AMT"].GetNullToZero());
                            editListView.MainGrid.SetValue(rowHandle, "BTNGU", "N");
                            editListView.MainGrid.SetValue(rowHandle, "VEND_NO", returnValue["RORD_VEND_NO"].GetNullToEmpty());
                        }
                        //체크해서 보낸다면 Type은 List<DataRow>
                        else if (form.returnValue.GetType() == typeof(List<DataRow>))
                        {
                            List<DataRow> selecteRows = form.returnValue as List<DataRow>;

                            //DataRow의 경우 Collection(List) 형태로 가지고 있으므로 item으로 값을 컨트롤 할 수 있음.
                            foreach (var item in selecteRows)
                            {
                                int curRowHandle = 0;

                                if (selecteRows.IndexOf(item) == 0)
                                {
                                    curRowHandle = rowHandle;
                                }
                                else
                                {
                                    AddNewRow();
                                    curRowHandle = editListView.MainGrid.MainView.RowCount - 1;
                                }

                                editListView.MainGrid.SetValue(curRowHandle, "JQTY", item["JQTY"].GetNullToZero());
                                editListView.MainGrid.SetValue(curRowHandle, "RORD_NO", item["RORD_NO"].GetNullToEmpty());
                                editListView.MainGrid.SetValue(curRowHandle, "RORD_SQ", item["RORD_SQ"].GetNullToEmpty());
                                editListView.MainGrid.SetValue(curRowHandle, "ITEM_NM", item["ITEM_NM"].GetNullToEmpty());
                                editListView.MainGrid.SetValue(curRowHandle, "ITEM_CD", item["ITEM_CD"].GetNullToEmpty());
                                editListView.MainGrid.SetValue(curRowHandle, "ITEM_RV", item["ITEM_RV"].GetNullToEmpty());
                                editListView.MainGrid.SetValue(curRowHandle, "ITEM_SIZE", item["ITEM_SIZE"].GetNullToEmpty());
                                editListView.MainGrid.SetValue(curRowHandle, "SUB_SIZE", item["SUB_SIZE"].GetNullToEmpty());
                                editListView.MainGrid.SetValue(curRowHandle, "QTY", item["QTY"].GetNullToZero());
                                editListView.MainGrid.SetValue(curRowHandle, "EXC_QTY", item["EXC_QTY"].GetNullToZero());
                                editListView.MainGrid.SetValue(curRowHandle, "UNIT_NM", item["UNIT_NM"].GetNullToEmpty());
                                editListView.MainGrid.SetValue(curRowHandle, "UNIT_CD", item["UNIT_CD"].GetNullToZero());
                                editListView.MainGrid.SetValue(curRowHandle, "UPR", item["UPR"].GetNullToZero());
                                editListView.MainGrid.SetValue(curRowHandle, "AMT", item["AMT"].GetNullToZero());
                                editListView.MainGrid.SetValue(curRowHandle, "BTNGU", "N");
                                editListView.MainGrid.SetValue(curRowHandle, "VEND_NO", item["RORD_VEND_NO"].GetNullToEmpty());

                                editListView.MainGrid.MainView.UpdateCurrentRow();

                                editListView.MainGrid.Focus();
                                editListView.MainGrid.SetFocus(curRowHandle, "QTY");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowErrBox(ex);
                }
            }
        }
        #endregion

        #region  // 불량등록 //

        private void Button_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD").GetNullToEmpty() != "" )
            {
                if(editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "OK_QTY").GetNullToZero() == 0)
                { 
                    BadCdQty returnValues = null;
                    int sumqty = 0;
                    string sBadClsGroup = string.Empty;
                    DataParam param = new DataParam();
                    param.Add("ITEM_CD", editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD"));
                    param.Add("PORD_NO", editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PORD_NO"));
                    param.Add("PORD_SQ", editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PORD_SQ"));
                    param.Add("EMP_NO", editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "EMP_NO"));

                    PD210250E20 form = new PD210250E20();
                    form.SetOpenFormSub(this, false, EditModeEnum.New, param);
                    form.ShowDialog();

                    if (form.DialogResult == DialogResult.OK)
                    {
                        if (form.ReturnDatas != null && form.ReturnDatas.Count > 0)
                        {
                            List<int> tmpqty = new List<int>();
                            List<string> tmpcd = new List<string>();
                            
                            tmpqty = form.ReturnDatas["BAD_QTY"] as List<int>;
                            tmpcd = form.ReturnDatas["PBAD_CLS"] as List<string>;

                            for (int i = 0; i < tmpcd.Count; i++)
                            {
                                badCdList.Add(new BadCdQty(tmpcd[i].GetNullToEmpty(), tmpqty[i].GetIntNullToZero() ));
                                sumqty = sumqty + tmpqty[i].GetIntNullToZero();
                            }
                            
                        }
                      
                            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BAD_QTY", sumqty);
                            //editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "PBAD_CLS", sBadClsGroup);
                            editListView.MainGrid.MainView.PostEditor();
                            gridExCompute();
                       
                    }
                }
                else
                {
                    MsgBox.Show("등록된 양품수량이 있습니다.");
                }
            }
            else
            {
                MsgBox.Show("품목을 선택해주세요.");
            }
        }
        #endregion

        #region 불량수량 계산
        /// 계산함수(재귀)
        /// </summary>
        /// <param name="totalCnt">수량</param>
        /// <param name="cdCnt">코드 갯수</param>
        public void CalcBadQty(double totalCnt, double cdCnt)
        {
            int qty = 0;

            if (cdCnt == 0)
            {
                //Console.WriteLine("계산종료");
            }
            else
            {
                qty = (int)Math.Ceiling(totalCnt / cdCnt);
                QtyList.Add(qty);

                CalcBadQty(totalCnt - qty, cdCnt - 1);
            }
        }
        #endregion

        #region // 금액 자동계산 //       
        void gridExOkQty_EditValueChanged(object sender, EventArgs e)
        {           
            if (editListView.MainGrid.GetValue(editListView.MainGrid.FocusedRowHandle, "BAD_QTY").GetIntNullToZero() == 0)
            {
                editListView.MainGrid.MainView.PostEditor();
                gridExCompute();
            }
            else
            {
                editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "OK_QTY", 0);
                MsgBox.Show("등록된 불량수량이 있습니다.");                          
            }
        }
        void gridExBadQty_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.MainView.PostEditor();
            if (editListView.MainGrid.GetValue(editListView.MainGrid.FocusedRowHandle, "OK_QTY").GetIntNullToZero() == 0)
            {
                gridExCompute();
            }
            else
            {
                MsgBox.Show("등록된 양품수량이 있습니다.");                
            }
        }
        
        void gridExCompute()
        {
            try
            {                
                int rowHandle = editListView.MainGrid.MainView.FocusedRowHandle;
                decimal iOkQty = editListView.MainGrid.GetValue(rowHandle, "OK_QTY").GetDecimalNullToZero();
                //int iBadQty = Convert.ToInt32(editListView.MainGrid.GetValue(rowHandle, "BAD_QTY").GetIntNullToZero());
                decimal decUpr = Convert.ToDecimal(editListView.MainGrid.GetValue(rowHandle, "UPR").GetDecimalNullToZero());
                decimal inpAmt = editListView.MainGrid.GetValue(rowHandle, "INP_AMT").GetDecimalNullToZero();

                inpAmt = iOkQty * decUpr;

                editListView.MainGrid.SetValue(rowHandle, "INP_QTY", iOkQty);
                editListView.MainGrid.SetValue(rowHandle, "INP_AMT", Math.Round(inpAmt));
                editListView.MainGrid.MainView.PostEditor();

                //총 입고수량 계산
                int cnt = editListView.MainGrid.MainView.RowCount;
                decimal totQty = 0;
                decimal totAmt = 0;

                for (int i = 0; i < cnt; i++)
                {
                    totQty = totQty + editListView.MainGrid.GetValue(i, "INP_QTY").GetNullToZero();
                    totAmt = totAmt + editListView.MainGrid.GetValue(i, "INP_AMT").GetNullToZero();
                }
                txtInpTotQty.Text = totQty.ToString();
                txtInpTotAmt.Text = totAmt.ToString();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        private void TxtVendNo_EditValueChanged(object value)
        {   
            if(value != null)
            { 
                List<DataRow> datarow = (editListView.DataSource as DataTable).AsEnumerable().Where(row => row["PORD_VEND_NO"].GetNullToEmpty() != "" && row["PORD_VEND_NO"].GetNullToEmpty() != txtVendNo.CodeId.GetNullToEmpty() && txtVendNo.CodeId.GetNullToEmpty() != "").ToList();
                bool chk = false;
                foreach (DataRow row in datarow)
                {
                    if (row["PORD_VEND_NO"].GetNullToEmpty() != txtVendNo.CodeId.GetNullToEmpty())
                    {
                        chk = true;
                    }
                }
                if (chk == true)
                {
                    ShowMsgBox("발주업체와 입고업체가 다릅니다.");
                    txtVendNo.CodeId = "";
                    txtVendNo.CodeName = "";
                    chkVendNo = true;
                }
            }
        }
        

        #region // 그리드 필수체크 //
        private bool DataValidateEditDtlGrid()
        {
            try
            {
                if (editListView.MainGrid.RecordCount > 0)
                {

                    for (int i = 0; i < editListView.MainGrid.MainView.DataRowCount; i++)
                    {
                        //string PART_CD = editListView.MainGrid.GetValue(i, "ITEM_CD").GetNullToEmpty();
                        //string UNIT_NM = editListView.MainGrid.GetValue(i, "UNIT_NM").GetNullToEmpty();
                        decimal iQty = editListView.MainGrid.GetValue(i, "INP_QTY").GetDecimalNullToZero();
                        decimal iBadQty = editListView.MainGrid.GetValue(i, "BAD_QTY").GetDecimalNullToZero();

                        //if (PART_CD == "")
                        //{
                        //    MsgBox.Show(string.Format("{0}행의 품목명을 입력하세요: ", i + 1));
                        //    return false;
                        //}
                        if (iQty == 0 && iBadQty == 0)
                        {
                            MsgBox.Show(string.Format("{0}행의 수량을 입력하세요.: ", i + 1));
                            return false;
                        }
                        //if (UNIT_NM == "")
                        //{
                        //    MsgBox.Show(string.Format("{0}행의 단위를 입력하세요.: ", i + 1));
                        //    return false;
                        //}
                    }
                }
                else if(editListView.MainGrid.RecordCount == 0)
                {
                    MsgBox.Show("입고 항목을 입력해주세요.");
                    return false;
                }
                return true;
            }
            catch
            {

                return false;
            }
        }
        #endregion
        private class BadCdQty
        {
            /// <summary>
            /// 불량코드
            /// </summary>
            public string badCd { get; set; }
            /// <summary>
            /// 불량수량
            /// </summary>
            public int badQty { get; set; }

            public BadCdQty(string _badCd, int _badQty)
            {
                this.badCd = _badCd;
                this.badQty = _badQty;
            }

        }
    }

   
}