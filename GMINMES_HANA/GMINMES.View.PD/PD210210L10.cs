#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD210210L10
// Description  : 발주서리스트
// Create By    : 2016.11.16 안경은
// Modified By  : 2017.08.28 김영회(직납추가)
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Enums;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using System.Threading;
using DevExpress.XtraEditors.Controls;
using DevExpress.Data;
using DevExpress.XtraBars.Ribbon.ViewInfo;
using GMINMES.Util.Handler;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;
using GMINMES.View.GridControls;
using GMINMES.Win.Reports;

namespace GMINMES.View.PD
{
    public partial class PD210210L10 : BaseForm
    {
        private int mFocusedRow = -1;

        #region Constructor
        public PD210210L10()
        {
            InitializeComponent();

            gridList.RowClick += gridList_RowClick;
            gridList2.RowClick += gridList2_RowClick;

            chkSelect.EditValueChanged += (sender, args) =>
            {
                foreach (DataRow row in gridList.DataTable.Rows)
                {
                    row["CHK"] = chkSelect.EditValue;
                }
            };

            //선택발주서 보기(출력물)
            btnSelectedReportView.Click += (sender, args) =>
            {
                DataParam param = new DataParam();
                param.SetValue("PORD_NO", string.Join("|", gridList.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").Select(row => row["PORD_NO"].GetNullToEmpty()).ToArray()));
                ReportLib.ReportSend roReportSend = ReportLib.PD210210P10(param, gridList.GetValue(gridList.FocusedRowHandle, "PORD_VEND_NO").GetNullToEmpty());
            };
            //선택발주서 팩스전송
            /*btnSelectedReportFax.Click += (sender, args) =>
            {
                int seed = 1;
                var sendList = gridList.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

                if (sendList.Count() > 0)
                {
                    if (MsgBox.Show("팩스를 일괄 발송 하시겠습니까?", "확인!!", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                    {
                        foreach (DataRow row in sendList)
                        {
                            SplashManager.ProgressShow(seed, sendList.Count(), $"발주번호 : {row["PORD_NO"]}{Environment.NewLine}구매발주서 팩스 발송 중...", "구매발주서 팩스 발송", (Image)ResourceHandler.GetViewResource("MailSend"));
                            DataParam param = new DataParam();
                            param.SetValue("PORD_NO", row["PORD_NO"].GetNullToEmpty());
                            ReportLib.ReportSend roReportSend = ReportLib.PD210210P10(param, row["PORD_VEND_NO"].GetNullToEmpty(), true, false);

                            if (roReportSend.Success)
                            {
                                List<SendDataV2> list = new List<SendDataV2>();

                                list.Add(new SendDataV2("USP_CD6010M0000_A10", new DataTable().RowAdd()
                                    .DataTableColumnInputData("R_CRUD", "I10")
                                    .DataTableColumnInputData("V_CLS", "10") // 팩스
                                    .DataTableColumnInputData("V_NO_TYPE", "10") // 전표종류
                                    .DataTableColumnInputData("V_KEY1", row["PORD_NO"].GetNullToEmpty())
                                    .DataTableColumnInputData("V_API_KEY1", roReportSend.ReceiptNum)
                                ));

                                ReturnData rtn = ProcCall(list);
                            }

                            seed++;
                        }

                        SplashManager.ProgressClose();
                    }
                }

            };*/
            //선택발주서  전송
            btnSelectedReportEmail.Click += (sender, args) =>
            {
                int seed = 1;
                var sendList = gridList.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

                if (sendList.Count() > 0)
                {
                    if (MsgBox.Show("메일을 일괄 발송 하시겠습니까?", "확인!!", MessageBoxButtons.YesNo) ==
                        System.Windows.Forms.DialogResult.Yes)
                    {
                        foreach (DataRow row in sendList)
                        {
                            SplashManager.ProgressShow(seed, sendList.Count(),
                                $"발주번호 : {row["PORD_NO"]}{Environment.NewLine}구매발주서 메일 발송 중...", "구매발주서 메일 발송",
                                (Image)ResourceHandler.GetViewResource("MailSend"));
                            DataParam param = new DataParam();
                            param.SetValue("PORD_NO", row["PORD_NO"].GetNullToEmpty());
                            ReportLib.ReportSend roReportSend =
                                ReportLib.PD210210P10(param, row["PORD_VEND_NO"].GetNullToEmpty(), false, true);

                            if (roReportSend.Success)
                            {
                                List<SendDataV2> list = new List<SendDataV2>();

                                list.Add(new SendDataV2("USP_CD6010M0000_A10", new DataTable().RowAdd()
                                    .DataTableColumnInputData("R_CRUD", "I10")
                                    .DataTableColumnInputData("V_CLS", "20") // 메일
                                    .DataTableColumnInputData("V_NO_TYPE", "10") // 전표종류
                                    .DataTableColumnInputData("V_KEY1", row["PORD_NO"].GetNullToEmpty())
                                ));

                                ReturnData rtn = ProcCall(list);
                            }

                            seed++;
                        }

                        SplashManager.ProgressClose();
                    }
                }
            };
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = true,
                Preview = true
            });
        }

        protected override void InitCombo()
        {
            try
            {

                lupPordCls.SetDefault();
                lupPordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1180", GlobalVar.CorpCd);

                //직납구분(직납을 사용안해 당사로 초기값 설정)
                lupDireCls.SetDefault();
                lupDireCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1390", GlobalVar.CorpCd);
                lupDireCls.SetSelectedIndex(0);


            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {
            //재직중인 구성원검색
            txtPordEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, txtPordEmpNo.CodeName });

            //거래처검색
            txtPordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, new List<object> { GlobalVar.CorpCd, txtPordVendNo.CodeName });


            txtPordEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtPordEmpNo.CodeId = param["EMP_NO"].ToString();
                    txtPordEmpNo.CodeName = param["EMP_NAME"].ToString();
                    txtPordOrgNo.CodeId = param["ORG_NO"].ToString();
                    txtPordOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            txtPordEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtPordEmpNo.CodeId = "";
                txtPordEmpNo.CodeName = "";
                txtPordOrgNo.CodeId = "";
                txtPordOrgNo.CodeName = "";
            };
            txtPordOrgNo.txtCodeNm.Properties.Buttons.Clear();
            txtPordOrgNo.txtCodeNm.SetEnable(false);

            try
            {
                SetFieldNames();

                datPordDt.EditFrValue = DateTime.Now.AddDays(-7);
                datPordDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void InitGrid()
        {
            try
            {
                gridList.Init();
                gridList.AddColumn("CHK");
                gridList.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridList.AddColumn("PORD_DT", "발주일자", HorzAlignment.Center);
                gridList.AddColumn("PORD_CLS_NM", "발주구분", HorzAlignment.Center);
                gridList.AddColumn("PORD_NM", "발주명칭", false);
                gridList.AddColumn("AMT", "공급가액", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("PORD_ORG_NM", "발주부서");
                gridList.AddColumn("PORD_EMP_NM", "발주담당자", HorzAlignment.Center);
                gridList.AddColumn("PORD_VEND_NM", "발주업체");
                gridList.AddColumn("VEND_REPR", "업체담당자", HorzAlignment.Center);
                gridList.AddColumn("REMK", "비고");
                gridList.AddColumn("PORD_VEND_NO", false);
                gridList.AddColumn("BUTTON_RPT", "발주서", HorzAlignment.Center);
                //gridList.AddColumn("BUTTON_RPT_FAX", "팩스", HorzAlignment.Center);
                gridList.AddColumn("BUTTON_RPT_EMAIL", "메일", HorzAlignment.Center);
                //gridList.AddColumn("FAX_STATUS_VIEW1");
                gridList.AddColumn("MAIL_STATUS_VIEW1");

                gridList.SetRepositoryItemButtonEdit("BUTTON_RPT", true, "구매발주서 보기", DevExpress.Images.ImageResourceCache.Default.GetImage("images/business%20objects/boreport_16x16.png"));
                gridList.SetEditable("BUTTON_RPT");

                //gridList.SetRepositoryItemButtonEdit("BUTTON_RPT_FAX", true, "구매발주서 팩스전송", DevExpress.Images.ImageResourceCache.Default.GetImage("images/print/fax_16x16.png"));
                //gridList.SetEditable("BUTTON_RPT_FAX");

                gridList.SetRepositoryItemButtonEdit("BUTTON_RPT_EMAIL", true, "구매발주서 메일전송", DevExpress.Images.ImageResourceCache.Default.GetImage("images/mail/emailtemplate_16x16.png"));
                gridList.SetEditable("BUTTON_RPT_EMAIL");

                //gridList.SetRepositoryItemButtonEdit("FAX_STATUS_VIEW1", false, "내역보기", DevExpress.Images.ImageResourceCache.Default.GetImage("images/find/find_16x16.png"));
                //gridList.SetEditable("FAX_STATUS_VIEW1");

                gridList.SetRepositoryItemButtonEdit("MAIL_STATUS_VIEW1", false, "내역보기", DevExpress.Images.ImageResourceCache.Default.GetImage("images/find/find_16x16.png"));
                gridList.SetEditable("MAIL_STATUS_VIEW1");

                gridList.MainView.Columns["CHK"].Width = 40;
                gridList.SetRepositoryItemCheckEdit("CHK");
                gridList.SetEditable(new List<string>
                {
                    "CHK"
                });
                ((RepositoryItemButtonEdit)gridList.Columns["BUTTON_RPT"].ColumnEdit).ButtonClick += (sender, args) =>
               {
                   DataParam param = new DataParam();
                   param.SetValue("PORD_NO", gridList.GetValue(gridList.FocusedRowHandle, "PORD_NO"));
                   ReportLib.ReportSend roReportSend = ReportLib.PD210210P10(param, gridList.GetValue(gridList.FocusedRowHandle, "PORD_VEND_NO").GetNullToEmpty());
               };

                //((RepositoryItemButtonEdit)gridList.Columns["FAX_STATUS_VIEW1"].ColumnEdit).ButtonClick += (sender, args) =>
                //{
                //    CodeHelp.FindData(CodeHelpTypeEnum.GetCd6010mFax, new List<object> { GlobalVar.CorpCd, "10", gridList.GetValue(gridList.MainView.FocusedRowHandle, "PORD_NO") });
                //};

                ((RepositoryItemButtonEdit)gridList.Columns["MAIL_STATUS_VIEW1"].ColumnEdit).ButtonClick += (sender, args) =>
                {
                    CodeHelp.FindData(CodeHelpTypeEnum.GetCd6010mEmail, new List<object> { GlobalVar.CorpCd, "10", gridList.GetValue(gridList.MainView.FocusedRowHandle, "PORD_NO") });
                };
                /*
                ((RepositoryItemButtonEdit)gridList.Columns["BUTTON_RPT_FAX"].ColumnEdit).ButtonClick += (sender, args) =>
                {

                    if (MsgBox.Show("팩스를 발송 하시겠습니까?", "확인!!", MessageBoxButtons.YesNo) ==
                        System.Windows.Forms.DialogResult.Yes)
                    {
                        DataParam param = new DataParam();
                        param.SetValue("PORD_NO", gridList.GetValue(gridList.FocusedRowHandle, "PORD_NO"));
                        ReportLib.ReportSend roReportSend =
                            ReportLib.PD210210P10(param,
                                gridList.GetValue(gridList.FocusedRowHandle, "PORD_VEND_NO").GetNullToEmpty(), true);

                        if (roReportSend.Success)
                        {
                            List<SendDataV2> list = new List<SendDataV2>();

                            list.Add(new SendDataV2("USP_CD6010M0000_A10", new DataTable().RowAdd()
                                .DataTableColumnInputData("R_CRUD", "I10")
                                .DataTableColumnInputData("V_CLS", "10") // 팩스
                                .DataTableColumnInputData("V_NO_TYPE", "10") // 전표종류
                                .DataTableColumnInputData("V_KEY1", gridList.GetValue(gridList.FocusedRowHandle, "PORD_NO"))
                                .DataTableColumnInputData("V_API_KEY1", roReportSend.ReceiptNum)
                            ));

                            ReturnData rtn = ProcCall(list);

                            ShowMsgBox("발송 하였습니다.");

                            DataLoad(null);
                        }
                        else
                        {
                            ShowMsgBox(roReportSend.ErrorMessage);
                        }
                    }
                };*/

                ((RepositoryItemButtonEdit)gridList.Columns["BUTTON_RPT_EMAIL"].ColumnEdit).ButtonClick += (sender, args) =>
                {
                    if (MsgBox.Show("메일을 발송 하시겠습니까?", "확인!!", MessageBoxButtons.YesNo) ==
                        System.Windows.Forms.DialogResult.Yes)
                    {
                        DataParam param = new DataParam();
                        param.SetValue("PORD_NO", gridList.GetValue(gridList.FocusedRowHandle, "PORD_NO"));
                        ReportLib.ReportSend roReportSend =
                            ReportLib.PD210210P10(param,
                                gridList.GetValue(gridList.FocusedRowHandle, "PORD_VEND_NO").GetNullToEmpty(), false,
                                true);

                        if (roReportSend.Success)
                        {
                            List<SendDataV2> list = new List<SendDataV2>();

                            list.Add(new SendDataV2("USP_CD6010M0000_A10", new DataTable().RowAdd()
                                .DataTableColumnInputData("R_CRUD", "I10")
                                .DataTableColumnInputData("V_CLS", "20") // 메일
                                .DataTableColumnInputData("V_NO_TYPE", "10") // 전표종류
                                .DataTableColumnInputData("V_KEY1", gridList.GetValue(gridList.FocusedRowHandle, "PORD_NO"))
                            ));

                            ReturnData rtn = ProcCall(list);

                            ShowMsgBox("발송 하였습니다.");

                            DataLoad(null);
                        }
                        else
                        {
                            ShowMsgBox(roReportSend.ErrorMessage);
                        }
                    }
                };

                gridList.BestFitColumns();
                gridList.EmptyDataTableBinding(true);

                gridList2.Init();
                gridList2.AddColumn("PORD_SQ", "발주순번", HorzAlignment.Center);
                gridList2.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridList2.AddColumn("ITEM_NM", "품목명");
                gridList2.AddColumn("ITEM_RV", "품목리비전",false);
                gridList2.AddColumn("ITEM_SIZE", "규격");
                gridList2.AddColumn("SUB_SIZE", "하위규격");
                gridList2.AddColumn("UNIT_NM", "단위");
                gridList2.AddColumn("UNIT_CD", "단위코드", false);
                gridList2.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList2.AddColumn("WGT", "이론중량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList2.AddColumn("REAL_WGT", "실중량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList2.AddColumn("AMT", "공급가액", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList2.AddColumn("PSAG_CLS", "사급구분", false);
                gridList2.AddColumn("PSAG_CLS_NM", "발주사급");
                gridList2.AddColumn("PSAG_WACD", "사급창고코드", false);
                gridList2.AddColumn("PSAG_WACD_NM", "사급창고");
                gridList2.AddColumn("QTY", "발주수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList2.AddColumn("EXC_QTY", "발주환산수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList2.AddColumn("IQTY", "입고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList2.AddColumn("JQTY", "발주잔량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList2.AddColumn("REQ_DT", "납품요구일자", HorzAlignment.Center, FormatType.DateTime, "d");
                gridList2.AddColumn("REQ_POSI", "납품장소");
                gridList2.AddColumn("REMK", "비고");

                gridList2.BestFitColumns();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 로우클릭 //
        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                ShowEdit(gridList.GetValue(e.RowHandle, "PORD_NO"));
            }
        }

        void gridList2_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                ShowEdit(gridList2.GetValue(e.RowHandle, "PORD_NO"));
            }

        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                PD210210E10 form = new PD210210E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            gridList2.DataSource = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_DIRE_CLS", "10"); //직납을 사용하지 않아 10:당사로 디폴트
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210210L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    chkSelect.EditValue = "N";
                    gridList.DataSource = res.GetData(0);
                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridList.BestFitColumns();
                    SetRecords(gridList.TotalRecords, gridList.CurrentRecords);

                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }

        ///마스터 서브 그리드 조회
        protected override void ActSelectedRow(DataParam param, GridEx grid)
        {
            if (grid != gridList)
                return;

            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = param.GetDictionaryToDataTable()
                    .SetParaRename()
                    .DataTableColumnInputData("CORP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("R_CRUD", "R11");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210210L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    gridList2.DataSource = res.GetData(0).GetDataTableColumnConvert("REQ_DT", typeof(DateTime))
                        .GetDataTableColumnConvert("EXC_QTY", typeof(Decimal))
                        .GetDataTableColumnConvert("IQTY", typeof(Decimal))
                        .GetDataTableColumnConvert("JQTY", typeof(Decimal));
                    //잔량구하기
                    gridList2.DataTable.Columns["JQTY"].Expression = "Convert(EXC_QTY - IQTY,System.Decimal)";
                    gridList2.BestFitColumns();
                    SetRecords(gridList2.RecordCount);
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null)
                {
                    res.Dispose();
                    res = null;
                }
                if (req != null)
                {
                    req.Dispose();
                    req = null;
                }
                CloseWait();
            }
        }

        #endregion

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

    }
}