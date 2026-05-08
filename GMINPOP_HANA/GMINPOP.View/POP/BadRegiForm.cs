using DevExpress.XtraLayout;
using GMINPOP.View.Bases;
using GMINPOP.View.Controls;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMINPOP.Util;
using System.Dynamic;
using GMINPOP.Models;
using DevExpress.Utils.Extensions;

namespace GMINPOP.View.POP
{
    public partial class BadRegiForm : BasePOPForm
    {
        List<BadCdQty> badCdList = new List<BadCdQty>();
        List<ButtonEx> btnBadCdList = new List<ButtonEx>();
        List<ButtonEx> btnBadCauList = new List<ButtonEx>();
        List<decimal> QtyList = new List<decimal>();

        string selectedCau = string.Empty;
        //string selectedCode = string.Empty;
        //List<ButtonEx> btnList = new List<ButtonEx>();
        public BadRegiForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void InitControls()
        {
            base.InitControls();

            #region 불량코드 
            DataTable badDt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1050", GlobalVar.CorpCd);

            if (badDt != null && badDt.Rows.Count > 0)
            {
                layoutControlEx1.BeginUpdate();
                lcGroupBadList.BeginUpdate();
                int totalColumn = 4; // Row당 버튼수 여기만 변경 하면 됨.
                int currentColumn = 0;

                for (int i = 0; i < totalColumn; i++)
                {
                    ColumnDefinition colDefinition = new ColumnDefinition();
                    colDefinition.SizeType = SizeType.Percent;
                    colDefinition.Width = Convert.ToDouble(100 / totalColumn);
                    lcGroupBadList.OptionsTableLayoutGroup.ColumnDefinitions.Add(colDefinition);
                }

                int rowCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(badDt.Rows.Count) / Convert.ToDecimal(totalColumn)));

                for (int i = 0; i < rowCount; i++)
                {
                    RowDefinition rowDefinition = new RowDefinition();
                    rowDefinition.SizeType = SizeType.AutoSize;
                    lcGroupBadList.OptionsTableLayoutGroup.RowDefinitions.Add(rowDefinition);
                }

                int currentColumnIndex = 0;

                int currentRowIndex = 0;


                int width = lcGroupBadList.Width / totalColumn;
                //lcGroupBadList.MaxSize = new Size(lcGroupBadList.Width, lcGroupBadList.Height);
                foreach (DataRow row in badDt.Rows)
                {

                    ButtonEx button = new ButtonEx();
                    button.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                    button.IsObjectState = ButtonEx.isObjectState.On;
                    button.ViewType = ButtonEx.viewType.BadReason;
                    button.Text = row["NM"].ToString();
                    button.Tag = row["ID"].ToString();
                    //button.AutoSize = true;

                    btnBadCdList.Add(button);

                    LayoutControlItem item = lcGroupBadList.AddItem(button.Text, button);

                    item.SizeConstraintsType = SizeConstraintsType.Custom;
                    item.OptionsTableLayoutItem.ColumnIndex = currentColumnIndex;
                    item.OptionsTableLayoutItem.RowIndex = currentRowIndex;

                    item.MaxSize = new System.Drawing.Size(width, 200);
                    //item.MinSize = new System.Drawing.Size(width, 0);

                    button.MaximumSize = new System.Drawing.Size(width, 200);
                    //button.MinimumSize = new System.Drawing.Size(width, 0);


                    button.Refresh();

                    item.TextVisible = false;

                    currentColumn++;
                    currentColumnIndex++;
                    if (currentColumnIndex == totalColumn)
                    {
                        currentColumnIndex = 0;
                        currentRowIndex++;
                    }


                    button.Click += delegate (object sender, EventArgs e)
                    {
                        ButtonEx senderButton = sender as ButtonEx;

                        if (senderButton != null)
                        {
                            
                            if (senderButton.ViewHot == ButtonEx.viewHot.On)
                            {
                                senderButton.ViewHot = View.Controls.ButtonEx.viewHot.Off;
                                senderButton.RefreshCreateViewInfo();
                                senderButton.Refresh();

                                badCdList.Remove(badCdList.Find(x => x.badCd == senderButton.Tag.GetNullToEmpty()));
                            }
                            else
                            {
                                senderButton.ViewHot = View.Controls.ButtonEx.viewHot.On;
                                senderButton.RefreshCreateViewInfo();
                                senderButton.Refresh();

                                //selectedCode = senderButton.Tag.GetNullToEmpty();
                                badCdList.Add(new BadCdQty(senderButton.Tag.GetNullToEmpty(), 0));
                            }
                        }

                        this.ActiveControl = ucrKeypad;
                        ucrKeypad.Focus();
                    };

                }

                lcGroupBadList.EndUpdate();
                layoutControlEx1.EndUpdate();
            }
            #endregion

            #region 불량원인
            lcGroupBadCauList.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            //if (GlobalVar.selectedPdirCls != "10")
            //{
            //    lcGroupBadCauList.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

            //    DataTable badCauDt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1060", GlobalVar.CorpCd);

            //    if (badCauDt != null && badCauDt.Rows.Count > 0)
            //    {
            //        layoutControlEx1.BeginUpdate();
            //        lcGroupBadCauList.BeginUpdate();
            //        int totalColumn = 4; // Row당 버튼수 여기만 변경 하면 됨.
            //        int currentColumn = 0;

            //        for (int i = 0; i < totalColumn; i++)
            //        {
            //            ColumnDefinition colDefinition = new ColumnDefinition();
            //            colDefinition.SizeType = SizeType.Percent;
            //            colDefinition.Width = Convert.ToDouble(100 / totalColumn);
            //            lcGroupBadCauList.OptionsTableLayoutGroup.ColumnDefinitions.Add(colDefinition);
            //        }

            //        int rowCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(badCauDt.Rows.Count) / Convert.ToDecimal(totalColumn)));

            //        for (int i = 0; i < rowCount; i++)
            //        {
            //            RowDefinition rowDefinition = new RowDefinition();
            //            rowDefinition.SizeType = SizeType.AutoSize;
            //            lcGroupBadCauList.OptionsTableLayoutGroup.RowDefinitions.Add(rowDefinition);
            //        }

            //        int currentColumnIndex = 0;

            //        int currentRowIndex = 0;


            //        int width = lcGroupBadCauList.Width / totalColumn;
            //        //lcGroupBadCauList.MaxSize = new Size(lcGroupBadCauList.Width, lcGroupBadCauList.Height);
            //        foreach (DataRow row in badCauDt.Rows)
            //        {

            //            ButtonEx button = new ButtonEx();
            //            button.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            //            button.IsObjectState = ButtonEx.isObjectState.On;
            //            button.ViewType = ButtonEx.viewType.BadReason;
            //            button.Text = row["NM"].ToString();
            //            button.Tag = row["ID"].ToString();
            //            //button.AutoSize = true;

            //            btnBadCauList.Add(button);

            //            LayoutControlItem item = lcGroupBadCauList.AddItem(button.Text, button);

            //            item.SizeConstraintsType = SizeConstraintsType.Custom;
            //            item.OptionsTableLayoutItem.ColumnIndex = currentColumnIndex;
            //            item.OptionsTableLayoutItem.RowIndex = currentRowIndex;

            //            item.MaxSize = new System.Drawing.Size(width, 200);
            //            //item.MinSize = new System.Drawing.Size(width, 0);

            //            button.MaximumSize = new System.Drawing.Size(width, 200);
            //            //button.MinimumSize = new System.Drawing.Size(width, 0);


            //            button.Refresh();

            //            item.TextVisible = false;

            //            currentColumn++;
            //            currentColumnIndex++;
            //            if (currentColumnIndex == totalColumn)
            //            {
            //                currentColumnIndex = 0;
            //                currentRowIndex++;
            //            }


            //            button.Click += delegate (object sender, EventArgs e)
            //            {
            //                selectedCau = string.Empty;
            //                RefreshBtnBadCauInfo();

            //                ButtonEx senderButton = sender as ButtonEx;

            //                if (senderButton != null)
            //                {
            //                    senderButton.ViewHot = View.Controls.ButtonEx.viewHot.On;
            //                    senderButton.RefreshCreateViewInfo();
            //                    senderButton.Refresh();

            //                    selectedCau = senderButton.Tag.GetNullToEmpty();
            //                }

            //                this.ActiveControl = ucrKeypad;
            //                ucrKeypad.Focus();
            //            };

            //        }

            //        lcGroupBadCauList.EndUpdate();
            //        layoutControlEx1.EndUpdate();
            //    }
            //}
            #endregion 
        }

        #region 버튼 초기화
        private void RefreshBtnBadCdInfo()
        {
            foreach (ButtonEx control in btnBadCdList)
            {
                control.ViewHot = View.Controls.ButtonEx.viewHot.Off;
                control.RefreshCreateViewInfo();
                control.Refresh();
            }

            badCdList.Clear();
        }

        private void RefreshBtnBadCauInfo()
        {
            foreach (ButtonEx control in btnBadCauList)
            {
                control.ViewHot = View.Controls.ButtonEx.viewHot.Off;
                control.RefreshCreateViewInfo();
                control.Refresh();
            }

            selectedCau = string.Empty;
        }
        #endregion

        private void btnClear_Click(object sender, EventArgs e)
        {
            RefreshBtnBadCdInfo();
            RefreshBtnBadCauInfo();

            ucrKeypad.Number = 0;
        }

        #region 불량수량 계산
        /// 계산함수(재귀)
        /// </summary>
        /// <param name="totalCnt">수량</param>
        /// <param name="cdCnt">코드 갯수</param>
        public void CalcBadQty(decimal totalCnt, decimal cdCnt)
        {
            decimal qty = 0;

            if (cdCnt == 0)
            {
                //Console.WriteLine("계산종료");
            }
            else
            {
                qty = Math.Round(totalCnt / cdCnt,2);
                QtyList.Add(qty);

                CalcBadQty(totalCnt - qty, cdCnt - 1);
            }
        }
        #endregion

        private void btnSave_Click(object sender, EventArgs e)
        {
            List<SendDataV2> list = new List<SendDataV2>();
            List<DataRow> EmpNoList = new List<DataRow>();

            string serialNo;

            EmpNoList = GlobalVar.EmpNoList;
            serialNo = GlobalVar.SerialNo.GetNullToEmpty();

            if (mMDCode.GetNullToEmpty() != string.Empty)
            {
                decimal badQty = ucrKeypad.Number * Convert.ToDecimal(mPbQty);
                CalcBadQty(badQty, badCdList.Count);
            }
            else
            {
                CalcBadQty(ucrKeypad.Number, badCdList.Count);
            }
            

            //POP생산실적(불량)
            if (GlobalVar.selectedPdirCls == "20")
            {
                if (EmpNoList.GetNullToEmpty() == "")
                {
                    ShowErrBox("작업자를 선택해 주세요.", true);
                    return;
                }

                //if (selectedCau == "")
                //{
                //    ShowErrBox("불량원인을 선택해주세요.", true);
                //    return;
                //}

                if (badCdList.Count == 0)
                {
                    ShowErrBox("불량유형을 선택해주세요.", true);
                    return;
                }

                list.Add(new SendDataV2("USP_PPP20120L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "I10")
                    .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                    .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                    .DataTableColumnInputData("V_MOLD_CD",mMDCode)
                    .DataTableColumnInputData("V_EQUI_CD",mEQInfo)
                    .DataTableColumnInputData("V_BAD_QTY", ucrKeypad.Number)
                    .DataTableColumnInputData("V_ESERI_NO", serialNo)
                    .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                    , "RTN_AQ", "USP_PPP20120L10_A10", "V_PSQ"
                    , "RTN_AQ", "USP_PPP20310L10_A10", "V_PSQ"
                ));

                for (int i = 0; i < badCdList.Count; i++)
                {
                    badCdList[i].badQty = QtyList[i];
                }

                foreach (var item in badCdList)
                {
                    list.Add(new SendDataV2("USP_PPP20120L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I20")
                        .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                        .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                        .DataTableColumnInputData("V_MOLD_CD", mMDCode)
                        .DataTableColumnInputData("V_BAD_QTY", item.badQty)
                        .DataTableColumnInputData("V_BAD_CD", item.badCd)
                        .DataTableColumnInputData("V_BCAU_CD", selectedCau)
                        .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                        ));
                }

                //list.Add(new SendDataV2("USP_PPP20120L10_A10", new DataTable().RowAdd()
                //    .DataTableColumnInputData("R_CRUD", "I20")
                //    .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                //    .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                //    .DataTableColumnInputData("V_BAD_QTY", ucrKeypad.Number)
                //    .DataTableColumnInputData("V_BAD_CD", selectedCode)
                //    .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                //));

                int outTotalCnt = ucrKeypad.Number.GetIntNullToZero();
                int personTotCnt = ucrKeypad.Number.GetIntNullToZero() / EmpNoList.Count;
                int bPersonTotCnt = personTotCnt + (ucrKeypad.Number.GetIntNullToZero() % EmpNoList.Count);

                for (int i = 0; i < EmpNoList.Count; i++)
                {
                    if (i == 0)
                    {
                        list.Add(new SendDataV2("USP_PPP20310L10_A10", new DataTable().RowAdd()
                          .DataTableColumnInputData("R_CRUD", "I10")
                          .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                          .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                          .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[i].ItemArray[0])
                          .DataTableColumnInputData("V_BAD_QTY", bPersonTotCnt.GetIntNullToZero())
                        ));
                    }
                    else
                    {
                        list.Add(new SendDataV2("USP_PPP20310L10_A10", new DataTable().RowAdd()
                          .DataTableColumnInputData("R_CRUD", "I10")
                          .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                          .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                          .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[i].ItemArray[0])
                          .DataTableColumnInputData("V_BAD_QTY", personTotCnt.GetIntNullToZero())
                        ));
                    }

                }
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"불량 {ucrKeypad.Number}개 정상적으로 등록 되었습니다.");

                    Application.OpenForms.OfType<MainForm>().First().BindCount();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            //POP입고(불량)
            else if (GlobalVar.selectedPdirCls == "10")
            {
                if (badCdList.Count == 0)
                {
                    ShowErrBox("불량유형을 선택해주세요.", true);
                    return;
                }
                for (int i = 0; i < badCdList.Count; i++)
                {
                    badCdList[i].badQty = QtyList[i];
                }
                List<SendDataV2> listInpNo = new List<SendDataV2>();

                listInpNo.Add(new SendDataV2("USP_PPN20110L10_A20", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_PORD_NO", mPdirNo)
                        .DataTableColumnInputData("V_PORD_SQ", mPdirSq)
                        .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0].GetNullToEmpty())
                    ));
                ReturnData rtnInpNo = ProcCall(listInpNo);
                string sInpNo = rtnInpNo.data.GetData(0).Rows[0]["RTN_KEY"].ToString();

                foreach (var item in badCdList)
                {
                    list.Add(new SendDataV2("USP_PPN20110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I20")      
                        .DataTableColumnInputData("V_INP_NO", sInpNo)
                        .DataTableColumnInputData("V_PORD_NO", mPdirNo)
                        .DataTableColumnInputData("V_PORD_SQ", mPdirSq)
                        .DataTableColumnInputData("V_BAD_QTY", item.badQty)
                        .DataTableColumnInputData("V_PBAD_CLS", item.badCd)
                        .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0].GetNullToEmpty())
                        ));
                }

                //foreach (var selectedCode in badCdList)
                //{
                //    list.Add(new SendDataV2("USP_PPN20110L10_A10", new DataTable().RowAdd()
                //        .DataTableColumnInputData("R_CRUD", "I20")
                //        .DataTableColumnInputData("V_PORD_NO", mPdirNo)
                //        .DataTableColumnInputData("V_PORD_SQ", mPdirSq)
                //        .DataTableColumnInputData("V_BAD_QTY", ucrKeypad.Number)
                //        .DataTableColumnInputData("V_PBAD_CLS", selectedCode)
                //    ));
                //}

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"불량 {ucrKeypad.Number}개 정상적으로 등록 되었습니다.");

                    Application.OpenForms.OfType<MainForm>().First().BindCount();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        private void ucrKeypad_EnterClick(object sender, EventArgs e)
        {
            btnSave.PerformClick();
        }

        public void Port1Rcv(string data)
        {
            ScanData(data);
        }

        public void Port2Rcv(string data)
        {
            ScanData(data);
        }

        /// <summary>
        /// 조립 시리얼 스캔시 생산 실적 등록
        /// </summary>
        /// <param name="data"></param>
        private void ScanData(string data)
        {
            badCdList.Clear();

            if (Application.OpenForms.OfType<ConfigForm>().Any())
            {
                return;
            }

            try
            {
                BarcodeInfo info = new BarcodeInfo(data);

                if (info.PreFix == "PM")
                {
                    badCdList.Add(new BadCdQty(info.BarcodeData, 0));
                    //selectedCode = info.BarcodeData;
                }
                else
                {
                    Message = LogMessage(FuncEx.LogType.ERROR, $"스캔된 불량유형 바코드가 존재 하지 않습니다." + Environment.NewLine + $"스캔바코드 {data}");
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }

        private class BadCdQty
        {
            /// <summary>
            /// 불량코드
            /// </summary>
            public string badCd { get; set; } 
            /// <summary>
            /// 불량수량
            /// </summary>
            public decimal badQty { get; set; }

            public BadCdQty(string _badCd, decimal _badQty)
            {
                this.badCd = _badCd;
                this.badQty = _badQty;
            }

        }
    }
}
