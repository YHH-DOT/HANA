using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Drawing;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
    public partial class SpinEditEx : SpinEdit
    {
		public bool mIsEnable = true;
        public SpinEditEx()
        {
            InitializeComponent();
            this.EnterMoveNextControl = true;
        }

		public void SetFormat(string formatString)
		{
			this.Properties.DisplayFormat.FormatType = FormatType.Numeric;
			this.Properties.DisplayFormat.FormatString = formatString;
			this.Properties.EditFormat.FormatType = FormatType.Numeric;
			this.Properties.EditFormat.FormatString = formatString;
			this.Properties.EditMask = formatString;
		}
        public bool mIsShowKeypad { get; set; } = true;
        public enum viewType
        {
            None,

            CntButton,

        }

        public void Clear()
		{
			this.EditValue = 0;
		}

		public int ValueInt
		{
			get
			{
				if (this.EditValue == null)
					return 0;
				else
					return Convert.ToInt32(this.EditValue);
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

			if (Properties.Buttons.Count > 0)
			{
				foreach (EditorButton btn in Properties.Buttons)
				{
					btn.Visible = bEnable;
				}
			}
		}

		public void SetForeColor(Color color)
		{
			Properties.Appearance.Options.UseForeColor = true;
			Properties.Appearance.ForeColor = color;
		}

		public void SetFont(Font font)
		{
			if (font == null)
			{
				Properties.Appearance.Options.UseFont = false;
			}
			else
			{
				Properties.Appearance.Options.UseFont = true;
				Properties.Appearance.Font = font;
			}
		}

		public void SetFont(float fontSize, FontStyle fontStyle = FontStyle.Regular)
		{
			Properties.Appearance.Options.UseFont = true;
			Properties.Appearance.Font = new Font(Properties.Appearance.Font.FontFamily, fontSize, fontStyle);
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
		public void ButtonClear()
		{
			Properties.Buttons.Clear();
		}
		public void ButtonHide()
		{
			foreach (EditorButton btn in Properties.Buttons)
				btn.Visible = false;		
		}
      
        viewType mViewType;
        public viewType ViewType
        {
            get { return mViewType; }
            set
            {

                mViewType = value;

                //Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);

                switch (mViewType)
                {
                    case viewType.None:
                        //this.ForeColor = currentSkin.TranslateColor(SystemColors.ControlText);
                        this.Font = new Font(AppearanceObject.DefaultFont, FontStyle.Regular);
                        break;
                    case viewType.CntButton:
                        DevExpress.Skins.SkinElement element;
                        string elementName;
                        elementName = DevExpress.Skins.CommonSkins.SkinHighlightedItem;
                        //element = currentSkin[elementName];
                       // Color skinBorderColor = element.Border.All;
                        //this.ForeColor = skinBorderColor;
                        //this.ForeColor = LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ActiveCaptionText);
                        this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size + 4f, FontStyle.Bold);
                        this.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat;
                        break;
                    default:
                        break;
                }

            }
        }
    }
}
