#region Document Header
/******************************************************************************
 * Class Name	: 인쇄
 * Description	: 보고서 라이브러리
 * Created		: 2017.11.22
 * Author		: 유병남
******************************************************************************/
#endregion

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;

using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using DevExpress.XtraPrinting;

using GMINMES.Models;
using GMINMES.Models.Helper;
using GMINMES.Util;
using GMINMES.View;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Win.Comm.HttpClients;
using System.Drawing.Printing;
using GMINMES.Util.Handler;
using GMINMES.View.Bases;

namespace GMINMES.View.PD
{
    public partial class PD310110T10 : DevExpress.XtraReports.UI.XtraReport
    {
        public PD310110T10()
        {
            InitializeComponent();
        }
        public PD310110T10(DataParam parameters)
        {
            InitializeComponent();
            DataLoad(parameters);
        }
        public void DataLoad(DataParam parameters)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PD310110T10_R10", parameters.GetDictionaryToDataTable()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_EIOB_NO", "201712100007")));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataSet ds = new DataSet();

                    ds.Tables.Add(rtn.data.GetData(0));

                    //테이블1의 테이블명과 키값을 설정한다.
                    ds.Tables[0].TableName = "MST";


                    //테이블1과 테이블2의 관계를 설정한다.

                    PD310110T10 rac = new PD310110T10();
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
                    string ourCompName = string.Empty;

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
                            ourCompName = rtn.data.GetData(1).Rows[0]["CORP_NM"].GetNullToEmpty();
                        }

                        if (rtn.data != null && rtn.data.GetData(0) != null && rtn.data.GetData(0).Rows.Count > 0)
                        {
                            vendNm = rtn.data.GetData(0).Rows[0]["VEND_NM"].GetNullToEmpty();
                            fileName = vendNm + $"_{EnumHandler.GetDescriptionFromEnumValue(filePath)}.pdf";
                            fileFullName = FuncEx.GetFileName(FuncEx.FileMiddlePath.Report, filePath, fileName, true);

                            if (string.IsNullOrEmpty(faxTitle))
                            {
                                faxTitle = "[" + ourCompName + "]" + $"{EnumHandler.GetDescriptionFromEnumValue(filePath)}";
                            }
                            if (string.IsNullOrEmpty(emailTitle))
                            {
                                emailTitle = "[" + ourCompName + "]" + $"{EnumHandler.GetDescriptionFromEnumValue(filePath)}";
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
    }
}
