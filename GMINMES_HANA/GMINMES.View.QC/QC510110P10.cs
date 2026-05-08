using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using GMINMES.Models;
using System.Data;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Bases;
using System.Collections.Generic;
using GMINMES.Win.Reports;
using GMINMES.View.Helper;
using GMINMES.Util;

namespace GMINMES.View.QC
{
    public partial class QC510110P10 : DevExpress.XtraReports.UI.XtraReport
    {
        public QC510110P10(DataParam param, DataTable dtparams)
        {
            InitializeComponent();
            DataLoad(param, dtparams);
        }


        public void DataLoad(DataParam param, DataTable dtparams)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_QC510110L10_R10", dtparams));

                ReturnData rtn = ReportLib.ProcCall(list);

                if (rtn.success)
                {


                    DataSet ds = new DataSet();
                    ds.Tables.Add(rtn.data.GetData(0));
                    ds.Tables.Add(rtn.data.GetData(1));
                    ds.Tables.Add(rtn.data.GetData(2)); //추가
        

                    //// Relations 및 PrimaryKey 정의
                    ds.Tables[0].TableName = "MST";
                    ds.Tables[1].TableName = "SUB1";
                    ds.Tables[2].TableName = "SUB2";  //기준이탈 , 개선조치 추가
                 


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

        //private static DataResult ServerProcRequest(DataRequest request)
        //{
        //    try
        //    {
        //        return (new ProcHttpClient()).Execute(request);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw (ex);
        //    }
        //}

        //public static ReturnData ProcCall(List<SendDataV2> para)
        //{
        //    using (ReturnData returnData = new ReturnData())
        //    {
        //        DataRequest req = null;
        //        DataResult res = null;
        //        try
        //        {
        //            req = new DataRequest();

        //            req.ProcParam.sendValueV2 = para;
        //            res = ServerProcRequest(req);

        //            if (!res.IsError)
        //            {
        //                if (res.Data == null || res.Data.GetData(0) == null && res.Data.GetData(0).Rows.Count < 1)
        //                {
        //                    returnData.success = false;
        //                }
        //                else
        //                {
        //                    returnData.errorMessages = res.Data.GetDataErrorMessage(null, true);
        //                    returnData.data = res.Data;
        //                    if (returnData.errorMessages.Count == 0)
        //                    {
        //                        returnData.success = true;
        //                    }
        //                    else
        //                    {
        //                        returnData.success = false;
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                returnData.success = false;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            returnData.success = false;
        //        }
        //        finally
        //        {
        //            if (req != null) { req.Dispose(); req = null; }
        //            if (res != null) { res.Dispose(); res = null; }
        //        }

        //        if (!returnData.success && returnData.errorMessages != null && returnData.errorMessages.Count > 0)
        //        {
        //            returnData.errorMessage = string.Join(Environment.NewLine, returnData.errorMessages);
        //        }

        //        return returnData;
        //    }
        //}
    
}
}
