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
    public partial class LotListForm : BasePOPForm, IBaseForm
    {
        public GridEx Grid { get { return gridEx; } }
        public string InputLotNo;

        public string PopupMessage
        {
            set
            {
                lblScan.Text = value;
            }
        }
        public LotListForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override void InitGrid()
        {
            base.InitGrid();
            gridEx.SetVisible(false,
                "CORP_CD", "LOT_STDT", "LOT_ENDT" ,"LOT_SIZE"
                );
        }
        protected override void InitControls()
        {
            base.InitControls();

            layoutControlItem3.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            txtLotNo.SetEnable(true);
        }

        protected override void DataInit()
        {
            base.DataInit();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            List<DataRow> EmpNoList = new List<DataRow>();
            EmpNoList = GlobalVar.EmpNoList;

            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_POP_PDIR_ST", new DataTable().RowAdd()
                                        .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                                        .DataTableColumnInputData("R_CRUD", "U10")
                                        .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                        .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                        .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                                        .DataTableColumnInputData("V_LINE_CLS", mLineCls)
                                        .DataTableColumnInputData("R_EMP_NO", EmpNoList[0].ItemArray[0])));

            ReturnData rtn = ProcCall(list);

            if (!rtn.success)
            {
                ShowErrBox(rtn.errorMessage);
            }

            this.DialogResult = DialogResult.OK;
        }

        public void Port1Rcv(string data)
        {
            ScanData(data);
        }

        public void Port2Rcv(string data)
        {
            ScanData(data);
        }

        private void ScanData(string data)
        {
            txtLotNo.Text = data.ToString();
        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            // 바코드 번호 수동 입력
            InputLotNo = txtLotNo.Text.GetNullToEmpty();

            DataRow FindRow = null;
            FindRow = this.gridEx.DataTable.AsEnumerable().Where(row => row["LOT_NO"].GetNullToEmpty() == InputLotNo).FirstOrDefault();
            
            if (FindRow != null)
            {
                FindRow.Delete();
            }
            else
            {
                ShowMsgBox("입력하신 로트번호와 일치하는 항목이 없습니다.");
            }

            this.gridEx.DataTable.AcceptChanges();
            this.txtLotNo.Text = "";

            //확인버튼 항상 활성화로 변경
            ////로트정보 로우가 전부 삭제되었을 때 확인버튼 활성화
            //if(this.gridEx.DataTable.Rows.Count == 0)
            //{
            //    layoutControlItem3.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            //}
        }
    }
}
