using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.LookAndFeel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraEditors.Drawing;
using DevExpress.Utils.Drawing;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
    public partial class ButtonEx : SimpleButton
    {
        public ButtonEx()
        {
            InitializeComponent();
        }

        //public ButtonEx(IContainer container)
        //{
        //	container.Add(this);

        //	InitializeComponent();
        //}
        public enum viewType
        {
            None,
            MainWork,
            CntButton,
            Popup,
            BadReason,


        }


        public enum isObjectState
        {
            On,
            Off,
        }

        public isObjectState IsObjectState { get; set; } = isObjectState.Off;

        public enum viewHot
        {
            On,
            Off,
        }

        public viewHot ViewHot { get; set; } = viewHot.Off;

        protected override DevExpress.XtraEditors.ViewInfo.BaseStyleControlViewInfo CreateViewInfo()
        {
            return new MyButtonViewInfo(this);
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

        public void InitStyle()
        {
            Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
            DevExpress.Skins.SkinElement element;

            this.Appearance.Options.UseTextOptions = false;
            this.Appearance.TextOptions.WordWrap = WordWrap.Default;

            string elementName;
            Color applyColor;
            switch (mViewType)
            {
                case viewType.None:
                    elementName = DevExpress.Skins.CommonColors.ControlText;
                    applyColor = currentSkin.Colors[elementName];
                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size, FontStyle.Regular);
                    break;
                case viewType.MainWork:
                    //this.AutoSize = false;
                    //if (WindowsFormsSettings.TouchUIMode == TouchUIMode.True)
                    //{
                    //    this.Appearance.Options.UseTextOptions = true;
                    //    this.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
                    //}
                    elementName = DevExpress.Skins.CommonColors.ControlText;
                    applyColor = currentSkin.Colors[elementName];
                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size, FontStyle.Bold);
                    break;
                case viewType.Popup:
                    elementName = DevExpress.Skins.CommonColors.ControlText;
                    applyColor = currentSkin.Colors[elementName];
                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size, FontStyle.Bold);
                    break;
                case viewType.BadReason:
                    elementName = DevExpress.Skins.CommonColors.ControlText;
                    applyColor = currentSkin.Colors[elementName];
                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size, FontStyle.Bold);
                    break;
                case viewType.CntButton:
                    elementName = DevExpress.Skins.CommonSkins.SkinHighlightedItem;
                    element = currentSkin[elementName];
                    applyColor = element.Border.All;
                    this.ForeColor = applyColor;
                    this.Font = new Font(AppearanceObject.DefaultFont.FontFamily, AppearanceObject.DefaultFont.Size, FontStyle.Bold);
                    this.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat;
                    break;
                default:
                    break;
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            RefreshCreateViewInfo();
        }

        public void RefreshCreateViewInfo()
        {
            CreateViewInfo();
        }
    }

    class MyButtonViewInfo : SimpleButtonViewInfo
    {
        public MyButtonViewInfo(SimpleButton owner) : base(owner) { }

        protected override DevExpress.Utils.Drawing.ObjectState CalcButtonState(EditorButtonObjectInfoArgs buttonInfo, DevExpress.Utils.Drawing.ObjectState state)
        {
            if ((this.Owner as ButtonEx).IsObjectState == ButtonEx.isObjectState.Off)
            {
                return base.CalcButtonState(buttonInfo, state);
            }
            else
            {
                if ((this.Owner as ButtonEx).ViewHot == ButtonEx.viewHot.On)
                {
                    return ObjectState.Hot;
                }
                else
                {
                    return ObjectState.Normal;
                }
            }
        }
    }
}
