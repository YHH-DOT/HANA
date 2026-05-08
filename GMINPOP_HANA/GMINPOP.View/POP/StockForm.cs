using GMINPOP.Models;
using GMINPOP.View.Bases;
using GMINPOP.View.Controls;
using GMINPOP.View.GridControls;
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
using GMINPOP.Win.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.Controls;

namespace GMINPOP.View.POP
{
    public partial class StockForm : BasePOPForm
    {
        #region Member
        public GridEx Grid { get { return gridEx; } }
        //작업자(소형 & 대형)
        //public RadioGroupEx RadioGroup { get { return rdoShifCls; } }
        //protected virtual void SelectedRow(object param) { }

        #endregion


        public StockForm()
        {
            InitializeComponent();

            btnClose.Click += BtnClose_Click;
            rdoTeamCls.SelectedValueChanged += RdoTeamCls_SelectedValueChanged;
            this.Shown += StockForm_Shown;

        }

        private void RdoTeamCls_SelectedValueChanged(object sender, EventArgs e)
        {
            List<SendDataV2> list = new List<SendDataV2>();
            string R_CRUD = "";

            if (GlobalVar.selectedPdirOrgNo != "161000")
            {
                R_CRUD = "R10";
            }
            else
            {
                R_CRUD = "R20";
            }

            // 재고현황
            list.Add(new SendDataV2("USP_POPPD000L01_I10", new DataTable().RowAdd()
                                  .DataTableColumnInputData("R_CRUD", R_CRUD)
                                  .DataTableColumnInputData("V_ORG_NO", rdoTeamCls.EditValue.ToString())
                                ));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                DataTable dt = rtn.data.GetData(0);

                List<ColumnInfo> listColumn = new List<ColumnInfo>();

                foreach (DataColumn col in dt.Columns)
                {
                    listColumn.Add(new ColumnInfo(col.ColumnName));
                }
               // rdoTeamCls.SetItemChecked(, true);
                gridEx.DataSource = dt;
            }
        }

       

        private void StockForm_Shown(object sender, EventArgs e)
        {
            gridEx.MainView.ClearSelection();
        }
        protected override void InitControls()
        {
            base.InitControls();
            if(GlobalVar.selectedPdirOrgNo == "160100")
                rdoTeamCls.SetItemChecked(1, true);
            if (GlobalVar.selectedPdirOrgNo == "160300")
                rdoTeamCls.SetItemChecked(2, true);
            if (GlobalVar.selectedPdirOrgNo == "160500")
                rdoTeamCls.SetItemChecked(3, true);
            if (GlobalVar.selectedPdirOrgNo == "160700")
                rdoTeamCls.SetItemChecked(4, true);
            if (GlobalVar.selectedPdirOrgNo == "160900")
                rdoTeamCls.SetItemChecked(5, true);
            if (GlobalVar.selectedPdirOrgNo == "161000")
                rdoTeamCls.SetItemChecked(0, true);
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
