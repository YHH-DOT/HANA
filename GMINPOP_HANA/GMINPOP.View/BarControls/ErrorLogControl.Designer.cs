namespace GMINPOP.View.BarControls
{
    partial class ErrorLogControl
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
            this.components = new System.ComponentModel.Container();
            this.lc = new DevExpress.XtraLayout.LayoutControl();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.chkTimer = new GMINPOP.View.Controls.CheckEditEx();
            this.btnSend = new GMINPOP.View.Controls.ButtonEx();
            this.btnRefresh = new GMINPOP.View.Controls.ButtonEx();
            this.gridEx = new GMINPOP.View.GridControls.GridEx();
            this.datFindDate = new GMINPOP.View.Controls.DateEditEx();
            this.lcFindDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemGridEx = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTimer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datFindDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datFindDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcFindDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGridEx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.chkTimer);
            this.lc.Controls.Add(this.btnSend);
            this.lc.Controls.Add(this.btnRefresh);
            this.lc.Controls.Add(this.gridEx);
            this.lc.Controls.Add(this.datFindDate);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 0);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(824, 292, 250, 350);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(772, 521);
            this.lc.TabIndex = 0;
            this.lc.Text = "layoutControl1";
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcFindDate,
            this.lcItemGridEx,
            this.emptySpaceItem1,
            this.simpleSeparator1,
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcGroupBase.Size = new System.Drawing.Size(772, 521);
            this.lcGroupBase.Text = "Root";
            this.lcGroupBase.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem1.Location = new System.Drawing.Point(161, 0);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(346, 26);
            this.emptySpaceItem1.Text = "emptySpaceItem1";
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 26);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(685, 2);
            this.simpleSeparator1.Text = "simpleSeparator1";
            // 
            // chkTimer
            // 
            this.chkTimer.Location = new System.Drawing.Point(511, 4);
            this.chkTimer.Name = "chkTimer";
            this.chkTimer.Properties.Caption = "타이머 종료";
            this.chkTimer.Size = new System.Drawing.Size(93, 19);
            this.chkTimer.StyleController = this.lc;
            this.chkTimer.TabIndex = 7;
            this.chkTimer.TabStop = false;
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(689, 4);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(79, 22);
            this.btnSend.StyleController = this.lc;
            this.btnSend.TabIndex = 6;
            this.btnSend.TabStop = false;
            this.btnSend.Text = "서버전송";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(608, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(77, 22);
            this.btnRefresh.StyleController = this.lc;
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "Refresh";
            // 
            // gridEx
            // 
            this.gridEx.ColumnAutoWidth = false;
            this.gridEx.DataSource = null;
            this.gridEx.Editable = false;
            this.gridEx.EnableAppearanceEvenRow = true;
            this.gridEx.EnableAppearanceFocusedCell = false;
            this.gridEx.EnableAppearanceFocusedRow = false;
            this.gridEx.EnableAppearanceOddRow = true;
            this.gridEx.FocusedColumn = null;
            this.gridEx.FocusedRowHandle = -2147483648;
            this.gridEx.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridEx.Landscape = false;
            this.gridEx.LayoutFileName = "";
            this.gridEx.Location = new System.Drawing.Point(4, 32);
            this.gridEx.MultiSelect = false;
            this.gridEx.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.gridEx.Name = "gridEx";
            this.gridEx.OperCompress = true;
            this.gridEx.PageFooterCenter = "";
            this.gridEx.PageFooterLeft = "";
            this.gridEx.PageFooterRight = "";
            this.gridEx.PageHeaderCenter = "";
            this.gridEx.PageHeaderLeft = "";
            this.gridEx.PageHeaderRight = "";
            this.gridEx.PrintFooter = "";
            this.gridEx.PrintHeader = "";
            this.gridEx.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.gridEx.ReadOnly = true;
            this.gridEx.ShowDetailButtons = false;
            this.gridEx.ShowFooter = false;
            this.gridEx.ShowGroupPanel = false;
            this.gridEx.ShowPaging = false;
            this.gridEx.Size = new System.Drawing.Size(764, 485);
            this.gridEx.TabIndex = 5;
            // 
            // datFindDate
            // 
            this.datFindDate.EditValue = null;
            this.datFindDate.Location = new System.Drawing.Point(41, 4);
            this.datFindDate.Name = "datFindDate";
            this.datFindDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datFindDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datFindDate.Properties.CalendarTimeProperties.CloseUpKey = new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F4);
            this.datFindDate.Properties.CalendarTimeProperties.PopupBorderStyle = DevExpress.XtraEditors.Controls.PopupBorderStyles.Default;
            this.datFindDate.Size = new System.Drawing.Size(120, 20);
            this.datFindDate.StyleController = this.lc;
            this.datFindDate.TabIndex = 4;
            // 
            // lcFindDate
            // 
            this.lcFindDate.Control = this.datFindDate;
            this.lcFindDate.CustomizationFormText = "Date: ";
            this.lcFindDate.Location = new System.Drawing.Point(0, 0);
            this.lcFindDate.Name = "lcFindDate";
            this.lcFindDate.Size = new System.Drawing.Size(161, 26);
            this.lcFindDate.Text = "Date: ";
            this.lcFindDate.TextSize = new System.Drawing.Size(34, 14);
            // 
            // lcItemGridEx
            // 
            this.lcItemGridEx.Control = this.gridEx;
            this.lcItemGridEx.CustomizationFormText = "lcItemGridEx";
            this.lcItemGridEx.Location = new System.Drawing.Point(0, 28);
            this.lcItemGridEx.Name = "lcItemGridEx";
            this.lcItemGridEx.Size = new System.Drawing.Size(768, 489);
            this.lcItemGridEx.Text = "lcItemGridEx";
            this.lcItemGridEx.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemGridEx.TextToControlDistance = 0;
            this.lcItemGridEx.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.btnRefresh;
            this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem1.Location = new System.Drawing.Point(604, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(81, 26);
            this.layoutControlItem1.Text = "layoutControlItem1";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextToControlDistance = 0;
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.btnSend;
            this.layoutControlItem2.CustomizationFormText = "layoutControlItem2";
            this.layoutControlItem2.Location = new System.Drawing.Point(685, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(83, 28);
            this.layoutControlItem2.Text = "layoutControlItem2";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextToControlDistance = 0;
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.chkTimer;
            this.layoutControlItem3.CustomizationFormText = "layoutControlItem3";
            this.layoutControlItem3.Location = new System.Drawing.Point(507, 0);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(97, 26);
            this.layoutControlItem3.Text = "layoutControlItem3";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextToControlDistance = 0;
            this.layoutControlItem3.TextVisible = false;
            // 
            // ErrorLogControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lc);
            this.Name = "ErrorLogControl";
            this.Size = new System.Drawing.Size(772, 521);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTimer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datFindDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datFindDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcFindDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGridEx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private Controls.DateEditEx datFindDate;
        private DevExpress.XtraLayout.LayoutControlItem lcFindDate;
        private GridControls.GridEx gridEx;
        private DevExpress.XtraLayout.LayoutControlItem lcItemGridEx;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
        private Controls.ButtonEx btnRefresh;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private Controls.ButtonEx btnSend;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private Controls.CheckEditEx chkTimer;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
    }
}
