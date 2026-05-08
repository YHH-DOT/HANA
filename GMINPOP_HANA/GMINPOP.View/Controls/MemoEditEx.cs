using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using System.Drawing;
using System.Runtime.InteropServices;

namespace GMINPOP.View.Controls
{
	[ToolboxItem(true)]
    public partial class MemoEditEx : MemoEdit
    {
		public bool mIsEnable = true;
		private const int EM_SETTABSTOPS = 0x00CB;

		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr SendMessage(IntPtr h, int msg, int wParam, int[] lParam);

        public MemoEditEx()
        {
            InitializeComponent();
        }

		//public MemoEditEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//}

        public void Clear()
        {
            this.Text = String.Empty;
        }

        public void Init()
        {
            this.Text = String.Empty;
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

		public void SetTabWidth(int tabWidth)
		{
			using (Graphics graphics = this.CreateGraphics())
			{
				var charWidth = (int)graphics.MeasureString("M", this.Font).Width;
				SendMessage(this.Handle, EM_SETTABSTOPS, 1, new int[] { tabWidth * charWidth });
			}
		}

		public void SetEnable(bool bEnable = false, Color? backColor = null)
		{
			mIsEnable = bEnable;
			Properties.AllowFocused = bEnable;
			Properties.ReadOnly = !bEnable;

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
