using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.Util;
using System.Collections.Generic;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Comm.HttpClients;
using System.Data;
using GMINMES.View.PD;
using System.Linq;

namespace GMINMES.View.PM
{
    public partial class PM150112T10 : DevExpress.XtraReports.UI.XtraReport
    {
        List<SubReportInfo> mSubReportInfos = new List<SubReportInfo>();

        public PM150112T10()
        {
            InitializeComponent();
        }

        public PM150112T10(DataParam param)
        {
            InitializeComponent();
            DataLoad(param);
        }

        public void DataLoad(DataParam param)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PM910112L10_R10", param.GetDictionaryToDataTable()
                    .DataTableColumnInputData("R_CRUD", "T10")
                    .DataTableColumnInputData("V_QRY_DT10_ST", param.GetValue("QRY_DT10_ST"))
                    .DataTableColumnInputData("V_QRY_DT10_ED", param.GetValue("QRY_DT10_ED"))));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataSet ds = new DataSet();

                    DataTable dtSub1 = rtn.data.GetData(0);
                    DataTable dtMst = dtSub1.DefaultView.ToTable(true, "A1010");

                    dtMst.TableName = "MST";
                    dtMst.PrimaryKey = new DataColumn[] { dtMst.Columns["A1010"] };

                    dtSub1.TableName = "SUB1";
                    dtSub1.PrimaryKey = new DataColumn[] { dtSub1.Columns["K1010"], dtSub1.Columns["A1010"] };

                    ds.Tables.Add(dtMst);
                    ds.Tables.Add(dtSub1);

                    ds.Relations.Add("MST_SUB1", ds.Tables["MST"].Columns["A1010"], ds.Tables["SUB1"].Columns["A1010"]);

                    PM150112T10 rac = new PM150112T10();

                    

                    rac.DataSource = ds;
                    PageSetting(rac);
                    rac.Margins.Left = 50;
                    rac.ShowPreview();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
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

        /// <summary>
        /// 페이지 A4 및 여백 설정
        /// </summary>
        /// <param name="xRpt"></param>
        public static void PageSetting(DevExpress.XtraReports.UI.XtraReport xRpt)
        {
            xRpt.PaperKind = System.Drawing.Printing.PaperKind.A4;
            xRpt.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter;
            xRpt.Margins.Left = 100;
            xRpt.Margins.Right = 100;
            xRpt.Margins.Top = 150;
            xRpt.Margins.Bottom = 100;
        }

        private void ReportHeader_AfterPrint(object sender, EventArgs e)
        {
            //xrLabel2.Text = Win.Utils.GlobalVar.EmpNm;
        }

        private void ReportHeader_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrLabel2.Text = "출력자 :" + Win.Utils.GlobalVar.EmpNm;
        }
    }
}
