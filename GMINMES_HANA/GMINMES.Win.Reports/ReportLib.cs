#region Document Header
/******************************************************************************
 * Class Name	: ReportLib
 * Description	: 보고서 라이브러리
******************************************************************************/
#endregion

using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Util.Handler;
using GMINMES.View;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Win.Utils;
using GMINMES.CL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;


namespace GMINMES.Win.Reports
{
    public static class ReportLib
    {

        //거래처별 연간거래현황 레포트
        public static string RptPsPrint(DataParam parameters, bool isOnlyPdfSave = false)
        {
            string returnFileName = string.Empty;

            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PS210310P10_R10", parameters.GetDictionaryToDataTable().DataTableColumnInputData("R_CRUD", "R10")));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataSet ds = new DataSet();
                    for (var i = 0; i < rtn.data.Count(); i++)
                    {
                        ds.Tables.Add(rtn.data.GetData(i));
                    }

                    PS.PS210310P10 rac = new PS.PS210310P10();
                    rac.DataSource = ds;
                    PageSetting(rac);
                    rac.Margins.Left = 50;

                    if (isOnlyPdfSave)
                    {
                        string vendNm = ds.Tables[0].Rows[0]["VEND_NM"].GetNullToEmpty() + "_연간거래현황.pdf";
                        string fileName = FuncEx.GetFileName(FuncEx.FileMiddlePath.Report, FuncEx.FileMiddlePath.YearSaleStatus, vendNm, true);
                        returnFileName = fileName;
                        rac.ExportToPdf(fileName);
                    }
                    else
                    {
                        rac.ShowPreview();
                    }

                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }

            return returnFileName;
        }

        public static void PS210110P10(DataParam parameters)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                List<SendDataV2> listSub = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PS210110P10_R10", parameters.GetDictionaryToDataTable().DataTableColumnInputData("R_CRUD", "R10")));
                list.Add(new SendDataV2("USP_PS210110P10_R10", parameters.GetDictionaryToDataTable().DataTableColumnInputData("R_CRUD", "R20")));
                //list.Add(new SendDataV2("USP_PS210110P10_R10", parameters.GetDictionaryToDataTable().DataTableColumnInputData("R_CRUD", "R30")));
                //list.Add(new SendDataV2("USP_PS210110P10_R10", parameters.GetDictionaryToDataTable().DataTableColumnInputData("R_CRUD", "R20")));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataSet ds = new DataSet();

                    int DEP_TAMT = 0;
                    for (var i = 0; i < rtn.data.GetData(0).Rows.Count; i++)
                    {
                        if (i == 0)
                        {
                            rtn.data.GetData(i).Columns.Add("DEP_TAMT");
                        }
                        DEP_TAMT = DEP_TAMT.GetIntNullToZero() + rtn.data.GetData(0).Rows[i]["TOTAMT"].GetIntNullToZero();
                        rtn.data.GetData(0).Rows[i]["DEP_TAMT"] = DEP_TAMT;
                    }
                    ds.Tables.Add(rtn.data.GetData(0));
                    ds.Tables.Add(rtn.data.GetData(1));
                    //ds1.Tables.Add(rtn.data.GetData(2));
                    //ds1.Tables.Add(rtn.data.GetData(3));


                    //테이블1의 테이블명과 키값을 설정한다.
                    ds.Tables[0].TableName = "USP_PS210110P10_R10";
                    //ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["EIOB_NO"], ds.Tables[0].Columns["EIOB_DT"] };
                    ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["EIOB_NO"] };

                    //테이블1의 테이블명과 키값을 설정한다.
                    //ds1.Tables[0].TableName = "USP_PS210110P10_R10";
                    ////ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["EIOB_NO"], ds.Tables[0].Columns["EIOB_DT"] };
                    //ds1.Tables[0].PrimaryKey = new DataColumn[] { ds1.Tables[0].Columns["SCLO_DT"] };

                    ////테이블2의 테이블명과 키값을 설정한다.
                    ds.Tables[1].TableName = "USP_PS210110P10_R20";
                    ds.Tables[1].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["EIOB_NO"], ds.Tables[1].Columns["EIOB_SQ"] };
                    //ds.Tables[1].PrimaryKey = new DataColumn[] {  ds.Tables[1].Columns["EIOB_DT"] };

                    //ds1.Tables[1].TableName = "USP_PS210110P10_R20";
                    //ds1.Tables[1].PrimaryKey = new DataColumn[] { ds1.Tables[1].Columns["SCLO_NO"], ds1.Tables[1].Columns["EIOB_NO"], ds1.Tables[1].Columns["SCLO_DT"], ds1.Tables[1].Columns["EIOB_SQ"] };
                    ////ds.Tables[1].PrimaryKey = new DataColumn[] {  ds.Tables[1].Columns["EIOB_DT"] };

                    ////테이블1과 테이블2의 관계를 설정한다.
                    ds.Relations.Add("USP_PS210110P10_R10_USP_PS210110P10_R20", ds.Tables["USP_PS210110P10_R10"].Columns["EIOB_NO"], ds.Tables["USP_PS210110P10_R20"].Columns["EIOB_NO"]);
                    ////ds.Relations.Add("USP_PS210110P10_R10_USP_PS210110P10_R20",
                    ////    new DataColumn[] { ds.Tables["USP_PS210110P10_R10"].Columns["EIOB_NO"], ds.Tables["USP_PS210110P10_R10"].Columns["ITEM_SIZE"] },
                    ////    new DataColumn[] { ds.Tables["USP_PS210110P10_R20"].Columns["EIOB_NO"], ds.Tables["USP_PS210110P10_R20"].Columns["ITEM_SIZE"] });

                    PS.PS210110P10 rac = new PS.PS210110P10();
                    rac.DataSource = ds;
                    PageSetting(rac);
                    rac.Margins.Left = 50;
                    rac.ShowPreview();
                    //PS.PS210210P10 rac1 = new PS.PS210210P10();
                    //rac1.DataSource = ds1;
                    //PageSetting(rac);
                    //rac1.Margins.Left = 50;
                    //rac1.ShowPreview();


                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }

        }

        /// <summary>
        /// 구매발주서
        /// </summary>
        /// <param name="parameters"></param>
        /// <param name="vendNo">거래처번호</param>
        /// <param name="isSendFax">팩스발송 여부</param>
        /// <param name="isSendEmail">메일발송 여부</param>
        public static ReportSend PD210210P10(DataParam parameters, string vendNo = "", bool isSendFax = false, bool isSendEmail = false)
        {
            ReportSend roReportSend = null;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PD210210P10_R10", parameters.GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R10")));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataSet ds = new DataSet();
                    ds.Tables.Add(rtn.data.GetData(0));
                    ds.Tables.Add(rtn.data.GetData(1));

                    // Relations 및 PrimaryKey 정의
                    ds.Tables[0].TableName = "MST";
                    ds.Tables[1].TableName = "SUB";
                    ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["PORD_NO"] };
                    ds.Tables[1].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["PORD_NO"], ds.Tables[1].Columns["PORD_SQ"] };
                    ds.Relations.Add("MST_SUB", ds.Tables[0].Columns["PORD_NO"], ds.Tables[1].Columns["PORD_NO"]);


                    PD.PD210210P10 rac = new PD.PD210210P10();
                    rac.DataSource = ds;
                    PageSetting(rac);

                    if (isSendFax || isSendEmail)
                    {
                        roReportSend = new ReportSend(rac, parameters, vendNo, FuncEx.FileMiddlePath.PurchaseOrderDraft, isSendFax, isSendEmail);
                    }
                    else
                    {
                        rac.ShowPreview();
                    }


                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }

            return roReportSend;
        }

        /// <summary>
        /// 작업지시서
        /// </summary>
        public static void PM150110P10(DataParam parameters, string vendNo = "", bool isSendFax = false, bool isSendEmail = false)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PM150110P10_R10", parameters.GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R10")));
                list.Add(new SendDataV2("USP_PM150110P10_R10", parameters.GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R11")));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataSet ds = new DataSet();
                    ds.Tables.Add(rtn.data.GetData(0));
                    ds.Tables.Add(rtn.data.GetData(1));
                    ds.Tables[1].Columns.Add("PDIR_NO", typeof(string));
                    ds.Tables[0].Columns.Add("BARCODE", typeof(string));

                    ds.Tables[0].Rows[0]["BARCODE"] = "PP" + ds.Tables[0].Rows[0]["PDIR_NO"];

                    foreach (DataRow row in ds.Tables[1].Rows)
                    {
                        //if (row["LVL"].GetIntNullToZero() == 0)
                        //{
                        //    row["ITEM_CD"] = row["PART_CD"];
                        //}
                        row["PDIR_NO"] = ds.Tables[0].Rows[0]["PDIR_NO"];
                        if (row["LVL"].GetIntNullToZero() == 0)
                            row["PART_CD"] = "" + row["PART_CD"];
                        if (row["LVL"].GetIntNullToZero() == 1)
                            row["PART_CD"] = "    " + row["PART_CD"];
                        if (row["LVL"].GetIntNullToZero() == 2)
                            row["PART_CD"] = "        " + row["PART_CD"];
                        if (row["LVL"].GetIntNullToZero() == 3)
                            row["PART_CD"] = "            " + row["PART_CD"];
                    }

                    // Relations 및 PrimaryKey 정의
                    ds.Tables[0].TableName = "MST";
                    ds.Tables[1].TableName = "BOM";
                    ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["PDIR_NO"] };
                    //ds.Tables[1].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["PDIR_NO"], ds.Tables[1].Columns["BKEY"] };
                    ds.Relations.Add("MST_BOM", ds.Tables[0].Columns["PDIR_NO"], ds.Tables[1].Columns["PDIR_NO"]);
                    
                    
                    if (CL_PM150110P10.SetDirPrint(GlobalVar.CorpCd) != "01")
                    {
                        PM.PM150110P10 rac = new PM.PM150110P10();
                        rac.DataSource = ds;
                        PageSetting(rac);
                        rac.Margins.Left = 50;
                        rac.ShowPreview();
                    }
                    else
                    {
                        PM.PM150110P20 rac2 = new PM.PM150110P20();
                        rac2.DataSource = ds;
                        PageSetting(rac2);
                        rac2.Margins.Left = 50;
                        rac2.ShowPreview();
                    }
                    

                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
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
                                faxTitle = "[" + ourCompName + "]" + $"{ EnumHandler.GetDescriptionFromEnumValue(filePath)}";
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
