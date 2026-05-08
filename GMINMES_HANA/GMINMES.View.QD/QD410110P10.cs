#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QD410110P10
// Description  : 클레임 관리 일지
// Create By    : 2020-12-09 NDH
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.NativeBricks;
using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.View.Bases;
using GMINMES.Util;
using GMINMES.View.Helper;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View;
using GMINMES.Win.Reports;

namespace GMINMES.View.QD
{
    public partial class QD410110P10 : DevExpress.XtraReports.UI.XtraReport
    {
        private byte[] array;
        private byte[] array2;

        public QD410110P10(DataParam param)
        {
            InitializeComponent();
            DataLoad(param);
        }

        public void DataLoad(DataParam param)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_QD410110P10_R10", param.GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10")
                ));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataTable dt = rtn.data.GetData(0);
                    DataRow dr = dt.Rows[0];

                    array = Convert.FromBase64String(dr["A1080"].GetNullToEmpty());
                    array2 = Convert.FromBase64String(dr["A1090"].GetNullToEmpty());

                    if (array.Count() > 0)
                    {
                        dt.Columns.Add("A1120", typeof(Image));

                        foreach (DataRow row in dt.Rows)
                        {
                            row["A1120"] = FuncEx.StringToImage(row["A1080"].GetNullToEmpty());
                        }
                        xrClaImg.Image = dr["A1120"] as Image;
                    }

                    if (array2.Count() > 0)
                    {
                        dt.Columns.Add("A1130", typeof(Image));

                        foreach (DataRow row in dt.Rows)
                        {
                            row["A1130"] = FuncEx.StringToImage(row["A1090"].GetNullToEmpty());
                        }
                        xrClaUpgImg.Image = dr["A1130"] as Image;
                    }

                    
                        DataSet ds = new DataSet();

                        ds.Tables.Add(dt);

                        ds.Tables[0].TableName = "MST";
                        ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["CLA_NO"] };
                    
                        this.DataSource = ds;

                }
                this.ShowPreview();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }
        }

        private void QD410110P20_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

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


