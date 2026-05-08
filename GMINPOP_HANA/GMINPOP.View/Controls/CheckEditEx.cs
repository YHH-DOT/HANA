using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using System.Drawing;

namespace GMINPOP.View.Controls
{
	[ToolboxItem(true)]
    public partial class CheckEditEx : CheckEdit
    {
		public bool mIsEnable = true;
        public CheckEditEx()
        {
            InitializeComponent();
			Init();
        }

		//public CheckEditEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//	Init();
		//}

		protected override void OnCreateControl()
		{
			base.OnCreateControl();
			if (this.DesignMode)
				Init();
		}

		public void Init()
		{
			this.Properties.AutoWidth = true;
			this.Properties.ValueChecked = "Y";
			this.Properties.ValueUnchecked = "N";
			this.EditValue = "N";
			this.Checked = false;
		}

		public void Clear()
		{
			this.CheckState = System.Windows.Forms.CheckState.Indeterminate;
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
		}
    }
}
