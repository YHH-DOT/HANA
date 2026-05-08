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
using DevExpress.XtraBars;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;

namespace GMINMES.View.ED
{
    public partial class ED110110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        public ED110110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            editEmdtlGrid.ActAddClicked += editEmdtlGrid_ActAddClicked;
            editEmdtlGrid.ActDeleteClicked += editEmdtlGrid_ActDeleteClicked;
            editMEmdtlGrid.ActAddClicked += editMEmdtlGrid_ActAddClicked;
            editMEmdtlGrid.ActDeleteClicked += editMEmdtlGrid_ActDeleteClicked;
            editMold21Grid.ActAddClicked += editMold21Grid_ActAddClicked;
            editMold21Grid.ActDeleteClicked += editMold21Grid_ActDeleteClicked;
            editMEmdtlGrid.MainGrid.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
            {
                string org = (editMEmdtlGrid.MainGrid.MainView.DataSource as DataView).Table.Rows[editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle]["BTNGU"].GetNullToEmpty();

                if (org == "Y" && (
                    editMEmdtlGrid.MainGrid.MainView.FocusedColumn.FieldName == "ITEM_NM"
                    ))
                {
                    e.Cancel = true;
                }

            };

            this.Shown += (sender, args) =>
            {
                //Shown 후에 필드명 재정리
                SetFieldNames();
                btnEquiSearch.PerformClick();
            };

            editEqui.ActLinkDeleteClicked += EditEqui_ActLinkDeleteClicked;

            tabbedControlGroup1.SelectedTabPage = layoutControlGroup1;
        }

        #region // 컨트롤셋팅 // 
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = true,
                Save = true,
                SaveAndClose = true,
                SaveAndNew = true,
                Cancel = false,
                Delete = true,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Copy = false,
                Refresh = false,
                Export = true,
                Print = true,
                Preview = true
            });

            if (this.MainParent.Contains("ED110210L10"))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Confirm = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    New = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Delete = false,
                    Cancel = false,
                    Export = true,
                    Print = true,
                    Preview = true

                });
            }
        }
        protected override void InitControls()
        {

            //txtRntVendNo.Tag = true;
            lcItemMoldCls.Tag = true;
            lcItemMoldNm.Tag = true;
            lcItemCtrDeptNo.Tag = true;
            lcItemCtrEmpNo.Tag = true;
            lcItemSetFactCls.Tag = true;
            lcItemAcqCls.Tag = true;
            lcItemAcqDt.Tag = true;
            lcItemDcqDt.Tag = true;
            lcItemUseYn.Tag = true;
            lcItemStatCls.Tag = true;
            lcItemSetProcCls.Tag = true;
            lcItemPbQty.Tag = true;
            ;

            //txtRntVendNo.txtCodeNm.SetEnable(false);
            txtMoldCd.SetEnable(false);

            SetFieldNames();

            // 관리담당자, 관리부서
            txtCtrEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, txtCtrEmpNo.CodeName });
            txtCtrEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtCtrEmpNo.CodeId = param["EMP_NO"].ToString();
                    txtCtrEmpNo.CodeName = param["EMP_NAME"].ToString();
                    txtCtrDeptNo.CodeId = param["ORG_NO"].ToString();
                    txtCtrDeptNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            txtCtrEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtCtrEmpNo.CodeId = "";
                txtCtrEmpNo.CodeName = "";
                txtCtrDeptNo.CodeId = "";
                txtCtrDeptNo.CodeName = "";
            };
            txtCtrDeptNo.txtCodeNm.Properties.Buttons.Clear();
            txtCtrDeptNo.txtCodeNm.SetEnable(false);

            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;

            if (this.MainParent.Contains("ED110210L10"))
            {
                controls.CallMethod("SetEnable");
            }

            //설비분류
            lupEquiCls.SetDefault();
            lupEquiCls.SetNullText("선택");
            lupEquiCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1010", GlobalVar.CorpCd);
            if (lupEquiCls.RowCount > 0) lupEquiCls.SelectedIndex = 0;

            if (this.EditMode == EditModeEnum.New)
                tabbedControlGroup1.TabPages[3].Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            else
                tabbedControlGroup1.TabPages[3].Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

            lcItemMtbf.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcItemMttr.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcItemMttf.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        }

        protected override void InitCombo()
        {

            //금형분류
            lupMoldCls.SetDefault();
            lupMoldCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "ED1010", GlobalVar.CorpCd);
            lupMoldCls.EditValueChanged += (object sender, EventArgs e) =>
            {
                editEmdtlGrid.MainGrid.Clear();
            };

            //설치공장 
            lupSetFactCls.SetDefault();
            lupSetFactCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "ED1080", GlobalVar.CorpCd);

            //설치공정
            lupSetProcCls.SetDefault();
            lupSetProcCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "ED1090", GlobalVar.CorpCd);

            //취득구분
            lupAcqCls.SetDefault();
            lupAcqCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "ED1020", GlobalVar.CorpCd);

            //보유구분
            lupOwnCls.SetDefault();
            lupOwnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "ED1030", GlobalVar.CorpCd);

            //금형상태
            lupStatCls.SetDefault();
            lupStatCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "ED1060", GlobalVar.CorpCd);

        }

        protected override void InitGrid()
        {
            try
            {
                //금형이력
                editEmdtlGrid.MainGrid.Init();
                editEmdtlGrid.MainGrid.AddColumn("MOLD_CD", "금형코드", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("EHST_NO", "이력전표번호", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("EHST_DT", "이력일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editEmdtlGrid.MainGrid.AddColumn("HST_CLS", "변동코드", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("HST_CONT", "변동항목");
                editEmdtlGrid.MainGrid.AddColumn("ISP_DT", "검사일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editEmdtlGrid.MainGrid.AddColumn("END_DT", "만료일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editEmdtlGrid.MainGrid.AddColumn("REP_TM", "소요시간", HorzAlignment.Far, FormatType.Numeric, "n0");
                editEmdtlGrid.MainGrid.AddColumn("HST_EMP_NO", "처리담당자", false);
                editEmdtlGrid.MainGrid.AddColumn("HST_ORG_NO", "처리부서코드", false);
                editEmdtlGrid.MainGrid.AddColumn("HST_EMP_NM", "처리담당자", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("HST_ORG_NM", "처리부서");
                editEmdtlGrid.MainGrid.AddColumn("CTR_EMP_NO", "담당자", false);
                editEmdtlGrid.MainGrid.AddColumn("CTR_ORG_NO", "부서코드", false);
                editEmdtlGrid.MainGrid.AddColumn("CTR_EMP_NM", "담당자");
                editEmdtlGrid.MainGrid.AddColumn("CTR_ORG_NM", "부서코드", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("CTR_VEND_NM", "거래처명");
                editEmdtlGrid.MainGrid.AddColumn("CTR_VEND", "거래처코드", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2");
                editEmdtlGrid.MainGrid.AddColumn("REMK", "비고");

                editEmdtlGrid.MainGrid.SetRepositoryItemSpinEdit("AMT", "n2", null, true);
                editEmdtlGrid.MainGrid.SetRepositoryItemSpinEdit("REP_TM", "n0", null, true);

                editEmdtlGrid.MainGrid.SetRepositoryItemDateEdit("ISP_DT", "d");
                editEmdtlGrid.MainGrid.SetRepositoryItemDateEdit("END_DT", "d");

                //처리담당자, 처리부서코드
                editEmdtlGrid.MainGrid.SetRepositoryItem("HST_EMP_NM", new RepositoryItemButtonEdit());
                editEmdtlGrid.MainGrid.Columns["HST_EMP_NM"].ColumnEdit.KeyDown += gridExHst_KeyDown;
                editEmdtlGrid.MainGrid.Columns["HST_EMP_NM"].ColumnEdit.EditValueChanged += gridExHst_EditValueChanged;
                ((RepositoryItemButtonEdit)editEmdtlGrid.MainGrid.Columns["HST_EMP_NM"].ColumnEdit).ButtonClick += gridExHst_ButtonClick;

                //담당자, 부서코드
                editEmdtlGrid.MainGrid.SetRepositoryItem("CTR_EMP_NM", new RepositoryItemButtonEdit());
                editEmdtlGrid.MainGrid.Columns["CTR_EMP_NM"].ColumnEdit.KeyDown += gridExCtr_KeyDown;
                editEmdtlGrid.MainGrid.Columns["CTR_EMP_NM"].ColumnEdit.EditValueChanged += gridExCtr_EditValueChanged;
                ((RepositoryItemButtonEdit)editEmdtlGrid.MainGrid.Columns["CTR_EMP_NM"].ColumnEdit).ButtonClick += gridExCtr_ButtonClick;

                //변동코드
                editEmdtlGrid.MainGrid.SetRepositoryItemLookUpEdit("HST_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "ED1050", GlobalVar.CorpCd, editEmdtlGrid.MainGrid.GetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_CLS") });

                //거래처코드
                editEmdtlGrid.MainGrid.SetRepositoryItem("CTR_VEND_NM", new RepositoryItemButtonEdit());
                editEmdtlGrid.MainGrid.Columns["CTR_VEND_NM"].ColumnEdit.KeyDown += gridExVendNo_KeyDown;
                editEmdtlGrid.MainGrid.Columns["CTR_VEND_NM"].ColumnEdit.EditValueChanged += gridExVendNo_EditValueChanged;
                ((RepositoryItemButtonEdit)editEmdtlGrid.MainGrid.Columns["CTR_VEND_NM"].ColumnEdit).ButtonClick += gridExVendNo_ButtonClick;

                editEmdtlGrid.MainGrid.Editable = true;
                editEmdtlGrid.ButtonLinkVisible = false;
                editEmdtlGrid.ButtonUnlinkVisible = false;
                editEmdtlGrid.ButtonExportVisible = false;

                if (this.MainParent.Contains("ED110110L10"))
                {
                    editEmdtlGrid.MainGrid.SetEditable(new List<string>
                        {
                            "EHST_DT", "HST_EMP_NM", "HST_CLS", "HST_CONT","ISP_DT", "END_DT",
                            "CTR_EMP_NM", "CTR_VEND_NM", "AMT", "REMK", "REP_TM"
                        });
                }

                editEmdtlGrid.MainGrid.SetWidth("HST_CONT", 100);
                editEmdtlGrid.MainGrid.SetWidth("EHST_DT", 100);
                editEmdtlGrid.MainGrid.SetWidth("ISP_DT", 100);
                editEmdtlGrid.MainGrid.SetWidth("END_DT", 100);
                editEmdtlGrid.MainGrid.SetWidth("CTR_VEND_NM", 120);
                editEmdtlGrid.MainGrid.SetWidth("REMK", 200);


                editEmdtlGrid.MainGrid.EmptyDataTableBinding(true);

                //금형타수이력
                editMold21Grid.MainGrid.Init();
                editMold21Grid.MainGrid.AddColumn("MOLD_CD", "금형코드", HorzAlignment.Center);
                editMold21Grid.MainGrid.AddColumn("SHOT_NO", "타수전표번호", HorzAlignment.Center);
                editMold21Grid.MainGrid.AddColumn("SHOT_DT", "타수일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editMold21Grid.MainGrid.AddColumn("SHOT_EMP_NO", "담당자코드", false);
                editMold21Grid.MainGrid.AddColumn("SHOT_EMP_NM", "담당자");
                editMold21Grid.MainGrid.AddColumn("SHOT_ORG_NO", "부서코드", false);
                editMold21Grid.MainGrid.AddColumn("SHOT_ORG_NM", "부서코드", HorzAlignment.Center);
                editMold21Grid.MainGrid.AddColumn("SHOT_CLS", "타수구분");
                editMold21Grid.MainGrid.AddColumn("SHOT_CNT", "타수", HorzAlignment.Far, FormatType.Numeric, "n0");
                editMold21Grid.MainGrid.AddColumn("PDIR_NO", "작업지시번호", HorzAlignment.Center);
                editMold21Grid.MainGrid.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center);
                editMold21Grid.MainGrid.AddColumn("PSQ", "실적번호", false);
                editMold21Grid.MainGrid.AddColumn("REMK", "비고");

                //담당자, 부서코드
                editMold21Grid.MainGrid.SetRepositoryItem("SHOT_EMP_NM", new RepositoryItemButtonEdit());
                editMold21Grid.MainGrid.Columns["SHOT_EMP_NM"].ColumnEdit.KeyDown += gridMold21Emp_KeyDown;
                editMold21Grid.MainGrid.Columns["SHOT_EMP_NM"].ColumnEdit.EditValueChanged += gridMold21Emp_EditValueChanged;
                ((RepositoryItemButtonEdit)editMold21Grid.MainGrid.Columns["SHOT_EMP_NM"].ColumnEdit).ButtonClick += gridMold21Emp_ButtonClick;

                //타수구분
                editMold21Grid.MainGrid.SetRepositoryItemLookUpEdit("SHOT_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "ED1120", GlobalVar.CorpCd, editMold21Grid.MainGrid.GetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CLS") });
                editMold21Grid.MainGrid.Columns["SHOT_CLS"].ColumnEdit.EditValueChanged += (sender, args) =>
                {
                    string ShotCls = "";
                    ShotCls = editMold21Grid.MainGrid.GetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CLS").GetNullToEmpty();
                    if (ShotCls == "10")   //10:초기화 경우 타수:0 으로 변경
                    {
                        editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CNT", 0);
                    }
                };

                //작업지시번호
                editMold21Grid.MainGrid.SetRepositoryItem("PDIR_NO", new RepositoryItemButtonEdit());
                editMold21Grid.MainGrid.Columns["PDIR_NO"].ColumnEdit.KeyDown += gridMold21Pdir_KeyDown;
                editMold21Grid.MainGrid.Columns["PDIR_NO"].ColumnEdit.EditValueChanged += gridMold21Pdir_EditValueChanged;
                ((RepositoryItemButtonEdit)editMold21Grid.MainGrid.Columns["PDIR_NO"].ColumnEdit).ButtonClick += gridMold21Pdir_ButtonClick;

                editMold21Grid.MainGrid.SetRepositoryItemDateEdit("SHOT_DT", "d");

                editMold21Grid.MainGrid.Editable = true;
                editMold21Grid.ButtonLinkVisible = false;
                editMold21Grid.ButtonUnlinkVisible = false;
                editMold21Grid.ButtonExportVisible = false;
                if (this.MainParent.Contains("ED110110L10"))
                {
                    editMold21Grid.MainGrid.SetEditable(new List<string>
                    {
                        "SHOT_DT", "SHOT_EMP_NM", "SHOT_CLS", "SHOT_CNT", "PDIR_NO", "REMK"
                    });
                }
                editMold21Grid.MainGrid.SetWidth("SHOT_CLS", 100);
                editMold21Grid.MainGrid.SetWidth("SHOT_NO", 120);
                editMold21Grid.MainGrid.SetWidth("SHOT_DT", 100);
                editMold21Grid.MainGrid.SetWidth("SHOT_CNT", 100);
                editMold21Grid.MainGrid.SetWidth("PDIR_NO", 120);
                editMold21Grid.MainGrid.SetWidth("PDIR_SQ", 50);
                editMold21Grid.MainGrid.SetWidth("SHOT_EMP_NM", 80);
                editMold21Grid.MainGrid.SetWidth("SHOT_ORG_NM", 100);
                editMold21Grid.MainGrid.SetWidth("REMK", 200);

                editMold21Grid.MainGrid.EmptyDataTableBinding(true);

                //금형생산제품목록
                editMEmdtlGrid.MainGrid.Init();
                editMEmdtlGrid.MainGrid.AddColumn("MOLD_CD", "금형코드", HorzAlignment.Center);
                editMEmdtlGrid.MainGrid.AddColumn("ITEM_NM", "품목명");
                editMEmdtlGrid.MainGrid.AddColumn("ITEM_CD", "품목명코드", HorzAlignment.Center);
                editMEmdtlGrid.MainGrid.AddColumn("ITEM_RV", "리비전");
                editMEmdtlGrid.MainGrid.AddColumn("ITEM_SIZE", "규격");
                editMEmdtlGrid.MainGrid.AddColumn("SUB_SIZE", "하위규격");
                editMEmdtlGrid.MainGrid.AddColumn("REMK", "비고");
                editMEmdtlGrid.MainGrid.AddColumn("BTNGU", "버튼구분", false);

                //제품코드
                editMEmdtlGrid.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                editMEmdtlGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExItem_KeyDown;
                editMEmdtlGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExItem_EditValueChanged;
                ((RepositoryItemButtonEdit)editMEmdtlGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExItem_ButtonClick;

                //editMEmdtlGrid.MainGrid.CellValueChanged += gridExMEquieCd_EditValueChanged;

                editMEmdtlGrid.MainGrid.Editable = true;
                editMEmdtlGrid.ButtonLinkVisible = false;
                editMEmdtlGrid.ButtonUnlinkVisible = false;
                editMEmdtlGrid.ButtonExportVisible = false;
                if (this.MainParent.Contains("ED110110L10"))
                {
                    editMEmdtlGrid.MainGrid.SetEditable(new List<string>
                    {
                        "ITEM_NM", "REMK",
                    });
                }
                editMEmdtlGrid.MainGrid.SetWidth("ITEM_CD", 100);
                editMEmdtlGrid.MainGrid.SetWidth("ITEM_NM", 170);
                editMEmdtlGrid.MainGrid.SetWidth("ITEM_SIZE", 170);
                editMEmdtlGrid.MainGrid.SetWidth("MOLD_CD", 100);
                editMEmdtlGrid.MainGrid.SetWidth("REMK", 400);

                editMEmdtlGrid.MainGrid.EmptyDataTableBinding(true);

                gridMEqui.Init();

                gridMEqui.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
                gridMEqui.AddColumn("EQUI_NM", "설비명");

                gridMEqui.SetWidth("EQUI_CD", 80);
                gridMEqui.SetWidth("EQUI_NM", 150);

                gridMEqui.Columns["EQUI_CD"].Fixed = FixedStyle.Left;
                gridMEqui.Columns["EQUI_NM"].Fixed = FixedStyle.Left;

                gridMEqui.BestFitColumns();

                gridMEqui.MainView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.RowSelect;
                gridMEqui.MainView.OptionsSelection.MultiSelect = true;
                gridMEqui.MainView.OptionsSelection.UseIndicatorForSelection = true;

                gridMEqui.MainView.MouseMove += new System.Windows.Forms.MouseEventHandler(view_MouseMove);
                gridMEqui.MainView.MouseDown += new System.Windows.Forms.MouseEventHandler(view_MouseDown);


                editEqui.MainGrid.Initialize();

                editEqui.MainGrid.OptionsDragAndDrop.AcceptOuterNodes = true;
                editEqui.MainGrid.OptionsDragAndDrop.CanCloneNodesOnDrop = true;
                editEqui.MainGrid.OptionsDragAndDrop.DragNodesMode = DragNodesMode.Multiple;
                editEqui.MainGrid.OptionsDragAndDrop.DropNodesMode = DropNodesMode.Advanced;

                editEqui.ButtonDeselectAllEnabled = false;
                editEqui.ButtonDeselectAllVisible = false;
                editEqui.ButtonSaveVisible = false;
                editEqui.ButtonSelectAllVisible = false;
                editEqui.ButtonExportVisible = false;
                editEqui.ButtonNewVisible = false;

                editEqui.MainGrid.AddColumn("CORP_CD", false);
                editEqui.MainGrid.AddColumn("EQUI_CD", "설비코드");
                editEqui.MainGrid.AddColumn("EQUI_NM", "설비명");

                //editEqui.MainGrid.KeyFieldName = "PART_SQ";
                //editEqui.MainGrid.ParentFieldName = "UP_PART_SQ";

                editEqui.MainGrid.Columns["EQUI_NM"].Tag = ValiType.Require;

                editEqui.MainGrid.DragOver += MainGrid_DragOver;
                editEqui.MainGrid.DragDrop += MainGrid_DragDrop;
                editEqui.MainGrid.CalcNodeDragImageIndex += MainGrid_CalcNodeDragImageIndex;
                editEqui.MainGrid.AfterDragNode += MainGrid_AfterDragNode;

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }
        protected override void DataInit()
        {
            txtMoldCd.EditValue = null;
            txtMoldUniqNo.Clear();
            txtMoldNm.EditValue = null;
            lupMoldCls.EditValue = null;
            txtRemk.EditValue = null;
            spnPbQty.EditValue = 1;
            spnAmt.EditValue = 0;
            spnConPbQty.EditValue = 0;
            spnAcmPbQty.EditValue = 0;
            spnConYy.EditValue = 0;
            spnConYy.EditValue = 0;
            spnMtbf.EditValue = 0;
            spnMttr.EditValue = 0;
            spnMttf.EditValue = 0;
            txtMoldSize.Clear();
            txtMoldNm.Clear();
            txtCtrEmpNo.CodeId = GlobalVar.EmpNo;
            txtCtrEmpNo.CodeName = GlobalVar.EmpNm;
            txtCtrDeptNo.CodeId = GlobalVar.OrgNo;
            txtCtrDeptNo.CodeName = GlobalVar.OrgNm;
            txtMoldMd.Clear();
            lupSetFactCls.Clear();
            lupSetProcCls.EditValue = "9000";
            lupAcqCls.Clear();
            txtMftVendNm.Clear();
            txtAsVendNm.Clear();
            dtpAcqDt.Clear();
            dtpDcqDt.EditValue = "9999-12-31";
            lupOwnCls.EditValue = "10";
            //txtRntVendNo.CodeId = null;
            //txtRntVendNo.CodeName = null;
            chkUseYn.EditValue = "Y";
            lupStatCls.EditValue = "10";
            txtMoldNo.Clear();
            txtMoldOrgNo.Clear();
            lupSetProcCls.EditValue = "0000";

            editEmdtlGrid.MainGrid.DataSource = null;
            editEmdtlGrid.MainGrid.EmptyDataTableBinding();

            editEmdtlGrid.SetToolbarVisible(true);
            editEmdtlGrid.ButtonAddVisible = true;
            editEmdtlGrid.ButtonAddEnabled = true;
            editEmdtlGrid.ButtonDeleteVisible = true;
            editEmdtlGrid.ButtonDeleteEnabled = true;
            editEmdtlGrid.SetEnable(true);

            editMEmdtlGrid.MainGrid.DataSource = null;
            editMEmdtlGrid.MainGrid.EmptyDataTableBinding();

            editMEmdtlGrid.SetToolbarVisible(true);
            editMEmdtlGrid.ButtonAddVisible = true;
            editMEmdtlGrid.ButtonAddEnabled = true;
            editMEmdtlGrid.ButtonDeleteVisible = true;
            editMEmdtlGrid.ButtonDeleteEnabled = true;
            editMEmdtlGrid.SetEnable(true);

            editMold21Grid.MainGrid.DataSource = null;
            editMold21Grid.MainGrid.EmptyDataTableBinding();

            editMold21Grid.SetToolbarVisible(true);
            editMold21Grid.ButtonAddVisible = true;
            editMold21Grid.ButtonAddEnabled = true;
            editMold21Grid.ButtonDeleteVisible = true;
            editMold21Grid.ButtonDeleteEnabled = true;
            editMold21Grid.SetEnable(true);

            editEqui.MainGrid.ClearNodes();
            //this.EditMode = Enums.EditModeEnum.New;
            lupMoldCls.Focus();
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

            try
            {

                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("MOLD_CD", param);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_ED110110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);

                        this.EditMode = Enums.EditModeEnum.Modify;

                        lupMoldCls.SetEnable(false);
                        txtMoldSize.Focus();

                        //금형이력
                        DataRequest req2 = new DataRequest();
                        DataTable dtParams2 = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                        dynamic sendValue2 = new ExpandoObject();
                        sendValue2.USP_ED110110E10_A20 = dtParams2;
                        req2.ProcParam.sendValue = sendValue2;

                        DataResult res2 = ServerProcRequest(req2);
                        if (!res2.IsError)
                        {
                            //DB를 갔다오면 String 형식으로 받아오기 때문에, DateTime으로 Convert
                            editEmdtlGrid.DataSource = res2.GetData(0).GetDataTableColumnConvert("EHST_DT", typeof(DateTime)).GetDataTableColumnConvert("ISP_DT", typeof(DateTime)).GetDataTableColumnConvert("END_DT", typeof(DateTime));
                            editEmdtlGrid.BestFitColumns();
                        }
                        else
                        {
                            ShowErrBox(res2.Message, res2.ErrorObject);
                        }

                        //금형생산제품
                        DataRequest req3 = new DataRequest();
                        DataTable dtParams3 = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                        dynamic sendValue3 = new ExpandoObject();
                        sendValue3.USP_ED110110E10_A30 = dtParams3;
                        req3.ProcParam.sendValue = sendValue3;

                        DataResult res3 = ServerProcRequest(req3);
                        if (!res3.IsError)
                        {
                            editMEmdtlGrid.DataSource = res3.GetData(0);
                            editMEmdtlGrid.BestFitColumns();
                        }

                        //금형타수이력
                        DataRequest req4 = new DataRequest();
                        DataTable dtParams4 = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                        dynamic sendValue4 = new ExpandoObject();
                        sendValue4.USP_ED110110E10_A40 = dtParams4;
                        req4.ProcParam.sendValue = sendValue4;

                        DataResult res4 = ServerProcRequest(req4);
                        if (!res4.IsError)
                        {
                            //DB를 갔다오면 String 형식으로 받아오기 때문에, DateTime으로 Convert
                            editMold21Grid.DataSource = res4.GetData(0).GetDataTableColumnConvert("SHOT_DT", typeof(DateTime));
                            editMold21Grid.BestFitColumns();
                        }
                        else
                        {
                            ShowErrBox(res4.Message, res4.ErrorObject);
                        }

                        EditEquiDataLoad(param);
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
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            //그리드 상태 업데이트
            editEmdtlGrid.MainGrid.MainView.PostEditor();
            editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();
            editMEmdtlGrid.MainGrid.MainView.PostEditor();
            editMEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();
            editMold21Grid.MainGrid.MainView.PostEditor();
            editMold21Grid.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidateeditEmdtlGrid() == false) return;
            if (PbQtyValidate() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtMoldMst = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10");
                DataTable dtEhstDtl = editEmdtlGrid.MainGrid.DataTable.GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("ISP_DT", typeof(DateTime)), new KeyValuePair<string, Type>("END_DT", typeof(DateTime)) }).GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("V_MOLD_CD", txtMoldCd.EditValue);
                DataTable dtMMoldMst = editMEmdtlGrid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();
                DataTable dtMold21Dtl = editMold21Grid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();
                DataTable dtEqui;

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_ED110110E10_A10 = new object[] { dtMoldMst, "V_MOLD_CD" };
                sendValue.USP_ED110110E10_A20 = dtEhstDtl;
                sendValue.USP_ED110110E10_A30 = dtMMoldMst;
                sendValue.USP_ED110110E10_A40 = dtMold21Dtl;

                if (this.EditMode != EditModeEnum.New)
                {
                    dtEqui = (editEqui.MainGrid.DataSource as DataTable)
                            .GetStateAddToDataTable()
                            .GetDataTableDateToStringConvert("yyyy-MM-dd").SetParaRename()
                            .DataTableColumnInputData("R_CRUD", "I10")
                            .DataTableColumnInputData("V_MOLD_CD", txtMoldCd.Text);

                    DataRow delRow = dtEqui.NewRow();
                    delRow["R_CRUD"] = "D10";
                    delRow["V_MOLD_CD"] = txtMoldCd.Text;
                    dtEqui.Rows.InsertAt(delRow, 0);

                    sendValue.USP_ED110110E10_A50 = dtEqui;
                }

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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
            }
        }

        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            if (txtMoldCd.EditValue == null)
                return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPordMst = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");
                DataTable dtPordDtl = editEmdtlGrid.MainGrid.DataTable.SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "D10")
                    .DataTableColumnInputData("V_MOLD_CD", txtMoldCd.EditValue);
                DataTable dtPordMDtl = editMEmdtlGrid.MainGrid.DataTable.SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "D10");
                DataTable dtPord21Dtl = editMold21Grid.MainGrid.DataTable.SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "D10");
                DataTable dtEqui = (editEqui.MainGrid.DataSource as DataTable)
                    .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_ED110110E10_A10 = new object[] { dtPordMst, "V_MOLD_CD" };
                sendValue.USP_ED110110E10_A20 = dtPordDtl;
                sendValue.USP_ED110110E10_A30 = dtPordMDtl;
                sendValue.USP_ED110110E10_A40 = dtPord21Dtl;
                sendValue.USP_ED110110E10_A50 = dtEqui;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
            }
        }
        #endregion

        #region // 금형이력 HST_EMP_NM 처리구성원, HST_ORG_NM 처리조직 // 
        void gridExHst_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExHstNmFind();
            }
        }


        void gridExHst_EditValueChanged(object sender, EventArgs e)
        {
            editEmdtlGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.FocusedRowHandle, "HST_ORG_NM", null);
            }
        }

        void gridExHst_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExHstNmFind();
            }
        }

        void gridExHstNmFind()
        {
            try
            {
                editEmdtlGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editEmdtlGrid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mcd1200m, new List<object> { GlobalVar.CorpCd, editEmdtlGrid.MainGrid.GetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_EMP_NM") });

                if (data != null)
                {
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "HST_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "HST_ORG_NM", ((DataParam)data).GetValue("ORG_NM"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "HST_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "HST_ORG_NO", ((DataParam)data).GetValue("ORG_NO"));

                    editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                    editEmdtlGrid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 금형이력 CTR_EMP_NM 구성원, CTR_ORG_NM 조직 // 
        void gridExCtr_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExCtrNmFind();
            }
        }


        void gridExCtr_EditValueChanged(object sender, EventArgs e)
        {
            editEmdtlGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.FocusedRowHandle, "CTR_ORG_NM", null);
            }
        }

        void gridExCtr_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExCtrNmFind();
            }
        }

        void gridExCtrNmFind()
        {
            try
            {
                editEmdtlGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editEmdtlGrid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mcd1200m, new List<object> { GlobalVar.CorpCd, editEmdtlGrid.MainGrid.GetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "CTR_EMP_NM") });

                if (data != null)
                {
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_ORG_NM", ((DataParam)data).GetValue("ORG_NM"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_ORG_NO", ((DataParam)data).GetValue("ORG_NO"));

                    editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                    editEmdtlGrid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 금형이력 거래처코드 CTR_VEND_NO  //
        // 거래처코드 가져오기
        void gridExVendNo_EditValueChanged(object sender, EventArgs e)
        {
            editEmdtlGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.FocusedRowHandle, "CTR_VEND", null);
            }
        }

        void gridExVendNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExVendNmFind();
            }
        }

        void gridExVendNo_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExVendNmFind();
            }
        }

        void gridExVendNmFind()
        {
            try
            {
                editEmdtlGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editEmdtlGrid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1600mv2, new List<object> { GlobalVar.CorpCd, editEmdtlGrid.MainGrid.GetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "CTR_VEND_NM") });

                if (data != null)
                {
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_VEND", ((DataParam)data).GetValue("VEND_NO"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_VEND_NM", ((DataParam)data).GetValue("VEND_NM"));

                    editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                    editEmdtlGrid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 생산제품목록 제품명, 제품코드 //
        void gridExItem_EditValueChanged(object sender, EventArgs e)
        {
            editMEmdtlGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editMEmdtlGrid.MainGrid.SetValue(editMEmdtlGrid.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }
        void gridExItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExItemNmFind();
            }
        }
        void gridExItem_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExItemNmFind();
            }
        }
        void gridExItemNmFind()
        {
            try
            {
                editMEmdtlGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editMEmdtlGrid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000m, new List<object> { GlobalVar.CorpCd, editMEmdtlGrid.MainGrid.GetValue(editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM") });

                if (data != null)
                {
                    editMEmdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    editMEmdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    editMEmdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                    editMEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                    editMEmdtlGrid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 금형타수이력 SHOT_EMP_NM 구성원, SHOT_ORG_NM 조직 // 
        void gridMold21Emp_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridMold21EmpNmFind();
            }
        }


        void gridMold21Emp_EditValueChanged(object sender, EventArgs e)
        {
            editMold21Grid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.FocusedRowHandle, "SHOT_ORG_NM", null);
            }
        }

        void gridMold21Emp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridMold21EmpNmFind();
            }
        }

        void gridMold21EmpNmFind()
        {
            try
            {
                editMold21Grid.MainGrid.MainView.PostEditor();
                int rowHandle = editMold21Grid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mcd1200m, new List<object> { GlobalVar.CorpCd, editMold21Grid.MainGrid.GetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_EMP_NM") });

                if (data != null)
                {
                    editMold21Grid.MainGrid.SetValue(rowHandle, "SHOT_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    editMold21Grid.MainGrid.SetValue(rowHandle, "SHOT_ORG_NM", ((DataParam)data).GetValue("ORG_NM"));
                    editMold21Grid.MainGrid.SetValue(rowHandle, "SHOT_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));
                    editMold21Grid.MainGrid.SetValue(rowHandle, "SHOT_ORG_NO", ((DataParam)data).GetValue("ORG_NO"));

                    editMold21Grid.MainGrid.MainView.UpdateCurrentRow();

                    editMold21Grid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 금형타수이력 PDIR_NO 작업지시번호 // 
        void gridMold21Pdir_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridMold21PdirNoFind();
            }
        }


        void gridMold21Pdir_EditValueChanged(object sender, EventArgs e)
        {
            editMold21Grid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.FocusedRowHandle, "PDIR_SQ", null);
                editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.FocusedRowHandle, "PSQ", null);
            }
        }

        void gridMold21Pdir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridMold21PdirNoFind();
            }
        }

        void gridMold21PdirNoFind()
        {
            try
            {
                editMold21Grid.MainGrid.MainView.PostEditor();
                int rowHandle = editMold21Grid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetPm4000m, new List<object> { GlobalVar.CorpCd, editMold21Grid.MainGrid.GetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "PDIR_NO").GetNullToEmpty(), editMold21Grid.MainGrid.GetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "PDIR_SQ").GetNullToEmpty(), editMold21Grid.MainGrid.GetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "PSQ").GetNullToEmpty() });

                if (data != null)
                {
                    string ShotCls = "";
                    ShotCls = editMold21Grid.MainGrid.GetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CLS").GetNullToEmpty();
                    if (ShotCls != "10")
                    {
                        editMold21Grid.MainGrid.SetValue(rowHandle, "SHOT_CNT", ((DataParam)data).GetValue("PRO_QTY").GetNullToZero());
                    }
                    editMold21Grid.MainGrid.SetValue(rowHandle, "PDIR_NO", ((DataParam)data).GetValue("PDIR_NO").GetNullToEmpty());
                    editMold21Grid.MainGrid.SetValue(rowHandle, "PDIR_SQ", ((DataParam)data).GetValue("PDIR_SQ").GetNullToEmpty());
                    editMold21Grid.MainGrid.SetValue(rowHandle, "PSQ", ((DataParam)data).GetValue("PSQ").GetNullToZero());

                    editMold21Grid.MainGrid.MainView.UpdateCurrentRow();

                    editMold21Grid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 그리드 추가, 삭제 //
        //금형이력
        void editEmdtlGrid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (lupMoldCls.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("금형분류를 먼저 선택하세요.");
                lupMoldCls.Focus();
                return;
            }
            AddNewRow();

        }
        void editEmdtlGrid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editEmdtlGrid.MainGrid.FocusedRowHandle < 0)
                return;

            editEmdtlGrid.MainGrid.MainView.DeleteRow(editEmdtlGrid.MainGrid.FocusedRowHandle);
        }
        private void AddNewRow()
        {
            editEmdtlGrid.MainGrid.MainView.PostEditor();
            editEmdtlGrid.MainGrid.MainView.AddNewRow();
            editEmdtlGrid.MainGrid.MainView.Focus();
            editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();
            editEmdtlGrid.MainGrid.MainView.FocusedRowHandle = editEmdtlGrid.MainGrid.MainView.RowCount - 1;
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_EMP_NM", GlobalVar.EmpNm);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_EMP_NO", GlobalVar.EmpNo);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_ORG_NM", GlobalVar.OrgNm);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_ORG_NO", GlobalVar.OrgNo);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "REP_TM", 0);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "MOLD_CD", txtMoldCd.EditValue);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "EHST_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            //금형구분이 계측기 일 때만, SetEditable 부여
            if (lupMoldCls.EditValue.GetNullToEmpty() == "30")
            {
                editEmdtlGrid.MainGrid.SetEditable("ISP_DT");
                editEmdtlGrid.MainGrid.SetEditable("END_DT");
            }
            else
            {
                editEmdtlGrid.MainGrid.SetEditable(false, "ISP_DT");
                editEmdtlGrid.MainGrid.SetEditable(false, "END_DT");
            }

        }

        //금형생산제품그리드
        void editMEmdtlGrid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow2();

        }
        void editMEmdtlGrid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editMEmdtlGrid.MainGrid.FocusedRowHandle < 0)
                return;

            editMEmdtlGrid.MainGrid.MainView.DeleteRow(editMEmdtlGrid.MainGrid.FocusedRowHandle);

        }
        private void AddNewRow2()
        {
            editMEmdtlGrid.MainGrid.MainView.PostEditor();
            editMEmdtlGrid.MainGrid.MainView.AddNewRow();
            editMEmdtlGrid.MainGrid.MainView.Focus();
            editMEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();
            editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle = editMEmdtlGrid.MainGrid.MainView.RowCount - 1;
            editMEmdtlGrid.MainGrid.SetValue(editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "BTNGU", "N");
            editMEmdtlGrid.MainGrid.SetValue(editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "MOLD_CD", txtMoldCd.EditValue);
        }
        //금형타수이력
        void editMold21Grid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (txtMoldCd.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("금형정보를 먼저 저장하세요.");
                txtMoldCd.Focus();
                return;
            }
            AddNewRow3();
        }
        void editMold21Grid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editMold21Grid.MainGrid.FocusedRowHandle < 0)
                return;

            editMold21Grid.MainGrid.MainView.DeleteRow(editMold21Grid.MainGrid.FocusedRowHandle);
        }
        private void AddNewRow3()
        {
            editMold21Grid.MainGrid.MainView.PostEditor();
            editMold21Grid.MainGrid.MainView.AddNewRow();
            editMold21Grid.MainGrid.MainView.Focus();
            editMold21Grid.MainGrid.MainView.UpdateCurrentRow();
            editMold21Grid.MainGrid.MainView.FocusedRowHandle = editMold21Grid.MainGrid.MainView.RowCount - 1;
            editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_EMP_NM", GlobalVar.EmpNm);
            editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_EMP_NO", GlobalVar.EmpNo);
            editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_ORG_NM", GlobalVar.OrgNm);
            editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_ORG_NO", GlobalVar.OrgNo);
            editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "MOLD_CD", txtMoldCd.EditValue);
            editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editMold21Grid.MainGrid.SetValue(editMold21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CNT", 0);
        }
        #endregion

        #region // 캐비티 수량 0 이하인지 체크 //
        private bool PbQtyValidate()
        {
            if(spnPbQty.EditValue.GetIntNullToZero() <= 0)
            {
                MsgBox.Show("캐비티는 1 이상이여야 합니다.");
                return false;
            }
            return true;
        }
        #endregion

        #region // 그리드필수 체크 //
        private bool DataValidateeditEmdtlGrid()
        {
            try
            {
                if (editEmdtlGrid.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < editEmdtlGrid.MainGrid.MainView.DataRowCount; i++)
                    {
                        string EHST_DT = editEmdtlGrid.MainGrid.GetValue(i, "EHST_DT").ToString();
                        string HST_ORG_NO = editEmdtlGrid.MainGrid.GetValue(i, "HST_ORG_NM").ToString();
                        string HST_EMP_NO = editEmdtlGrid.MainGrid.GetValue(i, "HST_EMP_NM").ToString();
                        string HST_CLS = editEmdtlGrid.MainGrid.GetValue(i, "HST_CLS").ToString();
                        string AMT = editEmdtlGrid.MainGrid.GetValue(i, "AMT").ToString();

                        if (EHST_DT == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 이력일자를 입력하세요: ", i + 1));
                            return false;
                        }

                        if (HST_ORG_NO == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 처리조직코드명을 입력하세요.: ", i + 1));
                            return false;
                        }

                        if (HST_EMP_NO == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 처리담당자를 입력하세요.: ", i + 1));
                            return false;
                        }

                        if (HST_CLS == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 변동코드를 입력하세요.: ", i + 1));
                            return false;
                        }

                        if (AMT == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 금액을 입력하세요.: ", i + 1));
                            return false;
                        }
                    }
                }

                if (editMEmdtlGrid.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < editMEmdtlGrid.MainGrid.MainView.DataRowCount; i++)
                    {
                        string ITEM_CD = editMEmdtlGrid.MainGrid.GetValue(i, "ITEM_CD").ToString();
                        if (ITEM_CD == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 제품코드를 선택하세요: ", i + 1));
                            return false;
                        }
                    }
                }

                if(editMold21Grid.MainGrid.RecordCount > 0)
                {
                    for(int i=0; i< editMold21Grid.MainGrid.MainView.DataRowCount; i++)
                    {
                        string SHOT_CLS = editMold21Grid.MainGrid.GetValue(i, "SHOT_CLS").ToString();
                        if(SHOT_CLS == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 타수구분을 선택하세요: ", i + 1));
                        }
                    }
                }

                return true;
            }
            catch
            {

                return false;
            }
        }

        #endregion

        #region // 외주일때 대여업체 필수 // 
        private void lupOwnClsEditValueChanged(object sender, EventArgs e)
        {
            //if (lupOwnCls.EditValue == null)
            //{
            //    txtRntVendNo.Clear();
            //    txtRntVendNo.txtCodeNm.SetEnable(false);

            //}
            //else if (lupOwnCls.EditValue.ToString() == "20")
            //{
            //    txtRntVendNo.txtCodeNm.SetEnable(true);
            //}
            //else
            //{
            //    txtRntVendNo.Clear();
            //    txtRntVendNo.txtCodeNm.SetEnable(false);
            //}
        }
        #endregion

        #region 설비검색 이벤트
        private void btnEquiSearch_Click(object sender, EventArgs e)

        {

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R01")
                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("V_EQUI_CLS", lupEquiCls.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_ED110110E10_A50 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridMEqui.DataSource = res.GetData(0);
                    gridMEqui.BestFitColumns();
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

        #region 설비리스트 데이터 로드
        private void EditEquiDataLoad(object param)
        {
            if (param == null)
            {
                return;
            }

            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "R10");
                data.Add("MOLD_CD", param);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_ED110110E10_A50 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    DataTable dtEqui = res.GetData(0);

                    editEqui.DataSource = dtEqui.GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("EFF_STDT", typeof(DateTime)), new KeyValuePair<string, Type>("EFF_ENDT", typeof(DateTime)) });

                    editEqui.MainGrid.BeginSort();
                    editEqui.MainGrid.EndSort();
                    editEqui.MainGrid.ExpandAll();
                    editEqui.MainGrid.BestFitColumns();
                    SetRecords(editEqui.MainGrid.AllNodesCount);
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

        #region 설비리스트 그리드 삭제 이벤트
        private void EditEqui_ActLinkDeleteClicked(object sender, ItemClickEventArgs e)
        {
            if (editEqui.MainGrid.FocusedNode != null)
            {
                editEqui.MainGrid.DeleteNode(editEqui.MainGrid.FocusedNode);
            }
        }
        #endregion

        #region 마우스 이벤트
        GridHitInfo downHitInfo = null;
        private void view_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            GridView view = sender as GridView;
            downHitInfo = null;
            GridHitInfo hitInfo = view.CalcHitInfo(new Point(e.X, e.Y));
            if (Control.ModifierKeys != Keys.None) return;
            if (e.Button == MouseButtons.Left && hitInfo.RowHandle >= 0)
                downHitInfo = hitInfo;
        }
        private void view_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            GridView view = sender as GridView;

            if (e.Button == MouseButtons.Left && downHitInfo != null)
            {
                Size dragSize = SystemInformation.DragSize;
                Rectangle dragRect = new Rectangle(new Point(downHitInfo.HitPoint.X - dragSize.Width / 2,
                    downHitInfo.HitPoint.Y - dragSize.Height / 2), dragSize);
                if (!dragRect.Contains(new Point(e.X, e.Y)))
                {
                    view.GridControl.DoDragDrop(GetDragData(view), DragDropEffects.All);
                    downHitInfo = null;
                    DevExpress.Utils.DXMouseEventArgs.GetMouseArgs(e).Handled = true;
                }

            }
        }
        List<DataRow> GetDragData(GridView view)
        {
            List<DataRow> list = new List<DataRow>();
            foreach (int index in view.GetSelectedRows())
            {
                list.Add(view.GetDataRow(index));
            }
            return list;
        }

        private void MainGrid_DragOver(object sender, DragEventArgs e)
        {
            Point pt = new Point(e.X, e.Y);
            pt = editEqui.MainGrid.PointToClient(pt);
            if (editEqui.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Empty)
                e.Effect = DragDropEffects.Move;
            else if (editEqui.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Row)
                e.Effect = DragDropEffects.Move;
            else
                e.Effect = DragDropEffects.Move;
        }

        private void MainGrid_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                Point pt = new Point(e.X, e.Y);
                pt = editEqui.MainGrid.PointToClient(pt);
                if (editEqui.MainGrid.CalcHitInfo(pt).HitInfoType == DevExpress.XtraTreeList.HitInfoType.Empty)
                {
                    List<DataRow> dataRows = e.Data.GetData(typeof(List<DataRow>)) as List<DataRow>;
                    if (dataRows != null && dataRows.Any())
                    {
                        foreach (DataRow orgRow in dataRows)
                        {
                            DataRow newRow = (editEqui.MainGrid.DataSource as DataTable).Clone().NewRow();

                            newRow["EQUI_CD"] = orgRow["EQUI_CD"];
                            newRow["EQUI_NM"] = orgRow["EQUI_NM"];
                            //newRow["DATA_REGDT"] = DateTime.Now.ToString("yyyy-MM-dd");
                            //newRow["DATA_REGNT"] = GlobalVar.EmpNo;

                            TreeListNode curNode = editEqui.MainGrid.AppendNode(newRow, null);
                            curNode.SetValue("VIEW_NO", editEqui.MainGrid.GetNodeIndex(curNode));
                        }

                        editEqui.BestFitColumns();
                    }
                }
                else     // 중간에 삽입하는 경우
                {
                    List<DataRow> dataRows = e.Data.GetData(typeof(List<DataRow>)) as List<DataRow>;
                    if (dataRows != null && dataRows.Any())
                    {
                        TreeListNode targetNode = editEqui.MainGrid.CalcHitInfo(pt).Node;
                        foreach (DataRow orgRow in dataRows)
                        {
                            DataRow newRow = (editEqui.MainGrid.DataSource as DataTable).Clone().NewRow();

                            newRow["EQUI_CD"] = orgRow["EQUI_CD"];
                            //newRow["EQUI_NM"] = orgRow["EQUI_NM"];
                            //newRow["DATA_REGDT"] = DateTime.Now.ToString("yyyy-MM-dd");
                            //newRow["DATA_REGNT"] = GlobalVar.EmpNo;

                            if (dragImageIndex == 0)
                            {
                            }
                            else if (dragImageIndex == 1)
                            {
                                // 활성 노트 상단에 추가
                                int curIndex = editEqui.MainGrid.GetNodeIndex(targetNode);
                                TreeListNode newNode = editEqui.MainGrid.AppendNode(newRow, targetNode.ParentNode);
                                editEqui.MainGrid.SetNodeIndex(newNode, curIndex);
                                newNode.SetValue("VIEW_NO", curIndex);
                                SaveNewRecordPosition(newNode);

                            }
                            else if (dragImageIndex == 2)
                            {
                                // 활성 노트 하단에 추가
                                int curIndex = editEqui.MainGrid.GetNodeIndex(targetNode);
                                TreeListNode newNode = editEqui.MainGrid.AppendNode(newRow, targetNode.ParentNode);
                                editEqui.MainGrid.SetNodeIndex(newNode, curIndex + 1);
                                newNode.SetValue("VIEW_NO", curIndex);
                                SaveNewRecordPosition(newNode);
                            }
                        }

                        editEqui.BestFitColumns();
                    }

                    TreeListNode treeNode = e.Data.GetData(typeof(TreeListNode)) as TreeListNode;
                    if (treeNode != null)
                    {
                        TreeListNode targetNode = editEqui.MainGrid.CalcHitInfo(pt).Node;

                        if (dragImageIndex == 1)
                        {
                            // 활성 노트 상단에 추가
                            int curIndex = editEqui.MainGrid.GetNodeIndex(targetNode);
                            editEqui.MainGrid.SetNodeIndex(treeNode, curIndex);

                            SaveNewRecordPosition(treeNode);
                            e.Effect = DragDropEffects.None;

                        }
                        else if (dragImageIndex == 2)
                        {
                            // 활성 노트 하단에 추가
                            int curIndex = editEqui.MainGrid.GetNodeIndex(targetNode);
                            editEqui.MainGrid.SetNodeIndex(treeNode, curIndex + 1);

                            SaveNewRecordPosition(treeNode);
                            e.Effect = DragDropEffects.None;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }

        private int dragImageIndex = -1;
        private void MainGrid_CalcNodeDragImageIndex(object sender, CalcNodeDragImageIndexEventArgs e)
        {
            if (e.ImageIndex != 1)
            {
                e.ImageIndex = 2;
            }

            dragImageIndex = e.ImageIndex;
        }

        private void MainGrid_AfterDragNode(object sender, AfterDragNodeEventArgs e)
        {
            SaveNewRecordPosition(e.Node);
        }

        private void SaveNewRecordPosition(TreeListNode node)
        {
            var nodes = node.ParentNode == null ? node.TreeList.Nodes
                : node.ParentNode.Nodes;
            for (var i = 0; i < nodes.Count; i++)
            {
                nodes[i].SetValue("DSP_SEQ", i);
            }
        }
        #endregion
    }
}