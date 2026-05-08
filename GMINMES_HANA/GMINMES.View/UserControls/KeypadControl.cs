using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraEditors;
using GMINMES.Win.Utils;
using System.ComponentModel;
using GMINMES.View.Controls;
using GMINMES.Util;
using System.Windows.Forms;
using DevExpress.XtraBars.Controls;

namespace GMINMES.View.UserControls
{
	[ToolboxItem(true)]
    public partial class KeypadControl : XtraUserControl
    {
        public event EventHandler EnterClick;
        public int Number { get { return spnNumber.EditValue.GetIntNullToZero(); } set { spnNumber.EditValue = value; } }
        public Control Owner { get; set; }

        public KeypadControl()
        {
            InitializeComponent();
            spnNumber.Clear();
        }

        private void buttonEx_Click(object sender, EventArgs e)
        {
            string buttonText = (sender as ButtonEx).Text;
            switch (buttonText)
            {
                case "Enter":

                    if (this.EnterClick != null)
                        this.EnterClick(this, e);

                    break;
                case "Back":
                    spnNumber.Focus();
                    SendKeys.Send("{BS}");
                    break;
                case "Clear":
                    spnNumber.Focus();
                    spnNumber.Clear();
                    break;
                case "Del":
                    spnNumber.Focus();
                    SendKeys.Send("{DEL}");
                    break;
                default:
                    spnNumber.Focus();
                    SendKeys.Send(buttonText);
                    break;
            }

        }
        
        private void popControl_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyData == Keys.NumPad0 || e.KeyData == Keys.D0)
            {
                buttonEx13.PerformClick();
            }
            else if (e.KeyData == Keys.NumPad1 || e.KeyData == Keys.D1)
            {
                buttonEx9.PerformClick();
            }
            else if (e.KeyData == Keys.NumPad2 || e.KeyData == Keys.D2)
            {
                buttonEx10.PerformClick();
            }
            else if (e.KeyData == Keys.NumPad3 || e.KeyData == Keys.D3)
            {
                buttonEx11.PerformClick();
            }
            else if (e.KeyData == Keys.NumPad4 || e.KeyData == Keys.D4)
            {
                buttonEx5.PerformClick();
            }
            else if (e.KeyData == Keys.NumPad5 || e.KeyData == Keys.D5)
            {
                buttonEx6.PerformClick();
            }
            else if (e.KeyData == Keys.NumPad6 || e.KeyData == Keys.D6)
            {
                buttonEx7.PerformClick();
            }
            else if (e.KeyData == Keys.NumPad7 || e.KeyData == Keys.D7)
            {
                buttonEx1.PerformClick();
            }
            else if (e.KeyData == Keys.NumPad8 || e.KeyData == Keys.D8)
            {
                buttonEx2.PerformClick();
            }
            else if (e.KeyData == Keys.NumPad9 || e.KeyData == Keys.D9)
            {
                buttonEx3.PerformClick();
            }
            else if (e.KeyData == Keys.Delete)
            {
                buttonEx14.PerformClick();
            }
            else if (e.KeyData == Keys.Back)
            {
                buttonEx4.PerformClick();
            }
            else if (e.KeyData == Keys.Enter)
            {
                buttonEx12.PerformClick();
            }
        }

        private void spnNumber_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                buttonEx12.PerformClick();
            }
        }
    }
}
