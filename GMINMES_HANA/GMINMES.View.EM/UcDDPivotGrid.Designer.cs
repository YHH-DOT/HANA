namespace GMINMES.View.EM
{
    partial class UcDDPivotGrid
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.layoutControlEx1 = new GMINMES.View.Controls.LayoutControlEx();
            this.Grid00 = new GMINMES.View.Controls.PivotGridEx();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).BeginInit();
            this.layoutControlEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Grid00)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControlEx1
            // 
            this.layoutControlEx1.AllowCustomization = false;
            this.layoutControlEx1.Controls.Add(this.Grid00);
            this.layoutControlEx1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlEx1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlEx1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.layoutControlEx1.Name = "layoutControlEx1";
            this.layoutControlEx1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2596, 362, 441, 604);
            this.layoutControlEx1.Root = this.layoutControlGroup1;
            this.layoutControlEx1.Size = new System.Drawing.Size(1422, 318);
            this.layoutControlEx1.TabIndex = 39;
            this.layoutControlEx1.Text = "layoutControlEx1";
            // 
            // Grid00
            // 
            this.Grid00.Location = new System.Drawing.Point(12, 12);
            this.Grid00.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Grid00.Name = "Grid00";
            this.Grid00.Size = new System.Drawing.Size(1398, 294);
            this.Grid00.TabIndex = 39;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(1422, 318);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.Grid00;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1402, 298);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // UcDDPivotGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControlEx1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UcDDPivotGrid";
            this.Size = new System.Drawing.Size(1422, 318);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).EndInit();
            this.layoutControlEx1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Grid00)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Controls.LayoutControlEx layoutControlEx1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        public Controls.PivotGridEx Grid00;
    }
}
