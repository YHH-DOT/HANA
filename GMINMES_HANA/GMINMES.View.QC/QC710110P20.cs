using System;
using GMINMES.Models;
using System.Collections.Generic;
using System.Data;
using GMINMES.View.Bases;
using GMINMES.Win.Reports;
using GMINMES.View.Helper;
using GMINMES.Util;
using System.Linq;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Win.Utils;

namespace GMINMES.View.QC
{
    public partial class QC710110P20 : DevExpress.XtraReports.UI.XtraReport
    {
        public QC710110P20()
        {
            InitializeComponent();
        }

        public QC710110P20(DataParam param)
        {
            InitializeComponent();
            DataLoad(param);
        }

        private void DataLoad(DataParam param)
        {
            try
            {
                GroupHeader1.RepeatEveryPage = true;
                GroupHeader2.RepeatEveryPage = true;
                List<SendDataV2> list = new List<SendDataV2>();

                //테스트중(GlobalVar.EmpNo)
                list.Add(new SendDataV2("USP_QC710110P10_R10", param.GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "P20")
                    .DataTableColumnInputData("EMP_NAME", GlobalVar.EmpNm)
                ));
                //list.Add(new SendDataV2("USP_QC710110P10_R10", param.GetDictionaryToDataTable().SetParaRename()
                //    .DataTableColumnInputData("EMP_NO", GlobalVar.EmpNo)
                //));
                
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataTable dt = rtn.data.GetData(0);
                    DataRow dr = dt.Rows[0];


                    DataSet ds = new DataSet();
                    ds.Tables.Add(rtn.data.GetData(0));
                    ds.Tables.Add(rtn.data.GetData(1));
                    ds.Tables.Add(rtn.data.GetData(2));
                    //ds.Tables.Add(rtn.data.GetData(3));


                    // Relations 및 PrimaryKey 정의
                    ds.Tables[0].TableName = "MST";
                    ds.Tables[1].TableName = "SUB1";
                    //ds.Tables[2].TableName = "SUB2";
                    ds.Tables[2].TableName = "SUB3";
                    //ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["CHK_MD_NO"] };
                    //ds.Tables[1].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["CHK_MD_NO"], ds.Tables[1].Columns["CHK_MD_SQ"] };
                    //ds.Relations.Add("MST_SUB", ds.Tables[0].Columns["CHK_MD_NO"], ds.Tables[1].Columns["CHK_MD_NO"]);
                    //ds.Tables[2].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["CHK_TEMP_NO"], ds.Tables[1].Columns["CHK_TEMP_SQ"] };
                    //ds.Relations.Add("MST_SUB", ds.Tables[0].Columns["CHK_TEMP_NO"], ds.Tables[1].Columns["CHK_TEMP_NO"]);

                    // 최소 로우 숫자
                    //int detailEmptyRowMaxCount = 3;

                    //foreach (DataRow masterRow in ds.Tables[0].Rows)
                    //{
                    //    int subRowCount = ds.Tables[1].AsEnumerable()
                    //        .Count(row => row["CHK_MD_NO"].GetNullToEmpty() == masterRow["CHK_MD_NO"].GetNullToEmpty());
                    //    if (subRowCount < detailEmptyRowMaxCount)
                    //    {
                    //        int addCount = detailEmptyRowMaxCount - subRowCount;

                    //        for (int i = 0; i < addCount; i++)
                    //        {
                    //            DataRow newRow = ds.Tables[1].NewRow();

                    //            newRow["CHK_MD_SQ"] = Guid.NewGuid().ToString().GetHashCode();
                    //            newRow["CHK_MD_NO"] = masterRow["CHK_MD_NO"].GetNullToEmpty();

                    //            ds.Tables[1].Rows.Add(newRow);
                    //        }
                    //    }
                    //}

                    // 최소 로우 숫자2
                    //int detailEmptyRowMaxCount2 = 3;
                    //
                    //foreach (DataRow masterRow in ds.Tables[0].Rows)
                    //{
                    //    int subRowCount = ds.Tables[2].AsEnumerable()
                    //        .Count(row => row["CHK_MD_NO"].GetNullToEmpty() == masterRow["CHK_MD_NO"].GetNullToEmpty());
                    //    if (subRowCount < detailEmptyRowMaxCount2)
                    //    {
                    //        int addCount = detailEmptyRowMaxCount2 - subRowCount;
                    //
                    //        for (int i = 0; i < addCount; i++)
                    //        {
                    //            DataRow newRow = ds.Tables[2].NewRow();
                    //
                    //            newRow["CHK_MD_SQ2"] = Guid.NewGuid().ToString().GetHashCode();
                    //            newRow["CHK_MD_NO"] = masterRow["CHK_MD_NO"].GetNullToEmpty();
                    //
                    //            ds.Tables[2].Rows.Add(newRow);
                    //        }
                    //    }
                    //}



                    this.DataSource = ds;

                }
                this.ShowPreview();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }
        }

        public static ReturnData ProcCall(List<SendDataV2> list)
        {
            using (ReturnData returnData = new ReturnData())
            {
                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();

                    req.ProcParam.sendValueV2 = list;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.Data == null || res.Data.GetData(0) == null && res.Data.GetData(0).Rows.Count < 1)
                        {
                            returnData.success = false;
                        }
                        else
                        {
                            returnData.errorMessages = res.Data.GetDataErrorMessage(null, true);
                            returnData.data = res.Data;
                            if (returnData.errorMessages.Count == 0)
                            {
                                returnData.success = true;
                            }
                            else
                            {
                                returnData.success = false;
                            }
                        }
                    }
                    else
                    {
                        returnData.success = false;
                    }
                }
                catch (Exception)
                {
                    returnData.success = false;
                }
                finally
                {
                    if (req != null) { req.Dispose(); req = null; }
                    if (res != null) { res.Dispose(); res = null; }
                }

                if (!returnData.success && returnData.errorMessages != null && returnData.errorMessages.Count > 0)
                {
                    returnData.errorMessage = string.Join(Environment.NewLine, returnData.errorMessages);
                }

                return returnData;
            }


        }

        private static DataResult ServerProcRequest(DataRequest request)
        {
            try
            {
                return (new ProcHttpClient()).Execute(request);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

    }
}
