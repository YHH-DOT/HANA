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
using DevExpress.Skins;
using DevExpress.LookAndFeel;

namespace GMINPOP.View.Controls
{
	[ToolboxItem(true)]
    public partial class TextEditEx : TextEdit
    {
		public bool mIsEnable = true;

        public enum viewType
        {
            None,

            CntButton,

        }


        viewType mViewType;
        public viewType ViewType
        {
            get { return mViewType; }
            set
            {

                mViewType = value;

                Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);

                switch (mViewType)
                {
                    case viewType.None:
                        this.ForeColor = currentSkin.TranslateColor(SystemColors.ControlText);
                        this.Font = new Font(AppearanceObject.DefaultFont, FontStyle.Regular);
                        break;
                    case viewType.CntButton:
                        DevExpress.Skins.SkinElement element;
                        string elementName;
                        elementName = DevExpress.Skins.CommonSkins.SkinHighlightedItem;
                        element = currentSkin[elementName];
                        Color skinBorderColor = element.Border.All;
                        this.ForeColor = skinBorderColor;
                        //this.ForeColor = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ActiveCaptionText);
                        this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size + 4f, FontStyle.Bold);
                        this.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat;
                        break;
                    default:
                        break;
                }

            }
        }

        public TextEditEx()
        {
            InitializeComponent();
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
            this.Properties.EditFormat.FormatType = FormatType.Numeric;
            this.Properties.EditFormat.FormatString = formatString;
            this.Properties.Mask.UseMaskAsDisplayFormat = true;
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
