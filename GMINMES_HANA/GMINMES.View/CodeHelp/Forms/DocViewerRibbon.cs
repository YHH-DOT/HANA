using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Util.Handler;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace GMINMES.View.Controls
{
    public partial class DocViewerRibbon : DevExpress.XtraEditors.XtraForm
    {

        /// <summary>
        /// 문서(XtraReport 타입)
        /// </summary>
        public object Source
        {
            get { return docViewer.DocumentSource; }
            set
            {
                docViewer.DocumentSource = value;

                if (docViewer.DocumentSource.GetType().Name == "PD210110T10") // 출고요청
                {
                    ribbonPageGroupFax.Visible = true;
                }
                else
                {
                    ribbonPageGroupFax.Visible = false;
                }
            }
        }

        /// <summary>
        /// 팩스제목
        /// </summary>
        public string FaxTitle
        {
            get { return barItemFaxTitle.EditValue.GetNullToEmpty(); }
            set { barItemFaxTitle.EditValue = value; }
        }

        /// <summary>
        /// 팩스수신번호
        /// </summary>
        public string FaxNo
        {
            get { return barItemFaxNo.EditValue.GetNullToEmpty(); }
            set { barItemFaxNo.EditValue = value; }
        }

        /// <summary>
        /// 팩스수신자명
        /// </summary>
        public string FaxRcvNm
        {
            get { return barItemFaxRcvNm.EditValue.GetNullToEmpty(); }
            set { barItemFaxRcvNm.EditValue = value; }
        }

        /// <summary>
        /// 전표종류(10:발주서, 20 :출고지시서)
        /// 팩스 전송시 이력을 추적하기 위해서 필수
        /// </summary>
        public string NoType { get; set; }

        /// <summary>
        /// 전표번호
        /// 팩스 전송시 이력을 추적하기 위해서 필수
        /// </summary>
        public string Key1 { get; set; }

        /// <summary>
        /// 팩스저장경로
        /// </summary>
        public FuncEx.FileMiddlePath FileMiddlePath { get; set; } = FuncEx.FileMiddlePath.Etc;
        public DocViewerRibbon()
        {
            InitializeComponent();
        }

        private void barItemFaxSend_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            bool Success = true;
            List<string> messages = new List<string>();
            try
            {
                string fileName = string.Empty;
                string fileFullName = string.Empty;
                string ourFaxNo = string.Empty;

                if (string.IsNullOrEmpty(FaxNo))
                {
                    throw new Exception("팩스번호를 입력하여 주십시오.");
                }
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_CD1000M0000_R10",
                    new DataTable().RowAdd().DataTableColumnInputData("R_CRUD", "R10")));
                ReturnData rtn = FuncEx.ProcCall(list);

                if (MsgBox.Show("팩스를 발송 하시겠습니까?", "확인!!", MessageBoxButtons.YesNo) ==
                    System.Windows.Forms.DialogResult.Yes)
                {
                    if (rtn.success)
                    {
                        if (rtn.data != null && rtn.data.GetData(0) != null && rtn.data.GetData(0).Rows.Count > 0)
                        {
                            ourFaxNo = rtn.data.GetData(0).Rows[0]["FAXNO"].GetNullToEmpty();
                        }

                        fileName = FaxRcvNm + $"_{EnumHandler.GetDescriptionFromEnumValue(FileMiddlePath)}.pdf";
                        fileFullName = FuncEx.GetFileName(FuncEx.FileMiddlePath.Report, FileMiddlePath, fileName, true);


                        if (Source is XtraReport)
                        {
                            (Source as XtraReport).ExportToPdf(fileFullName);
                        }

                        string receiptNum = APIPopbill.SendFAX(fileFullName, FaxTitle, ourFaxNo, FaxNo, FaxRcvNm);

                        if (!string.IsNullOrEmpty(receiptNum))
                        {
                            Success &= true;

                            if (!string.IsNullOrEmpty(NoType) && !string.IsNullOrEmpty(Key1))
                            {
                                list.Clear();

                                list.Add(new SendDataV2("USP_CD6010M0000_A10", new DataTable().RowAdd()
                                    .DataTableColumnInputData("R_CRUD", "I10")
                                    .DataTableColumnInputData("V_CLS", "10") // 팩스
                                    .DataTableColumnInputData("V_NO_TYPE", NoType) // 전표종류
                                    .DataTableColumnInputData("V_KEY1", Key1)
                                    .DataTableColumnInputData("V_API_KEY1", receiptNum)
                                ));

                                FuncEx.ProcCall(list);

                                if (rtn.success)
                                {

                                }
                            }
                            else
                            {
                                messages.Add(
                                    $"전표종류, 전표번호가 존재하지 않아 팩스 발송 이력데이터를 등록 하지 못 하였습니다.{Environment.NewLine}관리자에게 문의 하여 주십시오.");
                            }

                        }
                        else
                        {
                            messages.Add($"팩스 접수번호가 없습니다.");
                            Success &= false;
                        }

                    }
                }
                else
                    return;
            }
            catch (Exception ex)
            {
                Success = false;
                messages.Add(ex.Message);
            }

            if (Success)
            {
                messages.Insert(0, "발송 하였습니다.");
                MsgBox.Show(string.Join(Environment.NewLine, messages.ToArray()));

            }
            else
            {
                messages.Insert(0, "팩스 발송 중 오류가 발생 하였습니다.");
                MsgBox.ErrorShow(string.Join(Environment.NewLine, messages.ToArray()));
            }
        }
    }
}