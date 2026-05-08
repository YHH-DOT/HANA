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

namespace GMINPOP.View.Controls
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
            get { return new Size(datDateFr.Width + lbl.Width + datDateTo.Width, Math.Max(datDateFr.Height, datDateTo.Height)); }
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
   //         this.Width = datDateFr.Width + lbl.Width + datDateTo.Width;
			//this.Height = datDateTo.Height;
		}
		//private Size maxSize = new Size(214, 20);
		//public override Size MaximumSize
		//{
		//	get { return base.MaximumSize; }
		//	set { base.MaximumSize = maxSize; }
		//}

		public void SetEnable(bool bEnable = false, Color? backColor = null)
		{
			mIsEnable = bEnable;
			datDateFr.SetEnable(bEnable, backColor);
			datDateTo.SetEnable(bEnable, backColor);
		}
	}
}
