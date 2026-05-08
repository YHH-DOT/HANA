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
using DevExpress.Utils.Controls;
using GMINMES.Util;

namespace GMINMES.View.Controls
{
    [ToolboxItem(true)]
    public partial class CheckedListBoxControlEx : CheckedListBoxControl, IXtraResizableControl
    {
        #region IXtraResizableControl Members

        public event EventHandler Changed;

        bool IXtraResizableControl.IsCaptionVisible
        {
            get { return true; }
        }

        Size IXtraResizableControl.MaxSize
        {
            get { return new Size(1000, 1000); }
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
            set {
                var items = Items.Cast<CheckedListBoxItem>().Where(item => item.Value.GetNullToEmpty() == value.GetNullToEmpty());

                if (items.Any())
                {
                    foreach (var item in items)
                    {
                        item.CheckState = System.Windows.Forms.CheckState.Checked;
                    }
                }
                SelectedValue = value; }
        }

        public CheckedListBoxControlEx()
        {
            InitializeComponent();
            Init();
        }
        
        public void Init()
        {
            MultiColumn = true;
            CheckStyle = CheckStyles.Standard;
            CheckOnClick = true;
            this.BorderStyle = BorderStyles.NoBorder;
            SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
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
