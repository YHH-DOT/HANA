using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraEditors;
using GMINPOP.Win.Utils;
using System.ComponentModel;
using GMINPOP.View.Controls;
using GMINPOP.Util;
using System.Windows.Forms;
using DevExpress.XtraBars.Controls;

namespace GMINPOP.View.UserControls
{
    [ToolboxItem(true)]
    public partial class Keypad : XtraUserControl
    {
        public Decimal Number { get { return spnNumber.EditValue.GetDecimalNullToZero(); } set { spnNumber.EditValue = value; } }
        public Control Owner { get; set; }

        public Keypad()
        {
            InitializeComponent();

            spnNumber.Clear();
            spnNumber.SetFormat("n2");
            spnNumber.Focus();
        }

        private void buttonEx_Click(object sender, EventArgs e)
        {
            string buttonText = (sender as ButtonEx).Text;

            switch (buttonText)
            {
                case "Enter":

                    PopupContainerBarControl control = popControl.Parent as PopupContainerBarControl;
                    if (Owner != null)
                    {
                        if (Owner.GetType() == typeof(SpinEditEx))
                        {
                            (Owner as SpinEditEx).EditValue = Number;
                            (Owner as SpinEditEx).FindForm().Focus();
                            (Owner as SpinEditEx).FindForm().ActiveControl = null;
                        }
                        else if (Owner.GetType() == typeof(SpinEdit))
                        {
                            (Owner as SpinEdit).EditValue = Number;
                            (Owner as SpinEdit).FindForm().Focus();
                            (Owner as SpinEdit).FindForm().ActiveControl = null;
                        }
                    }
                    control.ClosePopup();

                    break;
                case "Back":
                    spnNumber.Focus();
                    SendKeys.Send("{BS}");
                    break;
                case "Clear":
                    spnNumber.Focus();
                    spnNumber.Clear();
                    break;

                default:
                    spnNumber.Focus();
                    SendKeys.Send(buttonText);
                    break;
            }
        }


        private void spnNumber_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                buttonEx12.PerformClick();
            }
        }

        private void spnNumber_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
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
            else if (e.KeyData == Keys.Back)
            {
                buttonEx4.PerformClick();
            }
            else if (e.KeyData == Keys.Enter)
            {
                buttonEx12.PerformClick();
            }
        }
    }
}
