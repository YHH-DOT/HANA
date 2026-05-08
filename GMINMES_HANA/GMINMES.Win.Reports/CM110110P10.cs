#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CM110110P10
// Description  : 수주, 수불, 매입, 매출 통합
// Create By    : 2017-12-26    강상규
//
//---------------------------------------------------------------------------
#endregion

using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GMINMES.Win.Reports
{
    public partial class CM110110P10 : DevExpress.XtraReports.UI.XtraReport
    {
        public CM110110P10()
        {
            InitializeComponent();
        }

        public CM110110P10(DataParam param)
        {
            InitializeComponent();
            DataLoad(param);
        }

        private void DataLoad(DataParam param)
        {
            try
            {
                if (param.GetValue("R_CRUD").GetNullToEmpty() == "R30" || param.GetValue("R_CRUD").GetNullToEmpty() == "R40")
                {
                    this.xrTableCell1.TextFormatString = "마감일 : {0}";
                }
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_CM110110P10_R10", param.GetDictionaryToDataTable()
                                    ));

                ReturnData rtn = ReportLib.ProcCall(list);

                if (rtn.success)
                {
                    if (param.GetValue("R_CRUD").GetNullToEmpty() == "R20")
                    {
                        if (rtn.data.GetData(0) != null && rtn.data.GetData(0).Rows.Count > 0)
                        {
                            if (rtn.data.GetData(0).Rows[0]["A1140"].GetNullToEmpty() == "50")
                            {
                                xrPictureBox1.Visible = true;
                                xrPictureBox2.Visible = true;
                            }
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

                    ds.Relations.Add("MST_SUB1", ds.Tables["MST"].Columns["K1010"], ds.Tables["SUB1"].Columns["K1010"]);


                    #region 빈 로우 추가(공간확보)

                    // 최소 로우 숫자
                    int detailEmptyRowMaxCount = 10;

                    foreach (DataRow masterRow in ds.Tables[0].Rows)
                    {
                        int subRowCount = ds.Tables[1].AsEnumerable()
                            .Count(row => row["K1010"].GetNullToEmpty() == masterRow["K1010"].GetNullToEmpty());
                        if (subRowCount < detailEmptyRowMaxCount)
                        {
                            int addCount = detailEmptyRowMaxCount - subRowCount;

                            for (int i = 0; i < addCount; i++)
                            {
                                DataRow newRow = ds.Tables[1].NewRow();

                                newRow["K1020"] = Guid.NewGuid().ToString().GetHashCode();
                                newRow["K1010"] = masterRow["K1010"].GetNullToEmpty();

                                if (i == 0)
                                {
                                    newRow["A1260"] = "= 이하여백 =";
                                }

                                ds.Tables[1].Rows.Add(newRow);
                            }
                        }
                    }
                    #endregion


                    this.DataSource = ds;
                    
                }
                //else
                //{
                //    ErrorMsgBox();
                //}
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
