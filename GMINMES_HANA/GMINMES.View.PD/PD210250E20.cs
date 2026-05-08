#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD210250E10
// Description  : 출고지시서등록
// Create By    : 2016.11.07 Kang Sang Kyu
// Modified By  : 2017.11.09 김영회
//
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////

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
using System.Globalization;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid;
using DevExpress.XtraBars;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.View.Controls;
using GMINMES.View.ZipCode;
using GMINMES.View.Handler;
using GMINMES.View.GridControls;
using GMINMES.Util;
using System.Text.RegularExpressions;
using GMINMES.Win.Utils;

#endregion

namespace GMINMES.View.PD
{
    public partial class PD210250E20 : BaseForm
    {
        List<BadCdQty> badCdList = new List<BadCdQty>();
        List<ButtonEx> btnBadCdList = new List<ButtonEx>();
        List<ButtonEx> btnBadCauList = new List<ButtonEx>();
        List<int> QtyList = new List<int>();
        public DataParam ReturnDatas = new DataParam();
        string selectedCau = string.Empty;
        string sPordNo = string.Empty;
        string sPordSq = string.Empty;
        #region Constructor     
        public PD210250E20()
        {
            InitializeComponent();
        }
        #endregion
        /*
        private void btnSave_Click(object sender, EventArgs e)
        {
            List<SendDataV2> list = new List<SendDataV2>();
            string EmpNoList;

            string serialNo;

            EmpNoList = GlobalVar.EmpNo;
           

            //if (mMDCode.GetNullToEmpty() != string.Empty)
            //{
            //    int badQty = ucrKeypad.Number * Int32.Parse(mPbQty);
            //    CalcBadQty(badQty, badCdList.Count);
            //}
            //else
            //{
                CalcBadQty(ucrKeypad.Number, badCdList.Count);
            //}


            //POP생산실적(불량)
            if (ParentForm.Name == "PD210250E10")
            {
                if (selectedCau == "")
                {
                    ShowErrBox("불량원인을 선택해주세요.");
                    return;
                }
                if (badCdList.Count == 0)
                {
                    ShowErrBox("불량유형을 선택해주세요.");
                    return;
                }

                //list.Add(new SendDataV2("USP_PPP20120L10_A10", new DataTable().RowAdd()
                //    .DataTableColumnInputData("R_CRUD", "I10")
                //    .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                //    .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                //    .DataTableColumnInputData("V_MOLD_CD", mMDCode)
                //    .DataTableColumnInputData("V_BAD_QTY", ucrKeypad.Number)
                //    //.DataTableColumnInputData("V_ESERI_NO", serialNo)
                //    .DataTableColumnInputData("V_WORK_EMP_NO", GlobalVar.EmpNo)
                //    , "RTN_AQ", "USP_PPP20120L10_A10", "V_PSQ"
                //    , "RTN_AQ", "USP_PPP20310L10_A10", "V_PSQ"
                //));

                for (int i = 0; i < badCdList.Count; i++)
                {
                    badCdList[i].badQty = QtyList[i];
                }

                //foreach (var item in badCdList)
                //{
                //    list.Add(new SendDataV2("USP_PPP20120L10_A10", new DataTable().RowAdd()
                //        .DataTableColumnInputData("R_CRUD", "I20")
                //        .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                //        .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                //        .DataTableColumnInputData("V_MOLD_CD", mMDCode)
                //        .DataTableColumnInputData("V_BAD_QTY", item.badQty)
                //        .DataTableColumnInputData("V_BAD_CD", item.badCd)
                //        .DataTableColumnInputData("V_BCAU_CD", selectedCau)
                //        .DataTableColumnInputData("V_WORK_EMP_NO", GlobalVar.EmpNo)
                //        ));
                //}

                int outTotalCnt = ucrKeypad.Number.GetIntNullToZero();
                int personTotCnt = 1;// ucrKeypad.Number.GetIntNullToZero() / EmpNoList.Count;
                int bPersonTotCnt = 1;// personTotCnt + (ucrKeypad.Number.GetIntNullToZero() % EmpNoList.Count);


                //list.Add(new SendDataV2("USP_PPP20310L10_A10", new DataTable().RowAdd()
                //  .DataTableColumnInputData("R_CRUD", "I10")
                //  .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                //  .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                //  .DataTableColumnInputData("V_WORK_EMP_NO", GlobalVar.EmpNo)
                //  .DataTableColumnInputData("V_BAD_QTY", personTotCnt.GetIntNullToZero())));
                    
               
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    //Message = LogMessage(FuncEx.LogType.NORMAL, $"불량 {ucrKeypad.Number}개 정상적으로 등록 되었습니다.");

                   // Application.OpenForms.OfType<MainForm>().First().BindCount();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            //POP입고(불량)
            else if (ParentForm.Name == "PD210250E10")
            {
                for (int i = 0; i < badCdList.Count; i++)
                {
                    badCdList[i].badQty = QtyList[i];
                }

                //foreach (var item in badCdList)
                //{
                //    list.Add(new SendDataV2("USP_PPN20110L10_A10", new DataTable().RowAdd()
                //        .DataTableColumnInputData("R_CRUD", "I20")
                //        .DataTableColumnInputData("V_PORD_NO", mPdirNo)
                //        .DataTableColumnInputData("V_PORD_SQ", mPdirSq)
                //        .DataTableColumnInputData("V_BAD_QTY", item.badQty)
                //        .DataTableColumnInputData("V_PBAD_CLS", item.badCd)
                //        .DataTableColumnInputData("V_INS_EMP_NO", GlobalVar.EmpNo)
                //        ));
                //}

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
                    //Message = LogMessage(FuncEx.LogType.NORMAL, $"불량 {ucrKeypad.Number}개 정상적으로 등록 되었습니다.");

                    //Application.OpenForms.OfType<MainForm>().First().BindCount();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
*/
        #region InitButtons
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Confirm = false,
                Refresh = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Preview = false,
                Print = false,
                Cancel = false,
                Delete = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            base.InitControls();
            #region 불량코드 
            DataTable badDt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1050", GlobalVar.CorpCd);

            if (badDt != null && badDt.Rows.Count > 0)
            {
                layoutControlEx1.BeginUpdate();
                lcGroupBadList.BeginUpdate();
                int totalColumn = 3; // Row당 버튼수 여기만 변경 하면 됨.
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


                int width2 = lcGroupBadList.Width / totalColumn;
                //lcGroupBadList.MaxSize = new Size(lcGroupBadList.Width, lcGroupBadList.Height);
                foreach (DataRow row in badDt.Rows)
                {

                    ButtonEx button = new ButtonEx();
                    button.Appearance.FontSizeDelta = 4;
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

                    item.MaxSize = new System.Drawing.Size(width2, 200);
                    //item.MinSize = new System.Drawing.Size(width, 0);

                    button.MaximumSize = new System.Drawing.Size(width2, 200);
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
                //lcGroupBadList.BestFit();
                //layoutControlEx1.BestFit();
                lcGroupBadList.EndUpdate();
                layoutControlEx1.EndUpdate();
            }
            #endregion

            //POP생산실적(불량)
            if (this.Name == "PD210250E30")
            {
                #region 불량원인
                lcGroupBadCauList.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                //if (GlobalVar.selectedPdirCls != "10")
                //{
                lcGroupBadCauList.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                DataTable badCauDt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1060", GlobalVar.CorpCd);

                if (badCauDt != null && badCauDt.Rows.Count > 0)
                {
                    layoutControlEx1.BeginUpdate();
                    lcGroupBadCauList.BeginUpdate();
                    int totalColumn = 6; // Row당 버튼수 여기만 변경 하면 됨.
                    int currentColumn = 0;

                    for (int i = 0; i < totalColumn; i++)
                    {
                        ColumnDefinition colDefinition = new ColumnDefinition();
                        colDefinition.SizeType = SizeType.Percent;
                        colDefinition.Width = Convert.ToDouble(100 / totalColumn);
                        lcGroupBadCauList.OptionsTableLayoutGroup.ColumnDefinitions.Add(colDefinition);
                    }

                    int rowCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(badCauDt.Rows.Count) / Convert.ToDecimal(totalColumn)));

                    for (int i = 0; i < rowCount; i++)
                    {
                        RowDefinition rowDefinition = new RowDefinition();
                        rowDefinition.SizeType = SizeType.AutoSize;
                        lcGroupBadCauList.OptionsTableLayoutGroup.RowDefinitions.Add(rowDefinition);
                    }

                    int currentColumnIndex = 0;

                    int currentRowIndex = 0;


                    int width = lcGroupBadCauList.Width / totalColumn;
                    //lcGroupBadCauList.MaxSize = new Size(lcGroupBadCauList.Width, lcGroupBadCauList.Height);
                    foreach (DataRow row in badCauDt.Rows)
                    {

                        ButtonEx button = new ButtonEx();
                        button.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                        button.IsObjectState = ButtonEx.isObjectState.On;
                        button.ViewType = ButtonEx.viewType.BadReason;
                        button.Text = row["NM"].ToString();
                        button.Tag = row["ID"].ToString();
                        //button.AutoSize = true;

                        btnBadCauList.Add(button);

                        LayoutControlItem item = lcGroupBadCauList.AddItem(button.Text, button);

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
                            selectedCau = string.Empty;
                            RefreshBtnBadCauInfo();

                            ButtonEx senderButton = sender as ButtonEx;

                            if (senderButton != null)
                            {
                                senderButton.ViewHot = View.Controls.ButtonEx.viewHot.On;
                                senderButton.RefreshCreateViewInfo();
                                senderButton.Refresh();

                                selectedCau = senderButton.Tag.GetNullToEmpty();
                            }

                            this.ActiveControl = ucrKeypad;
                            ucrKeypad.Focus();
                        };

                    }

                    lcGroupBadCauList.EndUpdate();
                    layoutControlEx1.EndUpdate();
                    // }
                }
                #endregion
            }
            else
            {
                this.lcGroupBadCauList.GroupBordersVisible = false;
                this.lcGroupBadCauList.TextVisible = false;
            }
                       
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                //DataInit();
                return;
            }

            DataRequest req = null;
            DataResult res = null;
            DataParam dtParams = new DataParam();

            try
            {
                dtParams = param as DataParam;
                sPordNo = dtParams["PORD_NO"].ToString();
                sPordSq = dtParams["PORD_SQ"].ToString();

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion
        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {         
            if (DataValidate(lc) == false) return;
         
            DataRequest req = null;
            DataResult res = null;

            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                List<string> lBadCls = new List<string>();
                string EmpNoList;
                //int iBad_Qty = 0;
                EmpNoList = GlobalVar.EmpNo;
                
                CalcBadQty(ucrKeypad.Number, badCdList.Count);

                //POP생산실적(불량)
                if (this.Name == "PD210250E10")
                {
                    if (selectedCau == "")
                    {
                        ShowErrBox("불량원인을 선택해주세요.");
                        return;
                    }
                    if (badCdList.Count == 0)
                    {
                        ShowErrBox("불량유형을 선택해주세요.");
                        return;
                    }

                    //list.Add(new SendDataV2("USP_PPP20120L10_A10", new DataTable().RowAdd()
                    //    .DataTableColumnInputData("R_CRUD", "I10")
                    //    .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                    //    .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                    //    .DataTableColumnInputData("V_MOLD_CD", mMDCode)
                    //    .DataTableColumnInputData("V_BAD_QTY", ucrKeypad.Number)
                    //    //.DataTableColumnInputData("V_ESERI_NO", serialNo)
                    //    .DataTableColumnInputData("V_WORK_EMP_NO", GlobalVar.EmpNo)
                    //    , "RTN_AQ", "USP_PPP20120L10_A10", "V_PSQ"
                    //    , "RTN_AQ", "USP_PPP20310L10_A10", "V_PSQ"
                    //));

                    for (int i = 0; i < badCdList.Count; i++)
                    {
                        badCdList[i].badQty = QtyList[i];
                    }

                    //foreach (var item in badCdList)
                    //{
                    //    list.Add(new SendDataV2("USP_PPP20120L10_A10", new DataTable().RowAdd()
                    //        .DataTableColumnInputData("R_CRUD", "I20")
                    //        .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                    //        .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                    //        .DataTableColumnInputData("V_MOLD_CD", mMDCode)
                    //        .DataTableColumnInputData("V_BAD_QTY", item.badQty)
                    //        .DataTableColumnInputData("V_BAD_CD", item.badCd)
                    //        .DataTableColumnInputData("V_BCAU_CD", selectedCau)
                    //        .DataTableColumnInputData("V_WORK_EMP_NO", GlobalVar.EmpNo)
                    //        ));
                    //}

                    int outTotalCnt = ucrKeypad.Number.GetIntNullToZero();
                    int personTotCnt = 1;// ucrKeypad.Number.GetIntNullToZero() / EmpNoList.Count;
                    int bPersonTotCnt = 1;// personTotCnt + (ucrKeypad.Number.GetIntNullToZero() % EmpNoList.Count);


                    //list.Add(new SendDataV2("USP_PPP20310L10_A10", new DataTable().RowAdd()
                    //  .DataTableColumnInputData("R_CRUD", "I10")
                    //  .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                    //  .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                    //  .DataTableColumnInputData("V_WORK_EMP_NO", GlobalVar.EmpNo)
                    //  .DataTableColumnInputData("V_BAD_QTY", personTotCnt.GetIntNullToZero())));

                }
                //POP입고(불량)
                else if (this.Name == "PD210250E20")
                {
                    //for (int i = 0; i < badCdList.Count; i++)
                    //{
                    //    badCdList[i].badQty = QtyList[i];
                    //}

                    foreach (var item in badCdList)
                    {
                        //list.Add(new SendDataV2("USP_PPN20110L10_A10", new DataTable().RowAdd()
                        //    .DataTableColumnInputData("R_CRUD", "I20")
                        //    .DataTableColumnInputData("V_PORD_NO", sPordNo)
                        //    .DataTableColumnInputData("V_PORD_SQ", sPordSq)
                        //    .DataTableColumnInputData("V_BAD_QTY", item.badQty)
                        //    .DataTableColumnInputData("V_PBAD_CLS", item.badCd)
                        //    .DataTableColumnInputData("V_INS_EMP_NO", GlobalVar.EmpNo)
                        //    ));
                        //iBad_Qty = iBad_Qty + item.badQty;
                        lBadCls.Add(item.badCd);

                     //   this.ReturnDatas.Add("BAD_QTY", item.badQty);
                     //   this.ReturnDatas.Add("PBAD_CLS", item.badCd);
                    }                 
                }
                this.ReturnDatas.Add("BAD_QTY", QtyList);
                this.ReturnDatas.Add("PBAD_CLS", lBadCls);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion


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

        #region 불량수량 계산
        /// 계산함수(재귀)
        /// </summary>
        /// <param name="totalCnt">수량</param>
        /// <param name="cdCnt">코드 갯수</param>
        public void CalcBadQty(double totalCnt, double cdCnt)
        {
            int qty = 0;
           // QtyList.Clear();
            if (cdCnt == 0)
            {
                //Console.WriteLine("계산종료");
            }
            else
            {
                qty = (int)Math.Ceiling(totalCnt / cdCnt);
                QtyList.Add(qty);

                CalcBadQty(totalCnt - qty, cdCnt - 1);
            }
        }
        #endregion

        private class BadCdQty
        {
            /// <summary>
            /// 불량코드
            /// </summary>
            public string badCd { get; set; }
            /// <summary>
            /// 불량수량
            /// </summary>
            public int badQty { get; set; }

            public BadCdQty(string _badCd, int _badQty)
            {
                this.badCd = _badCd;
                this.badQty = _badQty;
            }

        }

    }
}