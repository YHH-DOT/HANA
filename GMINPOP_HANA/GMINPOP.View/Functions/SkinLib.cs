
using System;
using System.Drawing;

using DevExpress.Skins;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Grid;

namespace GMINPOP.View
{
	public static class SkinLib
	{
		public static Color BackColor()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			//SkinElement element = currentSkin[CommonSkins.SkinLabelLine];
			//return currentSkin.TranslateColor(SystemColors.Control);	//element.Color.BackColor;
			return currentSkin.Colors.GetColor(CommonColors.Window);
		}
		public static Color ForeColor()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			//SkinElement element = currentSkin.TranslateColor(SystemColors.Control);		//currentSkin[CommonSkins.SkinLabelLine];
			//return currentSkin.TranslateColor(SystemColors.ControlText);	// element.Color.ForeColor;
			return currentSkin.Colors.GetColor(CommonColors.WindowText);
		}
		public static Color Control()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			//SkinElement element = currentSkin[CommonSkins.SkinLabelLine];
			//return currentSkin.TranslateColor(SystemColors.Control);	//element.Color.BackColor;
			return currentSkin.Colors.GetColor(CommonColors.Control);
		}
		public static Color ControlText()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			//SkinElement element = currentSkin.TranslateColor(SystemColors.Control);		//currentSkin[CommonSkins.SkinLabelLine];
			//return currentSkin.TranslateColor(SystemColors.ControlText);	// element.Color.ForeColor;
			return currentSkin.Colors.GetColor(CommonColors.ControlText);
		}
		public static Color DisableBackColor()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			//SkinElement element = currentSkin[CommonSkins.SkinLabelLine];
			//return currentSkin.TranslateColor(SystemColors.ControlDark);	//element.Color.BackColor;
			return currentSkin.Colors.GetColor(CommonColors.DisabledControl);
		}
		public static Color DisableForeColor()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			//SkinElement element = currentSkin.TranslateColor(SystemColors.Control);		//currentSkin[CommonSkins.SkinLabelLine];
			//return currentSkin.TranslateColor(SystemColors.GrayText);	// element.Color.ForeColor;			
			return currentSkin.Colors.GetColor(CommonColors.DisabledText);
		}
		public static Color HighlightBackColor()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			//return currentSkin.TranslateColor(CommonColors.Highlight);
			return currentSkin.Colors.GetColor(CommonColors.Highlight);
		}
		public static Color HighlightForeColor()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			//return currentSkin.TranslateColor(CommonColors.HighlightText);
			return currentSkin.Colors.GetColor(CommonColors.HighlightText);
		}
		public static Color Window()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			return currentSkin.Colors.GetColor(CommonColors.Window);
		}
		public static Color WindowText()
		{
			Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);
			return currentSkin.Colors.GetColor(CommonColors.WindowText);
		}
		public static Color GetFocusedRowBackColor(this GridView view)
		{
			return view.Appearance.FocusedRow.BackColor;
		}
		public static Color GetFocusedRowForeColor(this GridView view)
		{
			return view.Appearance.FocusedRow.ForeColor;
		}

		public static Color GridEditBackColor { get { return CommonSkins.GetSkin(UserLookAndFeel.Default).TranslateColor(SystemColors.Highlight); } }
		public static Color GridEditForeColor { get { return CommonSkins.GetSkin(UserLookAndFeel.Default).TranslateColor(SystemColors.HighlightText); } }
		//public static Color GridEditBorderColor { get { return CommonSkins.GetSkin(UserLookAndFeel.Default).TranslateColor(SystemColors.ActiveBorder); } }

		//public static Color GridEditBackColor { get { return ColorTranslator.FromHtml("#F1D47F"); } }
		//public static Color GridEditForeColor { get { return ColorTranslator.FromHtml("#000000"); } }

	}

    public class ColorHelper
    {
        public static Color GetControlColor(DevExpress.LookAndFeel.UserLookAndFeel provider)
        {
            return DevExpress.LookAndFeel.LookAndFeelHelper.GetSystemColor(provider, SystemColors.Control);
        }
        public static Color GetHighlightText(DevExpress.LookAndFeel.UserLookAndFeel provider)
        {
            return DevExpress.LookAndFeel.LookAndFeelHelper.GetSystemColor(provider, SystemColors.HighlightText);
        }
        public static Color GetHighlight(DevExpress.LookAndFeel.UserLookAndFeel provider)
        {
            return DevExpress.LookAndFeel.LookAndFeelHelper.GetSystemColor(provider, SystemColors.Highlight);
        }
        public static Color GetHotTrack(DevExpress.LookAndFeel.UserLookAndFeel provider)
        {
            return DevExpress.LookAndFeel.LookAndFeelHelper.GetSystemColor(provider, SystemColors.HotTrack);
        }
        public static Color TextColor
        {
            get { return CommonSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default).Colors.GetColor(CommonColors.ControlText); }
        }
        public static Color DisabledTextColor
        {
            get { return CommonSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default).Colors.GetColor(CommonColors.DisabledText); }
        }
        public static Color CriticalColor
        {
            get { return CommonColors.GetCriticalColor(DevExpress.LookAndFeel.UserLookAndFeel.Default); }
        }
        public static Color WarningColor
        {
            get { return CommonColors.GetWarningColor(DevExpress.LookAndFeel.UserLookAndFeel.Default); }
        }
        public static Color QuestionColor
        {
            get { return CommonColors.GetQuestionColor(DevExpress.LookAndFeel.UserLookAndFeel.Default); }
        }
        public static Color InformationColor
        {
            get { return CommonColors.GetInformationColor(DevExpress.LookAndFeel.UserLookAndFeel.Default); }
        }
        public static Color Info
        {
            get { return CommonSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default).Colors.GetColor(CommonColors.Info); }
        }

        public static Color SkinFilterControlGroupOperatorTextColor
        {
            get { return EditorsSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default).Colors.GetColor(EditorsSkins.SkinFilterControlGroupOperatorTextColor); }
        }

        public static Color SkinHyperlinkTextColor
        {
            get { return EditorsSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default).Colors.GetColor(EditorsSkins.SkinHyperlinkTextColor); }
        }

        public static Color SkinCalendarHolidayCellColor
        {
            get { return EditorsSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default).Colors.GetColor(EditorsSkins.SkinCalendarHolidayCellColor); }
        }

        public static Color SkinFilterControlOperatorTextColor
        {
            get { return EditorsSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default).Colors.GetColor(EditorsSkins.SkinFilterControlOperatorTextColor); }
        }
        public static Color SkinFilterControlFieldNameTextColor
        {
            get { return EditorsSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default).Colors.GetColor(EditorsSkins.SkinFilterControlFieldNameTextColor); }
        }
    }



    //public class LookAndFeelHelper
    //{
    //    public static Color GetSystemColor(UserLookAndFeel lookAndFeel, Color color)
    //    {
    //        if (lookAndFeel == null)
    //        {
    //            lookAndFeel = UserLookAndFeel.Default;
    //        }
    //        if (lookAndFeel.ActiveStyle != ActiveLookAndFeelStyle.Skin)
    //        {
    //            return color;
    //        }
    //        return GetSystemColorEx(lookAndFeel, color);
    //    }
    //    public static Color GetSystemColorEx(ISkinProvider provider, Color color)
    //    {
    //        if (color.IsSystemColor)
    //        {
    //            string name = null;
    //            switch (color.ToKnownColor())
    //            {
    //                case KnownColor.Control:
    //                    name = CommonColors.Control;
    //                    break;
    //                case KnownColor.ControlLight:
    //                    name = CommonColors.ReadOnly;
    //                    break;
    //                case KnownColor.ControlText:
    //                    name = CommonColors.ControlText;
    //                    break;
    //                case KnownColor.GrayText:
    //                    name = CommonColors.DisabledText;
    //                    break;
    //                case KnownColor.Highlight:
    //                    name = CommonColors.Highlight;
    //                    break;
    //                case KnownColor.HighlightText:
    //                    name = CommonColors.HighlightText;
    //                    break;
    //                case KnownColor.Info:
    //                    name = CommonColors.Info;
    //                    break;
    //                case KnownColor.InfoText:
    //                    name = CommonColors.InfoText;
    //                    break;
    //                case KnownColor.Menu:
    //                    name = CommonColors.Menu;
    //                    break;
    //                case KnownColor.MenuText:
    //                    name = CommonColors.MenuText;
    //                    break;
    //                case KnownColor.Window:
    //                    name = CommonColors.Window;
    //                    break;
    //                case KnownColor.WindowText:
    //                    name = CommonColors.WindowText;
    //                    break;
    //            }
    //            if (name != null)
    //            {
    //                return CommonSkins.GetSkin(provider).Colors.GetColor(name);
    //            }
    //        }
    //        return color;
    //    }
    //}
}
