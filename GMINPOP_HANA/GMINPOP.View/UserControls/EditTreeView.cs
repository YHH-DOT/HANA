using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraEditors;
using GMINPOP.View.Helper;
using GMINPOP.View.TreeControls;
using System.Data;
using DevExpress.XtraTreeList.Columns;
using System.ComponentModel;

namespace GMINPOP.View.UserControls
{
	[ToolboxItem(true)]
    public partial class EditTreeView : XtraUserControl
    {
        private string mCheckColumnName = "CHK";

        public EditTreeView()
        {
            InitializeComponent();
            barButtonSave.ItemClick += barButtonSave_ItemClick;
            barButtonDelete.ItemClick += barButtonDelete_ItemClick;
            barButtonExport.ItemClick += barButtonExport_ItemClick;
            barButtonSelectAll.ItemClick += barButtonSelectAll_ItemClick;
            barButtonDeselectAll.ItemClick += barButtonDeselectAll_ItemClick;
            barButtonNew.ItemClick += barButtonNew_ItemClick;
        }

        //---------------------------------------------------------------------
        // 추가속성
        //---------------------------------------------------------------------
        #region Extended Properties

        public TreeListEx MainGrid
        {
            get { return this.treeLink; }
        }

        public string CheckColumnName
        {
            get { return this.mCheckColumnName; }
            set { this.mCheckColumnName = value; }
        }

		public bool BarVisible
		{
			get { return bar.Visible; }
			set { bar.Visible = value; }
		}

        public bool ButtonNewVisible
        {
            get { return (barButtonNew.Visibility == DevExpress.XtraBars.BarItemVisibility.Never) ? false : true; }
			set { barButtonNew.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
        }

        public bool ButtonSaveVisible
        {
            get { return (barButtonSave.Visibility == DevExpress.XtraBars.BarItemVisibility.Never) ? false : true; }
			set { barButtonSave.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
        }

        public bool ButtonDeleteVisible
        {
            get { return (barButtonDelete.Visibility == DevExpress.XtraBars.BarItemVisibility.Never) ? false : true; }
			set { barButtonDelete.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
        }

        public bool ButtonSelectAllVisible
        {
            get { return (barButtonSelectAll.Visibility == DevExpress.XtraBars.BarItemVisibility.Never) ? false : true; }
			set { barButtonSelectAll.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
        }

        public bool ButtonDeselectAllVisible
        {
            get { return (barButtonDeselectAll.Visibility == DevExpress.XtraBars.BarItemVisibility.Never) ? false : true; }
			set { barButtonDeselectAll.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
        }

        public bool ButtonExportVisible
        {
            get { return (barButtonExport.Visibility == DevExpress.XtraBars.BarItemVisibility.Never) ? false : true; }
			set { barButtonExport.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
        }

		public bool ButtonNewEnabled
		{
			get { return barButtonNew.Enabled; }
			set { barButtonNew.Enabled = value; }
		}

		public bool ButtonSaveEnabled
		{
			get { return barButtonSave.Enabled; }
			set { barButtonSave.Enabled = value; }
		}

		public bool ButtonDeleteEnabled
		{
			get { return barButtonDelete.Enabled; }
			set { barButtonDelete.Enabled = value; }
		}

		public bool ButtonSelectAllEnabled
		{
			get { return barButtonSelectAll.Enabled; }
			set { barButtonSelectAll.Enabled = value; }
		}

		public bool ButtonDeselectAllEnabled
		{
			get { return barButtonDeselectAll.Enabled; }
			set { barButtonDeselectAll.Enabled = value; }
		}

		public bool ButtonExportEnabled
		{
			get { return (barButtonExport.Visibility == DevExpress.XtraBars.BarItemVisibility.Never) ? false : true; }
			set { barButtonExport.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
		}

        public object DataSource
        {
            get { return this.treeLink.DataSource; }
            set { this.treeLink.DataSource = value; }
        }

        public string KeyFieldName
        {
            get { return treeLink.KeyFieldName; }
            set { treeLink.KeyFieldName = value; }
        }
        public string ParentFieldName
        {
            get { return treeLink.ParentFieldName; }
            set { treeLink.ParentFieldName = value; }
        }

        public bool PopulateServiceColumns
        {
            get { return treeLink.OptionsBehavior.PopulateServiceColumns; }
            set { treeLink.OptionsBehavior.PopulateServiceColumns = value; }
        }

        public bool Editable
        {
            get { return treeLink.OptionsBehavior.Editable; }
            set { treeLink.OptionsBehavior.Editable = value; }
        }

        public TreeListColumnCollection Columns
        {
            get { return treeLink.Columns; }
        }

        #endregion

        //---------------------------------------------------------------------
        // Event Handling
        //---------------------------------------------------------------------       
        #region Event Handling

        //선택해제 이벤트 처리
        void barButtonDeselectAll_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (treeLink.AllNodesCount > 0)
                {
                    if (treeLink.OptionsView.ShowCheckBoxes == true)
                    {
                        treeLink.UncheckAll();
                    }
                    if (!String.IsNullOrEmpty(CheckColumnName))
                    {
                        foreach (DataRow dr in ((DataTable)treeLink.DataSource).Rows)
                        {
                            dr[CheckColumnName] = "N";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //전체선택 이벤트 처리
        void barButtonSelectAll_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (treeLink.AllNodesCount > 0)
                {
                    if (treeLink.OptionsView.ShowCheckBoxes == true)
                    {
                        treeLink.CheckAll();
                    }
                    if (!String.IsNullOrEmpty(CheckColumnName))
                    {
                        foreach (DataRow dr in ((DataTable)treeLink.DataSource).Rows)
                        {
                            dr[CheckColumnName] = "Y";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //Export 이벤트 처리
        void barButtonExport_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                //treeLink.ExportToXlsx();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        //삭제버튼 이벤트 상속
        void barButtonDelete_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (ActLinkDeleteClicked != null)
                ActLinkDeleteClicked(sender, e);
        }        

        public event DevExpress.XtraBars.ItemClickEventHandler ActLinkDeleteClicked;

        //저장버튼 이벤트 상속
        void barButtonSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (ActLinkSaveClicked != null)
                ActLinkSaveClicked(sender, e);
        }
        
        public event DevExpress.XtraBars.ItemClickEventHandler ActLinkSaveClicked;

        //신규버튼 이벤트 상속
        void barButtonNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (ActLinkNewClicked != null)
                ActLinkNewClicked(sender, e);
        }
        
        public event DevExpress.XtraBars.ItemClickEventHandler ActLinkNewClicked;

        #endregion

        public void ExpandAll()
        {
            treeLink.ExpandAll();
        }

        public void BestFitColumns()
        {
            treeLink.BestFitColumns();
            ExpandAll();            
        }
    }
}
