using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GMINMES.View.UserControls
{
    public partial class LabelStyle1 : UserControl
    {
        private bool mIsUseTitleLabel = false;
        public bool IsUseTitleLabel
        {
            get { return mIsUseTitleLabel; }
            set
            {
                mIsUseTitleLabel = value;
                lblTop.Visible = mIsUseTitleLabel;
            }
        }

        public string TitleText
        {
            get { return lblTop.Text; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    IsUseTitleLabel = false;
                }
                else
                {
                    IsUseTitleLabel = true;
                }
                lblTop.Text = value;
            }
        }

        public string ContentText
        {
            get { return lblContent.Text; }
            set { lblContent.Text = value; }
        }

        public float TitleFontSize
        {
            get { return lblTop.Font.Size; }
            set { lblTop.Font = new Font(lblTop.Font.FontFamily, value); }
        }

        public float ContentFontSize
        {
            get { return lblContent.Font.Size; }
            set { lblContent.Font = new Font(lblContent.Font.FontFamily, value); }
        }

        public Color TitleFontColor
        {
            set { lblTop.ForeColor = value; }
        }

        public Color ContentFontColor
        {
            set { lblContent.ForeColor = value; }
        }

        public Color TitleBackColor
        {
            set { lblTop.BackColor = value; }
        }

        public Color ContentBackColor
        {
            set { lblContent.BackColor = value; }
        }

        public LabelStyle1()
        {
            InitializeComponent();
        }
    }
}
