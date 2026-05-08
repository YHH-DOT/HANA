using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using System.Drawing;
using DevExpress.Utils;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
    public partial class TextEditEx : TextEdit
    {
		public bool mIsEnable = true;

        public bool text { get; set; }

        public TextEditEx()
        {
            InitializeComponent();
            this.EnterMoveNextControl = true;
        }

		//public TextEditEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//}

        public void Clear()
        {
			this.EditValue = null;
        }

        public void Init()
        {
			this.EditValue = null;
        }

        public void SetFormat(string formatString)
        {
            this.Properties.DisplayFormat.FormatType = FormatType.Custom;
            this.Properties.DisplayFormat.FormatString = formatString;

            this.Properties.EditFormat.FormatType = FormatType.Custom;
            this.Properties.EditFormat.FormatString = formatString;
            this.Properties.Mask.UseMaskAsDisplayFormat = true;

            this.Properties.Mask.EditMask = formatString;
            this.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Simple;
            this.Properties.Mask.SaveLiteral = false;
        }
        public void SetFormat2(string formatString)
        {
            this.Properties.DisplayFormat.FormatType = FormatType.Custom;
            this.Properties.DisplayFormat.FormatString = formatString;

            this.Properties.EditFormat.FormatType = FormatType.Custom;
            this.Properties.EditFormat.FormatString = formatString;
            this.Properties.Mask.UseMaskAsDisplayFormat = true;

            this.Properties.Mask.EditMask = formatString;
            this.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.Properties.Mask.SaveLiteral = false;
        }
        public void SetEnable(bool bEnable = false, Color? backColor = null)
		{
			mIsEnable = bEnable;
			Properties.AllowFocused = bEnable;
			Properties.ReadOnly = !bEnable;
			//Enabled = bEnable;

			if (backColor != null)
			{
				Properties.Appearance.Options.UseBackColor = true;
				Properties.Appearance.BackColor = (Color)backColor;
			}

			if (bEnable == false)
			{
				Properties.Appearance.Options.UseBackColor = false;
				Properties.Appearance.Options.UseForeColor = false;
			}

			//else
			//{
			//	Properties.Appearance.Options.UseBackColor = !bEnable;
			//	Properties.Appearance.Options.UseForeColor = !bEnable;

			//	if (!bEnable)
			//	{
			//		Properties.Appearance.BackColor = SkinLib.DisableBackColor();
			//		Properties.Appearance.ForeColor = SkinLib.DisableForeColor();
			//	}
			//}
		}

		public void SetForeColor(Color color)
		{
			Properties.Appearance.Options.UseForeColor = true;
			Properties.Appearance.ForeColor = color;
		}
		//public void SetBackColor(Color color)
		//{
		//	Properties.Appearance.Options.UseBackColor = true;
		//	Properties.Appearance.BackColor = color;
		//}	 

		protected override void OnEnter(EventArgs e)
		{
			if (!this.Properties.ReadOnly && this.Enabled)
				this.BackColor = SkinLib.HighlightBackColor();
			base.OnEnter(e);
		}
		protected override void OnLeave(EventArgs e)
		{
			if (!this.Properties.ReadOnly && this.Enabled)
				this.BackColor = SkinLib.BackColor();
			base.OnLeave(e);
		}
    }
}
