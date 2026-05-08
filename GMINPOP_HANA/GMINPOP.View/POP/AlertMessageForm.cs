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
using DevExpress.XtraEditors;
using GMINPOP.View.Helper;

namespace GMINPOP.View.POP
{
    public partial class AlertMessageForm : BasePOPForm, IBaseForm
    {
        DataTable dtScan = new DataTable();
        public string PopupMessage
        {
            set
            {
                //lblScan.Text = value;
            }
        }
        public AlertMessageForm()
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
            IsGridLoad = true;
        }
        protected override void InitControls()
        {
            base.InitControls();
        }


        protected override void DataInit()
        {
            base.DataInit();
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                // 알람
                list.Add(new SendDataV2("USP_PPR01110L10_R10", new DataTable().RowAdd()
                                      .DataTableColumnInputData("R_CRUD", "R10")
                                      .DataTableColumnInputData("V_POP_NO", GlobalVar.WaCd)
                                    ));

                ReturnData rtn = ProcCall(list);
                if (rtn.success)
                {
                    DataTable dt = rtn.data.GetData(0);
                    if (dt.Rows.Count.GetIntNullToZero() > 0)
                    {
                        memoEditEx1.Text = dt.Rows[0]["NOTI_CONTS"].GetNullToEmpty();
                    }
                    else
                    {
                        this.Close();
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        public void Port1Rcv(string data)
        {
            Scan(data);
        }

        private void Scan(string data)
        {
        }

        public void Port2Rcv(string data)
        {
            Scan(data);
        }

        public void Port3Rcv(string data)
        {
        }
    }
}
