using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Scrolling;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System.Windows.Forms;

namespace GMINPOP.View.GridControls
{
    partial class GridEx
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GridEx));
			this.cboPageSize = new GMINPOP.View.Controls.ComboBoxEditEx();
			this.btnPageLast = new GMINPOP.View.Controls.ButtonEx();
			this.btnBlockNext = new GMINPOP.View.Controls.ButtonEx();
			this.btnPageNext = new GMINPOP.View.Controls.ButtonEx();
			this.cboPageNo = new GMINPOP.View.Controls.ComboBoxEditEx();
			this.btnPagePrev = new GMINPOP.View.Controls.ButtonEx();
			this.btnBlockPrev = new GMINPOP.View.Controls.ButtonEx();
			this.btnPageFirst = new GMINPOP.View.Controls.ButtonEx();
			this.grid = new DevExpress.XtraGrid.GridControl();
			this.view = new GridViewEx();
			this.pnlPager = new DevExpress.XtraEditors.PanelControl();
			this.pnlSeperator = new DevExpress.XtraEditors.PanelControl();
			((System.ComponentModel.ISupportInitialize)(this.cboPageSize.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.cboPageNo.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.view)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pnlPager)).BeginInit();
			this.pnlPager.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pnlSeperator)).BeginInit();
			this.SuspendLayout();
			// 
			// cboPageSize
			// 
			this.cboPageSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.cboPageSize.DisplayMember = null;
			this.cboPageSize.Location = new System.Drawing.Point(469, 8);
			this.cboPageSize.Name = "cboPageSize";
			this.cboPageSize.Properties.AllowFocused = false;
			this.cboPageSize.Properties.AllowMouseWheel = false;
			this.cboPageSize.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
			this.cboPageSize.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.cboPageSize.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
			this.cboPageSize.SelectedValue = null;
			this.cboPageSize.Size = new System.Drawing.Size(106, 20);
			this.cboPageSize.TabIndex = 5;
			this.cboPageSize.ValueMember = null;
			// 
			// btnPageLast
			// 
			this.btnPageLast.Image = ((System.Drawing.Image)(resources.GetObject("btnPageLast.Image")));
			this.btnPageLast.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.btnPageLast.Location = new System.Drawing.Point(358, 8);
			this.btnPageLast.Name = "btnPageLast";
			this.btnPageLast.Size = new System.Drawing.Size(36, 20);
			this.btnPageLast.TabIndex = 0;
			this.btnPageLast.TabStop = false;
			this.btnPageLast.Text = "Last";
			// 
			// btnBlockNext
			// 
			this.btnBlockNext.Image = ((System.Drawing.Image)(resources.GetObject("btnBlockNext.Image")));
			this.btnBlockNext.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.btnBlockNext.Location = new System.Drawing.Point(316, 8);
			this.btnBlockNext.Name = "btnBlockNext";
			this.btnBlockNext.Size = new System.Drawing.Size(36, 20);
			this.btnBlockNext.TabIndex = 0;
			this.btnBlockNext.TabStop = false;
			this.btnBlockNext.Text = "Block Next";
			// 
			// btnPageNext
			// 
			this.btnPageNext.Image = ((System.Drawing.Image)(resources.GetObject("btnPageNext.Image")));
			this.btnPageNext.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.btnPageNext.Location = new System.Drawing.Point(274, 8);
			this.btnPageNext.Name = "btnPageNext";
			this.btnPageNext.Size = new System.Drawing.Size(36, 20);
			this.btnPageNext.TabIndex = 0;
			this.btnPageNext.TabStop = false;
			this.btnPageNext.Text = "Next";
			// 
			// cboPageNo
			// 
			this.cboPageNo.DisplayMember = null;
			this.cboPageNo.Location = new System.Drawing.Point(131, 8);
			this.cboPageNo.Name = "cboPageNo";
			this.cboPageNo.Properties.AllowFocused = false;
			this.cboPageNo.Properties.AllowMouseWheel = false;
			this.cboPageNo.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
			this.cboPageNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.cboPageNo.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
			this.cboPageNo.SelectedValue = null;
			this.cboPageNo.Size = new System.Drawing.Size(137, 20);
			this.cboPageNo.TabIndex = 0;
			this.cboPageNo.TabStop = false;
			this.cboPageNo.ValueMember = null;
			// 
			// btnPagePrev
			// 
			this.btnPagePrev.Image = ((System.Drawing.Image)(resources.GetObject("btnPagePrev.Image")));
			this.btnPagePrev.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.btnPagePrev.Location = new System.Drawing.Point(89, 8);
			this.btnPagePrev.Name = "btnPagePrev";
			this.btnPagePrev.Size = new System.Drawing.Size(36, 20);
			this.btnPagePrev.TabIndex = 0;
			this.btnPagePrev.TabStop = false;
			this.btnPagePrev.Text = "Previous";
			// 
			// btnBlockPrev
			// 
			this.btnBlockPrev.Image = ((System.Drawing.Image)(resources.GetObject("btnBlockPrev.Image")));
			this.btnBlockPrev.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.btnBlockPrev.Location = new System.Drawing.Point(47, 8);
			this.btnBlockPrev.Name = "btnBlockPrev";
			this.btnBlockPrev.Size = new System.Drawing.Size(36, 20);
			this.btnBlockPrev.TabIndex = 0;
			this.btnBlockPrev.TabStop = false;
			this.btnBlockPrev.Text = "Block Previous";
			// 
			// btnPageFirst
			// 
			this.btnPageFirst.Image = ((System.Drawing.Image)(resources.GetObject("btnPageFirst.Image")));
			this.btnPageFirst.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
			this.btnPageFirst.Location = new System.Drawing.Point(5, 8);
			this.btnPageFirst.Name = "btnPageFirst";
			this.btnPageFirst.Size = new System.Drawing.Size(36, 20);
			this.btnPageFirst.TabIndex = 0;
			this.btnPageFirst.TabStop = false;
			this.btnPageFirst.Text = "First";
			// 
			// grid
			// 
			this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
			this.grid.Location = new System.Drawing.Point(0, 0);
			this.grid.MainView = this.view;
			this.grid.Margin = new System.Windows.Forms.Padding(0);
			this.grid.Name = "grid";
			this.grid.Size = new System.Drawing.Size(581, 302);
			this.grid.TabIndex = 4;
			this.grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.view});
			// 
			// view
			// 
			this.view.GridControl = this.grid;
			this.view.Name = "view";
			// 
			// pnlPager
			// 
			this.pnlPager.Controls.Add(this.btnPageFirst);
			this.pnlPager.Controls.Add(this.btnBlockPrev);
			this.pnlPager.Controls.Add(this.btnPagePrev);
			this.pnlPager.Controls.Add(this.cboPageNo);
			this.pnlPager.Controls.Add(this.cboPageSize);
			this.pnlPager.Controls.Add(this.btnPageNext);
			this.pnlPager.Controls.Add(this.btnPageLast);
			this.pnlPager.Controls.Add(this.btnBlockNext);
			this.pnlPager.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlPager.Location = new System.Drawing.Point(0, 304);
			this.pnlPager.Margin = new System.Windows.Forms.Padding(0);
			this.pnlPager.Name = "pnlPager";
			this.pnlPager.Size = new System.Drawing.Size(581, 35);
			this.pnlPager.TabIndex = 5;
			// 
			// pnlSeperator
			// 
			this.pnlSeperator.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.pnlSeperator.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlSeperator.Location = new System.Drawing.Point(0, 302);
			this.pnlSeperator.Margin = new System.Windows.Forms.Padding(0);
			this.pnlSeperator.Name = "pnlSeperator";
			this.pnlSeperator.Size = new System.Drawing.Size(581, 2);
			this.pnlSeperator.TabIndex = 6;
			// 
			// GridEx
			// 
			this.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.Appearance.Options.UseBackColor = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.grid);
			this.Controls.Add(this.pnlSeperator);
			this.Controls.Add(this.pnlPager);
			this.Name = "GridEx";
			this.Size = new System.Drawing.Size(581, 339);
			((System.ComponentModel.ISupportInitialize)(this.cboPageSize.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.cboPageNo.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.view)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pnlPager)).EndInit();
			this.pnlPager.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pnlSeperator)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

		private DevExpress.XtraGrid.GridControl grid;
		private DevExpress.XtraGrid.Views.Grid.GridView view;
        private Controls.ButtonEx btnPageLast;
        private Controls.ButtonEx btnBlockNext;
        private Controls.ButtonEx btnPageNext;
        private Controls.ComboBoxEditEx cboPageNo;
        private Controls.ButtonEx btnPagePrev;
        private Controls.ButtonEx btnBlockPrev;
		private Controls.ButtonEx btnPageFirst;
		private Controls.ComboBoxEditEx cboPageSize;
		private DevExpress.XtraEditors.PanelControl pnlPager;
		private DevExpress.XtraEditors.PanelControl pnlSeperator;
    }

    public class GridViewEx : GridView
    {
        public GridViewEx() : base() { }
        public GridViewEx(GridControl grid) : base(grid) { }

        protected override ScrollInfo CreateScrollInfo()
        {
            return new ScrollInfoEx(this);
        }
    }

    public class ScrollInfoEx : ScrollInfo
    {
        public ScrollInfoEx(BaseView view) : base(view) { }

        public override int VScrollSize
        {
            get { return SystemInformation.VerticalScrollBarWidth * 2; }
        }

        protected override int HScrollHeight
        {
            get { return SystemInformation.HorizontalScrollBarHeight * 2; }
        }


    }

}
