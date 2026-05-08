using DevExpress.XtraLayout;
using GMINPOP.View.Bases;
using GMINPOP.View.Controls;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMINPOP.Util;
using System.Dynamic;
using GMINPOP.Models;
using GMINPOP.View.Interfaces;
using DevExpress.Utils;
using GMINPOP.View.GridControls;

namespace GMINPOP.View.POP
{
    public partial class AllocationForm : BasePOPForm, IBaseForm
    { 
        public GridEx Grid { get { return gridEx; } }

        public string PopupMessage
        {
            set
            {
                lblScan.Text = value;
            }
        }
        public AllocationForm()
        {
            InitializeComponent();
            gridEx.RowCellClick += GridEx_RowCellClick;
            

        }
       
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Column.FieldName != "DX$CheckboxSelectorColumn")
            {
                bool check = gridEx.GetValue(gridEx.FocusedRowHandle, "DX$CheckboxSelectorColumn").GetBoolNullToFalse();

                if (check)
                {
                    gridEx.MainView.UnselectRow(gridEx.FocusedRowHandle);
                }
                else
                {
                    gridEx.MainView.SelectRow(gridEx.FocusedRowHandle);
                }
                PopupMessage = "선택된 " + e.Column.Caption + Environment.NewLine + e.CellValue.GetNullToEmpty();
            }
        }

        protected override void InitGrid()
        {
            base.InitGrid();
            
        }
        protected override void InitControls()
        {
            base.InitControls();
            rdoTimeCls.SetSelected(0, true);
        }



        protected override void DataInit()
        {
            base.DataInit();
            gridEx.SetVisible(false, "ID");
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            WorkOrOut = "Out";
            DataTable dt = gridEx.DataTable;
            
            GlobalVar.EmetsubCls = gridEx.GetValue(gridEx.FocusedRowHandle, "ID").GetNullToEmpty(); //배차종류
            GlobalVar.ReqTmCls = rdoTimeCls.EditValue.GetNullToEmpty();//오전오후

            Title3 = $"{gridEx.GetValue(gridEx.FocusedRowHandle, "NM").GetNullToEmpty()}({gridEx.GetValue(gridEx.FocusedRowHandle, "CD_DS").GetNullToEmpty()})";
            if(rdoTimeCls.EditValue.GetNullToEmpty() == "50")
            Title4 = $"오후";
            else if(rdoTimeCls.EditValue.GetNullToEmpty() == "10")
            Title4 = $"오전";

            ReceiveData("WorkPDIR", null, DataCallback, null);
            PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
            this.Close();
        }

    }
}
