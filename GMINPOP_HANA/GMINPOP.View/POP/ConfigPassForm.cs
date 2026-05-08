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

namespace GMINPOP.View.POP
{
    public partial class ConfigPassForm : BasePOPForm
    {
        string passWord = string.Empty;
        public string PopupMessage
        {
            set
            {
                lblScan.Text = value;
            }
        }
        public ConfigPassForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        protected override void InitControls()
        {
            base.InitControls();

            PopupMessage = $"비밀번호 입력 후 확인버튼을 클릭하여 주십시오.";

            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("Tool_ETCINFO", new DataTable().RowAdd()
                 .DataTableColumnInputData("R_CRUD", "R10")
                 .DataTableColumnInputData("V_CLS1", "CONPASS")
                 .DataTableColumnInputData("V_CLS2", "LABEL")
                ));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                if (rtn.data.GetData(0) != null && rtn.data.GetData(0).Rows.Count > 0)
                {
                    passWord = rtn.data.GetData(0).Rows[0]["VAR1"].ToString();
                }
            }
        }
        

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (passWord != txtPass.Text)
            {
                PopupMessage = $"비밀번호가 잘못 되었습니다.{Environment.NewLine}확인하여 주십시오.";
            }
            else
            {
                this.DialogResult = DialogResult.Yes;
            }
        }
        
    }
}
