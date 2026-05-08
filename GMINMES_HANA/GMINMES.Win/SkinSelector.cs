using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraBars.Helpers;
using DevExpress.LookAndFeel;

namespace GMINMES.Win
{
    public partial class SkinSelector : DevExpress.XtraEditors.XtraForm
    {
        public SkinSelector()
        {
            InitializeComponent();
            InitSkin();
            btnOK.Click += btnOK_Click;
        }

        void btnOK_Click(object sender, EventArgs e)
        {
            Close();
        }

        void InitSkin()
        {
            SkinHelper.InitSkinGallery(galleryControl, true);
        }
    }
}