using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using GMINMES.Models;
using System.Collections.Generic;
using GMINMES.Util;
using GMINMES.View.Bases;
using System.Data;
using System.Linq;
using GMINMES.Win.Comm.HttpClients;

namespace GMINMES.View.QC
{
    public partial class QC610110P10 : DevExpress.XtraReports.UI.XtraReport
    {
        public QC610110P10(DataParam param)
        {
            InitializeComponent();

            DataLoad(param);
        }

        public void DataLoad(DataParam param)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_QC610110L10_R10", param.GetDictionaryToDataTable()
                .SetParaRename()
                .DataTableColumnInputData("V_EMP_NM", Win.Utils.GlobalVar.EmpNm)
                ));

            if (param["R_CRUD"].GetNullToEmpty() == "P10")
            {
                xrTableCell3.Text = "작업지시번호";
            }
            else
            {
                xrTableCell3.Text = "발주전표번호"; 

            }

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                DataSet ds = new DataSet();
                ds.Tables.Add(rtn.data.GetData(0));
                ds.Tables[0].TableName = "MST";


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
