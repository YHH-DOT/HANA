using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using System.Drawing;
using GMINMES.View.Handler;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
    public partial class CheckEditEx : CheckEdit
    {
		public bool mIsEnable = true;

        [Browsable(true)]
        public string YText { get; set; }
        [Browsable(true)]
        public string NText { get; set; }
        public CheckEditEx()
        {
            InitializeComponent();
            this.EnterMoveNextControl = true;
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

        protected override void OnEditValueChanged()
        {
            if (this.EditValue == null)
            {
                this.EditValue = "N";
            }

            switch (this.EditValue.ToString())
            {
                case "Y":
                    if (YText != null && !string.IsNullOrEmpty(YText))
                    {
                        this.Text = YText; 
                    }
                    break;
                case "N":
                    if (NText != null && !string.IsNullOrEmpty(NText))
                    {
                        this.Text = NText; 
                    }
                    break;
                default:
                    break;
            }

            base.OnEditValueChanged();
        }
    }
}
