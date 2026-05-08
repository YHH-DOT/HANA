#region DocumentInfomation
/*
 * File			: CodeHelpTreeForm
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 코드헬프 트리구조 폼
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Data;

using DevExpress.XtraEditors;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList.Columns;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.View.Handler;

namespace GMINMES.View
{
    public partial class CodeHelpTreeForm : BaseFindForm
    {
        #region Variables

        private CodeHelpParam mCodeHelpParamData = null;
        private bool mIsOrderby = false;

        #endregion

        #region Constructor
        public CodeHelpTreeForm()
        {
            InitializeComponent();
            Init();

            treeList.MouseDoubleClick += treeListEx_MouseDoubleClick;
            txtFindText.ButtonClick += txtFindText_ButtonClick;
            txtFindText.KeyDown += txtFindText_KeyDown;
        }
        #endregion

        #region Init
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

            treeList.Initialize();
            treeList.OptionsView.ShowHorzLines = false;
            treeList.OptionsView.ShowVertLines = false;
            treeList.OptionsView.EnableAppearanceEvenRow = false;
            treeList.OptionsView.EnableAppearanceOddRow = false;
        }
        #endregion

        #region Properties

        public CodeHelpParam CodeHelpParamData
        {
            get { return this.mCodeHelpParamData; }
            set
            {
                this.mCodeHelpParamData = value;

                if (value.SqlId == "CD1200Mv2")
                {
                    treeList.FilterNode += (object sender, DevExpress.XtraTreeList.FilterNodeEventArgs e) =>
                    {
                        if (txtFindText.Text == "")
                        {
                            if (e.Node.ParentNode == null)
                            {
                                e.Node.Visible = false;
                                e.Handled = true;
                            }
                        }
                    };
                    treeList.OptionsBehavior.EnableFiltering = true;
                    treeList.OptionsFilter.FilterMode = DevExpress.XtraTreeList.FilterMode.Smart;

                }
            }
        }


        public string KeyFieldName
        {
            get { return treeList.KeyFieldName; }
            set { treeList.KeyFieldName = value; }
        }

        public string ParentFieldName
        {
            get { return treeList.ParentFieldName; }
            set { treeList.ParentFieldName = value; }
        }

        public object RootValue
        {
            get { return treeList.RootValue; }
            set { treeList.RootValue = value; }
        }

        #endregion

        #region Events

        void treeListEx_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.Clicks == 2)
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
        }
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (ReturnData != null)
                DialogResult = System.Windows.Forms.DialogResult.OK;
            else
                DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        #endregion

        #region Methods

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            DoSetting();
        }

        //---------------------------------------------------------------------
        // Method
        //---------------------------------------------------------------------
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

            if (txtFindText.Visible)
                txtFindText.Focus();

            if (findCount == 0)
            {
                DoSearch();
            }
        }

        public void DoSearch()
        {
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

                if (txtFindText.EditValue != null && txtFindText.EditValue.ToString() != "")
                {
                    treeList.KeyFieldName = "";
                    treeList.ParentFieldName = "";
                    treeList.RootValue = "";
                }
                else
                {
                    treeList.KeyFieldName = CodeHelpParamData.KeyField;
                    treeList.ParentFieldName = CodeHelpParamData.PidField;
                    treeList.RootValue = CodeHelpParamData.RootValue;
                }
                int totalRows = 0;
                DataTable dt = CodeHelp.GetData(this.CodeHelpParamData.SqlId, param, this.CodeHelpParamData.Parameters, out totalRows);
                SetData(dt);
                SetMessage("조회가 완료되었습니다.");

            }
            catch (Exception ex)
            {
                SetMessage("조회 중 오류가 발생하였습니다.");
                ShowErrBox(ex);
                SetMessage("");
            }
        }

        private void SetGridColumnName(DataTable dt)
        {
            try
            {
                int displayColumnCount = 0;

                if (dt != null)
                {
                    List<string> displayFields = GetDisplayFields();

                    treeList.Columns.Clear();
                    foreach (DataColumn col in dt.Columns)
                    {
                        int i = -1;
                        if (displayFields == null)
                        {
                            i = 1;
                            if (dt.Columns.Count > 1)
                                displayColumnCount++;
                        }
                        else
                        {
                            i = displayFields.FindIndex(x => x.StartsWith(col.ColumnName));
                            if (i > -1)
                            {
                                displayColumnCount++;
                            }
                        }
                        treeList.AddColumn(col.ColumnName, (i > -1) ? true : false);
                        if (col.ColumnName.Equals("SORT_SEQ"))
                        {
                            this.mIsOrderby = true;
                        }
                    }

                    if (displayColumnCount == 1)
                    {
                        treeList.OptionsView.AutoWidth = true;
                        treeList.OptionsView.ShowColumns = false;
                    }
                    else
                    {
                        treeList.OptionsView.AutoWidth = false;
                        treeList.OptionsView.ShowColumns = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        public void SetData(DataTable dt)
        {
            if (dt != null)
            {
                //그리드컬럼 정의
                SetGridColumnName(dt);
                treeList.DataSource = dt;
                treeList.BestFitColumns();
                //treeList.ExpandLevel(2);
                treeList.ExpandAll();
                if (this.mIsOrderby)
                {
                    treeList.BeginSort();
                    treeList.Columns["SORT_SEQ"].SortOrder = SortOrder.Ascending;
                    treeList.EndSort();
                }
                SetRecordCount(treeList.AllNodesCount);
                treeList.Focus();
            }
            else
            {
                treeList.DataSource = null;
                SetRecordCount(0);
                if (this.CodeHelpParamData.IsFindText)
                {
                    txtFindText.Focus();
                }
            }
        }

        private void SelectData()
        {
            try
            {
                if (treeList.FocusedNode == null)
                    return;

                DataParam returnValue = new DataParam();
                foreach (TreeListColumn col in treeList.Columns)
                {
                    returnValue.Add(col.FieldName, treeList.FocusedNode.GetValue(col.FieldName));
                }
                this.ReturnData = returnValue;
                this.ChangeCount++;
                Close();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        #endregion

        #region GetDisplayFields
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