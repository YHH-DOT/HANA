#region Document Header
/******************************************************************************
 * Class Name	: 인쇄
 * Description	: 보고서 라이브러리
 * Created		: 2017.11.22
 * Author		: 유병남
******************************************************************************/
#endregion

using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Util.Handler;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Comm.HttpClients;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GMINMES.View.PM
{
    public partial class PM150110T20 : DevExpress.XtraReports.UI.XtraReport
    {
        List<SubReportInfo> mSubReportInfos = new List<SubReportInfo>();
        public bool OrgDocument { get; set; } = true;

        public PM150110T20()
        {
            InitializeComponent();
        }
        public PM150110T20(DataParam parameters)
        {
            InitializeComponent();
            DataLoad(parameters);
        }

        private void xrPageInfo1_PrintOnPage(object sender, PrintOnPageEventArgs e)         
        {
            if (OrgDocument)
            {
                List<string> pages = (sender as XRPageInfo).Text.Split('/').ToList();

                if (pages[0] == pages[1])
                {
                    List<VisualBrick> brisBricks = new List<VisualBrick>();
                    DevExpress.XtraPrinting.Native.NestedBrickIterator iterator = new DevExpress.XtraPrinting.Native.NestedBrickIterator(this.Pages[e.PageIndex].InnerBricks);
                    while (iterator.MoveNext())
                    {
                        VisualBrick visualBrick = iterator.CurrentBrick as VisualBrick;
                        if (visualBrick != null)
                            brisBricks.Add(visualBrick);

                    }

                    brisBricks.OfType<LabelBrick>().Where(item => (item.BrickOwner).Name == "xrLabel2").First().Text =
                        "(공급받는자용)";

                    SubReportInfo info = new SubReportInfo();

                    PM150110T20 racItem = new PM150110T20();
                    racItem.OrgDocument = false;
                    DataSet dsSub = (this.DataSource as DataSet).Copy();

                    racItem.DataSource = dsSub;
                    racItem.CreateDocument();
                    info.Pages = racItem.Pages;
                    info.PageIndex = e.PageIndex;
                    mSubReportInfos.Add(info);
                }
            }

        }

        private void PM150110T20_AfterPrint(object sender, EventArgs e)
        {
            int seed = 0;

            foreach (SubReportInfo info in mSubReportInfos)
            {
                int insertPageIndex = info.PageIndex + seed + 1;

                foreach (Page page in info.Pages.Reverse())
                {
                    this.Pages.Insert(insertPageIndex, page);
                }

                seed = info.Pages.Count;
            }
        }


        public void DataLoad(DataParam parameters)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PM150110E20_A10", parameters.GetDictionaryToDataTable()
                    .DataTableColumnInputData("R_CRUD", "T10")
                    .DataTableColumnInputData("V_PDIR_NO", parameters.GetValue("PDIR_NO"))
                    .DataTableColumnInputData("V_PDIR_SQ", parameters.GetValue("PDIR_SQ"))));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataSet ds = new DataSet();

                    DataTable dtSub1 = rtn.data.GetData(0);
                    DataTable dtMst = dtSub1.DefaultView.ToTable(true, "A1010", "A1020", "A1030", "A1040", "A1050",
                        "A1060", "A1070", "A1080", "A1090", "K1010");

                    dtMst.TableName = "MST";
                    dtMst.PrimaryKey = new DataColumn[] { dtMst.Columns["K1010"] };

                    dtSub1.TableName = "SUB1";
                    dtSub1.PrimaryKey = new DataColumn[] { dtSub1.Columns["K1010"], dtSub1.Columns["B1010"], dtSub1.Columns["B1020"] };

                    ds.Tables.Add(dtMst);
                    ds.Tables.Add(dtSub1);

                    ds.Relations.Add("MST_SUB1", ds.Tables["MST"].Columns["K1010"], ds.Tables["SUB1"].Columns["K1010"]);


                    PM150110T20 rac = new PM150110T20();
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

        public static DataSet ServerProcRequestToDataSet(string spName, DataParam param)
        {
            DataRequest req = null;
            DataSet ds = new DataSet();

            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.Param = param;

                DataResult result = (new ProcHttpClient()).Execute(req);

                foreach (var item in result.Data)
                {
                    ds.Tables.Add(result.Data[item.Key]);
                }

                return ds;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
            }
        }
        public class ReportSend
        {
            /// <summary>
            /// 레포트 저장 파일명
            /// </summary>
            public string FileName { get; set; }
            /// <summary>
            /// 레포트 저장 파일명(물리경로)
            /// </summary>
            public string FileFullName { get; set; }
            /// <summary>
            /// 발송 팩스 번호
            /// </summary>
            public string FaxNo { get; set; }
            /// <summary>
            /// 발송 메일 주소
            /// </summary>
            public string Email { get; set; }
            /// <summary>
            /// 발송할 팩스번호 DB 필드명
            /// </summary>

            public string FaxFieldName { get; set; }
            /// <summary>
            /// 메일 팩스번호 DB 필드명
            /// </summary>

            public string EmailName { get; set; }

            /// <summary>
            /// 거래처번호
            /// </summary>
            public string VendNo { get; set; }

            /// <summary>
            /// 에러메세지
            /// </summary>
            public string ErrorMessage { get; set; }

            /// <summary>
            /// FAX API 접수번호
            /// </summary>
            public string ReceiptNum { get; set; }


            /// <summary>
            /// 성공여부
            /// </summary>
            public bool Success { get; set; }

            /// <summary>
            /// 파라미터
            /// </summary>
            public DataParam Parameters { get; set; }

            public ReportSend(XtraReport rac, DataParam parameters, string vendNo, FuncEx.FileMiddlePath filePath, bool isSendFax = true, bool isSendEmail = true
                , string faxTitle = ""
                , string emailTitle = ""
                , string emailBody = ""
                , string faxFieldName = "FAXNO"
                , string emailName = "EMAIL1")
            {
                Success = true;
                try
                {
                    Parameters = parameters;
                    FuncEx.FileMiddlePath midlMiddlePath = filePath;
                    string fileName = string.Empty;
                    string vendNm = string.Empty;
                    string fileFullName = string.Empty;
                    string ourFaxNo = string.Empty;
                    string ourEmail = string.Empty;

                    List<SendDataV2> list = new List<SendDataV2>();

                    list.Add(new SendDataV2("USP_CD130110L10_R10", new DataTable().RowAdd().DataTableColumnInputData("V_VEND_NO", vendNo).DataTableColumnInputData("R_CRUD", "R11")));
                    list.Add(new SendDataV2("USP_CD1000M0000_R10", new DataTable().RowAdd().DataTableColumnInputData("R_CRUD", "R10")));
                    ReturnData rtn = ProcCall(list);

                    if (rtn.success)
                    {
                        if (rtn.data != null && rtn.data.GetData(1) != null && rtn.data.GetData(1).Rows.Count > 0)
                        {
                            ourFaxNo = rtn.data.GetData(1).Rows[0]["FAXNO"].GetNullToEmpty();
                            ourEmail = rtn.data.GetData(1).Rows[0]["EMAIL"].GetNullToEmpty();
                        }

                        if (rtn.data != null && rtn.data.GetData(0) != null && rtn.data.GetData(0).Rows.Count > 0)
                        {
                            vendNm = rtn.data.GetData(0).Rows[0]["VEND_NM"].GetNullToEmpty();
                            fileName = vendNm + $"_{EnumHandler.GetDescriptionFromEnumValue(filePath)}.pdf";
                            fileFullName = FuncEx.GetFileName(FuncEx.FileMiddlePath.Report, filePath, fileName, true);

                            if (string.IsNullOrEmpty(faxTitle))
                            {
                                faxTitle = $"[대진브로아]{EnumHandler.GetDescriptionFromEnumValue(filePath)}";
                            }
                            if (string.IsNullOrEmpty(emailTitle))
                            {
                                emailTitle = $"[대진브로아]{EnumHandler.GetDescriptionFromEnumValue(filePath)}";
                            }
                            if (string.IsNullOrEmpty(emailBody))
                            {
                                emailBody = emailTitle;
                            }

                            FileName = fileName;
                            FileFullName = fileFullName;

                            if (isSendFax || isSendEmail)
                            {
                                rac.ExportToPdf(fileFullName);
                            }

                            if (isSendFax)
                            {
                                FaxNo = rtn.data.GetData(0).Rows[0][faxFieldName].GetNullToEmpty();

                                ReceiptNum = APIPopbill.SendFAX(fileFullName, faxTitle, ourFaxNo, FaxNo, vendNm);

                                if (!string.IsNullOrEmpty(ReceiptNum))
                                {
                                    Success &= true;
                                }
                                else
                                {
                                    Success &= true;
                                }
                            }

                            if (isSendEmail)
                            {
                                Email = rtn.data.GetData(0).Rows[0][emailName].GetNullToEmpty();

                                if (string.IsNullOrEmpty(Email))
                                {
                                    Success = false;
                                    ErrorMessage = "발송할 메일 주소가 없습니다.";
                                }
                                else
                                {
                                    Success &= FuncLib.SendMail(null, ourEmail, new string[] { Email }, null, null, emailTitle, emailBody, new string[] { fileFullName });
                                }

                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    ErrorMessage = ex.Message;
                    Success = false;
                }

            }

        }

        public class SubReportInfo
        {
            public string No { get; set; }
            public int PageIndex { get; set; }

            public PageList Pages { get; set; }
        }








    }
}
