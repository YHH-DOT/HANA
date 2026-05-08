using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using GMINPOP.Models;
using GMINPOP.Util;
using GMINPOP.Util.Encrypts;
using GMINPOP.Util.Handler;
using GMINPOP.View.Bases;
using GMINPOP.View.Controls;
using GMINPOP.View.Interfaces;
using GMINPOP.Win.Utils;
using GMINPOP.Win.Utils.Enums;
using GMINPOP.Win.Utils.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GMINPOP.View.POP
{
    public partial class ConfigForm : BasePOPForm, IBaseForm
    {
        #region Member
        public bool isNotSettingInit = false;
        public string isSettingInitMessage = string.Empty;
        List<object> baud = new List<object>() { 75, 110, 134, 150, 300, 600, 1200, 1800, 2400, 4800, 7200, 9600, 14400, 19200, 38400, 57600, 115200, 128000 };
        Control[] controls = null;
        string oldCoprCd = string.Empty;
        #endregion

        public ConfigForm()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            oldCoprCd = GlobalVar.CorpCd;

            InitControl();
            InitSkin();

            btnOk.Click += btnOk_Click;
            btnCancel.Click += btnCancel_Click;

            galleryControl.Gallery.ItemClick += Gallery_ItemClick;


            //WindowsFormsSettings.TouchUIMode = TouchUIMode.True;
            //WindowsFormsSettings.AllowAutoScale = DefaultBoolean.True;


            //WindowsFormsSettings.TouchScaleFactor = 0;
            //WindowsFormsSettings.AllowHoverAnimation = DefaultBoolean.True;
            //WindowsFormsSettings.DefaultPrintFont = AppearanceObject.DefaultFont;
            //WindowsFormsSettings.FocusRectStyle = DevExpress.Utils.Paint.DXDashStyle.Solid;
            //WindowsFormsSettings.SetDPIAware()


            //if (GlobalVar.CorpCd != "1000")
            //{
            //    lcGroupBarcode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //}


            //바코드 발행 탭 사용 안 함
            lcGroupBarcode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            //바코드 발행 사용 할때 아래 주석 풀면 됨
            //DataTable dataTable = CodeHelp.FindList(CodeHelpTypeEnum.GetEtcinfo, GlobalVar.CorpCd, "LOT", "USEYN");

            //if(dataTable != null && dataTable.Rows.Count > 0)
            //{
            //    if(dataTable.Rows[0].Field<string>("VALUE") == "Y")
            //    {
            //        lcGroupBarcode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            //    }
            //}
            


            this.Shown += (object sender, EventArgs e) =>
            {
                gridBarcodeList.ShowGroupPanel = false;
            };

        }

        private void gridBarcodeList_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            string lotNo = string.Empty;

            if (e.Button == MouseButtons.Left && e.Clicks == 1)
            {
                if (e.RowHandle < 0) return;
                lotNo = gridBarcodeList.GetValue(gridBarcodeList.FocusedRowHandle, "LOT_NO").GetNullToEmpty();
                txtLotNo1.EditValue = lotNo.Substring(0, lotNo.Length - 4);
                txtLotNo2.EditValue = lotNo.Substring(lotNo.Length - 4);

                try
                {
                    List<SendDataV2> list = new List<SendDataV2>();
                    list.Add(new SendDataV2("USP_POP_BARCODE_SETUP", new DataTable().RowAdd()
                                           .DataTableColumnInputData("R_CRUD", "R20")
                                           .DataTableColumnInputData("V_LOT_NO", lotNo)
                                         ));

                    ReturnData rtn = ProcCall(list);

                    if (rtn.success)
                    {
                        lupBarcodeItem.CodeId = rtn.data.GetData(0).Rows[0]["ITEM_CD"];
                        lupBarcodeItem.CodeName = rtn.data.GetData(0).Rows[0]["ITEM_NM"];
                        lupBarcodeRv.EditValue = rtn.data.GetData(0).Rows[0]["ITEM_RV"];
                        spnBarcodeItemQty.EditValue = rtn.data.GetData(0).Rows[0]["QTY"];
                        spnBarcodeItemQty.ReadOnly = true;
                    }
                }
                catch (Exception ex)
                {
                    ShowErrBox("바코드 선택 오류");
                }
            }
        }

        private void Gallery_ItemClick(object sender, DevExpress.XtraBars.Ribbon.GalleryItemClickEventArgs e)
        {
            foreach (Form item in Application.OpenForms.OfType<XtraForm>())
            {
                Control[] controls = item.Controls.OfType<LayoutControlEx>().First().GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

                controls.CallMethod("InitStyle");
            }

            controls.CallMethod("InitStyle");
        }

        protected override void DataInit()
        {
            base.DataInit();

            if (isNotSettingInit && !string.IsNullOrEmpty(isSettingInitMessage))
            {
                ShowMsgBox(isSettingInitMessage);
            }
        }
        private void InitControl()
        {
            lcTab.SelectedTabPageIndex = 0;

            cboTouchUIMode.Properties.Items.AddEnum(typeof(TouchUIMode));
            cboAutoScaleMode.Properties.Items.AddEnum(typeof(AutoScaleMode));

            cboTouchUIMode.EditValue = GlobalVar.TouchUIMode;
            cboAutoScaleMode.EditValue = GlobalVar.AutoScaleMode;

            chkKeypad.YText = "사용";
            chkKeypad.NText = "미사용";
            chkKeypad.EditValue = "Y";
            chkKeypad.Properties.AllowGrayed = false;

            txtLotNo2.ReadOnly = true;
            spnBarcodeItemQty.ReadOnly = false;

            chkKeypad.EditValue = GlobalVar.isShowKeypad.GetNullToEmpty();

            spnPubCount.EditValue = GlobalVar.PubCount;
            rdoPrintCls.EditValue = GlobalVar.PrintCls;
            spnRefresh.EditValue = GlobalVar.RefreshTime;

            memPrintCommand.Text = GlobalVar.LabelCommand;

            string[] sPorts = SerialPort.GetPortNames();

            foreach (var item in controls.Where(item => item.Tag.GetNullToEmpty() == "BAUD RATE").OfType<ComboBoxEditEx>().ToList())
            {
                item.Items.Clear();
                item.Items.AddRange(baud.ToArray());
                item.SelectedItem = 9600;
            }


            foreach (var item in controls.Where(item => item.Tag.GetNullToEmpty() == "PORT").OfType<ComboBoxEditEx>().ToList())
            {
                item.Items.Clear();
                item.Items.Add("None");
                if (sPorts.Length > 0)
                {
                    item.Items.AddRange(sPorts);
                    item.SelectedIndex = 0;
                }
            }

            foreach (var item in controls.Where(item => item.Tag.GetNullToEmpty() == "PARITY").OfType<ComboBoxEditEx>().ToList())
            {
                item.Items.Clear();
                foreach (string s in Enum.GetNames(typeof(Parity)))
                {
                    item.Items.Add(s);
                }
                item.SelectedIndex = 0;
            }
            foreach (var item in controls.Where(item => item.Tag.GetNullToEmpty() == "DATA BITS").OfType<ComboBoxEditEx>().ToList())
            {
                item.Items.Clear();
                item.Items.Add(5);
                item.Items.Add(6);
                item.Items.Add(7);
                item.Items.Add(8);
                item.SelectedItem = 8;
            }
            foreach (var item in controls.Where(item => item.Tag.GetNullToEmpty() == "STOP BITS").OfType<ComboBoxEditEx>().ToList())
            {
                item.Items.Clear();
                item.Items.Add((decimal)1);
                item.Items.Add((decimal)1.5);
                item.Items.Add((decimal)2);
                item.SelectedItem = 1;
            }

            lupCorpCd.SetDefault();
            lupCorpCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCompanies);
            if (lupCorpCd.RowCount > 0) lupCorpCd.SelectedIndex = 0;

            // 일반회사 유병남 2019-01-03
            /*
            lupWaCd.SetDefault();
            lupWaCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
            if (lupWaCd.RowCount > 0) lupWaCd.SelectedIndex = 0;
            */
            lupWaCd.SetDefault();
            lupWaCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1091", GlobalVar.CorpCd);
            if (lupWaCd.RowCount > 0) lupWaCd.SelectedIndex = 0;

            lupBarcodeItem.SetInit(CodeHelpTypeEnum.GetPd1000mv4, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, lupBarcodeItem.CodeName });

            spnBarcodeItemQty.EditValue = 0;
            txtBarcodeItem.SetEnable();

            // 유병남코멘트처리
            //DataTable dtBarcodeItem = CodeHelp.FindList(CodeHelpTypeEnum.GetPd1000m, GlobalVar.CorpCd).GetColumnFilter("CUST_ITEM_CD", "ITEM_NM");
            //lupBarcodeItem.DataSource = dtBarcodeItem;
            //lupBarcodeItem.Properties.DisplayMember = "ITEM_NM";
            //lupBarcodeItem.Properties.ValueMember = "CUST_ITEM_CD";
            //lupBarcodeItem.Properties.BestFitMode = BestFitMode.BestFitResizePopup;

            // 유병남코멘트처리
            //DataTable dtBarcodePart = CodeHelp.FindList(CodeHelpTypeEnum.GetRm1000mv2, GlobalVar.CorpCd).GetColumnFilter("CUST_PART_CD", "PART_NM");
            //lupBarcodePart.DataSource = dtBarcodePart;
            //lupBarcodePart.Properties.DisplayMember = "PART_NM";
            //lupBarcodePart.Properties.ValueMember = "CUST_PART_CD";
            //lupBarcodePart.Properties.BestFitMode = BestFitMode.BestFitResizePopup;

            //로트번호 채번하는 부분 진행중


            //    lotNo = $"LOT{year}{month}{day}01A1CC";

            //txtLotNo1.Text = lotNo;
            //spnBarcodeStartReel.EditValue = 1;
            //memBarcodeFull.Text = GlobalVar.LabelCommand;


            gridBarcodeList.AddColumn("LOT_NO", "바코드");
            gridBarcodeList.AddColumn("LOT_STDT", "생성일자");
            gridBarcodeList.AddColumn("COMMAND", "명령어", false);

            gridBarcodeList.BestFitColumns();

            memBarcodeFull.Text = "^XA ^BY3,3.0,50^FS ^FO140,50^A1N,20,20^FD[ITEM_CD]^FS ^FO80,100^BCN,100,Y,N^FD[BARCODE]^FS ^XZ";

            lupBarcodeItem.EditValueChanged += (object value) =>
            {
                spnBarcodeItemQty.EditValue = '0';
                spnBarcodeItemQty.ReadOnly = false;
                //txtBarcodeItem.Text = lupBarcodeItem.EditValue.GetNullToEmpty();
                DataParam param = value as DataParam;
                DataTable dt = new DataTable();

                if (param != null)
                {
                    lupBarcodeItem.CodeId = param["ITEM_CD"].GetNullToEmpty();
                    lupBarcodeItem.CodeName = param["ITEM_NM"].GetNullToEmpty();
                    lupBarcodeRv.EditValue = param["ITEM_RV"].GetNullToEmpty();

                    //우측 그리드 데이터 로드
                    BarCodeDataLoad(lupBarcodeItem.CodeId.GetNullToEmpty(), lupBarcodeRv.EditValue.GetNullToEmpty());

                    //로트 번호 자동채번
                    dt = BarCodeSetUp(lupBarcodeItem.CodeId.GetNullToEmpty(), lupBarcodeRv.EditValue.GetNullToEmpty());

                    if (dt != null)
                    {
                        txtLotNo1.EditValue = dt.Rows[0]["RTN_KEY"].GetNullToEmpty();
                        txtLotNo2.EditValue = dt.Rows[0]["RTN_SQ"].GetNullToEmpty();
                    }
                    else
                    {
                        ShowMsgBox("제품 선택 중 오류발생");
                        return;
                    }

                }

                if (param == null || value == DBNull.Value || string.IsNullOrEmpty(value.ToString()))
                {
                    lupBarcodeItem.CodeId = null;
                    lupBarcodeItem.CodeName = null;
                    lupBarcodeRv.EditValue = null;
                    spnBarcodeItemQty.EditValue = '0';
                    txtLotNo1.EditValue = null;
                    txtLotNo2.EditValue = null;
                    spnBarcodeItemQty.ReadOnly = false;
                }
            };
        }

        private void BarCodeDataLoad(string itemCd, string itemRv)
        {
            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_POP_BARCODE_SETUP", new DataTable().RowAdd()
                                   .DataTableColumnInputData("R_CRUD", "R10")
                                   .DataTableColumnInputData("V_ITEM_CD", itemCd)
                                   .DataTableColumnInputData("V_ITEM_RV", itemRv)
                                 ));

            ReturnData rtn = ProcCall(list);
            if (rtn.success)
            {
                gridBarcodeList.DataSource = rtn.data.GetData(0);
            }
            else
            {
                ShowErrBox("바코드 리스트 로드 실패");
            }
        }

        private DataTable BarCodeSetUp(string itemCd, string itemRv)
        {

            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_POP_BARCODE_SETUP", new DataTable().RowAdd()
                                   .DataTableColumnInputData("R_CRUD", "R10")
                                   .DataTableColumnInputData("V_ITEM_CD", itemCd)
                                   .DataTableColumnInputData("V_ITEM_RV", itemRv)
                                 ));

            ReturnData rtn = ProcCall(list);
            if (rtn.success)
            {
                return rtn.data.GetData(1);
            }
            else
            {
                return null;
            }
        }

        void InitSkin()
        {
            UserLookAndFeel.Default.SetSkinStyle(GlobalVar.SkinName);
            SkinHelper.InitSkinGallery(galleryControl, true);
        }

        void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        void btnOk_Click(object sender, EventArgs e)
        {
            bool reStart = false;
            /* 유병남 2019-01-03
            if (oldCoprCd != lupCorpCd.EditValue.GetNullToEmpty())
            {
                reStart = true;
            }

            if (reStart)
            {
                if (ShowMsgResultBox($"저장시 프로그램을 재시작 합니다.{Environment.NewLine}저장 하시겠습니까?{Environment.NewLine}재시작 후 창고코드 설정 및 기타 환경값을 다시 확인하여 주십시오.") != DialogResult.Yes)
                {
                    return;
                }
            }
            */

            RegistryHandler.SetValue(Consts.LoginInfoPath, "CID", AES.AESEncrypt128(lupCorpCd.EditValue.ToString(), null));
            GlobalVar.CorpCd = lupCorpCd.EditValue.ToString();
            GlobalVar.CorpNm = lupCorpCd.Text;

            GlobalVar.Culture = txtCulture.EditValue.ToString();
            GlobalVar.FontName = txtFont.EditValue.ToString();
            GlobalVar.FontSize = Convert.ToSingle(spnFontSize.EditValue);

            //GlobalVar.MainFormStyle = (rdgFormStyle.EditValue.ToString().Equals("Ribbon")) ? MainFormStyle.Ribbon : MainFormStyle.General;
            //GlobalVar.OpenFormStyle = (rdgSubFormStyle.EditValue.ToString().Equals("Docking")) ? OpenFormStyle.Docking : OpenFormStyle.Floating;

            GlobalVar.SkinName = UserLookAndFeel.Default.SkinName;

            GlobalVar.IsReal = rdgServerMode.EditValue.ToString();

            GlobalVar.WebServerMode = rgWebServerMode.EditValue.ToString();
            GlobalVar.TestServerURI = txtTestServerUri.EditValue.ToString();
            GlobalVar.RealServerURI = txtRealServerUri.EditValue.ToString();
            GlobalVar.DebugServerURI = txtDebugServerURI.EditValue.ToString();

            GlobalVar.Port1Port = cboScan1Port.SelectedItem.GetNullToEmpty();
            GlobalVar.Port1Baud = cboScan1Baud.SelectedItem.GetIntNullToZero();
            GlobalVar.Port1DataBit = cboScan1Data.SelectedItem.GetIntNullToZero();
            GlobalVar.Port1StopBit = cboScan1Stop.SelectedItem.GetNullToZero();
            GlobalVar.Port1Parity = cboScan1Parity.SelectedItem.GetNullToEmpty();

            GlobalVar.Port2Port = cboScan2Port.SelectedItem.GetNullToEmpty();
            GlobalVar.Port2Baud = cboScan2Baud.SelectedItem.GetIntNullToZero();
            GlobalVar.Port2DataBit = cboScan2Data.SelectedItem.GetIntNullToZero();
            GlobalVar.Port2StopBit = cboScan2Stop.SelectedItem.GetNullToZero();
            GlobalVar.Port2Parity = cboScan2Parity.SelectedItem.GetNullToEmpty();

            GlobalVar.Port3Port = cboPrinterPort.SelectedItem.GetNullToEmpty();
            GlobalVar.Port3Baud = cboPrinterBaud.SelectedItem.GetIntNullToZero();
            GlobalVar.Port3DataBit = cboPrinterData.SelectedItem.GetIntNullToZero();
            GlobalVar.Port3StopBit = cboPrinterStop.SelectedItem.GetNullToZero();
            GlobalVar.Port3Parity = cboPrinterParity.SelectedItem.GetNullToEmpty();

            GlobalVar.Port4Port = cboWeight1Port.SelectedItem.GetNullToEmpty();
            GlobalVar.Port4Baud = cboWeight1Baud.SelectedItem.GetIntNullToZero();
            GlobalVar.Port4DataBit = cboWeight1Data.SelectedItem.GetIntNullToZero();
            GlobalVar.Port4StopBit = cboWeight1Stop.SelectedItem.GetNullToZero();
            GlobalVar.Port4Parity = cboWeight1Parity.SelectedItem.GetNullToEmpty();

            GlobalVar.Port5Port = cboWeight2Port.SelectedItem.GetNullToEmpty();
            GlobalVar.Port5Baud = cboWeight2Baud.SelectedItem.GetIntNullToZero();
            GlobalVar.Port5DataBit = cboWeight2Data.SelectedItem.GetIntNullToZero();
            GlobalVar.Port5StopBit = cboWeight2Stop.SelectedItem.GetNullToZero();
            GlobalVar.Port5Parity = cboWeight2Parity.SelectedItem.GetNullToEmpty();

            GlobalVar.isShowKeypad = chkKeypad.EditValue.GetNullToEmpty();


            AppearanceObject.DefaultFont = new Font(GlobalVar.FontName, GlobalVar.FontSize);
            UserLookAndFeel.Default.SetSkinStyle(GlobalVar.SkinName);

            GlobalVar.TouchUIMode = WindowsFormsSettings.TouchUIMode = (TouchUIMode)cboTouchUIMode.EditValue;

            foreach (Form item in Application.OpenForms.OfType<XtraForm>())
            {
                item.AutoScaleMode = (AutoScaleMode)cboAutoScaleMode.EditValue;
                Control[] controls = item.Controls.OfType<LayoutControlEx>().First().GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

                controls.CallMethod("InitStyle");
            }
            GlobalVar.AutoScaleMode = (AutoScaleMode)cboAutoScaleMode.EditValue;

            GlobalVar.PubCount = spnPubCount.EditValue.GetIntNullToZero();
            GlobalVar.PrintDelay = 500;
            GlobalVar.PrintCls = rdoPrintCls.EditValue.GetNullToEmpty();
            GlobalVar.WaCd = lupWaCd.EditValue.GetNullToEmpty();
            GlobalVar.WaNm = lupWaCd.Text;

            //피엔씨코리아 POP 컴퓨터마다 라인 설정. POR1 = '', POP2 = 02, POP03 = 03
            //공백시 모든 라인 출력 가능
            DataRowView dr = (DataRowView)lupWaCd.GetSelectedDataRow();
            GlobalVar.LineCls = dr == null ? string.Empty : dr.Row.Field<string>("CD_V1").ToString();

            controls.CallMethod("InitStyle");

            SettingHelper.SetSettings();

            InitEquip();

            #region DB처리

            if (memPrintCommand.Text.Length > 10)
            {
                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();

                    DataTable dtSave1 = new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_CLS1", "PRINT")
                        .DataTableColumnInputData("V_CLS2", "LABEL")
                        .DataTableColumnInputData("V_VAR1", memPrintCommand.Text)
                        ;


                    dynamic sendValue = new ExpandoObject();

                    if (oldCoprCd == GlobalVar.CorpCd)
                    {
                        if (memPrintCommand.Text != "")
                        {
                            sendValue.Tool_ETCINFO = dtSave1;
                        }
                    }

                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                        if (errorMessages.Count == 0)
                        {
                            GlobalVar.LabelCommand = memPrintCommand.Text;
                        }
                        else
                        {
                            Message = LogMessage(FuncEx.LogType.ERROR, string.Join(Environment.NewLine, errorMessages));
                        }

                    }
                    else
                    {
                        Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                }
                catch (Exception ex)
                {
                    ShowErrBox(ex);
                }
                finally
                {
                    if (req != null) { req.Dispose(); req = null; }
                    if (res != null) { res.Dispose(); res = null; }
                }
            }

            #endregion

            if (this.Modal)
            {
                this.DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                Close();
            }


            if (reStart)
            {
                Application.Exit();
                Application.Restart();
            }
            else
            {
                Message = LogMessage(FuncEx.LogType.NORMAL, "환경값을 저장 하였습니다.");
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            txtCulture.EditValue = GlobalVar.Culture;
            txtFont.EditValue = AppearanceObject.DefaultFont.FontFamily.Name;
            spnFontSize.EditValue = AppearanceObject.DefaultFont.SizeInPoints;

            string cid = RegistryHandler.GetValue(Consts.LoginInfoPath, "CID");
            if (!String.IsNullOrEmpty(cid))
                lupCorpCd.EditValue = AES.AESDecrypt128(cid, null);

            //rdgFormStyle.EditValue = GlobalVar.MainFormStyle.ToString();
            //rdgSubFormStyle.EditValue = GlobalVar.OpenFormStyle.ToString();

            rdgServerMode.EditValue = GlobalVar.IsReal;
            rgWebServerMode.EditValue = GlobalVar.WebServerMode;
            txtTestServerUri.EditValue = GlobalVar.TestServerURI;
            txtRealServerUri.EditValue = GlobalVar.RealServerURI;
            txtDebugServerURI.EditValue = GlobalVar.DebugServerURI;

            cboScan1Port.SelectedItem = GlobalVar.Port1Port;
            cboScan1Baud.SelectedItem = GlobalVar.Port1Baud;
            cboScan1Data.SelectedItem = GlobalVar.Port1DataBit;
            cboScan1Stop.SelectedItem = GlobalVar.Port1StopBit;
            cboScan1Parity.SelectedItem = GlobalVar.Port1Parity;

            cboScan2Port.SelectedItem = GlobalVar.Port2Port;
            cboScan2Baud.SelectedItem = GlobalVar.Port2Baud;
            cboScan2Data.SelectedItem = GlobalVar.Port2DataBit;
            cboScan2Stop.SelectedItem = GlobalVar.Port2StopBit;
            cboScan2Parity.SelectedItem = GlobalVar.Port2Parity;

            cboPrinterPort.SelectedItem = GlobalVar.Port3Port;
            cboPrinterBaud.SelectedItem = GlobalVar.Port3Baud;
            cboPrinterData.SelectedItem = GlobalVar.Port3DataBit;
            cboPrinterStop.SelectedItem = GlobalVar.Port3StopBit;
            cboPrinterParity.SelectedItem = GlobalVar.Port3Parity;

            cboWeight1Port.SelectedItem = GlobalVar.Port4Port;
            cboWeight1Baud.SelectedItem = GlobalVar.Port4Baud;
            cboWeight1Data.SelectedItem = GlobalVar.Port4DataBit;
            cboWeight1Stop.SelectedItem = GlobalVar.Port4StopBit;
            cboWeight1Parity.SelectedItem = GlobalVar.Port4Parity;

            cboWeight2Port.SelectedItem = GlobalVar.Port5Port;
            cboWeight2Baud.SelectedItem = GlobalVar.Port5Baud;
            cboWeight2Data.SelectedItem = GlobalVar.Port5DataBit;
            cboWeight2Stop.SelectedItem = GlobalVar.Port5StopBit;
            cboWeight2Parity.SelectedItem = GlobalVar.Port5Parity;

            lupWaCd.EditValue = GlobalVar.WaCd;

        }

        protected override void OnFormClosing(System.Windows.Forms.FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }

        private void btnScan1Open_Click(object sender, EventArgs e)
        {
            string returnMessage = PortOpen(portScan1, cboScan1Port, cboScan1Baud, cboScan1Data, cboScan1Stop, cboScan1Parity);
            ShowMsgBox(returnMessage);
        }

        private void btnScan2Open_Click(object sender, EventArgs e)
        {
            string returnMessage = PortOpen(portScan2, cboScan2Port, cboScan2Baud, cboScan2Data, cboScan2Stop, cboScan2Parity);
            ShowMsgBox(returnMessage);
        }

        private void btnPrinterOpen_Click(object sender, EventArgs e)
        {
            string returnMessage = PortOpen(portPrint, cboPrinterPort, cboPrinterBaud, cboPrinterData, cboPrinterStop, cboPrinterParity);
            ShowMsgBox(returnMessage);
        }

        private void btnWeight1Open_Click(object sender, EventArgs e)
        {
            string returnMessage = PortOpen(portWeight1, cboWeight1Port, cboWeight1Baud, cboWeight1Data, cboWeight1Stop, cboWeight1Parity);
            ShowMsgBox(returnMessage);
        }

        private void btnWeight2Open_Click(object sender, EventArgs e)
        {
            string returnMessage = PortOpen(portWeight2, cboWeight2Port, cboWeight2Baud, cboWeight2Data, cboWeight2Stop, cboWeight2Parity);
            ShowMsgBox(returnMessage);
        }

        private void btnScan1Close_Click(object sender, EventArgs e)
        {
            string returnMessage = PortClose(portScan1);
            ShowMsgBox(returnMessage);
        }

        private void btnScan2Close_Click(object sender, EventArgs e)
        {
            string returnMessage = PortClose(portScan2);
            ShowMsgBox(returnMessage);
        }

        private void btnPrinterClose_Click(object sender, EventArgs e)
        {
            string returnMessage = PortClose(portPrint);
            ShowMsgBox(returnMessage);
        }

        private void btnWeight1Close_Click(object sender, EventArgs e)
        {
            string returnMessage = PortClose(portWeight1);
            ShowMsgBox(returnMessage);
        }

        private void btnWeight2Close_Click(object sender, EventArgs e)
        {
            string returnMessage = PortClose(portWeight2);
            ShowMsgBox(returnMessage);
        }

        public void Port1Rcv(string data)
        {
            memScan1Output.Text += (data + Environment.NewLine);
        }

        public void Port2Rcv(string data)
        {
            memScan2Output.Text += (data + Environment.NewLine);
        }

        public void Port3Rcv(string data)
        {

        }

        private void btnPrinterPushlish_Click(object sender, EventArgs e)
        {
            PortWrite(portPrint, memPrinterInput.Text);
        }

        private void layoutControlItem34_DoubleClick(object sender, EventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
            {
                layoutControlGroup7.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
        }

        private void btnBarcodeGen_Click(object sender, EventArgs e)
        {
            string lotNo = string.Empty;
            lotNo = txtLotNo1.Text + txtLotNo2.Text;

            if (lupBarcodeItem.CodeId.GetNullToEmpty() == string.Empty)
            {
                Message = LogMessage(FuncEx.LogType.ERROR, $"품목을 선택하여 주십시오.");
                return;
            }
            //if (spnBarcodeReelQty.EditValue.GetIntNullToZero() < 1)
            //{
            //    Message = LogMessage(FuncEx.LogType.ERROR, $"발행 수량을 입력하여 주십시오.");
            //    return;
            //}

            if (txtLotNo1.EditValue.GetNullToEmpty() == string.Empty)
            {
                Message = LogMessage(FuncEx.LogType.ERROR, $"로트 번호를 입력하여 주십시오.");
                return;
            }

            if (spnBarcodeItemQty.EditValue.GetNullToZero() < 1)
            {
                Message = LogMessage(FuncEx.LogType.ERROR, $"제품 수량이 0일때는 바코드를 생성할 수 없습니다.");
                return;
            }
            if (gridBarcodeList.DataTable.AsEnumerable().Where(row => row["LOT_NO"].GetNullToEmpty() == lotNo).Any())
            {
                Message = LogMessage(FuncEx.LogType.ERROR, $"중복된 로트번호 입니다.");
                return;
            }
            try
            {
                //수동생성은 생성정보를 같이 생성해야 나중에 찾을 수 있음
                //GUID사용

                Guid guid = Guid.NewGuid();
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_LOT_CREATE", new DataTable().RowAdd()
                                       .DataTableColumnInputData("R_CLS", "20")
                                       .DataTableColumnInputData("V_DIV_TOT", spnBarcodeItemQty.EditValue)
                                       .DataTableColumnInputData("V_ITEM_CD", lupBarcodeItem.CodeId)
                                       .DataTableColumnInputData("V_ITEM_RV", lupBarcodeRv.EditValue)
                                       .DataTableColumnInputData("V_CUST_LOT_NO", txtLotNo1.Text)
                                       .DataTableColumnInputData("V_GEN_ID",guid)
                                     ));

                ReturnData rtn = ProcCall(list);
                if (rtn.success)
                {
                    ShowMsgBox("바코드가 생성되었습니다.");

                    List<SendDataV2> list2 = new List<SendDataV2>();
                    list2.Add(new SendDataV2("USP_LOT_RNP", new DataTable().RowAdd()
                                           .DataTableColumnInputData("R_CLS", "90")
                                           .DataTableColumnInputData("V_QTY", spnBarcodeItemQty.EditValue)
                                           .DataTableColumnInputData("V_CUST_LOT_NO", txtLotNo1.Text)
                                           .DataTableColumnInputData("V_GEN_ID",guid)
                                         ));

                    ReturnData rtn2 = ProcCall(list2);
                    if (rtn2.success)
                    {
                        BarCodeDataLoad(lupBarcodeItem.CodeId.GetNullToEmpty(), lupBarcodeRv.EditValue.GetNullToEmpty());
                    }
                }

            }
            catch (Exception)
            {
                ShowErrBox("바코드 생성 중 오류 발생");
            }
            //try
            //{
            //    if (txtBarcodeItem.Text.Length != 10)
            //    {
            //        Message = LogMessage(FuncEx.LogType.ERROR, $"업체제품코드를 10자리 입력하여 주십시오.");
            //        return;
            //    }

            //    if (txtBarcodeLotNo.Text.Length != 10)
            //    {
            //        Message = LogMessage(FuncEx.LogType.ERROR, $"로트번로를 10자리 입력하여 주십시오.");
            //        return;
            //    }


            //    //if ((spnBarcodeStartReel.EditValue.GetIntNullToZero() + spnBarcodeReelQty.EditValue.GetIntNullToZero()) > 10000)
            //    //{
            //    //    Message = LogMessage(FuncEx.LogType.ERROR, $"릴번호는 9999자리를 초과할 순 없습니다.");
            //    //    return;
            //    //}

            //    if (spnBarcodeReelQty.EditValue.GetIntNullToZero() < 1)
            //    {
            //        Message = LogMessage(FuncEx.LogType.ERROR, $"발행 수량을 입력하여 주십시오.");
            //        return;
            //    }


            //    DataTable dt = new DataTable();
            //    dt.Columns.Add("BARCODE");
            //    dt.Columns.Add("COMMAND");

            //    int mod = spnBarcodeReelQty.EditValue.GetIntNullToZero() % spnBarcodeItemQty.EditValue.GetIntNullToZero();
            //    int genCount = spnBarcodeReelQty.EditValue.GetIntNullToZero() / spnBarcodeItemQty.EditValue.GetIntNullToZero();

            //    if (mod != 0)
            //    {
            //        if (ShowMsgResultBox($"{genCount + 1}건 생성 합니다. 마지막 잔량 수량은{mod}개 입니다.{Environment.NewLine}생성 하시겠습니까?") == DialogResult.Yes)
            //        {
            //            for (int i = spnBarcodeStartReel.EditValue.GetIntNullToZero(); i < (spnBarcodeStartReel.EditValue.GetIntNullToZero() + genCount + 1); i++)
            //            {
            //                string barcode = memBarcodeFull.Text;
            //                string command = memPrintCommand.Text;

            //                barcode = barcode.Replace("[ITEM_NO]", txtBarcodeItem.Text);

            //                if (i == (spnBarcodeStartReel.EditValue.GetIntNullToZero() + genCount))
            //                {
            //                    barcode = barcode.Replace("[ITEM_QTY]", mod.ToString().PadLeft(12, '0'));
            //                }
            //                else
            //                {
            //                    barcode = barcode.Replace("[ITEM_QTY]", spnBarcodeItemQty.EditValue.ToString().PadLeft(12, '0'));
            //                }

            //                barcode = barcode.Replace("[LOT_NO]", txtBarcodeLotNo.Text);
            //                barcode = barcode.Replace("[REEL_NO]", i.ToString().PadLeft(4, '0'));

            //                command = command.Replace("[LABEL]", barcode);

            //                dt.Rows.Add(barcode, command);
            //            }
            //        }
            //        else
            //        {
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        for (int i = spnBarcodeStartReel.EditValue.GetIntNullToZero(); i < (spnBarcodeStartReel.EditValue.GetIntNullToZero() + genCount); i++)
            //        {
            //            string barcode = memBarcodeFull.Text;
            //            string command = memPrintCommand.Text;

            //            barcode = barcode.Replace("[ITEM_NO]", txtBarcodeItem.Text);
            //            barcode = barcode.Replace("[ITEM_QTY]", spnBarcodeItemQty.EditValue.ToString().PadLeft(12, '0'));
            //            barcode = barcode.Replace("[LOT_NO]", txtBarcodeLotNo.Text);
            //            barcode = barcode.Replace("[REEL_NO]", i.ToString().PadLeft(4, '0'));

            //            command = command.Replace("[LABEL]", barcode);
            //            command = command.Replace("[REEL_NO]", i.ToString().PadLeft(4, '0'));

            //            dt.Rows.Add(barcode, command);
            //        }
            //    }

            //    //for (int i = spnBarcodeStartReel.EditValue.GetIntNullToZero(); i < (spnBarcodeStartReel.EditValue.GetIntNullToZero() + spnBarcodeReelQty.EditValue.GetIntNullToZero()); i++)
            //    //{
            //    //    string barcode = memBarcodeFull.Text;
            //    //    string command = memPrintCommand.Text;

            //    //    barcode = barcode.Replace("[ITEM_NO]", txtBarcodeItem.Text);
            //    //    barcode = barcode.Replace("[ITEM_QTY]", spnBarcodeItemQty.EditValue.ToString().PadLeft(12, '0'));
            //    //    barcode = barcode.Replace("[LOT_NO]", txtBarcodeLotNo.Text);
            //    //    barcode = barcode.Replace("[REEL_NO]", i.ToString().PadLeft(4, '0'));

            //    //    command = command.Replace("[LABEL]", barcode);

            //    //    dt.Rows.Add(barcode, command);
            //    //}

            //    gridBarcodeList.DataSource = dt;
            //    gridBarcodeList.BestFitColumns();
            //}
            //catch (Exception ex)
            //{
            //    ShowErrBox(ex);
            //}

        }

        private void btnBarcodePrint_Click(object sender, EventArgs e)
        {
            ShowWait();

            try
            {
                if(spnBarcodeReelQty.EditValue.GetNullToZero() == 0)
                {
                    ShowErrBox("발행수량을 입력해주세요.");
                }

                string sendBarcode = memBarcodeFull.EditValue.GetNullToEmpty();

                sendBarcode = sendBarcode.Replace("[ITEM_CD]", lupBarcodeItem.CodeId.GetNullToEmpty());
                sendBarcode = sendBarcode.Replace("[BARCODE]", txtLotNo1.Text + txtLotNo2.Text);

                for (int i = 0; i < spnBarcodeReelQty.EditValue.GetNullToZero(); i++)
                {
                    Thread.Sleep(100);
                    PortWrite(portPrint, sendBarcode);
                }
            }
            //이전코드
            //try
            //{
            //    foreach (DataRow row in gridBarcodeList.DataTable.Rows)
            //    {
            //        Thread.Sleep(100);
            //        string sendBarcode = row["COMMAND"].GetNullToEmpty();
                    //PortWrite(portPrint, sendBarcode);// 라벨출력
            //    }
            //}
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                CloseWait();
            }
        }
    }

}
