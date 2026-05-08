using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using GMINPOP.Models;
using GMINPOP.Util;
using GMINPOP.View.Controls;
using GMINPOP.View.GridControls;
using GMINPOP.View.Interfaces;
using GMINPOP.View.POP;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GMINPOP.View.Bases
{
    public partial class BaseUIPOPForm : BasePOPForm
    {
        #region Member
        public GridEx Grid { get { return gridEx; } }

        #endregion
        
        
        public BaseUIPOPForm()
        {
            InitializeComponent();

            btnOK.Click += BtnOK_Click;
            btnClose.Click += BtnClose_Click;
            gridEx.RowClick += GridEx_RowClick;
        }

        private void GridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (gridEx.MainView.FocusedRowHandle < 0)
            {
                return;
            }
            if (e.Clicks == 2)
            {
                if (gridEx.MainView.FocusedRowHandle > -1)
                {
                    ReceiveData("CommonRowClick", gridEx.MainView.GetRow(gridEx.MainView.FocusedRowHandle), DataCallback, ParamData);
                }

                if (this.Modal)
                {
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    this.Close();
                }
            }
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (gridEx.MainView.FocusedRowHandle > -1)
            {
                //ReceiveData("CommonRowClick", gridEx.MainView.GetRow(gridEx.MainView.FocusedRowHandle), DataCallback, ParamData);
            }

            if (this.Modal)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.Close();
            }

        }
        
        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (this.Modal)
            {
                this.DialogResult = DialogResult.Cancel;
            }
            else
            {
                this.Close();
            }
            
        }

    }
}
