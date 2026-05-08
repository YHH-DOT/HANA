using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Skins;
using System.Drawing;
using DevExpress.Utils.Text;

namespace GMINPOP.View.Controls
{
    [ToolboxItem(true)]
    public partial class LabelControlEx : LabelControl
    {
        public enum viewType
        {
            None,

            MainHeader,

            ConfigEquipLabel,

            PopupFormTitle,

            MainBottomLogMessage,

            SCanBarcode,

            PopupLog,



        }

        viewType mViewType;
        public viewType ViewType
        {
            get { return mViewType; }
            set
            {

                mViewType = value;

                InitStyle();

            }
        }

        private void UpdateFontSize()
        {
            if (ViewType == viewType.MainBottomLogMessage
                || ViewType == viewType.PopupLog
                || ViewType == viewType.MainHeader
                || ViewType == viewType.SCanBarcode
                )
            {
                int textHeight = this.ClientRectangle.Height  -this.Padding.Top - this.Padding.Bottom;
                using (Graphics g = CreateGraphics())
                {
                    int newLineCount = this.Text.Split(new string[] { Environment.NewLine }, StringSplitOptions.None).Count();

                    if (newLineCount > 1)
                    {
                        textHeight = Convert.ToInt32(textHeight) / newLineCount;
                        string[] texts = this.Text.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                        string maxlengthText = texts[0];

                        maxlengthText = texts.Select(item => new { Length = item.Length, Content = item }).OrderByDescending(item => item.Length).Take(1).First().Content;
                        this.Font = new Font(this.Font.FontFamily, GetBestFontSize(textHeight, maxlengthText), this.Font.Style);

                    }
                    else
                    {
                        textHeight = Convert.ToInt32(textHeight);
                        this.Font = new Font(this.Font.FontFamily, GetBestFontSize(textHeight, this.Text), this.Font.Style);

                    }

                    
                }
            }
        }


        protected int GetBestFontSize(int height, string text)
        {
            using (Graphics g = CreateGraphics())
            {
                int returnFontHeight = this.Font.Height;
                int maxFontSize = 70;
                for (int i = 1; i <= maxFontSize; i++)
                {
                    using (Font test_font =
                        new Font(Font.FontFamily, i))
                    {
                        SizeF text_size = g.MeasureString(text, test_font);
                        if ((text_size.Height > height))
                        {
                            returnFontHeight = i - 2;
                            break;
                        }
                        else if ((text_size.Width > Width))
                        {
                            returnFontHeight = i - 1;
                            break;
                        }
                    }
                }

                if (returnFontHeight > 0)
                {
                    return returnFontHeight;
                }
                else
                {
                    return this.Font.Height;
                }
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);

            UpdateFontSize();
        }

        public void InitStyle()
        {
            Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
            this.AutoEllipsis = false;
            DevExpress.Skins.SkinElement element;
            string elementName;
            Color applyColor;
            switch (mViewType)
            {
                case viewType.MainHeader:
                    elementName = DevExpress.Skins.CommonColors.ControlText;
                    applyColor = currentSkin.Colors[elementName];

                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size + 8f, FontStyle.Bold);
                    this.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
                    this.Appearance.TextOptions.VAlignment = VertAlignment.Center;
                    
                    break;
                case viewType.PopupFormTitle:
                    elementName = DevExpress.Skins.CommonColors.ControlText;
                    applyColor = currentSkin.Colors[elementName];

                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size + 8f, FontStyle.Bold);
                    this.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
                    this.Appearance.TextOptions.VAlignment = VertAlignment.Center;

                    break;
                case viewType.MainBottomLogMessage:
                    this.AutoEllipsis = false;
                    break;
                case viewType.SCanBarcode:
                    elementName = DevExpress.Skins.CommonColors.ControlText;
                    applyColor = currentSkin.Colors[elementName];

                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size + 12f, FontStyle.Bold);
                    this.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
                    this.Appearance.TextOptions.VAlignment = VertAlignment.Center;

                    break;
                case viewType.PopupLog:
                    elementName = DevExpress.Skins.CommonColors.ControlText;
                    applyColor = currentSkin.Colors[elementName];

                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size + 4f, FontStyle.Bold);
                    this.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
                    this.Appearance.TextOptions.VAlignment = VertAlignment.Center;

                    break;
                default:
                    elementName = DevExpress.Skins.CommonColors.ControlText;
                    applyColor = currentSkin.Colors[elementName];
                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size, FontStyle.Regular);
                    break;
            }
        }

        public LabelControlEx()
        {
            InitializeComponent();

            //label1_Resize(this, EventArgs.Empty);
        }


        protected override void OnCreateControl()
        {
            base.OnCreateControl();


        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
        }
    }
}
