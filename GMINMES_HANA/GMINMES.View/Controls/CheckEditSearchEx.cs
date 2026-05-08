using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;
using GMINMES.View.Handler;

namespace GMINMES.View.Controls
{
    [ToolboxItem(true)]
    public partial class CheckEditSearchEx : CheckEdit
    {
        public bool mIsEnable = true;
        [Browsable(true)]
        public string YText { get; set; }
        [Browsable(true)]
        public string NText { get; set; }
        [Browsable(true)]
        public string AllText { get; set; }


        public CheckEditSearchEx()
        {
            InitializeComponent();
            this.EnterMoveNextControl = true;
            Init();
        }
      
        //public CheckEditSearchEx(IContainer container)
        //{
        //	container.Add(this);

        //	InitializeComponent();
        //	Init();
        //}

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            if (this.DesignMode)
                Init();
        }

        public void Init()
        {
            this.Properties.AutoWidth = true;
            this.Properties.ValueChecked = "Y";
            this.Properties.ValueUnchecked = "N";
            this.EditValue = "N";
            //this.Checked = false;
            this.Properties.AllowGrayed = true;
        }

        public void Clear()
        {
            this.CheckState = System.Windows.Forms.CheckState.Indeterminate;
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
        }

        protected override void OnEditValueChanged()
        {
            if (this.EditValue == null)
            {
                this.EditValue = "";
            }

            switch (this.EditValue.ToString())
            {
                case "Y":
                    if (YText != null && !string.IsNullOrEmpty(YText))
                    {
                        this.Text = YText; break;
                    }
                    else
                    {
                        this.Text = DomainResourceHandler.GetFieldNamePascal("SearchCheckY"); break;
                    }

                case "N":
                    if (NText != null && !string.IsNullOrEmpty(NText))
                    {
                        this.Text = NText; break;
                    }
                    else
                    {
                        this.Text = DomainResourceHandler.GetFieldNamePascal("SearchCheckN"); break;
                    }

                case "":
                    if (AllText != null && !string.IsNullOrEmpty(AllText))
                    {
                        this.Text = AllText; break;
                    }
                    else
                    {
                        this.Text = DomainResourceHandler.GetFieldNamePascal("SearchCheckAll"); break;
                    }

                default:
                    break;
            }

            base.OnEditValueChanged();
        }
    }
}
