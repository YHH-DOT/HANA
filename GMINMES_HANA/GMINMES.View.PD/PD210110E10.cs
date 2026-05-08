#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD210110E10
// Description  : 출고지시서등록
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
    public partial class PD210110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PD210110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //납품구분방법
            lupEmetCls.EditValueChanged += (object sender, EventArgs e) =>
            {
                lupEmetsubCls.DataSource = null;
                

                if (lupEmetCls.EditValue.GetNullToEmpty() == "")
                {
                    if (lupEmetsubCls.Tag != null)
                    {
                        lupEmetsubCls.DataSource = lupEmetsubCls.Tag;
                    }
                }
                else
                {
                    DataTable dt = lupEmetsubCls.Tag as DataTable;
                    if (dt != null)
                    {
                        var rowFilter = dt.AsEnumerable()
                            .Where(row => row["CD_V1"].GetNullToEmpty() == lupEmetCls.EditValue.GetNullToEmpty());
                        if (rowFilter.Any())
                        {
                            lupEmetsubCls.DataSource = rowFilter.CopyToDataTable();
                        }
                    }
                }

                lupEmetsubCls.EditValue = "";
            };
            this.Shown += delegate (object sender, EventArgs e)
            {
                lupEdirCls.Focus();
            };
            //상세그리드 추가
            editListView.ActAddClicked += editListView_ActAddClicked;
            //상세그리드 삭제
            editListView.ActDeleteClicked += editListView_ActDeleteClicked;
            //상세그리드에 수주번호를 넣어놨을 때, 마스터 업체를 바꿀 경우 이벤트
            txtEdirVendNo.EditValueChanged += TxtEdirVendNo_EditValueChanged;
        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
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
                Delete = true
            });
            if (this.MainParent.Contains("PD210150L10"))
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
                    New = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Cancel = false,
                    Delete = false

                });
            }
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            // 필수항목

            lcItemEdirDt.Tag = true;
            lcItemEdirCls.Tag = true;
            lcItemWacd.Tag = true;
            lcItemEdirOrgNo.Tag = true;
            lcItemEdirEmpNo.Tag = true;
            lcItemTrnsEmpNo.Tag = true;
            lcItemEdirVendNo.Tag = true;
            //lcItemEmetCls.Tag = true;
            lcItemEdirTmCls.Tag = true;
            //lcItemEmetsubCls.Tag = true;

            //레이블 명칭 설정
            SetFieldNames();

            txtEdirNo.SetEnable();
            txtDataRegnt.SetEnable();
            txtDataRegdt.SetEnable();

            //품목검색
            txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });
            //구성원검색
            txtEdirEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", new List<object> { GlobalVar.CorpCd, txtEdirEmpNo.CodeName   });
            
            txtEdirEmpNo.EditValueChanged += (object value) =>
            {
                 DataParam param = value as DataParam;
                 if (param != null)
                 {
                     txtEdirEmpNo.CodeId = param["EMP_NO"].ToString();
                     txtEdirEmpNo.CodeName = param["EMP_NAME"].ToString();
                     txtEdirOrgNo.CodeId = param["ORG_NO"].ToString();
                     txtEdirOrgNo.CodeName = param["ORG_NM"].ToString();
                 }
            };
            txtEdirEmpNo.DeleteButtonClicked+= (object sender, ButtonPressedEventArgs e) =>
            {
                txtEdirEmpNo.CodeId = "";
                txtEdirEmpNo.CodeName = "";
                txtEdirOrgNo.CodeId = "";
                txtEdirOrgNo.CodeName = "";
            };
            
            lueWacd.EditValue = 10;
            txtEdirOrgNo.txtCodeNm.Properties.Buttons.Clear();
            txtEdirOrgNo.txtCodeNm.SetEnable(false);
            txtEdirOrgNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "ORG_NO", "ORG_NM", "EDIR_ORG_NO", "EDIR_ORG_NO_NM", new List<object> { GlobalVar.CorpCd, txtEdirEmpNo.CodeName });

            fteTrnsEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, fteTrnsEmpNo.CodeName });
            
            txtEdirVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", "EDIR_VEND_NO", "EDIR_VEND_NO_NM", new List<object> { GlobalVar.CorpCd, txtEdirVendNo.CodeName });
            //txtEdirVendNo.EditValueChanged += (object value) =>
            //{
            //    DataParam param = value as DataParam;
            //    if (param != null)
            //    {
            //        txtEdirVendNo.CodeId = param["VEND_NO"].ToString();
            //        txtEdirVendNo.CodeName = param["VEND_NM"].ToString();
            //        lueRegnCls.EditValue = param["REGN_CLS"].ToString();
            //    }
            //};

            spnQty.SetFormat("n0");
            spnQty.ButtonHide();

            //출고지시서조회(PD210150L10)에서 호출 시 SetEnable
            if (this.MainParent.Contains("PD210150L10"))
            {
                controls.CallMethod("SetEnable");
            }
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                editListView.MainGrid.Init();
                editListView.MainGrid.AddColumn("EDIR_NO", "출고지시번호", false);
                editListView.MainGrid.AddColumn("EDIR_SQ", "출고지시순번", false);
                editListView.MainGrid.AddColumn("JQTY", "재고수량", false);
                editListView.MainGrid.AddColumn("RORD_NO", "수주번호", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("RORD_SQ", "수주순번", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("IP_FLAG_NM", "구분", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("ITEM_NM", "품목명");
                editListView.MainGrid.AddColumn("ITEM_CD", "품목코드");
                editListView.MainGrid.AddColumn("ITEM_RV", "품목리비전",false);
                editListView.MainGrid.AddColumn("ITEM_SIZE", "규격");
                editListView.MainGrid.AddColumn("SUB_SIZE", "하위규격");
                editListView.MainGrid.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("EXC_QTY", "환산수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("UNIT_CD", "단위코드", false);
                editListView.MainGrid.AddColumn("UNIT_NM", "단위명");
                editListView.MainGrid.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2");
                editListView.MainGrid.AddColumn("REMK", "비고");
                editListView.MainGrid.AddColumn("BTNGU", "버튼구분", false);
                editListView.MainGrid.AddColumn("VEND_NO", "거래처", false);
                editListView.MainGrid.AddColumn("COM_YN", "완료여부", false);


                editListView.MainGrid.SetVisible(false, "UPR", "AMT");

                editListView.MainGrid.SetRepositoryItemSpinEdit("QTY", "n2", null, true);
                editListView.MainGrid.SetRepositoryItemSpinEdit("UPR", "n2", null, true);
                editListView.MainGrid.SetRepositoryItemSpinEdit("AMT", "n2", null, true);

                //금액 자동계산
                editListView.MainGrid.Columns["QTY"].ColumnEdit.EditValueChanged += gridExQty_EditValueChanged;
                editListView.MainGrid.Columns["UPR"].ColumnEdit.EditValueChanged += gridExUpr_EditValueChanged;

                //품목코드 그리드 버튼
                editListView.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                editListView.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExItem_KeyDown;
                editListView.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExItem_EditValueChanged;
                ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExItem_ButtonClick;

                //수주전표 그리드 버튼
                editListView.MainGrid.SetRepositoryItem("RORD_NO", new RepositoryItemButtonEdit());
                editListView.MainGrid.Columns["RORD_NO"].ColumnEdit.KeyDown += gridExRordNo_KeyDown;
                editListView.MainGrid.Columns["RORD_NO"].ColumnEdit.EditValueChanged += gridExRordNo_EditValueChanged;
                ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["RORD_NO"].ColumnEdit).ButtonClick += gridExRordNo_ButtonClick;

                //단위
                editListView.MainGrid.SetRepositoryItem("UNIT_NM", new RepositoryItemButtonEdit());
                editListView.MainGrid.Columns["UNIT_NM"].ColumnEdit.KeyDown += gridExUnit_KeyDown;
                editListView.MainGrid.Columns["UNIT_NM"].ColumnEdit.EditValueChanged += gridExUnit_EditValueChanged;
                ((RepositoryItemButtonEdit)editListView.MainGrid.Columns["UNIT_NM"].ColumnEdit).ButtonClick += gridExUnit_ButtonClick;

                editListView.MainGrid.Editable = true;
                editListView.ButtonLinkVisible = false;
                editListView.ButtonUnlinkVisible = false;
                editListView.ButtonExportVisible = false;

                editListView.MainGrid.SetEditable(new List<string>
                {
                    "QTY", "UPR", "ITEM_NM", "RORD_NO", "UNIT_NM"
                });
                editListView.MainGrid.SetWidth("RORD_NO", 120);
                editListView.MainGrid.SetWidth("ITEM_CD", 150);
                editListView.MainGrid.SetWidth("ITEM_NM", 180);
                editListView.MainGrid.SetWidth("ITEM_SIZE", 180);
                editListView.MainGrid.SetWidth("QTY", 80);
                editListView.MainGrid.SetWidth("UPR", 80);
                editListView.MainGrid.SetWidth("AMT", 140);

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
                lupEdirCls.SetDefault();
                lupEdirCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1100", GlobalVar.CorpCd);

                lueWacd.SetDefault();
                lueWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);

                lueRwacd.SetDefault();
                lueRwacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);


                lueRegnCls.SetDefault();
                lueRegnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1050", GlobalVar.CorpCd);


                //납품방법 추가(2017-08-28 김영회)
                lupEmetCls.SetDefault();
                lupEmetCls.SetNullText("선택");
                lupEmetCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1360", GlobalVar.CorpCd);
                if (lupEmetCls.RowCount > 0) lupEmetCls.SelectedIndex = 0;

                //납품방법상세
                lupEmetsubCls.SetDefault();
                lupEmetsubCls.SetNullText("선택");
                lupEmetsubCls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1370", GlobalVar.CorpCd);
                lupEmetsubCls.DataSource = (lupEmetsubCls.Tag as DataTable).Copy();
                if (lupEmetsubCls.RowCount > 0) lupEmetsubCls.SelectedIndex = 0;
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

            dteEdirDt.DateTime = DateTime.Now;

            txtEdirEmpNo.CodeId = GlobalVar.EmpNo;
            txtEdirEmpNo.CodeName = GlobalVar.EmpNm;
            txtEdirOrgNo.CodeId = GlobalVar.OrgNo;
            txtEdirOrgNo.CodeName = GlobalVar.OrgNm;
            fteTrnsEmpNo.CodeId = GlobalVar.EmpNo;
            fteTrnsEmpNo.CodeName = GlobalVar.EmpNm;
            spnQty.EditValue = 0;
            lueWacd.EditValue = "10";
            this.EditMode = Enums.EditModeEnum.New;
            rdoEdirTmCls.EditValue = "10";
            //지시구분 Default 설정 (대진브로아는 출고지시만 사용)
            lupEdirCls.EditValue = "10";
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

                DataTable dtParams = new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_EDIR_NO", param.ToString())
                    .DataTableColumnInputData("V_PAGE_NO",1)
                    .DataTableColumnInputData("V_PAGE_SIZE", 1);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];

                        dr.lcGroupBind(lc);

                        if (!string.IsNullOrEmpty(txtEdirNo.Text))
                        {
                            fteTrnsEmpNo.CodeId = dr["TRNS_EMP_NO"];
                            fteTrnsEmpNo.CodeName = dr["TRNS_EMP_NM"];
                            txtEdirEmpNo.CodeId = dr["EDIR_EMP_NO"];
                            txtEdirEmpNo.CodeName = dr["EDIR_EMP_NM"];
                            txtEdirOrgNo.CodeId = dr["EDIR_ORG_NO"];
                            txtEdirOrgNo.CodeName = dr["EDIR_ORG_NM"];

                            string RegTmCls = null;
                            RegTmCls = dr["EDIR_TM_CLS"].GetNullToEmpty(); 
                            if (RegTmCls == "10")
                            {
                                rdoEdirTmCls.EditValue = "10";
                            }
                            else
                            {
                                rdoEdirTmCls.EditValue = "50";
                            }

                            this.EditMode = EditModeEnum.Modify;
                            lueWacd.SetEnable();
                            beeRordNo.SetEnable();
                            lupEdirCls.SetEnable();

                            ListView_Load(param.ToString());
                        }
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
                sendValue.USP_PD210110E10_A20 = dtParams;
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
            if (this.EditMode != EditModeEnum.New)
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

            ShowWait();

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();
                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_EDIR_TM_CLS", rdoEdirTmCls.EditValue);

                //DataTable dtDtl = editListView.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();
                DataTable dtDtl = editListView.MainGrid.DataTable.SetParaRename().GetStateAddToDataTable();

                sendValue.USP_PD210110E10_A10 = new object[] { dtMst, "V_EDIR_NO" };
                sendValue.USP_PD210110E10_A20 = dtDtl;
                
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

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "D10");

                sendValue.USP_PD210110E10_A10 = dtMst;

                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                        //삭제시 EditMode는 List로 바꿔준다. 
                        //TxtEdirVendNo_EditValueChanged 함수에서 조건을 걸기위해 사용하므로 다른곳에서 사용 시 삭제할것.
                        //이슈 : 삭제시 Grid 시점문제로 인해 Vend_NO 컬럼이 없다고 알럿이 떳음.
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
            if(this.txtEdirVendNo.EditValue.GetNullToEmpty()==string.Empty)
            {
                ShowMsgBox("출고업체를 먼저 선택해주세요");

                return;
            }

            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.AddNewRow();
            editListView.MainGrid.MainView.Focus();
            editListView.MainGrid.MainView.UpdateCurrentRow();
            editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU", "N");
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "RORD_NO", "");

        }
        #endregion

        #region // 품목명, 품목코드 Grid Button 이벤트 //
        void gridExItem_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }
        void gridExItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU").GetNullToEmpty() == "N")
                {
                    gridExItemNmFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExItem_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU").GetNullToEmpty() == "N")
                {
                    gridExItemNmFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExItemNmFind()
        {
            try
            {
                editListView.MainGrid.MainView.PostEditor();
                int rowHandle = editListView.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetPd1000m, new List<object> { GlobalVar.CorpCd, editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD") });

                if (data != null)
                {
                    if (data.GetType() == typeof(DataParam))
                    {
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_SIZE", ((DataParam)data).GetValue("ITEM_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "SUB_SIZE", ((DataParam)data).GetValue("SUB_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", ((DataParam)data).GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", ((DataParam)data).GetValue("UNIT_CD"));
                        //editListView.MainGrid.SetValue(rowHandle, "UPR", Convert.ToDecimal(((DataParam)data).GetValue("ITEM_PRI").GetDecimalNullToZero()));

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_RV", listDataParam.First().GetValue("ITEM_RV"));
                        editListView.MainGrid.SetValue(rowHandle, "ITEM_SIZE", listDataParam.First().GetValue("ITEM_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "SUB_SIZE", listDataParam.First().GetValue("SUB_SIZE"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", listDataParam.First().GetValue("UNIT_NM"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", listDataParam.First().GetValue("UNIT_CD"));
                        //editListView.MainGrid.SetValue(rowHandle, "UPR", Convert.ToDecimal(listDataParam.First().GetValue("ITEM_PRI").GetDecimalNullToZero()));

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

                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", item.GetValue("ITEM_CD"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_NM", item.GetValue("ITEM_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_RV", item.GetValue("ITEM_RV"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_SIZE", item.GetValue("ITEM_SIZE"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "SUB_SIZE", item.GetValue("SUB_SIZE"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_NM", item.GetValue("UNIT_NM"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_CD", item.GetValue("UNIT_CD"));
                                //editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UPR", Convert.ToDecimal(item.GetValue("ITEM_PRI").GetDecimalNullToZero()));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "REQ_DT", DateTime.Now.ToString("yyyy-MM-dd"));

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
            if (txtEdirVendNo.EditValue.GetNullToEmpty() == "")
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
                    dataList.Add("EDIR_VEND_NO", txtEdirVendNo.CodeId.GetNullToEmpty());
                    dataList.Add("EDIR_VEND_NM", txtEdirVendNo.CodeName.GetNullToEmpty());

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

        #region // 단위명 //
        void gridExUnit_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "UNIT_NM", null);
            }
        }
        void gridExUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT").GetNullToEmpty() == "Y")
                //{
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU").GetNullToEmpty() == "N")
                {
                    gridExUnitFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExUnit_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                //if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT").GetNullToEmpty() == "Y")
                //{
                if (editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU").GetNullToEmpty() == "N")
                {
                    gridExUnitFind();
                }
                else
                {
                    MsgBox.Show("수정 불가합니다.");
                    return;
                }
            }
        }
        void gridExUnitFind()
        {
            try
            {
                editListView.MainGrid.MainView.PostEditor();
                int rowHandle = editListView.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPD2500_UNIT_SALES, new List<object> { GlobalVar.CorpCd
                                                                                                            , editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_CD")
                                                                                                            , editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ITEM_RV")});

                if (data != null)
                {

                    if (data.GetType() == typeof(DataParam))
                    {
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", ((DataParam)data).GetValue("UNIT_NM"));
                        //editListView.MainGrid.SetValue(rowHandle, "UNIT_NM_CD", ((DataParam)data).GetValue("UNIT_NM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", ((DataParam)data).GetValue("UNIT_CD"));
                        //editListView.MainGrid.SetValue(rowHandle, "ISEDIT", "Y");

                        editListView.MainGrid.MainView.UpdateCurrentRow();

                        editListView.MainGrid.Focus();
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;

                        editListView.MainGrid.SetValue(rowHandle, "UNIT_NM", listDataParam.First().GetValue("UNIT_NM"));
                        //editListView.MainGrid.SetValue(rowHandle, "UNIT_NM_CD", listDataParam.First().GetValue("UNIT_NM_CD"));
                        editListView.MainGrid.SetValue(rowHandle, "UNIT_CD", listDataParam.First().GetValue("UNIT_CD"));
                        //editListView.MainGrid.SetValue(rowHandle, "ISEDIT", "Y");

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
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_NM", item.GetValue("UNIT_NM"));
                                //editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_NM_CD", item.GetValue("UNIT_NM_CD"));
                                editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "UNIT_CD", item.GetValue("UNIT_CD"));
                                //editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ISEDIT", "Y");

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

        #region // 금액 자동계산 //       
        void gridExUpr_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.MainView.PostEditor();
            gridExCompute();
        }
        void gridExQty_EditValueChanged(object sender, EventArgs e)
        {
            editListView.MainGrid.MainView.PostEditor();
            gridExCompute();
        }
        /*
        void editListView_CellValueChanged(object sender, CellValueChangedEventArgs e)

        {
            if (!IsLoaded)
                return;

            GridView view = (GridView)sender;
            int rowHandle = editListView.MainGrid.FocusedRowHandle;

            if (e.Column.FieldName == "QTY" || e.Column.FieldName == "UPR")
            {

                editListView.MainGrid.MainView.PostEditor();
                gridExCompute();
            }
        }
        */
        void gridExCompute()

        {
            try
            {
                /*
                int rowHandle = editListView.MainGrid.MainView.FocusedRowHandle;
                int decJQty = Convert.ToInt32(editListView.MainGrid.GetValue(rowHandle, "JQTY").GetIntNullToZero());
                int decQty = Convert.ToInt32(editListView.MainGrid.GetValue(rowHandle, "QTY").GetIntNullToZero());
                int decUpr = Convert.ToInt32(editListView.MainGrid.GetValue(rowHandle, "UPR").GetIntNullToZero());
                int decAmt = 0;

                if (decQty > decJQty)
                {
                    MsgBox.Show("재고수량이 부족합니다.");
                    return;
                }
                editListView.MainGrid.SetValue(rowHandle, "AMT", decQty * decUpr);
                editListView.MainGrid.MainView.PostEditor();
                */
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }
        private void TxtEdirVendNo_EditValueChanged(object value)
        {
            //업체 선택 시 지역구분 자동완성
            DataParam param = value as DataParam;
            if (param != null)
            {
                lueRegnCls.EditValue = param["REGN_CLS"].ToString();
            }

            //업체 삭제시 이벤트(그리드를 삭제함)
            if (this.EditMode != EditModeEnum.List)
            {
                if (txtEdirVendNo.EditValue.GetNullToEmpty() == "")
                {
                    if((editListView.DataSource as DataTable).AsEnumerable().Any(row => row["VEND_NO"].GetNullToEmpty() != ""))
                    {
                        List<DataRow> datarow = (editListView.DataSource as DataTable).AsEnumerable().Where(row => row["VEND_NO"].GetNullToEmpty() != "").ToList();
                        foreach (DataRow row in datarow)
                        {
                            row.Delete();
                        }
                        if (datarow.Count > 0)
                        {
                            ShowMsgBox("출고업체가 변경되어 상세내역이 삭제되었습니다.");
                        }
                    }
                    //업체를 삭제하면 지역구분 초기화
                    lueRegnCls.EditValue = "";

                    (editListView.DataSource as DataTable).AcceptChanges();
                }
                else
                {
                    List<DataRow> datarow = (editListView.DataSource as DataTable).AsEnumerable().Where(row => row["VEND_NO"].GetNullToEmpty() != "" && row["VEND_NO"].GetNullToEmpty() != txtEdirVendNo.EditValue.GetNullToEmpty()).ToList();
                    foreach (DataRow row in datarow)
                    {
                        row.Delete();
                    }
                    if (datarow.Count > 0)
                    {
                        ShowMsgBox("출고업체가 변경되어 상세내역이 삭제되었습니다.");
                    }

                    (editListView.DataSource as DataTable).AcceptChanges();
                }
            }
        }
        #endregion

        #region // 그리드 필수체크 //
        private bool DataValidateEditDtlGrid()
        {
            try
            {
                if (editListView.MainGrid.RecordCount > 0)
                {

                    for (int i = 0; i < editListView.MainGrid.MainView.DataRowCount; i++)
                    {
                        string PART_CD = editListView.MainGrid.GetValue(i, "ITEM_CD").GetNullToEmpty();
                        string UNIT_NM = editListView.MainGrid.GetValue(i, "UNIT_NM").GetNullToEmpty();
                        int QTY = editListView.MainGrid.GetValue(i, "QTY").GetIntNullToZero();

                        if (PART_CD == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 품목명을 입력하세요: ", i + 1));
                            return false;
                        }
                        if (QTY == 0)
                        {
                            MsgBox.Show(string.Format("{0}행의 수량를 입력하세요.: ", i + 1));
                            return false;
                        }
                        if (UNIT_NM == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 단위를 입력하세요.: ", i + 1));
                            return false;
                        }
                    }
                }
                else if(editListView.MainGrid.RecordCount == 0)
                {
                    MsgBox.Show("출고 항목을 입력해주세요.");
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
    }
}