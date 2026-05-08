#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QD710110P10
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
    public partial class QD710110P10 : DevExpress.XtraReports.UI.XtraReport
    {

        public QD710110P10(DataParam param)
        {
            InitializeComponent();
            DataLoad(param);
        }

        public void DataLoad(DataParam param)
        {
            try
            {
                GroupHeader1.RepeatEveryPage = true;
                GroupHeader2.RepeatEveryPage = true;
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_QD710110P10_R10", param.GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "P10")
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
                    ds.Tables[1].TableName = "SUB";
                    ds.Tables[2].TableName = "SUB2";
                    ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["CHK_MD_NO"] };
                    ds.Tables[1].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["CHK_MD_NO"], ds.Tables[1].Columns["CHK_MD_SQ"] };
                    ds.Relations.Add("MST_SUB", ds.Tables[0].Columns["CHK_MD_NO"], ds.Tables[1].Columns["CHK_MD_NO"]);
                    ds.Tables[2].PrimaryKey = new DataColumn[] { ds.Tables[2].Columns["CHK_MD_NO"], ds.Tables[2].Columns["CHK_MD_SQ2"] };
                    ds.Relations.Add("MST_SUB1", ds.Tables[0].Columns["CHK_MD_NO"], ds.Tables[2].Columns["CHK_MD_NO"]);


                    //xrTable9.Report.DataSource = ds.Tables[2];

                    DetailReportBand detailReport = this.FindControl("DetailReport", true) as DetailReportBand;
                    detailReport.DataMember = String.Format("{0}.{1}", "MST", "MST_SUB");

                    DetailReportBand detailReport1 = this.FindControl("DetailReport1", true) as DetailReportBand;
                    detailReport1.DataMember = String.Format("{0}.{1}", "MST", "MST_SUB1");

                    // 최소 로우 숫자
                    int detailEmptyRowMaxCount = 3;

                    foreach (DataRow masterRow in ds.Tables[0].Rows)
                    {
                        int subRowCount = ds.Tables[1].AsEnumerable()
                            .Count(row => row["CHK_MD_NO"].GetNullToEmpty() == masterRow["CHK_MD_NO"].GetNullToEmpty());
                        if (subRowCount < detailEmptyRowMaxCount)
                        {
                            int addCount = detailEmptyRowMaxCount - subRowCount;

                            for (int i = 0; i < addCount; i++)
                            {
                                DataRow newRow = ds.Tables[1].NewRow();

                                newRow["CHK_MD_SQ"] = Guid.NewGuid().ToString().GetHashCode();
                                newRow["CHK_MD_NO"] = masterRow["CHK_MD_NO"].GetNullToEmpty();

                                ds.Tables[1].Rows.Add(newRow);
                            }
                        }
                    }

                    // 최소 로우 숫자2
                    int detailEmptyRowMaxCount2 = 3;

                    foreach (DataRow masterRow in ds.Tables[0].Rows)
                    {
                        int subRowCount = ds.Tables[2].AsEnumerable()
                            .Count(row => row["CHK_MD_NO"].GetNullToEmpty() == masterRow["CHK_MD_NO"].GetNullToEmpty());
                        if (subRowCount < detailEmptyRowMaxCount2)
                        {
                            int addCount = detailEmptyRowMaxCount2 - subRowCount;

                            for (int i = 0; i < addCount; i++)
                            {
                                DataRow newRow = ds.Tables[2].NewRow();

                                newRow["CHK_MD_SQ2"] = Guid.NewGuid().ToString().GetHashCode();
                                newRow["CHK_MD_NO"] = masterRow["CHK_MD_NO"].GetNullToEmpty();

                                ds.Tables[2].Rows.Add(newRow);
                            }
                        }
                    }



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

        private void PageHeader_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }

        private GroupHeaderBand GroupHeader2;
        private XRPageInfo xrPageInfo1;
        private XRControlStyle xrControlStyle1;
        private DetailReportBand DetailReport2;
        private DetailBand Detail3;
        private XRTable xrTable10;
        private XRTableRow xrTableRow18;
        private XRTableCell xrTableCell56;
        private XRTableCell xrTableCell57;
        private GroupHeaderBand GroupHeader3;
        private XRTableRow xrTableRow16;
        private XRTableCell xrTableCell51;
        private XRTableCell xrTableCell58;
        private XRTableCell xrTableCell59;
        private XRTableCell xrTableCell60;
    }


}