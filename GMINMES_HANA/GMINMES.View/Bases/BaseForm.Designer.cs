namespace GMINMES.View.Bases
{
    partial class BaseForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BaseForm));
            this.barManager = new DevExpress.XtraBars.BarManager();
            this.barTools = new DevExpress.XtraBars.Bar();
            this.barButtonRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonNew = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonCopy = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonDelete = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonValidate = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonSave = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonSaveAndNew = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonSaveAndClose = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonCancel = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonConfirm = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonPrevious = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonNext = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonDownload = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonExport = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonPreview = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonPrint = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonClose = new DevExpress.XtraBars.BarButtonItem();
            this.barStatusBar = new DevExpress.XtraBars.Bar();
            this.barStatusBarMessage = new DevExpress.XtraBars.BarStaticItem();
            this.barStatusBarRecords = new DevExpress.XtraBars.BarStaticItem();
            this.barStatusBarEditMode = new DevExpress.XtraBars.BarStaticItem();
            this.barStaticFormId = new DevExpress.XtraBars.BarStaticItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).BeginInit();
            this.SuspendLayout();
            // 
            // barManager
            // 
            this.barManager.AllowCustomization = false;
            this.barManager.AllowMoveBarOnToolbar = false;
            this.barManager.AllowQuickCustomization = false;
            this.barManager.AllowShowToolbarsPopup = false;
            this.barManager.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.barTools,
            this.barStatusBar});
            this.barManager.DockControls.Add(this.barDockControlTop);
            this.barManager.DockControls.Add(this.barDockControlBottom);
            this.barManager.DockControls.Add(this.barDockControlLeft);
            this.barManager.DockControls.Add(this.barDockControlRight);
            this.barManager.Form = this;
            this.barManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barStatusBarMessage,
            this.barStatusBarEditMode,
            this.barButtonNew,
            this.barButtonCopy,
            this.barButtonSave,
            this.barButtonSaveAndClose,
            this.barButtonSaveAndNew,
            this.barButtonCancel,
            this.barButtonDelete,
            this.barButtonConfirm,
            this.barButtonRefresh,
            this.barButtonPrevious,
            this.barButtonNext,
            this.barButtonDownload,
            this.barButtonExport,
            this.barButtonPreview,
            this.barButtonPrint,
            this.barButtonClose,
            this.barButtonValidate,
            this.barStatusBarRecords,
            this.barStaticFormId});
            this.barManager.MaxItemId = 22;
            this.barManager.StatusBar = this.barStatusBar;
            // 
            // barTools
            // 
            this.barTools.BarAppearance.Disabled.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barTools.BarAppearance.Disabled.Options.UseFont = true;
            this.barTools.BarAppearance.Hovered.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barTools.BarAppearance.Hovered.Options.UseFont = true;
            this.barTools.BarAppearance.Normal.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barTools.BarAppearance.Normal.Options.UseFont = true;
            this.barTools.BarAppearance.Pressed.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.barTools.BarAppearance.Pressed.Options.UseFont = true;
            this.barTools.BarName = "Tools";
            this.barTools.DockCol = 0;
            this.barTools.DockRow = 0;
            this.barTools.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.barTools.FloatLocation = new System.Drawing.Point(365, 145);
            this.barTools.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonRefresh, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonNew, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonCopy, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonDelete, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonValidate, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonSave, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonSaveAndNew),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonSaveAndClose),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonCancel, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonConfirm, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonPrevious, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonNext, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonDownload, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonExport, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonPreview, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonPrint),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonClose, true)});
            this.barTools.OptionsBar.AllowQuickCustomization = false;
            this.barTools.OptionsBar.DrawDragBorder = false;
            this.barTools.OptionsBar.UseWholeRow = true;
            this.barTools.Text = "Tools";
            // 
            // barButtonRefresh
            // 
            this.barButtonRefresh.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonRefresh.Caption = "조회[F2]";
            this.barButtonRefresh.Id = 8;
            this.barButtonRefresh.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonRefresh.ImageOptions.Image")));
            this.barButtonRefresh.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonRefresh.ImageOptions.LargeImage")));
            this.barButtonRefresh.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F2);
            this.barButtonRefresh.Name = "barButtonRefresh";
            this.barButtonRefresh.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonNew
            // 
            this.barButtonNew.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonNew.Caption = "추가[F3]";
            this.barButtonNew.Id = 2;
            this.barButtonNew.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonNew.ImageOptions.Image")));
            this.barButtonNew.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonNew.ImageOptions.LargeImage")));
            this.barButtonNew.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F3);
            this.barButtonNew.Name = "barButtonNew";
            this.barButtonNew.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonCopy
            // 
            this.barButtonCopy.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonCopy.Caption = "복사[F4]";
            this.barButtonCopy.Id = 19;
            this.barButtonCopy.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonCopy.ImageOptions.Image")));
            this.barButtonCopy.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonCopy.ImageOptions.LargeImage")));
            this.barButtonCopy.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F4);
            this.barButtonCopy.Name = "barButtonCopy";
            this.barButtonCopy.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonDelete
            // 
            this.barButtonDelete.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonDelete.Caption = "삭제[F6]";
            this.barButtonDelete.Id = 7;
            this.barButtonDelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonDelete.ImageOptions.Image")));
            this.barButtonDelete.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonDelete.ImageOptions.LargeImage")));
            this.barButtonDelete.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F6);
            this.barButtonDelete.Name = "barButtonDelete";
            this.barButtonDelete.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonValidate
            // 
            this.barButtonValidate.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonValidate.Caption = "오류검사";
            this.barButtonValidate.Id = 17;
            this.barButtonValidate.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonValidate.ImageOptions.Image")));
            this.barButtonValidate.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonValidate.ImageOptions.LargeImage")));
            this.barButtonValidate.Name = "barButtonValidate";
            this.barButtonValidate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonSave
            // 
            this.barButtonSave.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonSave.Caption = "저장[F7]";
            this.barButtonSave.Id = 3;
            this.barButtonSave.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonSave.ImageOptions.Image")));
            this.barButtonSave.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonSave.ImageOptions.LargeImage")));
            this.barButtonSave.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F7);
            this.barButtonSave.Name = "barButtonSave";
            this.barButtonSave.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonSaveAndNew
            // 
            this.barButtonSaveAndNew.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonSaveAndNew.Caption = "저장후 신규추가[Alt+F7]";
            this.barButtonSaveAndNew.Id = 5;
            this.barButtonSaveAndNew.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonSaveAndNew.ImageOptions.Image")));
            this.barButtonSaveAndNew.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonSaveAndNew.ImageOptions.LargeImage")));
            this.barButtonSaveAndNew.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F7));
            this.barButtonSaveAndNew.Name = "barButtonSaveAndNew";
            // 
            // barButtonSaveAndClose
            // 
            this.barButtonSaveAndClose.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonSaveAndClose.Caption = "저장후 닫기[Ctrl+F7]";
            this.barButtonSaveAndClose.Id = 4;
            this.barButtonSaveAndClose.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonSaveAndClose.ImageOptions.Image")));
            this.barButtonSaveAndClose.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonSaveAndClose.ImageOptions.LargeImage")));
            this.barButtonSaveAndClose.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F7));
            this.barButtonSaveAndClose.Name = "barButtonSaveAndClose";
            // 
            // barButtonCancel
            // 
            this.barButtonCancel.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonCancel.Caption = "취소[F8]";
            this.barButtonCancel.Id = 6;
            this.barButtonCancel.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonCancel.ImageOptions.Image")));
            this.barButtonCancel.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonCancel.ImageOptions.LargeImage")));
            this.barButtonCancel.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F8);
            this.barButtonCancel.Name = "barButtonCancel";
            this.barButtonCancel.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonConfirm
            // 
            this.barButtonConfirm.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonConfirm.Caption = "확정";
            this.barButtonConfirm.Id = 16;
            this.barButtonConfirm.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonConfirm.ImageOptions.Image")));
            this.barButtonConfirm.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonConfirm.ImageOptions.LargeImage")));
            this.barButtonConfirm.Name = "barButtonConfirm";
            this.barButtonConfirm.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonPrevious
            // 
            this.barButtonPrevious.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonPrevious.Caption = "이전";
            this.barButtonPrevious.Id = 9;
            this.barButtonPrevious.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonPrevious.ImageOptions.Image")));
            this.barButtonPrevious.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonPrevious.ImageOptions.LargeImage")));
            this.barButtonPrevious.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.Up));
            this.barButtonPrevious.Name = "barButtonPrevious";
            this.barButtonPrevious.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonNext
            // 
            this.barButtonNext.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonNext.Caption = "다음";
            this.barButtonNext.Id = 10;
            this.barButtonNext.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonNext.ImageOptions.Image")));
            this.barButtonNext.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonNext.ImageOptions.LargeImage")));
            this.barButtonNext.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.Down));
            this.barButtonNext.Name = "barButtonNext";
            this.barButtonNext.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonDownload
            // 
            this.barButtonDownload.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonDownload.Caption = "다운로드";
            this.barButtonDownload.Id = 11;
            this.barButtonDownload.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonDownload.ImageOptions.Image")));
            this.barButtonDownload.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonDownload.ImageOptions.LargeImage")));
            this.barButtonDownload.Name = "barButtonDownload";
            this.barButtonDownload.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonExport
            // 
            this.barButtonExport.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonExport.Caption = "엑셀[F9]";
            this.barButtonExport.Id = 12;
            this.barButtonExport.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonExport.ImageOptions.Image")));
            this.barButtonExport.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonExport.ImageOptions.LargeImage")));
            this.barButtonExport.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F9);
            this.barButtonExport.Name = "barButtonExport";
            this.barButtonExport.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonPreview
            // 
            this.barButtonPreview.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonPreview.Caption = "미리보기[F10]";
            this.barButtonPreview.Id = 13;
            this.barButtonPreview.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonPreview.ImageOptions.Image")));
            this.barButtonPreview.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonPreview.ImageOptions.LargeImage")));
            this.barButtonPreview.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F10);
            this.barButtonPreview.Name = "barButtonPreview";
            this.barButtonPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonPrint
            // 
            this.barButtonPrint.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonPrint.Caption = "인쇄[F11]";
            this.barButtonPrint.Id = 14;
            this.barButtonPrint.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonPrint.ImageOptions.Image")));
            this.barButtonPrint.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonPrint.ImageOptions.LargeImage")));
            this.barButtonPrint.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F11);
            this.barButtonPrint.Name = "barButtonPrint";
            this.barButtonPrint.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonClose
            // 
            this.barButtonClose.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barButtonClose.Caption = "종료[F12]";
            this.barButtonClose.Id = 15;
            this.barButtonClose.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonClose.ImageOptions.Image")));
            this.barButtonClose.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonClose.ImageOptions.LargeImage")));
            this.barButtonClose.ItemShortcut = new DevExpress.XtraBars.BarShortcut(System.Windows.Forms.Keys.F12);
            this.barButtonClose.Name = "barButtonClose";
            this.barButtonClose.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barStatusBar
            // 
            this.barStatusBar.BarName = "Status bar";
            this.barStatusBar.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            this.barStatusBar.DockCol = 0;
            this.barStatusBar.DockRow = 0;
            this.barStatusBar.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            this.barStatusBar.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barStatusBarMessage),
            new DevExpress.XtraBars.LinkPersistInfo(this.barStatusBarRecords),
            new DevExpress.XtraBars.LinkPersistInfo(this.barStatusBarEditMode),
            new DevExpress.XtraBars.LinkPersistInfo(this.barStaticFormId)});
            this.barStatusBar.OptionsBar.AllowQuickCustomization = false;
            this.barStatusBar.OptionsBar.DrawDragBorder = false;
            this.barStatusBar.OptionsBar.UseWholeRow = true;
            this.barStatusBar.Text = "Status bar";
            // 
            // barStatusBarMessage
            // 
            this.barStatusBarMessage.AutoSize = DevExpress.XtraBars.BarStaticItemSize.Spring;
            this.barStatusBarMessage.Caption = "[Message]";
            this.barStatusBarMessage.Id = 0;
            this.barStatusBarMessage.Name = "barStatusBarMessage";
            this.barStatusBarMessage.Size = new System.Drawing.Size(32, 0);
            this.barStatusBarMessage.Width = 32;
            // 
            // barStatusBarRecords
            // 
            this.barStatusBarRecords.Caption = "[Records]";
            this.barStatusBarRecords.Id = 18;
            this.barStatusBarRecords.Name = "barStatusBarRecords";
            // 
            // barStatusBarEditMode
            // 
            this.barStatusBarEditMode.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.barStatusBarEditMode.Caption = "[Edit Mode]";
            this.barStatusBarEditMode.Id = 1;
            this.barStatusBarEditMode.Name = "barStatusBarEditMode";
            // 
            // barStaticFormId
            // 
            this.barStaticFormId.Caption = "[Form ID]";
            this.barStaticFormId.Id = 21;
            this.barStaticFormId.Name = "barStaticFormId";
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager;
            this.barDockControlTop.Size = new System.Drawing.Size(1370, 47);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 517);
            this.barDockControlBottom.Manager = this.barManager;
            this.barDockControlBottom.Size = new System.Drawing.Size(1370, 25);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 47);
            this.barDockControlLeft.Manager = this.barManager;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 470);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1370, 47);
            this.barDockControlRight.Manager = this.barManager;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 470);
            // 
            // BaseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 542);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "BaseForm";
            this.Text = "BaseForm";
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.BarManager barManager;
        private DevExpress.XtraBars.Bar barTools;
        private DevExpress.XtraBars.Bar barStatusBar;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarStaticItem barStatusBarMessage;
        private DevExpress.XtraBars.BarStaticItem barStatusBarEditMode;
        private DevExpress.XtraBars.BarButtonItem barButtonNew;
        private DevExpress.XtraBars.BarButtonItem barButtonSaveAndClose;
        private DevExpress.XtraBars.BarButtonItem barButtonSaveAndNew;
        private DevExpress.XtraBars.BarButtonItem barButtonCancel;
        private DevExpress.XtraBars.BarButtonItem barButtonDelete;
        private DevExpress.XtraBars.BarButtonItem barButtonRefresh;
        private DevExpress.XtraBars.BarButtonItem barButtonPrevious;
        private DevExpress.XtraBars.BarButtonItem barButtonNext;
        private DevExpress.XtraBars.BarButtonItem barButtonDownload;
        private DevExpress.XtraBars.BarButtonItem barButtonExport;
        private DevExpress.XtraBars.BarButtonItem barButtonPreview;
        private DevExpress.XtraBars.BarButtonItem barButtonPrint;
        private DevExpress.XtraBars.BarButtonItem barButtonClose;
        private DevExpress.XtraBars.BarButtonItem barButtonConfirm;
        private DevExpress.XtraBars.BarButtonItem barButtonValidate;
        private DevExpress.XtraBars.BarStaticItem barStatusBarRecords;
		private DevExpress.XtraBars.BarButtonItem barButtonCopy;
		private DevExpress.XtraBars.BarStaticItem barStaticFormId;
        private DevExpress.XtraBars.BarButtonItem barButtonSave;
    }
}