using System;
using DevExpress.XtraEditors;
using GMINMES.View.Helper;
using GMINMES.View.GridControls;
using System.ComponentModel;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using DevExpress.XtraBars;
using System.Drawing;

namespace GMINMES.View.UserControls
{
	[ToolboxItem(true)]
    public partial class EditListView : XtraUserControl
	{
		#region Variables
		private Dictionary<BarButtonItem, BarItemVisibility> mShowButtons = new Dictionary<BarButtonItem, BarItemVisibility>();


        [Category("ToolBarVisible")]
        [Description("툴바 보이기/숨기기")]
        public bool BarToolsVisiBle {
	        get { return barTools.Visible; }
	        set { barTools.Visible = value; }
	    }

		#endregion
		/// <summary>
		/// Constructor
		/// </summary>
        public EditListView()
        {
           
            InitializeComponent();
			barButtonAdd.ItemClick += barButtonAdd_ItemClick;
			barButtonDelete.ItemClick += barButtonDelete_ItemClick;
            barButtonLink.ItemClick += barButtonLink_ItemClick;
            barButtonUnlink.ItemClick += barButtonUnlink_ItemClick;
            barButtonExport.ItemClick += barButtonExport_ItemClick;
        }

		#region User Defined Properties

		[Browsable(false)]
		public GMINMES.View.GridControls.GridEx.GridViewType ViewType 
		{ 
			get { return gridLink.ViewType; } 
			set { gridLink.ViewType = value; } 
		}

		[Browsable(false)]
		public GridEx MainGrid
        {
            get { return this.gridLink; }
        }

		[Browsable(false)]
        public object DataSource
        {
            get { return this.gridLink.DataSource; }
            set { this.gridLink.DataSource = value; }
        }

		#region // Toolbar Button Visible /////////////////////////////////////

		[Browsable(false)]
		public bool ButtonAddVisible
		{
			get { return (this.barButtonAdd.Visibility == DevExpress.XtraBars.BarItemVisibility.Always) ? true : false; }
			set { this.barButtonAdd.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
		}

		[Browsable(false)]
		public bool ButtonDeleteVisible
		{
			get { return (this.barButtonDelete.Visibility == DevExpress.XtraBars.BarItemVisibility.Always) ? true : false; }
			set { this.barButtonDelete.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
		}

		[Browsable(false)]
		public bool ButtonLinkVisible
		{
			get { return (this.barButtonLink.Visibility == DevExpress.XtraBars.BarItemVisibility.Always) ? true : false; }
			set { this.barButtonLink.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
		}

		[Browsable(false)]
		public bool ButtonUnlinkVisible
		{
			get { return (this.barButtonUnlink.Visibility == DevExpress.XtraBars.BarItemVisibility.Always) ? true : false; }
			set { this.barButtonUnlink.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
		}

		[Browsable(false)]
		public bool ButtonExportVisible
		{
			get { return (this.barButtonExport.Visibility == DevExpress.XtraBars.BarItemVisibility.Always) ? true : false; }
			set { this.barButtonExport.Visibility = (value) ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never; }
		}
		
		#endregion

		#region // Toolbar Button Enabled /////////////////////////////////////

		[Browsable(false)]
		public bool ButtonAddEnabled
		{
			get { return this.barButtonAdd.Enabled; }
			set { this.barButtonAdd.Enabled = value; }
		}

		[Browsable(false)]
		public bool ButtonDeleteEnabled
		{
			get { return this.barButtonDelete.Enabled; }
			set { this.barButtonDelete.Enabled = value; }
		}

		[Browsable(false)]
		public bool ButtonLinkEnabled
		{
			get { return this.barButtonLink.Enabled; }
			set { this.barButtonLink.Enabled = value; }
		}

		[Browsable(false)]
		public bool ButtonUnlinkEnabled
		{
			get { return this.barButtonUnlink.Enabled; }
			set { this.barButtonUnlink.Enabled = value; }
		}

		[Browsable(false)]
		public bool ButtonExportEnabled
		{
			get { return this.barButtonExport.Enabled; }
			set { this.barButtonExport.Enabled = value; }
		}
		
		#endregion

		#region // Toolbar Button Caption /////////////////////////////////////

		[Browsable(false)]
		public string ButtonAddCaption
		{
			get { return this.barButtonAdd.Caption; }
			set { this.barButtonAdd.Caption = value.Contains("[Ctrl + Ins]") ? value : value + "[Ctrl + Ins]"; }
		}

		[Browsable(false)]
		public string ButtonDeleteCaption
		{
			get { return this.barButtonDelete.Caption; }
			set { this.barButtonDelete.Caption = value.Contains("[Ctrl + Del]") ? value : value + "[Ctrl + Del]"; ; }
		}

		[Browsable(false)]
		public string ButtonLinkCaption
		{
			get { return this.barButtonLink.Caption; }
			set { this.barButtonLink.Caption = value; }
		}

		[Browsable(false)]
		public string ButtonUnlinkCaption
		{
			get { return this.barButtonUnlink.Caption; }
			set { this.barButtonUnlink.Caption = value; }
		}

		[Browsable(false)]
		public string ButtonExportCaption
		{
			get { return this.barButtonExport.Caption; }
			set { this.barButtonExport.Caption = value; }
		}
		
		#endregion

		[Browsable(false)]
		public Bar ToolBar { get { return barTools; } }
		#endregion

		#region User defined events

		/// <summary>
		/// 파일변환버튼 클릭 이벤트
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		void barButtonExport_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                gridLink.ExportToXlsx();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

		/// <summary>
		/// 연결해제버튼 클릭 이벤트
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
        void barButtonUnlink_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (ActUnlinkClicked != null)
                ActUnlinkClicked(sender, e);
        }
        public event DevExpress.XtraBars.ItemClickEventHandler ActUnlinkClicked;

		/// <summary>
		/// 연결버튼 클릭 이벤트
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
        void barButtonLink_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (ActLinkClicked != null)
                ActLinkClicked(sender, e);
        }
        public event DevExpress.XtraBars.ItemClickEventHandler ActLinkClicked;

		/// <summary>
		/// 삭제버튼 클릭 이벤트
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		void barButtonDelete_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (ActDeleteClicked != null)
				ActDeleteClicked(sender, e);
		}
		public event DevExpress.XtraBars.ItemClickEventHandler ActDeleteClicked;

		/// <summary>
		/// 추가버튼 클릭 이벤트
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		void barButtonAdd_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (ActAddClicked != null)
				ActAddClicked(sender, e);
		}
		public event DevExpress.XtraBars.ItemClickEventHandler ActAddClicked;

		#endregion

		#region User defined methods

		public void BestFitColumns()
        {
            gridLink.BestFitColumns();
		}

		public void SetToolbarVisible(bool visible)
		{
			this.barTools.Visible = visible;
		}

		public void SetEnable(bool bEnable = false, Color? backColor = null)
		{
			if (mShowButtons.Count == 0)
			{
				foreach (BarButtonItemLink item in barTools.ItemLinks)
				{
					BarButtonItem btn = item.Item as BarButtonItem;
					if (btn.Tag == null && btn.Visibility == BarItemVisibility.Always)
					{
						btn.Tag = true;
						mShowButtons.Add(btn, BarItemVisibility.Always);
					}
				}
			}

			foreach (KeyValuePair<BarButtonItem, BarItemVisibility> item in mShowButtons)
			{
				if (!bEnable)
				{
					item.Key.Visibility = BarItemVisibility.Never;
				}
				else
				{
					item.Key.Visibility = BarItemVisibility.Always;
				}
			}

			gridLink.MainView.OptionsBehavior.ReadOnly = !bEnable;
            gridLink.SetEnable(bEnable);
            barTools.Visible = bEnable;
		}

        public void Clear()
        {
            if (gridLink.DataSource != null && gridLink.DataTable is DataTable)
            {
                (gridLink.DataTable as DataTable).Rows.Clear();
                gridLink.MainView.RefreshData();
            }
        }

        #endregion

    }
}
