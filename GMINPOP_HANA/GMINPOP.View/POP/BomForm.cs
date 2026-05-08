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
using GMINPOP.View.UserControls;

namespace GMINPOP.View.POP
{
    public partial class BomForm : BasePOPForm, IBaseForm
    {
        public GridEx Grid { get { return gridEx; } }

        public string PopupMessage
        {
            set
            {
                lblScan.Text = value;
            }
        }
        public BomForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void InitGrid()
        {
            base.InitGrid();
            gridEx.SetVisible(false,
                "PART_SQ","UP_PART_SQ", "PROV_CLS_NM", "OUT_PROC_CD", "OUT_ORG_NO", "OUT_ORG_NM", "OUT_VEND_NO"
                , "WACD", "OUT_VEND_NM", "BOMCD_CLS", "BOMCD_CLS_NM", "EFF_STDT", "PROV_CLS", "EFF_ENDT_ORG"
                , "EFF_ENDT", "DSP_SEQ", "DEF_CLS", "WORK_CLS_NM","CORP_CD", "WORK_CLS", "ITEMM_CLS", "ROUTE_CD"
                , "BOM_CD" , "BOM_RV","CHK","ISEDIT","ITEM_CD","ITEM_RV","ITEM_SIZE","ITEM_NM","SUB_SIZE" , "TOTAL_CNT"
                ,"INS_CLS"
                );
        }
        protected override void InitControls()
        {
            base.InitControls();
            ItemNm.EditValue = gridEx.DataTable.Rows[0]["ITEM_NM"];
            ItemCd.EditValue = GlobalVar.ItemCd;
            ItemRv.EditValue = GlobalVar.ItemRv;
            ItemSize.EditValue = gridEx.DataTable.Rows[0]["ITEM_SIZE"];
            SubSize.EditValue = gridEx.DataTable.Rows[0]["SUB_SIZE"];
            ItemNm.SetEnable(false);
            ItemCd.SetEnable(false);
            ItemRv.SetEnable(false);
            ItemSize.SetEnable(false);
            SubSize.SetEnable(false);
        }



        protected override void DataInit()
        {
            base.DataInit();
        }
    }
}
