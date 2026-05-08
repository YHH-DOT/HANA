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
    public partial class MatRegiEndForm : BasePOPForm, IBaseForm
    {
        DataTable dtScan = new DataTable();
        public string PopupMessage
        {
            set
            {
                lblScan.Text = value;
            }
        }
        public MatRegiEndForm()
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
            PopupMessage = "선택된 " + e.Column.Caption + Environment.NewLine + e.CellValue.GetNullToEmpty();
        }

        protected override void InitGrid()
        {
            base.InitGrid();

            gridEx.Init();
            gridEx.ShowPaging = false;
            gridEx.SetPageSize(100);

            gridEx.AddColumn("PART_CD");
            gridEx.AddColumn("PART_NM");
            gridEx.AddColumn("SPART_CD", "업체품목코드");
            gridEx.AddColumn("PSERI_NO", "자재로트번호");
            gridEx.AddColumn("PART_PRI", false);
            gridEx.AddColumn("PARTS_CNT", false);

            gridEx.EmptyDataTableBinding(true);
            gridEx.BestFitColumns();

            dtScan = gridEx.DataTable;

            IsGridLoad = true;
        }
        protected override void InitControls()
        {
            base.InitControls();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            dtScan.Rows.Clear();
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (gridEx.DataTable.Rows.Count < 1)
            {
                Message = LogMessage(FuncEx.LogType.NORMAL, $"사용완료할 자재가 없습니다.");
                return;
            }
            if (gridEx.DataTable.AsEnumerable().Where(row => row["SPART_CD"].ToString() == "").Any())
            {
                Message = LogMessage(FuncEx.LogType.NORMAL, $"자재코드가 등록되지 않았습니다.");
                return;
            }
            if (gridEx.DataTable.AsEnumerable().Where(row => row["PSERI_NO"].ToString() == "").Any())
            {
                Message = LogMessage(FuncEx.LogType.NORMAL, $"자재로트번호가 등록되지 않았습니다.");
                return;
            }


            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_POPRM100E01_I10", (new DataParam() {
                {"R_CRUD", "I10"}
                , {"R_EMP_NO", mWorker}
                , {"V_WORK_EMP_NO", mWorker}
            }).GetDictionaryToDataTable()
                , "RTN_KEY", "USP_POPRM100E01_I20", "V_PUSE_NO"));

            DataTable dt2 = gridEx.DataTable.SetParaRename()
                 .DataTableColumnInputData("R_CRUD", "I10");

            dt2.Columns.Add("V_MSERI_NO", typeof(string), "V_SPART_CD");

            list.Add(new SendDataV2("USP_POPRM100E01_I20", dt2));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                Message = LogMessage(FuncEx.LogType.NORMAL, $"자재 {gridEx.DataTable.Rows.Count}개를 정상적으로 사용완료 처리 하였습니다.");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        public void Port1Rcv(string data)
        {
            Scan(data);
        }

        private void Scan(string data)
        {

            Message = "스캔된 바코드" + Environment.NewLine + data;

            DataRow row = null;
            bool newLine = false;

            if (dtScan.Rows.Count == 0)
            {
                row = dtScan.NewRow();
            }
            else
            {
                row = dtScan.AsEnumerable().Last();
            }
            if (row["SPART_CD"].ToString() != "" && row["PSERI_NO"].ToString() != "")
            {
                row = dtScan.NewRow();
            }

            if (row["SPART_CD"].ToString() == "")
            {
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_POPRM100L01_R10 = (new DataParam() { { "V_CUST_PART_CD", data } }).GetDictionaryToDataTable();
                ReturnData rtn = ProcCall(sendValue);

                if (rtn.success)
                {
                    row["SPART_CD"] = data;

                    row["PART_CD"] = rtn.data.GetData(0).Rows[0]["PART_CD"].GetNullToEmpty();
                    row["PART_NM"] = rtn.data.GetData(0).Rows[0]["PART_NM"].GetNullToEmpty();
                    row["PART_PRI"] = rtn.data.GetData(0).Rows[0]["PART_PRI"].GetNullToEmpty();
                    row["PARTS_CNT"] = rtn.data.GetData(0).Rows[0]["PARTS_CNT"].GetNullToEmpty();

                    newLine = true;
                }
            }
            else
            {
                if (row["PSERI_NO"].ToString() == "")
                {
                    row["PSERI_NO"] = data;
                }
            }

            if (newLine)
            {
                dtScan.Rows.Add(row);
            }
            gridEx.BestFitColumns();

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
