using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System.Drawing;
using System.Data;
using GMINPOP.Util;
using DevExpress.Utils.Controls;

namespace GMINPOP.View.Controls
{
    [ToolboxItem(true)]
    public partial class RadioGroupEx : CheckedListBoxControl, IXtraResizableControl
    {
        #region IXtraResizableControl Members

        public event EventHandler Changed;

        bool IXtraResizableControl.IsCaptionVisible
        {
            get { return true; }
        }

        Size IXtraResizableControl.MaxSize
        {
            get { return new Size(1000, this.Height); }
        }

        Size IXtraResizableControl.MinSize
        {
            get { return new Size(20, 20); }
        }

        #endregion

        public bool mIsEnable = true;

        public object EditValue
        {
            get { return SelectedValue; }
            set
            {


                foreach (CheckedListBoxItem item in Items)
                {
                    item.CheckState = System.Windows.Forms.CheckState.Unchecked;
                }
                var items = Items.Cast<CheckedListBoxItem>().Where(item => item.Value == value);

                if (items.Any())
                {
                    foreach (var item in items)
                    {
                        item.CheckState = System.Windows.Forms.CheckState.Checked;
                    }
                }
                SelectedValue = value;
            }
        }

        public RadioGroupEx()
        {
            InitializeComponent();
            Init();

            this.ItemCheck += RadioGroupEx_ItemCheck;
            this.ItemChecking += RadioGroupEx_ItemChecking;
        }

        private void RadioGroupEx_ItemChecking(object sender, ItemCheckingEventArgs e)
        {
            if (this.Items[e.Index].Value.GetNullToEmpty() == EditValue.GetNullToEmpty() &&
                e.NewValue == System.Windows.Forms.CheckState.Unchecked && e.OldValue == System.Windows.Forms.CheckState.Checked)
            {
                e.Cancel = true;
            }
        }

        private void RadioGroupEx_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.State == System.Windows.Forms.CheckState.Checked)
                for (int ix = 0; ix < Items.Count; ++ix)
                    if (e.Index != ix) SetItemChecked(ix, false);
        }

        public void Init()
        {
            MultiColumn = true;
            CheckStyle = CheckStyles.Radio;
            CheckOnClick = true;
            this.BorderStyle = BorderStyles.NoBorder;
            SelectionMode = System.Windows.Forms.SelectionMode.One;
            this.MinimumSize = new Size(this.Width, 20);
        }

        public void Clear()
        {
            this.EditValue = null;
        }

        public void SetEnable(bool bEnable = false, Color? backColor = null)
        {
            mIsEnable = bEnable;
            this.Enabled = bEnable;
        }
    }
}
