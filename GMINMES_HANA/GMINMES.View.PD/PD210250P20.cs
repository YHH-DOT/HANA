using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using GMINMES.Models;
using System.Collections.Generic;
using GMINMES.View.Bases;
using GMINMES.Util;
using System.Data;
using System.Linq;
using GMINMES.Win.Comm.HttpClients;

namespace GMINMES.View.PD
{
    public partial class PD210250P20 : DevExpress.XtraReports.UI.XtraReport
    {
        public PD210250P20(DataParam param, DataTable dtparams)
        {
            InitializeComponent();
            DataLoad(param, dtparams);
        }

        public void DataLoad(DataParam param, DataTable dtparams)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PD210250L30_R10", dtparams));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                DataSet ds = new DataSet();
                ds.Tables.Add(rtn.data.GetData(0));
                ds.Tables.Add(rtn.data.GetData(1));
                ds.Tables.Add(rtn.data.GetData(2));

                //// Relations 및 PrimaryKey 정의
                ds.Tables[0].TableName = "MST";
                ds.Tables[1].TableName = "SUB1";
                ds.Tables[2].TableName = "SUB2";


                //ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["K1010"] };
                //ds.Tables[1].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["K1010"], ds.Tables[1].Columns["K1020"] };

                //ds.Relations.Add("MST_SUB1", ds.Tables["MST"].Columns["K1010"], ds.Tables["SUB1"].Columns["K1010"]);

                //#region 빈 로우 추가(공간확보)

                ////최소 로우 숫자
                //int detailEmptyRowMaxCount = 16;

                //foreach (DataRow masterRow in ds.Tables[0].Rows)
                //{
                //    int subRowCount = ds.Tables[1].AsEnumerable()
                //        .Count(row => row["K1010"].GetNullToEmpty() == masterRow["K1010"].GetNullToEmpty());

                //    if (subRowCount < detailEmptyRowMaxCount)
                //    {
                //        int addCount = detailEmptyRowMaxCount - subRowCount;

                //        for (int i = 0; i < addCount; i++)
                //        {
                //            DataRow newRow = ds.Tables[1].NewRow();

                //            newRow["K1020"] = Guid.NewGuid().ToString().GetHashCode();
                //            newRow["K1010"] = masterRow["K1010"].GetNullToEmpty();

                //            ds.Tables[1].Rows.Add(newRow);
                //        }
                //    }
                //}
                //#endregion


                this.DataSource = ds;
            }
            this.ShowPreview();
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

        public static ReturnData ProcCall(List<SendDataV2> para)
        {
            using (ReturnData returnData = new ReturnData())
            {
                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();

                    req.ProcParam.sendValueV2 = para;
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
                catch (Exception ex)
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
    }
}
