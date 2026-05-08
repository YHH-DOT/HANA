#region Header 
//---------------------------------------------------------------------------
//
// Class Name   : PM210120E10
// Description  : LOSS실적 등록폼
// Create By    : 2022.11.16 이성덕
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
using GMINMES.Util.Resources;
using GMINMES.View.Interfaces;
using GMINMES.View.Functions;
using System.Text.RegularExpressions;

#endregion

namespace GMINMES.View.PM
{
    public partial class PM210120E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        public PM210120E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridM11.ActAddClicked += gridM11_ActAddClicked;
            gridM11.ActDeleteClicked += gridM11_ActDeleteClicked;
            gridM12.ActAddClicked += gridM12_ActAddClicked;
            gridM12.ActDeleteClicked += gridM12_ActDeleteClicked;
            //gridM13.ActAddClicked += gridM13_ActAddClicked;
            //gridM13.ActDeleteClicked += gridM13_ActDeleteClicked;
            
            spnLossQty.EditValueChanged += spnLossQty_EditValueChanged;

            btnDel.Click += btnDel_Click;
            btnMod.Click += btnMod_Click;
        }
        
        #region InitButtons
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = true,
                SaveAndClose = true,
                SaveAndNew = true,
                Delete = false,
                Confirm = false,
                Cancel = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Copy = false,
                Print = false,
                Refresh = false,
                Preview = false
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            lcItemWorkDt.Tag = true;
            lcItemWorkEmpNo.Tag = true;
            lcItemShifCls.Tag = true;
            lcItemWorkTt.Tag = true;
            lcItemPdirCls.Tag = true;

            //등록자
            txtWorkEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtWorkEmpNo.CodeName });
            //설비코드
            txtEquiCd.SetInit(CodeHelpTypeEnum.GetEm1000m, "EQUI_CD", "EQUI_NM", new List<object> { GlobalVar.CorpCd, txtEquiCd.CodeName });
            //레이블 명칭 설정
            SetFieldNames();

            spnProQty.SetEnable(false);
            spnBadQty.SetEnable(false);
            spnTotProQty.SetEnable(false);
            //spnLossQty.SetEnable(false);
            spnGodQty.SetEnable(false);
            txtPdirNo.SetEnable(false);
            txtPsq.SetEnable(false);

            dttWorkTt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;

        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                //생산실적 자재정보 그리드 설정
                gridM11.MainGrid.Init();
                gridM11.MainGrid.AddColumn("PDIR_NO", "지시번호", false);
                gridM11.MainGrid.AddColumn("PDIR_SQ", "지시순번", false);
                gridM11.MainGrid.AddColumn("PSQ", "실적순번", false);
                gridM11.MainGrid.AddColumn("PAQ", "실적항번", false);
                gridM11.MainGrid.AddColumn("ITEM_NM", "품목명");
                gridM11.MainGrid.AddColumn("ITEM_CD", "품목코드");
                gridM11.MainGrid.AddColumn("REQ_QTY", "대당소요량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("OUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("REMK", "비고");


                // 출고수량 -> 대당소요량*생산수량
                gridM11.MainGrid.SetRepositoryItemSpinEdit("REQ_QTY", "n2", null, true);
                gridM11.MainGrid.Columns["REQ_QTY"].ColumnEdit.KeyDown += gridM11ReqQty_KeyDown;
                gridM11.MainGrid.Columns["REQ_QTY"].ColumnEdit.EditValueChanged += gridM11ReqQty_EditValueChanged;
                //품목코드, 품목명
                gridM11.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                gridM11.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridM11Item_KeyDown;
                gridM11.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridM11Item_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM11.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridM11Item_ButtonClick;

                gridM11.MainGrid.EmptyDataTableBinding();
                gridM11.MainGrid.BestFitColumns();

                gridM11.MainGrid.SetWidth("ITEM_CD", 80);
                gridM11.MainGrid.SetWidth("ITEM_NM", 120);
                gridM11.MainGrid.SetWidth("REQ_QTY", 80);
                gridM11.MainGrid.SetWidth("OUT_QTY", 80);
                gridM11.MainGrid.SetWidth("REMK", 150);

                gridM11.MainGrid.MainView.Columns["REQ_QTY"].Tag = ValiType.NotZero;
                gridM11.MainGrid.MainView.Columns["ITEM_NM"].Tag = ValiType.Require;

                gridM11.MainGrid.Editable = true;
                gridM11.ButtonLinkVisible = false;
                gridM11.ButtonUnlinkVisible = false;
                gridM11.ButtonExportVisible = false;
                gridM11.ButtonDeleteVisible = true;
                gridM11.ButtonAddVisible = true;

                gridM11.MainGrid.SetEditable(new List<string>
                {
                    "ITEM_NM", "REMK", "REQ_QTY", "OUT_QTY"
                });

                //생산실적 작업자정보 그리드 설정
                gridM12.MainGrid.Init();
                gridM12.MainGrid.AddColumn("PDIR_NO", "지시번호", false);
                gridM12.MainGrid.AddColumn("PDIR_SQ", "지시순번", false);
                gridM12.MainGrid.AddColumn("PSQ", "실적순번", false);
                gridM12.MainGrid.AddColumn("WSQ", "실적항번", false);
                gridM12.MainGrid.AddColumn("WORK_EMP_NM", "작업자");
                gridM12.MainGrid.AddColumn("WORK_EMP_NO", "작업자코드");
                gridM12.MainGrid.AddColumn("REMK", "비고");

                //작업자, 작업자코드
                gridM12.MainGrid.SetRepositoryItem("WORK_EMP_NM", new RepositoryItemButtonEdit());
                gridM12.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit.KeyDown += gridM12Emp_KeyDown;
                gridM12.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit.EditValueChanged += gridM12Emp_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM12.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit).ButtonClick += gridM12Emp_ButtonClick;

                gridM12.MainGrid.EmptyDataTableBinding();
                gridM12.MainGrid.BestFitColumns();
                gridM12.MainGrid.ShowGroupPanel = true;

                gridM12.MainGrid.SetWidth("WORK_EMP_NO", 60);
                gridM12.MainGrid.SetWidth("WORK_EMP_NM", 100);
                gridM12.MainGrid.SetWidth("REMK", 120);

                gridM12.MainGrid.Editable = true;
                gridM12.ButtonLinkVisible = false;
                gridM12.ButtonUnlinkVisible = false;
                gridM12.ButtonExportVisible = false;

                gridM12.MainGrid.SetEditable(new List<string>
                {
                    "WORK_EMP_NM", "REMK"
                });

                gridM12.MainGrid.MainView.Columns["WORK_EMP_NM"].Tag = ValiType.Require;

                //생산실적 불량정보 그리드 설정
                gridM13.MainGrid.Init();
                gridM13.MainGrid.AddColumn("CORP_CD", "회사코드", false);
                gridM13.MainGrid.AddColumn("PDIR_NO", "지시번호", false);
                gridM12.MainGrid.AddColumn("PDIR_SQ", "지시순번", false);
                gridM13.MainGrid.AddColumn("BSQ", "LOSS순번", false);
                //gridM13.MainGrid.AddColumn("LOSS_CD", "LOSS코드");
                gridM13.MainGrid.AddColumn("BCAU_NM", "LOSS원인명", false);
                //gridM13.MainGrid.AddColumn("BCAU_CD", "LOSS원인코드", false);
                gridM13.MainGrid.AddColumn("PSQ", "실적순번");
                gridM13.MainGrid.AddColumn("LOSS_QTY", "LOSS수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                //gridM13.MainGrid.AddColumn("BACU_REMK", "LOSS원인기록");
                gridM13.MainGrid.AddColumn("WORK_EMP_NM", "검사자", false);
                gridM13.MainGrid.AddColumn("WORK_EMP_NO", "검사자코드", false);
                //gridM13.MainGrid.AddColumn("BAD_CNT", "불량점수", HorzAlignment.Far, FormatType.Numeric, "n0", false);
                gridM13.MainGrid.AddColumn("REMK", "비고", false);

                //gridM13.MainGrid.SetRepositoryItemSpinEdit("BAD_CNT", "n2", null, true);

                //불량코드
                //gridM13.MainGrid.SetRepositoryItemLookUpEdit("LOSS_CD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                //    new List<object> { "PM1070", GlobalVar.CorpCd, gridM13.MainGrid.GetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "LOSS_CD") }, "선택");
                //불량수량 자동계산
                gridM13.MainGrid.SetRepositoryItemSpinEdit("LOSS_QTY", "n2", null, true);
                //gridM13.MainGrid.CellValueChanged += gridM13_CellValueChanged;
                //gridM13.MainGrid.Columns["LOSS_QTY"].ColumnEdit.KeyDown += gridM13_KeyDown;
                //gridM13.MainGrid.Columns["LOSS_QTY"].ColumnEdit.EditValueChanged += gridM13_EditValueChanged;
                //검사자, 검사자코드
                gridM13.MainGrid.SetRepositoryItem("WORK_EMP_NM", new RepositoryItemButtonEdit());
                gridM13.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit.KeyDown += gridExEmp_KeyDown;
                gridM13.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit.EditValueChanged += gridExEmp_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM13.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit).ButtonClick += gridExEmp_ButtonClick;
                //불량원인, 불량원인코드
                //gridM13.MainGrid.SetRepositoryItem("BCAU_NM", new RepositoryItemButtonEdit());
                //gridM13.MainGrid.Columns["BCAU_NM"].ColumnEdit.KeyDown += gridExBcau_KeyDown;
                //gridM13.MainGrid.Columns["BCAU_NM"].ColumnEdit.EditValueChanged += gridExBcau_EditValueChanged;
                //((RepositoryItemButtonEdit)gridM13.MainGrid.Columns["BCAU_NM"].ColumnEdit).ButtonClick += gridExBcau_ButtonClick;

                gridM13.MainGrid.EmptyDataTableBinding();
                gridM13.MainGrid.BestFitColumns();
                gridM13.MainGrid.Editable = true;
                gridM13.ButtonLinkVisible = false;
                gridM13.ButtonUnlinkVisible = false;
                gridM13.ButtonExportVisible = false;

                gridM13.MainGrid.SetEditable(new List<string>
                {
                    //"LOSS_CD",
                    "LOSS_QTY", "WORK_EMP_NM",
                    "BCAU_NM"
                    //, "BACU_REMK"
                });

                //gridM13.MainGrid.MainView.Columns["LOSS_CD"].Tag = ValiType.Require;
                gridM13.MainGrid.MainView.Columns["LOSS_QTY"].Tag = ValiType.NotZero;
                //gridM13.MainGrid.MainView.Columns["BCAU_CD"].Tag = ValiType.Require;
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
                //작업조
                lupShifCls.SetDefault();
                lupShifCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1030", GlobalVar.CorpCd);
                //지시공정
                lupProcCd.SetDefault();
                lupProcCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);
                //지시구분
                lupPdirCls.SetDefault();
                lupPdirCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1020", GlobalVar.CorpCd);
                //작업라인
                lupLineCls.SetDefault();
                lupLineCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2040", GlobalVar.CorpCd);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            txtPdirNo.Clear();
            txtPsq.Clear();
            datWorkDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            spnGodQty.EditValue = 0;
            spnProQty.EditValue = 0;
            spnBadQty.EditValue = 0;
            spnLossQty.EditValue = 0;
            lupShifCls.EditValue = "10";
            lupLineCls.EditValue = "00";
            txtWorkEmpNo.CodeId = GlobalVar.EmpNo;
            txtWorkEmpNo.CodeName = GlobalVar.EmpNm;
            txtEquiCd.Clear();
            txtRemk.Clear();

            this.EditMode = Enums.EditModeEnum.New;
            datWorkDt.Focus();
        }
        #endregion

        #region // 로우추가,삭제 //

        #region // gridM11 자재정보그리드
        void gridM11_ActDeleteClicked(object sender, ItemClickEventArgs e)
        {
            if (gridM11.MainGrid.FocusedRowHandle < 0)
                return;

            gridM11.MainGrid.MainView.DeleteRow(gridM11.MainGrid.FocusedRowHandle);
        }
        void gridM11_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddItemNewRow();
        }
        private void AddItemNewRow()
        {
            try
            {
                gridM11.MainGrid.MainView.PostEditor();
                gridM11.MainGrid.MainView.AddNewRow();
                gridM11.MainGrid.MainView.Focus();
                gridM11.MainGrid.MainView.UpdateCurrentRow();
                gridM11.MainGrid.MainView.FocusedRowHandle = gridM14.MainGrid.MainView.RowCount - 1;
                gridM11.MainGrid.SetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PDIR_NO", txtPdirNo.EditValue.GetNullToEmpty());
                gridM11.MainGrid.SetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PDIR_SQ", txtPdirSq.EditValue.GetNullToEmpty());
                gridM11.MainGrid.SetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "REQ_QTY", 0);
                gridM11.MainGrid.SetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "OUT_QTY", 0);

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
        #region // gridM12 작업자정보그리드
        void gridM12_ActDeleteClicked(object sender, ItemClickEventArgs e)
        {
            if (gridM12.MainGrid.FocusedRowHandle < 0)
                return;

            gridM12.MainGrid.MainView.DeleteRow(gridM12.MainGrid.FocusedRowHandle);
        }
        void gridM12_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddEmpNoNewRow();
        }
        private void AddEmpNoNewRow()
        {
            try
            {
                gridM12.MainGrid.MainView.PostEditor();
                gridM12.MainGrid.MainView.AddNewRow();
                gridM12.MainGrid.MainView.Focus();
                gridM12.MainGrid.MainView.UpdateCurrentRow();
                gridM12.MainGrid.MainView.FocusedRowHandle = gridM14.MainGrid.MainView.RowCount - 1;
                gridM12.MainGrid.SetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PDIR_NO", txtPdirNo.EditValue.GetNullToEmpty());
                gridM12.MainGrid.SetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PDIR_SQ", txtPdirSq.EditValue.GetNullToEmpty());
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
        #region // gridM13 불량정보그리드   
        //void gridM13_ActDeleteClicked(object sender, ItemClickEventArgs e)
        //{
        //    if (gridM13.MainGrid.FocusedRowHandle < 0)
        //        return;
        //
        //    gridM13.MainGrid.MainView.DeleteRow(gridM13.MainGrid.FocusedRowHandle);
        //}
        //void gridM13_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        //{
        //    AddBadNewRow();
        //}
        private void AddBadNewRow()
        {
            try
            {
                if (gridM13.MainGrid.RecordCount < 1)
                {
                    gridM13.MainGrid.MainView.PostEditor();
                    gridM13.MainGrid.MainView.AddNewRow();
                    gridM13.MainGrid.MainView.Focus();
                    gridM13.MainGrid.MainView.UpdateCurrentRow();
                    gridM13.MainGrid.MainView.FocusedRowHandle = gridM13.MainGrid.MainView.RowCount - 1;
                    gridM13.MainGrid.SetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "PDIR_NO", txtPdirNo.EditValue.GetNullToEmpty());
                    gridM13.MainGrid.SetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "PDIR_SQ", txtPdirSq.EditValue.GetNullToEmpty());
                    gridM13.MainGrid.SetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NM", GlobalVar.EmpNm);
                    gridM13.MainGrid.SetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NO", GlobalVar.EmpNo);
                    //gridM13.MainGrid.SetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "BCAU_CD", "1010");
                    gridM13.MainGrid.SetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "BCAU_NM", "찍힘");
                }
                else
                {
                    MsgBox.Show("하나의 LOSS정보만 입력 가능합니다.");
                }
                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #endregion

        #region // 데이터 핸들링 //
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

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210120E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);
                        string PdirCls = dr["PDIR_CLS"].GetNullToEmpty();

                        datWorkDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
                        //spnGodQty.EditValue = 0;
                        //spnProQty.EditValue = 0;
                        //spnPdirQty.EditValue = 0;
                        lupShifCls.EditValue = "10";
                        txtWorkEmpNo.CodeId = GlobalVar.EmpNo;
                        txtWorkEmpNo.CodeName = GlobalVar.EmpNm;

                        this.EditMode = Enums.EditModeEnum.Modify;
                        txtEquiCd.Focus();
                        spnJwrkQty.SetEnable(false);
                        spnProQty.SetEnable(false);
                        spnTotProQty.SetEnable(false);
                        spnPdirQty.SetEnable(false);
                        spnBadQty.SetEnable(false);
                        //spnLossQty.SetEnable(false);
                        txtPdirNo.SetEnable(false);
                        txtPdirSq.SetEnable(false);
                        txtPsq.SetEnable(false);
                        lupPdirCls.SetEnable(false);
                        lupProcCd.SetEnable(false);

                        //지시구분:생산특수 일 때 그리드 추가삭제버튼 활성화 
                        if (PdirCls == "20")
                        {
                            gridM11.MainGrid.Editable = true;
                            gridM11.ButtonLinkVisible = false;
                            gridM11.ButtonUnlinkVisible = false;
                            gridM11.ButtonExportVisible = false;
                            gridM11.ButtonDeleteVisible = true;
                            gridM11.ButtonAddVisible = true;

                            gridM11.MainGrid.SetEditable(new List<string>
                            {
                                "ITEM_NM", "REMK", "REQ_QTY"
                            });
                        }
                        gridM11.MainGrid.Clear();
                        gridM12.MainGrid.Clear();
                        gridM13.MainGrid.Clear();
                    }

                    //작업자내역 불러오기
                    //DataRequest req2 = new DataRequest();
                    //dynamic sendValue2 = new ExpandoObject();
                    //sendValue2.USP_PM210120E10_A12 = dtParams;
                    //req2.ProcParam.sendValue = sendValue2;
                    //
                    //DataResult res2 = ServerProcRequest(req2);
                    //if (!res2.IsError)
                    //{
                    //    gridM12.DataSource = res2.GetData(0);
                    //    gridM12.BestFitColumns();
                    //}
                    //else
                    //{
                    //    ShowErrBox(res2.Message, res2.ErrorObject);
                    //}

                    //불량내역 불러오기
                    DataRequest req3 = new DataRequest();
                    dynamic sendValue3 = new ExpandoObject();
                    sendValue3.USP_PM210120E10_A13 = dtParams;
                    req3.ProcParam.sendValue = sendValue3;

                    DataResult res3 = ServerProcRequest(req3);
                    if (!res3.IsError)
                    {
                        if (res3.Data != null && res3.GetData(0) != null && res3.GetData(0).Rows.Count > 0)
                        {
                            gridM13.DataSource = res3.GetData(0);
                            gridM13.BestFitColumns();
                        }
                        else
                        {
                            this.EditMode = Enums.EditModeEnum.New;
                        }
                            
                    }
                    else
                    {
                        ShowErrBox(res3.Message, res3.ErrorObject);
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
                spnLossQty.Text = "0";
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
        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridM11.MainGrid.MainView.PostEditor();
            gridM11.MainGrid.MainView.UpdateCurrentRow();
            gridM12.MainGrid.MainView.PostEditor();
            gridM12.MainGrid.MainView.UpdateCurrentRow();
            gridM13.MainGrid.MainView.PostEditor();
            gridM13.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DataValidategridM12() == false) return;
            if (DataValidate(gridM11.MainGrid) == false) return;
            if (DataValidate(gridM12.MainGrid) == false) return;
            if (DataValidate(gridM13.MainGrid) == false) return;
            
            double outval = 0;
            bool rtn4 = double.TryParse(spnLossQty.Text, out outval);
            if (outval <= 0 ) { MsgBox.Show("LOSS 수량 입력해주세요."); return; }

            try
            {
                //txtRemk.Text = txtRemk.Text.Trim();
                //DataTable dtPsqMst = FuncEx.lcGroupToDataTable(lcGroupEditBase)
                //        .DataTableColumnInputData("R_CRUD", "I10");
                //DataTable dtEmpMst = gridM12.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                //        .DataTableColumnInputData("V_PDIR_NO", txtPdirNo.EditValue)
                //        .DataTableColumnInputData("V_PDIR_SQ", txtPdirSq.EditValue)
                //        .DataTableColumnInputData("R_CRUD", "I10")
                //        .DataTableColumnInputData("V_WCNT", gridM13.MainGrid.MainView.DataRowCount + 1);
                //
                //List<SendDataV2> list = new List<SendDataV2>();
                //list.Add(new SendDataV2("USP_PM210120E10_A10", dtPsqMst
                //    , "RTN_AQ", "USP_PM210120E10_A12", "V_PSQ"));
                //list.Add(new SendDataV2("USP_PM210120E10_A12", dtEmpMst));     

                txtRemk.Text = txtRemk.Text.Trim();
                DataTable dtPsqMst = FuncEx.lcGroupToDataTable(lcGroupEditBase)
                        .DataTableColumnInputData("R_CRUD", "I10");
                DataTable dtEmpMst = gridM12.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                        .DataTableColumnInputData("V_PDIR_NO", txtPdirNo.EditValue)
                        .DataTableColumnInputData("V_PDIR_SQ", txtPdirSq.EditValue)
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_WCNT", gridM13.MainGrid.MainView.DataRowCount + 1);

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PM210120E10_A10", dtPsqMst
                    , "RTN_AQ", "USP_PM210120E10_A12", "V_PSQ"));
                list.Add(new SendDataV2("USP_PM210120E10_A12", dtEmpMst));     


                ReturnData rtn = ProcCall(list);
                if (rtn.success)
                {
                    decimal Psq = rtn.data.GetData(0).Rows[0]["RTN_AQ"].GetNullToZero();
                    //불량등록
                    if (outval > 0)
                    {
                        try
                        {
                            //DataTable dtBadtMst = gridM13.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                            //                .DataTableColumnInputData("V_PDIR_NO", txtPdirNo.EditValue)
                            //                .DataTableColumnInputData("V_PDIR_SQ", txtPdirSq.EditValue)
                            //                .DataTableColumnInputData("V_PSQ", Psq)
                            //                .DataTableColumnInputData("R_CRUD", "I10");

                            DataTable dtBadtMst = FuncEx.lcGroupToDataTable(lcGroupEditBase)
                                .DataTableColumnInputData("R_CRUD", "I10")
                                .DataTableColumnInputData("V_PSQ", Psq);

                            List <SendDataV2> list2 = new List<SendDataV2>();
                            list2.Add(new SendDataV2("USP_PM210120E10_A13", dtBadtMst));     
                            ReturnData rtn2 = ProcCall(list2);

                            if (rtn2.success)
                            {
                                //ShowMsgBox("처리 되었습니다.");
                            }
                            else
                            {
                                ShowErrBox(rtn.errorMessage);
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowErrBox(ex);
                        }
                    }

                    //마지막 무조건 호출(전표자동생성)
                    DataTable dtAllMst = FuncEx.lcGroupToDataTable(lcGroupEditBase)
                        .DataTableColumnInputData("V_PSQ", Psq)
                        .DataTableColumnInputData("R_CRUD", "I11");

                    List<SendDataV2> list3 = new List<SendDataV2>();
                    list3.Add(new SendDataV2("USP_PM210120E10_A10", dtAllMst));
                    ReturnData rtn3 = ProcCall(list3);
                    if (rtn3.success)
                    {
                        ShowMsgBox("처리 되었습니다.");
                    }
                    else
                    {
                        ShowErrBox(rtn3.errorMessage);
                    }
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                DataParam data = new DataParam();
                data.Add("PDIR_NO", txtPdirNo.EditValue);
                data.Add("PDIR_SQ", txtPdirSq.EditValue);
                callback(arg, data);
            }

        }
        #endregion
        #endregion

        #region // 작업자 체크 //
        private bool DataValidategridM12()
        {
            try
            {
                if (gridM12.MainGrid.RecordCount == 0)
                {
                    MsgBox.Show("작업자를 입력해주세요.");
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

        #region // 품목명, 품목코드 //
        void gridM11Item_EditValueChanged(object sender, EventArgs e)
        {
            gridM11.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM11.MainGrid.SetValue(gridM11.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }
        void gridM11Item_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridM11ItemNmFind();
            }
        }
        void gridM11Item_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridM11ItemNmFind();
            }
        }
        void gridM11ItemNmFind()
        {
            try
            {
                gridM11.MainGrid.MainView.PostEditor();
                int rowHandle = gridM11.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetPd1000m, new List<object> { GlobalVar.CorpCd, gridM11.MainGrid.GetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "ITEM_NM") });
                if (data != null)
                {
                    if (data.GetType() == typeof(DataParam))
                    {
                        gridM11.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                        gridM11.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                        gridM11.MainGrid.SetValue(rowHandle, "REQ_QTY", 0);
                        gridM11.MainGrid.SetValue(rowHandle, "OUT_QTY", 0);
                        gridM11.MainGrid.MainView.UpdateCurrentRow();
                        gridM11.MainGrid.Focus();
                        gridM11.MainGrid.SetFocus(rowHandle, "REQ_QTY");
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;
                        gridM11.MainGrid.SetValue(rowHandle, "ITEM_CD", listDataParam.First().GetValue("ITEM_CD"));
                        gridM11.MainGrid.SetValue(rowHandle, "ITEM_NM", listDataParam.First().GetValue("ITEM_NM"));
                        gridM11.MainGrid.SetValue(rowHandle, "REQ_QTY", 0);
                        gridM11.MainGrid.SetValue(rowHandle, "OUT_QTY", 0);
                        gridM11.MainGrid.MainView.UpdateCurrentRow();
                        gridM11.MainGrid.Focus();
                        gridM11.MainGrid.SetFocus(rowHandle, "REQ_QTY");

                        if (listDataParam.Count > 1)
                        {
                            foreach (var item in listDataParam.Skip(1))
                            {
                                gridM11.MainGrid.MainView.PostEditor();
                                gridM11.MainGrid.MainView.AddNewRow();
                                gridM11.MainGrid.MainView.Focus();
                                gridM11.MainGrid.MainView.UpdateCurrentRow();

                                gridM11.MainGrid.SetValue(gridM11.MainGrid.MainView.RowCount - 1, "ITEM_CD", item.GetValue("ITEM_CD"));
                                gridM11.MainGrid.SetValue(gridM11.MainGrid.MainView.RowCount - 1, "ITEM_NM", item.GetValue("ITEM_NM"));
                                gridM11.MainGrid.SetValue(gridM11.MainGrid.MainView.RowCount - 1, "REQ_QTY", 0);
                                gridM11.MainGrid.SetValue(gridM11.MainGrid.MainView.RowCount - 1, "OUT_QTY", 0);
                                gridM11.MainGrid.MainView.UpdateCurrentRow();
                                gridM11.MainGrid.Focus();
                                gridM11.MainGrid.SetFocus(gridM11.MainGrid.MainView.RowCount - 1, "REQ_QTY");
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

        #region // 작업자, 작업자코드 //
        void gridM12Emp_EditValueChanged(object sender, EventArgs e)
        {
            gridM12.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM12.MainGrid.SetValue(gridM12.MainGrid.FocusedRowHandle, "WORK_EMP_CD", null);
            }
        }
        void gridM12Emp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridM12EmpNmFind();
            }
        }
        void gridM12Emp_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridM12EmpNmFind();
            }
        }
        void gridM12EmpNmFind()
        {
            try
            {
                gridM12.MainGrid.MainView.PostEditor();
                int rowHandle = gridM12.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mv1, new List<object> { GlobalVar.CorpCd, gridM12.MainGrid.GetValue(gridM12.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NM") });
                if (data != null)
                {
                    gridM12.MainGrid.SetValue(rowHandle, "WORK_EMP_NO", ((DataParam)data).GetValue("ID"));
                    gridM12.MainGrid.SetValue(rowHandle, "WORK_EMP_NM", ((DataParam)data).GetValue("NM"));
                    gridM12.MainGrid.MainView.UpdateCurrentRow();
                    gridM12.MainGrid.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 검사자, 검사코드 //
        void gridExEmp_EditValueChanged(object sender, EventArgs e)
        {
            gridM13.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM13.MainGrid.SetValue(gridM13.MainGrid.FocusedRowHandle, "WORK_EMP_CD", null);
            }
        }

        void gridExEmp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExEmpNmFind();
            }
        }
        void gridExEmp_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExEmpNmFind();
            }
        }

        void gridExEmpNmFind()
        {
            try
            {
                gridM13.MainGrid.MainView.PostEditor();
                int rowHandle = gridM13.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400m, new List<object> { GlobalVar.CorpCd, gridM13.MainGrid.GetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NM") });

                if (data != null)
                {
                    gridM13.MainGrid.SetValue(rowHandle, "WORK_EMP_NO", ((DataParam)data).GetValue("ID"));
                    gridM13.MainGrid.SetValue(rowHandle, "WORK_EMP_NM", ((DataParam)data).GetValue("NM"));

                    gridM13.MainGrid.MainView.UpdateCurrentRow();

                    gridM13.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //#region // 불량원인, 불량원인코드 //
        //void gridExBcau_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        gridExBcauNmFind();
        //    }
        //}

        //void gridExBcauNmFind()
        //{
        //    try
        //    {
        //        gridM13.MainGrid.MainView.PostEditor();
        //        int rowHandle = gridM13.MainGrid.FocusedRowHandle;
        //
        //        object data = null;
        //
        //        data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd4000m, new List<object> { "PM1060", GlobalVar.CorpCd, gridM13.MainGrid.GetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "BCAU_NM") });
        //
        //        if (data != null)
        //        {
        //            gridM13.MainGrid.SetValue(rowHandle, "BCAU_CD", ((DataParam)data).GetValue("ID"));
        //            gridM13.MainGrid.SetValue(rowHandle, "BCAU_NM", ((DataParam)data).GetValue("NM"));
        //
        //            gridM13.MainGrid.MainView.UpdateCurrentRow();
        //
        //            gridM13.MainGrid.Focus();
        //        }
        //
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex);
        //    }
        //}
        //#endregion

        #region // 생산수량 자동계산 //
        //void spnGodQty_EditValueChanged(object sender, EventArgs e)
        //{
        //    gridExCompute();
        //}
        void spnLossQty_EditValueChanged(object sender, EventArgs e)
        {
            gridExCompute();
        }
        //void spnProQty_EditValueChanged(object sender, EventArgs e)
        //{
        //    gridM11ReqQtyCompute();
        //}
        void gridExCompute()
        {
            try
            {
                decimal LossQty = Convert.ToDecimal(spnLossQty.EditValue);

                if (LossQty < 0)
                {
                    MsgBox.Show("음수 값이 입력되었습니다. 다시 확인해주세요.");
                    spnGodQty.EditValue = 0;
                    return;
                }
                else
                {
                    spnProQty.EditValue = LossQty;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // LOSS정보-> LOSS수량 자동계산
        //void gridM13_EditValueChanged(object sender, EventArgs e)
        //{
        //    gridM13.MainGrid.MainView.PostEditor();
        //    gridM13Compute();
        //}
        //void gridM13_KeyDown(object sender, KeyEventArgs e)
        //{
        //    gridM13.MainGrid.MainView.PostEditor();
        //    gridM13Compute();
        //}
        //void gridM13_CellValueChanged(object sender, EventArgs e)
        //{
        //    gridM13.MainGrid.MainView.PostEditor();
        //    gridM13Compute();
        //}
        //void gridM13Compute()
        //{
        //    try
        //    {
        //        if (gridM13.MainGrid.RecordCount > 0)
        //        {
        //            decimal LossQty = 0;
        //            decimal tLossQty = 0;
        //            for (int i = 0; i < gridM13.MainGrid.MainView.DataRowCount; i++)
        //            {
        //                LossQty = gridM13.MainGrid.GetValue(i, "LOSS_QTY").GetDecimalNullToZero();
        //                if (LossQty < 0)
        //                {
        //                    MsgBox.Show("음수 값이 입력되었습니다. 다시 확인해주세요.");
        //                    gridM13.MainGrid.SetValue(i, "LOSS_QTY", 0);
        //                    LossQty = 0;
        //                    //return;
        //                }
        //                tLossQty += LossQty;
        //
        //            }
        //            spnLossQty.EditValue = tLossQty;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex);
        //    }
        //
        //}
        #endregion

        #region // 자재정보-> 출고수량 자동계산
        void gridM11ReqQty_EditValueChanged(object sender, EventArgs e)
        {
            gridM11.MainGrid.MainView.PostEditor();
            gridM11ReqQtyCompute();
        }
        void gridM11ReqQty_KeyDown(object sender, KeyEventArgs e)
        {
            gridM11.MainGrid.MainView.PostEditor();
            gridM11ReqQtyCompute();
        }
        void gridM11ReqQtyCompute()
        {
            try
            {
                if (gridM11.MainGrid.RecordCount > 0)
                {
                    decimal ReqQty = 0;
                    decimal OutQty = 0;
                    decimal ProQty = spnProQty.EditValue.GetDecimalNullToZero();
                    for (int i = 0; i < gridM11.MainGrid.MainView.DataRowCount; i++)
                    {
                        ReqQty = gridM11.MainGrid.GetValue(i, "REQ_QTY").GetDecimalNullToZero();
                        OutQty = ReqQty * ProQty;   // 출고수량 = 대당소요량 * 생산수량
                        gridM11.MainGrid.SetValue(i, "OUT_QTY", OutQty);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }
        #endregion

        #region LOSS 수정
        private void btnMod_Click(object sender, EventArgs e)
        {
            if (gridM13.MainGrid.RecordCount == 0) { MsgBox.Show("등록된 LOSS가 없습니다."); return; }
            if (gridM13.MainGrid.GetValue(0, "LOSS_QTY").GetDecimalNullToZero() <= 0)
            {
                MsgBox.Show("0보다 큰 수를 입력하세요.");
                return;
            }
            try
            {
                DataModify(System.Reflection.MethodBase.GetCurrentMethod().Name, DataCallback);
            }
            catch (Exception ex)
            {

                ShowErrBox(ex);
            }
        }

        protected void DataModify(object arg, SaveCallback callback)
        {
            gridM13.MainGrid.MainView.PostEditor();
            gridM13.MainGrid.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            ShowWait();

            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                DataTable dtLosstMst = gridM13.MainGrid.DataTable.SetParaRename().DataTableColumnInputData("R_CRUD", "U10");

                if (gridM13.MainGrid.FocusedRowHandle < 0) { MsgBox.Show("수정할 데이터를 선택하세요."); return; }

                DataTable dtLosstMst_1 = dtLosstMst.Clone();
                dtLosstMst_1.ImportRow(dtLosstMst.Rows[gridM13.MainGrid.FocusedRowHandle]);
                dtLosstMst_1.AcceptChanges();
                sendValue.USP_PM210120E10_A20 = dtLosstMst_1;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                        this.EditMode = EditModeEnum.List;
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

                DataParam data = new DataParam();
                data.Add("PDIR_NO", txtPdirNo.EditValue);
                data.Add("PDIR_SQ", txtPdirSq.EditValue);
                arg = "ActSave";
                callback(arg, data);

                CloseWait();
            }
        }
        #endregion

        #region LOSS 삭제
        private void btnDel_Click(object sender, EventArgs e)
        {
            if (gridM13.MainGrid.RecordCount == 0) { MsgBox.Show("등록된 LOSS가 없습니다."); return; }
            try
            {
                DataDelete(System.Reflection.MethodBase.GetCurrentMethod().Name, DataCallback);
            }
            catch (Exception ex)
            {

                ShowErrBox(ex);
            }
        }
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            gridM13.MainGrid.MainView.PostEditor();
            gridM13.MainGrid.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            ShowWait();

            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                DataTable dtLosstMst = gridM13.MainGrid.DataTable.SetParaRename().DataTableColumnInputData("R_CRUD", "D10");

                if (gridM13.MainGrid.FocusedRowHandle < 0) { MsgBox.Show("수정할 데이터를 선택하세요."); return; }

                DataTable dtLosstMst_1 = dtLosstMst.Clone();
                dtLosstMst_1.ImportRow(dtLosstMst.Rows[gridM13.MainGrid.FocusedRowHandle]);
                dtLosstMst_1.AcceptChanges();
                sendValue.USP_PM210120E10_A20 = dtLosstMst_1;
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

                DataParam data = new DataParam();
                data.Add("PDIR_NO", txtPdirNo.EditValue);
                data.Add("PDIR_SQ", txtPdirSq.EditValue);
                arg = "ActSave";
                callback(arg, data);
                CloseWait();
            }
        }
        #endregion
        
    }
}