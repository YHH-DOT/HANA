#region Header 
//---------------------------------------------------------------------------
//
// Class Name   : PM210150E10
// Description  : 생산실적 등록폼
// Create By    : 2016.12.01 안경은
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
	public partial class PM210150E10 : BaseForm
	{
        #region Member
        Control[] controls = null;
        #endregion

        public PM210150E10()
		{
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
        }

        protected override void InitButtons()
        {
            
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Confirm = false,
                Cancel = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Copy = false,
                Print = false,
                Refresh = false,
                Preview = false,
                Delete = true  //삭제 추가
            });
            
        }

        #region InitControls
        protected override void InitControls()
		{
            lcItemWorkDt.Tag = true;            
            lcItemWorkEmpNo.Tag = true;
            lcItemShifCls.Tag = true;
            lcItemWorkTt.Tag = true;
            lcItemPdirCls.Tag = true;
            dttWorkTt.Tag = true;

            //등록자
            txtWorkEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtWorkEmpNo.CodeName });
            //설비코드
            txtEquiCd.SetInit(CodeHelpTypeEnum.GetEm1000m, "EQUI_CD", "EQUI_NM", new List<object> { GlobalVar.CorpCd, txtEquiCd.CodeName });
            //레이블 명칭 설정
            SetFieldNames();
            controls.CallMethod("SetEnable");

            lcTabPageItem.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            this.EditMode = Enums.EditModeEnum.Modify;
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            // 컨트롤 초기화
            controls.CallMethod("Clear");
            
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

                gridM11.MainGrid.Editable = false;
                gridM11.ButtonLinkVisible = false;
                gridM11.ButtonUnlinkVisible = false;
                gridM11.ButtonExportVisible = false;
                gridM11.ButtonDeleteVisible = false;
                gridM11.ButtonAddVisible = false;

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

                gridM12.MainGrid.Editable = false;
                gridM12.ButtonLinkVisible = false;
                gridM12.ButtonUnlinkVisible = false;
                gridM12.ButtonExportVisible = false;
                gridM12.ButtonDeleteVisible = false;
                gridM12.ButtonAddVisible = false;

                gridM12.MainGrid.MainView.Columns["WORK_EMP_NM"].Tag = ValiType.Require;

                //생산실적 불량정보 그리드 설정
                gridM13.MainGrid.Init();
                gridM13.MainGrid.AddColumn("PDIR_NO", "지시번호", false);
                gridM12.MainGrid.AddColumn("PDIR_SQ", "지시순번", false);
                gridM13.MainGrid.AddColumn("BSQ", "불량순번", false);
                gridM13.MainGrid.AddColumn("BAD_CD", "불량코드");
                gridM13.MainGrid.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM13.MainGrid.AddColumn("BAD_CNT", "불량점수", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM13.MainGrid.AddColumn("WORK_EMP_NM", "검사자");
                gridM13.MainGrid.AddColumn("WORK_EMP_NO", "검사자코드");
                gridM13.MainGrid.AddColumn("BCAU_NM", "불량원인명");
                gridM13.MainGrid.AddColumn("BCAU_CD", "불량원인코드", false);
                gridM13.MainGrid.AddColumn("BACU_REMK", "불량원인기록");
                gridM13.MainGrid.AddColumn("REMK", "비고", false);

                gridM13.MainGrid.SetRepositoryItemSpinEdit("BAD_CNT", "n0", null, true);

                //불량코드
                gridM13.MainGrid.SetRepositoryItemLookUpEdit("BAD_CD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PM1050", GlobalVar.CorpCd, gridM13.MainGrid.GetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "BAD_CD") }, "선택");
                //검사자, 검사자코드
                gridM13.MainGrid.SetRepositoryItem("WORK_EMP_NM", new RepositoryItemButtonEdit());
                gridM13.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit.KeyDown += gridExEmp_KeyDown;
                gridM13.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit.EditValueChanged += gridExEmp_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM13.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit).ButtonClick += gridExEmp_ButtonClick;
                //불량원인, 불량원인코드
                gridM13.MainGrid.SetRepositoryItem("BCAU_NM", new RepositoryItemButtonEdit());
                gridM13.MainGrid.Columns["BCAU_NM"].ColumnEdit.KeyDown += gridExBcau_KeyDown;
                gridM13.MainGrid.Columns["BCAU_NM"].ColumnEdit.EditValueChanged += gridExBcau_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM13.MainGrid.Columns["BCAU_NM"].ColumnEdit).ButtonClick += gridExBcau_ButtonClick;

                gridM13.MainGrid.EmptyDataTableBinding();
                gridM13.MainGrid.BestFitColumns();
                gridM13.MainGrid.Editable = false;
                gridM13.ButtonLinkVisible = false;
                gridM13.ButtonUnlinkVisible = false;
                gridM13.ButtonExportVisible = false;
                gridM13.ButtonDeleteVisible = false;
                gridM13.ButtonAddVisible = false;

                gridM13.MainGrid.MainView.Columns["BAD_CD"].Tag = ValiType.Require;
                gridM13.MainGrid.MainView.Columns["BAD_QTY"].Tag = ValiType.NotZero;
                gridM13.MainGrid.MainView.Columns["BCAU_CD"].Tag = ValiType.Require;

            }
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        #endregion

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

        #region // 데이터 핸들링 //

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
                //생산실적 마스터 불러오기
                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210150E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);
                        dttWorkTt.EditValue = dr["WORK_TT"].GetNullToEmpty();

                        string PdirCls = dr["PDIR_CLS"].GetNullToEmpty();
                        //특수생산일 경우 자재내역 불러오기
                        if (PdirCls == "20")
                        {
                            DataRequest req1 = new DataRequest();
                            dynamic sendValue1 = new ExpandoObject();
                            sendValue1.USP_PM210110E10_A11 = dtParams;
                            req1.ProcParam.sendValue = sendValue1;
                            DataResult res1 = ServerProcRequest(req1);
                            if (!res1.IsError)
                            {
                                gridM11.DataSource = res1.GetData(0);
                                gridM11.BestFitColumns();
                            }
                            else
                            {
                                ShowErrBox(res1.Message, res1.ErrorObject);
                            }
                        }

                        //작업자내역 불러오기
                        DataRequest req2 = new DataRequest();
                        dynamic sendValue2 = new ExpandoObject();
                        sendValue2.USP_PM210110E10_A12 = dtParams;
                        req2.ProcParam.sendValue = sendValue2;

                        DataResult res2 = ServerProcRequest(req2);
                        if (!res2.IsError)
                        {
                            gridM12.DataSource = res2.GetData(0);
                            gridM12.BestFitColumns();
                        }
                        else
                        {
                            ShowErrBox(res2.Message, res2.ErrorObject);
                        }

                        //불량내역 불러오기
                        DataRequest req3 = new DataRequest();
                        dynamic sendValue3 = new ExpandoObject();
                        sendValue3.USP_PM210110E10_A13 = dtParams;
                        req3.ProcParam.sendValue = sendValue3;

                        DataResult res3 = ServerProcRequest(req3);
                        if (!res3.IsError)
                        {
                            gridM13.DataSource = res3.GetData(0);
                            gridM13.BestFitColumns();
                        }
                        else
                        {
                            ShowErrBox(res3.Message, res3.ErrorObject);
                        }
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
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

        #region // 실적삭제 //
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            ShowWait();

            try
            {
                req = new DataRequest();

                DataTable dtPMmst = FuncEx.lcGroupToDataTable(lcGroupEditBase)
                    .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210150E10_A10 = dtPMmst;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);
                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));    // 처리 되었습니다.
                        callback(arg, res.GetReturnValue());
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
                // 삭제 후 닫기
                Close();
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
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400m, new List<object> { GlobalVar.CorpCd, gridM12.MainGrid.GetValue(gridM12.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NM") });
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

        #region // 불량원인, 불량원인코드 //
        void gridExBcau_EditValueChanged(object sender, EventArgs e)
        {
            gridM13.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM13.MainGrid.SetValue(gridM13.MainGrid.FocusedRowHandle, "BCAU_CD", null);
            }
        }

        void gridExBcau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExBcauNmFind();
            }
        }
        void gridExBcau_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExBcauNmFind();
            }
        }

        void gridExBcauNmFind()
        {
            try
            {
                gridM13.MainGrid.MainView.PostEditor();
                int rowHandle = gridM13.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd4000m, new List<object> { "PM1060", GlobalVar.CorpCd, gridM13.MainGrid.GetValue(gridM13.MainGrid.MainView.FocusedRowHandle, "BCAU_NM") });

                if (data != null)
                {
                    gridM13.MainGrid.SetValue(rowHandle, "BCAU_CD", ((DataParam)data).GetValue("ID"));
                    gridM13.MainGrid.SetValue(rowHandle, "BCAU_NM", ((DataParam)data).GetValue("NM"));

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
    }
}