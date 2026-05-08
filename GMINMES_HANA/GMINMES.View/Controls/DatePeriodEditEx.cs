using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Utils.Controls;
using GMINMES.Util;
using DevExpress.Utils;
using GMINMES.View.Helper;

namespace GMINMES.View.Controls
{
	public partial class DatePeriodEditEx : DevExpress.XtraEditors.XtraUserControl, IXtraResizableControl
    {
        #region IXtraResizableControl Members

        public event EventHandler Changed;

        bool IXtraResizableControl.IsCaptionVisible
        {
            get { return true; }
        }

        Size IXtraResizableControl.MaxSize
        {
            get { return new Size(0, Math.Max(datDateFr.Height, datDateTo.Height)); }
        }

        Size IXtraResizableControl.MinSize
        {
            get { return new Size(datDateFr.Width + datDateTo.Width + lbl.Width, Math.Max(datDateFr.Height, datDateTo.Height)); }
        }

        #endregion


        public bool mIsEnable = true;
		public DatePeriodEditEx()
		{
			InitializeComponent();
			Init();
		}

		public DateEditEx DateFrEdit
		{
			get { return this.datDateFr; }
			set { this.datDateFr = value; }
		}

		public DateEditEx DateToEdit
		{
			get { return this.datDateTo; }
			set { this.datDateTo = value; }
		}

		public object EditFrValue
		{
			get { return this.datDateFr.EditValue; }
			set { this.datDateFr.EditValue = value; }
		}

		public object EditToValue
		{
			get { return this.datDateTo.EditValue; }
			set { this.datDateTo.EditValue = value; }
		}

		public void Init()
		{
			this.datDateFr.Init();
			this.datDateTo.Init();

            datDateFr.ButtonClick += (object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e) => {
                if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)
                {
                    datDateFr.Clear();
                }
                else if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Left)
                {
                    if (datDateFr.EditValue == null)
                    {
                        datDateFr.EditValue = DateTime.Now.AddDays(-7);
                    }
                    else if (!string.IsNullOrEmpty(datDateFr.EditValue.GetNullToEmpty()))
                    {
                        datDateFr.EditValue = Convert.ToDateTime(datDateFr.EditValue).AddDays(-7);
                    }
                }
            };

            datDateTo.ButtonClick += (object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e) => {
                if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)
                {
                    datDateTo.Clear();
                }
                else if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Left)
                {
                    if (datDateTo.EditValue == null)
                    {
                        datDateTo.EditValue = DateTime.Now.AddDays(-7);
                    }
                    else if (!string.IsNullOrEmpty(datDateTo.EditValue.GetNullToEmpty()))
                    {
                        datDateTo.EditValue = Convert.ToDateTime(datDateTo.EditValue).AddDays(-7);
                    }
                }
            };
        }

		public void Clear()
		{
			this.datDateFr.EditValue = null;
			this.datDateTo.EditValue = null;
		}

		public void ClearFr()
		{
			this.datDateFr.EditValue = null;
		}

		public void ClearTo()
		{
			this.datDateTo.EditValue = null;
		}

		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
		}

		public void SetEnable(bool bEnable = false, Color? backColor = null)
		{
			mIsEnable = bEnable;
			datDateFr.SetEnable(bEnable, backColor);
			datDateTo.SetEnable(bEnable, backColor);
		}

        public void SetMonthCalendar()
        {
            datDateFr.SetMonthCalendar();
            datDateTo.SetMonthCalendar();
        }

        public void SetYearCalendar()
        {
            datDateFr.SetYearCalendar();
            datDateTo.SetYearCalendar();
        }

        public void Validation()
        {
            DateTime dateFr = new DateTime();
            DateTime dateTo = new DateTime();

            dateFr = this.datDateFr.DateTime;
            dateTo = this.datDateTo.DateTime;

            if (dateTo.Year == 1)
            {
                this.datDateTo.DateTime = DateTime.MaxValue;
                dateTo = DateTime.MaxValue;
            }
            if (dateFr.Year == 1)
            {
                this.datDateFr.DateTime = DateTime.MinValue;
                dateFr = DateTime.MinValue;
            }
            if (dateFr.Date > dateTo.Date)
            {
                MsgBox.Show("시작일이 종료일보다 큽니다.", "확인");
                this.datDateFr.Focus();
                return;
            }
        }
    }
}
