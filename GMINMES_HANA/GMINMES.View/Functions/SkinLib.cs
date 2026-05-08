
using System;
using System.Drawing;

using DevExpress.Skins;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Grid;

namespace GMINMES.View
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
}
