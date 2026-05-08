using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraEditors;
using GMINPOP.Win.Utils;
using System.ComponentModel;

namespace GMINPOP.View.UserControls
{
	[ToolboxItem(true)]
    public partial class EditInfo : XtraUserControl
    {
        public EditInfo()
        {
            InitializeComponent();
            Initialize();
        }

        public void Initialize()
        {
            txtCreateUser.TabStop = false;
            txtCreateUser.Properties.AllowFocused = false;
            txtCreateUser.Properties.ReadOnly = true;

            txtCreateTime.TabStop = false;
            txtCreateTime.Properties.AllowFocused = false;
            txtCreateTime.Properties.ReadOnly = true;

            txtModifyUser.TabStop = false;
            txtModifyUser.Properties.AllowFocused = false;
            txtModifyUser.Properties.ReadOnly = true;

            txtModifyTime.TabStop = false;
            txtModifyTime.Properties.AllowFocused = false;
            txtModifyTime.Properties.ReadOnly = true;
        }

        public object CreateUser
        {
            get { return this.txtCreateUser.Text; }
            set { txtCreateUser.Text = value.ToString(); }
        }
        public object CreateTime
        {
            get { return this.txtCreateTime.EditValue; }
            set
            {
                if (value != null)
                {
                    if (value.GetType() == typeof(DateTime))
                        txtCreateTime.Text = String.Format("{0:yyyy.MM.dd HH:mm}", Convert.ToDateTime(value));
                    else
                        txtCreateTime.Text = value.ToString();
                }
            }
        }
        public object ModifyUser
        {
            get { return this.txtModifyUser.Text; }
            set { txtModifyUser.Text = value.ToString(); }
        }
        public object ModifyTime
        {
            get { return this.txtModifyTime.EditValue; }
            set
            {
                if (value != null)
                {
                    if (value.GetType() == typeof(DateTime))
                        txtModifyTime.Text = String.Format("{0:yyyy.MM.dd HH:mm}", Convert.ToDateTime(value));
                    else
                        txtModifyTime.Text = value.ToString();
                }
            }
        }
        public void Clear()
        {
            txtCreateTime.Text = String.Empty;
            txtCreateUser.Text = String.Empty;
            txtModifyTime.Text = String.Empty;
            txtModifyUser.Text = String.Empty;
        }

        public void Init()
        {
            CreateTime = DateTime.Now;
            CreateUser = GlobalVar.UserName;
            ModifyTime = DateTime.Now;
            ModifyUser = GlobalVar.UserName;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.BackColor = Parent.BackColor;
            lc.BackColor = Parent.BackColor;
        }
    }
}
