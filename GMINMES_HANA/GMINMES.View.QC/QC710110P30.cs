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
    public partial class QC710110P30 : DevExpress.XtraReports.UI.XtraReport
    {
        public QC710110P30()
        {
            InitializeComponent();
        }

        public QC710110P30(DataParam param)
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
                
                list.Add(new SendDataV2("USP_QC710110P10_R10", param.GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "P30")
                    .DataTableColumnInputData("EMP_NAME", GlobalVar.EmpNm)
                ));

                ReturnData rtn = ProcCall(list);
                if (rtn.success)
                {
                    DataTable dt = rtn.data.GetData(0);
                    DataRow dr = dt.Rows[0];

                    DataSet ds = new DataSet();
                    ds.Tables.Add(rtn.data.GetData(0));
                    ds.Tables.Add(rtn.data.GetData(1));
                    ds.Tables.Add(rtn.data.GetData(2));

                    // Relations 및 PrimaryKey 정의
                    ds.Tables[0].TableName = "MST";
                    ds.Tables[1].TableName = "SUB1";
                    //ds.Tables[2].TableName = "SUB2";
                    ds.Tables[2].TableName = "SUB3";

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
