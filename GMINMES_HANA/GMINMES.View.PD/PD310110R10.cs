using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using GMINMES.View.Helper;
using System.Data;
using GMINMES.Util;
using GMINMES.Models;
using GMINMES.View.Bases;
using GMINMES.Win.Reports;
using System.Collections.Generic;
using System.Linq;

namespace GMINMES.View.PD
{
    public partial class PD310110R10 : DevExpress.XtraReports.UI.XtraReport
    {
        public PD310110R10()
        {
            InitializeComponent();
        }

        public PD310110R10(DataParam param)
        {
            InitializeComponent();
            DataLoad(param);
        }
        private void DataLoad(DataParam param)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PD310110R10_R10", param.GetDictionaryToDataTable()
                                    ));

                ReturnData rtn = ReportLib.ProcCall(list);

                if (rtn.success)
                {
                 
                    if (rtn.data.GetData(0) != null && rtn.data.GetData(0).Rows.Count > 0)
                    {
                        if (rtn.data.GetData(0).Rows[0]["A1140"].GetNullToEmpty() == "50")
                        {
                            xrPictureBox1.Visible = true;
                            xrPictureBox2.Visible = true;
                        }
                    }                 

                    DataSet ds = new DataSet();

                    foreach (DataRow row in rtn.data.GetData(0).Rows)
                    {
                        row["A1130"] = row["B1010"].GetIntNullToZero().ChangeStringCash();
                    }

                    ds.Tables.Add(rtn.data.GetData(0));
                    ds.Tables.Add(rtn.data.GetData(1));

                    ds.Tables[0].TableName = "MST";
                    ds.Tables[1].TableName = "SUB1";

                    ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["K1010"] };
                    ds.Tables[1].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["K1010"], ds.Tables[1].Columns["K1020"] };


                    #region 빈 로우 추가(공간확보)

                    // 최소 로우 숫자
                    int detailEmptyRowMaxCount = 8;
                 
                    int subRowCount = ds.Tables[1].AsEnumerable()
                        .Count();
                    if (subRowCount < detailEmptyRowMaxCount)
                    {
                        int addCount = detailEmptyRowMaxCount - subRowCount;

                        for (int i = 0; i < addCount; i++)
                        {
                            DataRow newRow = ds.Tables[1].NewRow();

                            newRow["K1020"] = Guid.NewGuid().ToString().GetHashCode();
                            newRow["K1010"] = ds.Tables[0].Rows[0]["K1010"].GetNullToEmpty();

                            if (i == 0)
                            {
                                newRow["A1260"] = "= 이하여백 =";
                            }

                            ds.Tables[1].Rows.Add(newRow);
                        }
                    }              
                    #endregion

                    this.DataSource = ds;

                }
                else
                {
                    MsgBox.ErrorShow(rtn.errorMessage);
                    return;
                }
                this.ShowPreview();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }
        }
    }
}
