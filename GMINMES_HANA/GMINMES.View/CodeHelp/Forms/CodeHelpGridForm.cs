#region DocumentInfomation
/*
 * File			: CodeHelpGridForm
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 코드헬프 그리드구조 폼
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

#region // Using //////////////////////////////////////////////////////////////
using DevExpress.XtraGrid.Columns;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Handler;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

#endregion

namespace GMINMES.View
{
    public partial class CodeHelpGridForm : BaseFindForm
    {
        #region // Variables ////////////////////////////////////////////////////////
        private CodeHelpParam mCodeHelpParamData = null;
        /// <summary>
        /// 검색 팝업창 검색어 필수 여부
        /// </summary>
        public bool isSearchTextRequire = false;
        /// <summary>
        /// 멀티선택여부
        /// </summary>
        public bool isMultiSelect = false;
        #endregion

        #region // Constructor ////////////////////////////////////////////////
        public CodeHelpGridForm()
        {
            InitializeComponent();
            Init();

            gridList.RowClick += gridEx_RowClick;
            gridList.MainView.KeyDown += gridList_KeyDown;
            gridList.PagingChanged += gridList_PagingChanged;
            txtFindText.ButtonClick += txtFindText_ButtonClick;
            txtFindText.KeyDown += txtFindText_KeyDown;
            btnSelectInput.Click += BtnSelectInput_Click;
        }

        void gridList_PagingChanged(object sender, EventArgs e)
        {
            if (!this.mCodeHelpParamData.IsPaging)
                return;

            DoSearch();
        }

        #endregion

        #region // Init /////////////////////////////////////////////////////////////

        private void Init()
        {
            lc.BeginUpdate();

            lcItemFindText.Text = DomainResourceHandler.GetFieldName("FIND_TEXT") + ":";
            lcItemFindText.AppearanceItemCaption.Options.UseTextOptions = true;
            lcItemFindText.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

            lcItemUseYn.Text = DomainResourceHandler.GetFieldName("USE_YN") + ":";
            lcItemUseYn.AppearanceItemCaption.Options.UseTextOptions = true;
            lcItemUseYn.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

            lc.EndUpdate();

            lupUseYn.SetDefault();
            lupUseYn.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCodeMst, "USE_YN");
            if (lupUseYn.RowCount > 0) lupUseYn.EditValue = "Y";

            gridList.Init();
        }

        #endregion

        #region // Extended Properties //////////////////////////////////////////////

        public CodeHelpParam CodeHelpParamData
        {
            get { return this.mCodeHelpParamData; }
            set { this.mCodeHelpParamData = value; }
        }

        #endregion

        #region // Events ///////////////////////////////////////////////////////////
        private void BtnSelectInput_Click(object sender, EventArgs e)
        {
            if (gridList.SelectedRows.Length < 1)
                return;

            try
            {
                List<DataParam> returnDatas = new List<DataParam>();

                foreach (int index in gridList.SelectedRows)
                {
                    DataParam returnValue = new DataParam();
                    foreach (GridColumn col in gridList.Columns)
                    {
                        returnValue.SetValue(col.FieldName, gridList.GetValue(index, col.FieldName));
                    }

                    returnDatas.Add(returnValue);
                    this.ChangeCount++;
                }

                this.ReturnDatas = returnDatas;
                Close();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        void gridList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SelectData();
        }

        void gridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                SelectData();
            }
        }

        void txtFindText_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph)
            {
                DoSearch();
            }
        }
        void txtFindText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DoSearch();
            }
            else if (e.KeyCode == Keys.Down)
            {
                if (gridList.RecordCount > 0)
                {
                    gridList.FocusedRowHandle = 0;
                    gridList.Focus();
                }
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            DoSetting();
        }

        #endregion

        #region // Methods ////////////////////////////////////////////////////

        public void DoSetting()
        {
            int findCount = 0;

            if (this.CodeHelpParamData == null)
                return;

            //검색어입력란 유무에 따라 컨트롤 Visible 설정
            if (!this.CodeHelpParamData.IsFindText)
            {
                lcItemFindText.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcItemFindText.Control.Visible = false;
                txtFindText.Visible = false;
                txtFindText.EditValue = null;
            }
            else
            {
                if (this.CodeHelpParamData.Parameters != null && this.CodeHelpParamData.Parameters.Count > 0)
                {
                    if (this.CodeHelpParamData.IsPaging)
                        txtFindText.EditValue = this.CodeHelpParamData.Parameters[this.CodeHelpParamData.Parameters.Count - 3];
                    else
                        txtFindText.EditValue = this.CodeHelpParamData.Parameters[this.CodeHelpParamData.Parameters.Count - 1];
                }
                findCount++;
            }

            //사용유무 입력란 유무에 따른 컨트롤 Visible 설정
            if (!this.CodeHelpParamData.IsUseYn)
            {
                lcItemUseYn.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcItemUseYn.Control.Visible = false;
                lupUseYn.Visible = false;
                esItem1.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
            else
            {
                lupUseYn.EditValue = "Y";
                findCount++;
            }

            if (findCount == 0)
            {
                lcGroupSearch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                lcSepFind.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }

            if (gridList.RecordCount > 0)
            {
                gridList.FocusedRowHandle = 0;
                gridList.Focus();
            }
            else
            {
                if (findCount == 0)
                {
                    DoSearch();
                }

                if (txtFindText.Visible)
                    txtFindText.Focus();
            }

            if (isMultiSelect)
            {
                gridList.MainView.OptionsSelection.CheckBoxSelectorColumnWidth = 40;
                gridList.MainView.OptionsSelection.MultiSelect = true;
                gridList.MainView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
                gridList.MainView.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;

                lc.GetItemByControl(btnSelectInput).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                gridList.MainView.ClearSelection();
            }
        }

        public void DoSearch()
        {
            if (isSearchTextRequire && string.IsNullOrEmpty(txtFindText.Text.Trim()))
            {
                ShowMsgBox("검색어를 입력하여 주십시오.");
                txtFindText.Focus();
                return;
            }
            SetMessage("조회하는 중입니다... 잠시만...");

            try
            {
                DataParam param = new DataParam();
                if (this.CodeHelpParamData.IsFindText)
                {
                    param.SetValue("FIND_TEXT", txtFindText.EditValue);
                }
                if (this.CodeHelpParamData.IsUseYn)
                {
                    param.SetValue("USE_YN", lupUseYn.EditValue);
                }
                if (this.CodeHelpParamData.IsPaging)
                {
                    param.SetValue("PAGE_NO", gridList.PageNo);
                    param.SetValue("PAGE_SIZE", gridList.PageSize);
                }

                int totalRows = 0;
                DataTable dt = CodeHelp.GetData(this.CodeHelpParamData.SqlId, param, this.CodeHelpParamData.Parameters, out totalRows);
                SetGridData(dt, totalRows);
                SetMessage("조회가 완료되었습니다.");
            }
            catch (Exception ex)
            {
                SetMessage("조회 중 오류가 발생하였습니다.");
                ShowErrBox(ex);
                SetMessage("");
            }
        }

        public void SetData(DataTable dt, int totalRows)
        {
            if (this.CodeHelpParamData.IsPaging)
            {
                gridList.ShowPaging = true;
                gridList.SetPageSize(100);
                gridList.SetPageNo(1);
            }
            else
            {
                gridList.ShowPaging = false;
            }

            SetGridData(dt, totalRows);
        }

        private void SetGridData(DataTable dt, int totalRows)
        {
            if (dt != null)
            {
                //그리드컬럼 정의
                SetGridColumnName(dt);
                gridList.DataSource = dt;

                if (this.CodeHelpParamData.IsPaging)
                {
                    gridList.CurrentRecords = (dt == null) ? 0 : dt.Rows.Count;
                    gridList.TotalRecords = totalRows;
                    gridList.SetPaging();
                    SetRecordCount(gridList.RecordCount, totalRows);
                }
                else
                {
                    SetRecordCount(gridList.RecordCount);
                }
                gridList.BestFitColumns();
                gridList.FocusedRowHandle = 0;
                gridList.Focus();
            }
            else
            {
                gridList.DataSource = null;
                SetRecordCount(0);
                if (this.CodeHelpParamData.IsFindText)
                {
                    txtFindText.Focus();
                }
            }
        }

        private void SetGridColumnName(DataTable dt)
        {
            try
            {
                if (dt != null)
                {
                    List<string> displayFields = GetDisplayFields();

                    gridList.Columns.Clear();
                    foreach (DataColumn col in dt.Columns)
                    {
                        int i = (displayFields == null) ? 1 : displayFields.FindIndex(x => x.Equals(col.ColumnName));
                        gridList.AddColumn(col.ColumnName, (i > -1) ? true : false);
                        if (col.ColumnName.EndsWith("ITEM_CD"))
                            gridList.SetHorzAlign(col.ColumnName, DevExpress.Utils.HorzAlignment.Near);
                        else if (col.ColumnName.EndsWith("_CD") ||
                            col.ColumnName.EndsWith("_TP") ||
                            col.ColumnName.EndsWith("_TP_NM") ||
                            col.ColumnName.EndsWith("_NO") ||
                            col.ColumnName.EndsWith("_YN"))
                            gridList.SetHorzAlign(col.ColumnName, DevExpress.Utils.HorzAlignment.Center);
                        else if (col.ColumnName.EndsWith("_QTY") ||
                            col.ColumnName.EndsWith("_AMT") ||
                            col.ColumnName.EndsWith("_PRICE"))
                        {
                            gridList.SetFormat(col.ColumnName, DevExpress.Utils.FormatType.Numeric, "n2");
                            gridList.SetHorzAlign(col.ColumnName, DevExpress.Utils.HorzAlignment.Far);
                        }

                        if (col.ColumnName.EndsWith("_YN"))
                        {
                            gridList.SetRepositoryItemCheckEdit(col.ColumnName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void SelectData()
        {
            try
            {
                if (gridList.FocusedRowHandle < 0)
                    return;

                if (mCodeHelpParamData.SqlId.GetNullToEmpty() == "CD6010M_FAX")
                {
                    System.Diagnostics.Process.Start($"https://www.popbill.com/SmsFax/TiffFile/{gridList.GetValue(gridList.FocusedRowHandle, "RECEIPTNUM")}");
                }
                else
                {
                    DataParam returnValue = new DataParam();
                    foreach (GridColumn col in gridList.Columns)
                    {
                        returnValue.SetValue(col.FieldName, gridList.GetValue(gridList.FocusedRowHandle, col.FieldName));
                    }
                    this.ReturnData = returnValue;
                    this.ChangeCount++;
                    Close();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private List<string> GetDisplayFields()
        {
            if (String.IsNullOrEmpty(this.CodeHelpParamData.DispFields))
                return null;

            string[] fields = this.CodeHelpParamData.DispFields.Split(',');

            if (fields == null)
                return null;

            List<string> df = new List<string>();
            foreach (string s in fields)
            {
                df.Add(s.Trim());
            }
            return df;
        }
        #endregion

        #region ProcessCmdKey
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Escape)) // 닫기
            {
                this.Close();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion
    }
}