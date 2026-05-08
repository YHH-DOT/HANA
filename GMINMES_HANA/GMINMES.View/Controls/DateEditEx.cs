
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;
using System.Drawing;
using GMINMES.Util;
using DevExpress.XtraEditors.Controls;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
	public partial class DateEditEx : DateEdit
	{
		public bool mIsEnable = true;
		public DateEditEx()
		{
			InitializeComponent();
            this.EnterMoveNextControl = true;
            this.Properties.Mask.MaskType = MaskType.DateTimeAdvancingCaret;
		}

		public void Clear()
		{
			this.EditValue = null;
		}

		public void Init()
		{
			this.EditValue = DateTime.Now;
		}

		public override object EditValue
		{
			get
			{
				return base.EditValue;
			}
			set
			{
				if (value == DBNull.Value)
					value = null;
				base.EditValue = value;
			}
		}

		[Browsable(false)]
		public string EditValueChar8
		{
			get { return (this.EditValue == null) ? "" : this.DateTime.ToString("yyyyMMdd"); }
			set { if (value != null && !string.IsNullOrEmpty(value)) this.EditValue = Convert.ToDateTime(value.GetDateTimeConvert("yyyy-MM-dd")).ToShortDateString(); }
		}

		[Browsable(false)]
		public string EditValueChar10
		{
			get { return (this.EditValue == null) ? "" : this.DateTime.ToString("yyyy.MM.dd"); }
		}

        [Browsable(false)]
        public string EditValueChar10Dash
        {
            get { return (this.EditValue == null) ? "" : this.DateTime.ToString("yyyy-MM-dd"); }
            set { if (value != null && !string.IsNullOrEmpty(value)) this.EditValue = Convert.ToDateTime(value.GetDateTimeConvert("yyyy-MM-dd")).ToShortDateString(); }
        }

        [Browsable(false)]
        public string EditValueChar4
        {
            get { return (this.EditValue == null) ? "" : this.DateTime.ToString("yyyy"); }
        }

		public void SetFormat(string formatString)
		{
			this.Properties.EditFormat.FormatType = FormatType.DateTime;
			this.Properties.EditFormat.FormatString = formatString;
			this.Properties.DisplayFormat.FormatType = FormatType.DateTime;
			this.Properties.DisplayFormat.FormatString = formatString;
			this.Properties.Mask.MaskType = MaskType.DateTime;
			this.Properties.Mask.EditMask = formatString;
		}

		public void SetFormatDate()
		{
			SetFormat("yyyy.MM.dd");
		}

		public void SetFormatDateTime()
		{
			SetFormat("yyyy.MM.dd HH:mm:ss");
		}

		public void SetFormatDateTimeMin()
		{
			SetFormat("yyyy.MM.dd HH:mm");
		}

		public void SetForeColor(Color color)
		{
			Properties.Appearance.Options.UseForeColor = true;
			Properties.Appearance.ForeColor = color;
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

        public void SetMonthCalendar()
        {
            this.Properties.EditMask = "yyyy-MM";
            this.Properties.Mask.EditMask = "yyyy-MM";
            this.Properties.DisplayFormat.FormatString = "yyyy-MM";
            this.Properties.VistaCalendarViewStyle = VistaCalendarViewStyle.YearView;
            this.Properties.VistaDisplayMode = DefaultBoolean.True;
            this.Properties.Mask.UseMaskAsDisplayFormat = true;
        }

        public void SetYearCalendar()
        {
            this.Properties.EditMask = "yyyy";
            this.Properties.Mask.EditMask = "yyyy";
            this.Properties.DisplayFormat.FormatString = "yyyy";
            this.Properties.VistaCalendarViewStyle = VistaCalendarViewStyle.YearsGroupView;
            this.Properties.VistaDisplayMode = DefaultBoolean.True;
            this.Properties.Mask.UseMaskAsDisplayFormat = true;
        }
    }
}
