
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Drawing;

using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
    public partial class ButtonEditEx : ButtonEdit
    {
		public bool mIsEnable = true;
		public object mDataValue = null;

		public delegate void DataDeletedEventHandler();
		public event DataDeletedEventHandler DataDeleted = null;

        public ButtonEditEx()
        {
            InitializeComponent();
            this.EnterMoveNextControl = true;

            this.KeyDown += ButtonEditEx_KeyDown;
			this.EditValueChanged += ButtonEditEx_EditValueChanged;
        }

		void ButtonEditEx_EditValueChanged(object sender, EventArgs e)
		{
			if (this.EditValue == null || String.IsNullOrEmpty(this.EditValue.ToString()))
				this.mDataValue = null;
		}

		void ButtonEditEx_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
		{
			if (e.KeyCode == System.Windows.Forms.Keys.Delete)
			{
				this.EditValue = null;
				this.mDataValue = null;
				if (DataDeleted != null)
					DataDeleted();
			}
		}

		//public ButtonEditEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//}

		public object DataValue
		{
			get { return this.mDataValue; }
			set { this.mDataValue = value; }
		}

		public void Clear()
		{
			this.EditValue = null;
		}

		public void SetEnable(bool bEnable = false, Color? backColor=null)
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

			if (Properties.Buttons.Count > 0)
			{
				foreach (EditorButton btn in Properties.Buttons)
				{
					btn.Visible = bEnable;
				}
			}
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
