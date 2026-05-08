using DevExpress.Utils;
using DevExpress.XtraSplashScreen;
using FactMES.View.QD;
using GMINPOP.Models;
using GMINPOP.Util;
using GMINPOP.Util.Handler;
using GMINPOP.View.Controls;
using GMINPOP.View.POP;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GMINPOP.View.Bases
{
    public partial class BaseUIForm : BaseForm
    {
        #region Member
        public List<ButtonEx> btnWorkers = new List<ButtonEx>();
        public List<ButtonEx> btnfunctions = new List<ButtonEx>();
        Control[] controls = null;
        BaseForm bw = new BaseForm();

        public string MainMessage
        {
            get { return lblBottomMessage.Text; }
            set { lblBottomMessage.Text = value; }
        }

        //public new string Title { get { return lblTitle.Text; } set { lblTitle.Text = value; } }
        //상단 고정영역설정
        public new string Title1 { get { return lblTitle1.Text; } set { lblTitle1.Text = value; } } // 왼쪽 대메뉴 선택표시
        public new string Title2 { get { return lblTitle2.Text; } set { lblTitle2.Text = value.Replace(Environment.NewLine, ""); } } // 오른쪽 대메뉴 선택표시
        public new string Title3 { get { return lblTitle3.Text; } set { lblTitle3.Text = value; } } // 라인/설비 표시
        public string Leafy { get { return btnLeafy.Text; } set { btnLeafy.Text = value; } }    //엽채류
        public string Bulbs { get { return btnBulbs.Text; } set { btnBulbs.Text = value; } }    //구근류

        public new string Title4  // 작업자표시  
        {
            get { return lblTitle4.Text; }
            set
            {
                lblTitle4.Text = value;
                lblTitle4NameShifCls.Text = (lblTitle4.Text);
            }
        }


        public int selectedIndex = -1;
        #endregion

        #region 생성자
        public BaseUIForm()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            if (File.Exists(Application.StartupPath + "//logo.png"))
            {
                Image image = new Bitmap(Application.StartupPath + "//logo.png");
                pictureEdit1.Image = image;
                layoutControlItem1.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
            else
            {
                layoutControlItem1.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            }
        }
        #endregion

        #region 이벤트

        // 공정선택 - 대륜산업사용 - 내용미파악상택
        private void BtnProc_Click(object sender, EventArgs e)
        {
            DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);
            string filterString = GlobalVar.selectedPdirCls;
            var dtfilter = dt.AsEnumerable().Where(row => row["CD_V1"].ToString() == filterString);
            if (dtfilter.Any())
            {
                dt = dtfilter.CopyToDataTable();
            }

            List<ColumnInfo> listColumn = new List<ColumnInfo>();
            listColumn.Add(new ColumnInfo("ID", columnCaption: "공정코드"));
            listColumn.Add(new ColumnInfo("NM", columnCaption: "공정명"));
            ShowForm(typeof(BaseUIPOPForm), true, listColumn, dt, "공정선택", 50, 50, "PM1010");
        }

        // 작업자선택
        private void BtnWorker_Click(object sender, EventArgs e)
        {
            DataTable dt1 = new DataTable();
            dt1 = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1200mWorker, GlobalVar.CorpCd, GlobalVar.selectedDepart);
            dt1.Columns.Add("ISEDIT");
            List<ColumnInfo> listColumn = new List<ColumnInfo>();
            foreach (DataColumn col in dt1.Columns)
            {
                if (col.ColumnName != "ISEDIT")
                {
                    listColumn.Add(new ColumnInfo(col.ColumnName));
                }
            }
            ShowForm(typeof(WorkerForm), true, listColumn, dt1, "작업자선택", 60, 80, "WORKER");
        }


        protected override void InitControls()
        {
            base.InitControls();

            Timer timer = new Timer();
            timer.Tick += Timer_Tick;
            timer.Interval = 1000;
            timer.Start();


            if (GlobalVar.RefreshTime != 0)
            {
                Timer RefreshView = new Timer();
                RefreshView.Tick += RefreshView_Tick;
                RefreshView.Interval = GlobalVar.RefreshTime * 1000 * 60;
                RefreshView.Start();
            }

            PdirClsChangeInit();

            btnAppExit.Click += BtnAppExit_Click;
            btnSetConfig.Click += BtnSetConfig_Click;
            //작업자선택
            btnWorker.Click += BtnWorker_Click;
            //공정선택
            btnProcCd.Click += BtnProcCd_Click;
            btnPdirEnd.Click += BtnPdirEnd_Click;
            btnLabelGen.Click += BtnLabelGen_Click;
            //전자저울 무게 버튼 테스트
            btnPdirType6.Click += BtnPdirType6_Click;

            btnPdirWeight.Click += BtnPdirWeight_Click;
            btnLeafy.Click += BtnLeafy_Click;
            btnBulbs.Click += BtnBulbs_Click;

            btnWorkers = controls.OfType<ButtonEx>().Where(item => item.Name.ToUpper().Contains("BTNPDIRCLS")).ToList();
            btnfunctions = controls.OfType<ButtonEx>().Where(item => item.Name.ToUpper().Contains("BTNPDIRTYPE")).ToList();
            foreach (var item in btnWorkers)
            {
                lc.GetItemByControl(item).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                item.IsObjectState = ButtonEx.isObjectState.On;
            }
        }
        private void BtnWeightSearch()
        {
            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_POP_WEIGHT", new DataTable().RowAdd()
                                    .DataTableColumnInputData("R_CRUD", "R11")
                                    ));
            ReturnData rtn3 = ProcCall(list);
            if (rtn3.success)
            {
                /*
                 * SDW 2023.09.18
                 * System.InvalidOperationException: 컬렉션이 수정되었습니다. 열거 작업이 실행되지 않을 수도 있습니다.
                 * 위 오류가 발생한다는 도입기업의 메시지가 계속 발생하여 컬력션에 접근하지 않고 바로 Leafy와 Bulbs에 접근하도록 코드 수정
                 * 주석처리후 INVOKE METHOD로 직접접근.
                 * 이 오류가 아닐경우 후속 모니터링 필요함.
                 */
                //Application.OpenForms.OfType<BaseUIForm>().FirstOrDefault().Leafy = $"엽채류\n" + rtn3.data.GetData(0).Rows[0]["PDIR_WEIGHT"].GetNullToEmpty() + "KG";  //주석 23.09.18
                //Application.OpenForms.OfType<BaseUIForm>().FirstOrDefault().Bulbs = $"구근류\n" + rtn3.data.GetData(1).Rows[0]["PDIR_WEIGHT"].GetNullToEmpty() + "KG"; //주석 23.09.18

                //무명 INVOKE METHOD 시작
                this.Invoke(new MethodInvoker(
                                                            delegate ()
                                                            {
                                                                //delegate 함수 정의
                                                                this.Leafy = $"엽채류\n" + rtn3.data.GetData(0).Rows[0]["PDIR_WEIGHT"].GetNullToEmpty() + "KG";
                                                                this.Bulbs = $"구근류\n" + rtn3.data.GetData(1).Rows[0]["PDIR_WEIGHT"].GetNullToEmpty() + "KG";

                                                            }
                                                        )
                            );//무명 INVOKE METHOD 종료
            }
        }
        private void BtnBulbs_Click(object sender, EventArgs e)
        {
            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_POP_WEIGHT", new DataTable().RowAdd()
                                    .DataTableColumnInputData("R_CRUD", "U12")
                                    ));

            ReturnData rtn = ProcCall(list);
            if (rtn.success)
            {
                BtnWeightSearch();
            }
        }

        private void BtnLeafy_Click(object sender, EventArgs e)
        {
            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_POP_WEIGHT", new DataTable().RowAdd()
                                    .DataTableColumnInputData("R_CRUD", "U11")
                                    ));

            ReturnData rtn = ProcCall(list);
            if (rtn.success)
            {
                BtnWeightSearch();
            }
        }

        private void BtnPdirWeight_Click(object sender, EventArgs e)
        {
            List<DataRow> EmpNoList = new List<DataRow>();
            EmpNoList = GlobalVar.EmpNoList;

            if (EmpNoList.GetNullToEmpty() == String.Empty)
            {
                ShowErrBox("작업자를 선택하여 주십시오.", true);
                Message = LogMessage(FuncEx.LogType.NORMAL, $"작업자를 선택하여 주십시오.");
                return;
            }
            string message = string.Empty;
            if (GlobalVar.selectedPdirCls == "20")
            {
                //if (mPdirNo == "")
                //{
                //    ShowErrBox("작업을 먼저 선택하여 주십시오.", true);
                //    return;
                //}
                string PdirWeight = null;
                string PdirWeight1 = Application.OpenForms.OfType<MainForm>().FirstOrDefault().PdirWeight1;
                string PdirWeight2 = Application.OpenForms.OfType<MainForm>().FirstOrDefault().PdirWeight2;

                if(PdirWeight1 != "0" && PdirWeight2 != "0")
                {
                    ShowErrBox("엽채류, 구근류 무게중 하나만 입력하여 주십시오.", true);
                    return;
                }

                if(mPdirNo == "")
                {
                    ShowErrBox("작업을 먼저 선택하여 주십시오.", true);
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"작업을 먼저 선택하여 주십시오.");
                    return;
                }

                if(PdirWeight1 == "0" && PdirWeight2 == "0")
                {
                    ShowErrBox("무게를 입력하세요.", true);
                    return;
                }

                List<SendDataV2> list2 = new List<SendDataV2>();

                if (PdirWeight1 == null || PdirWeight1 == "0")
                {
                    PdirWeight = PdirWeight2;
                    list2.Add(new SendDataV2("USP_POP_WEIGHT", new DataTable().RowAdd()
                                           .DataTableColumnInputData("R_CRUD", "I10")
                                           .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                           .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                                           .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                                           .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                           .DataTableColumnInputData("V_EMP_NO", EmpNoList[0].ItemArray[0])
                                           .DataTableColumnInputData("V_WEIGHT_GUBUN", "BULBS")     //구근류
                                           .DataTableColumnInputData("V_PDIR_WEIGHT", PdirWeight)
                                           .DataTableColumnInputData("V_WEIGHT_AUTO", "N")
                                         ));
                }
                else
                {
                    PdirWeight = PdirWeight1;
                    list2.Add(new SendDataV2("USP_POP_WEIGHT", new DataTable().RowAdd()
                                           .DataTableColumnInputData("R_CRUD", "I10")
                                           .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                           .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                                           .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                                           .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                           .DataTableColumnInputData("V_EMP_NO", EmpNoList[0].ItemArray[0])
                                           .DataTableColumnInputData("V_WEIGHT_GUBUN", "LEAFY")     //엽채류
                                           .DataTableColumnInputData("V_PDIR_WEIGHT", PdirWeight)
                                           .DataTableColumnInputData("V_WEIGHT_AUTO", "N")
                                         ));
                }
                ReturnData rtn2 = ProcCall(list2);

                if (rtn2.success)
                {
                    Message = LogMessage(FuncEx.LogType.NORMAL, $"지시번호 {mPdirNo} 를 완료처리 하였습니다.");
                    BtnWeightSearch();
                }
                else
                {
                    return;
                }

                ReceiveData("WorkPDIR", null, DataCallback, null);
                PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
                btnPdirEnd.Text = "시작";
                WorkEnd();

            }

        }

        private void BtnPdirType6_Click(object sender, EventArgs e)
        {
            if (ShowForm(typeof(WeightForm), true, null, null, "무게조회", 100, 90) == DialogResult.OK)
            {

            }
        }


        //공정선택
        private void BtnProcCd_Click(object sender, EventArgs e)
        {
            DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);

            dt = dt.AsEnumerable().Where(row => row["CD_V1"].GetNullToEmpty() == "10").CopyToDataTable();

            List<ColumnInfo> listColumn = new List<ColumnInfo>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "CD_V4")
                {
                    listColumn.Add(new ColumnInfo(col.ColumnName, visible: false));
                }
                else
                {
                    listColumn.Add(new ColumnInfo(col.ColumnName));
                }

            }
            GlobalVar.EmpNoList = null;
            Title4 = "";
            Title3 = "";
            //ShowForm(typeof(ProcCdForm), true, listColumn, dt, "공정선택", 70, 70, "PM1010");

            if (ShowForm(typeof(ProcCdForm), true, listColumn, dt, "공정선택", 50, 70, "PM1010") == DialogResult.OK)
            {
                string title3 = Title3;
                btnPdirCls2.PerformClick();
                Title3 = title3;
            }
        }


        /// <summary>
        /// 라벨발행 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLabelGen_Click(object sender, EventArgs e)
        {
            GlobalVar.selectedPdirCls = "40";

            if (ShowForm(typeof(LabelPubForm), true, null, null, "라벨발행", 100, 90) == DialogResult.OK)
            {

            }
        }

        private void RefreshView_Tick(object sender, EventArgs e)
        {
            ReceiveData("WorkPDIR", null, DataCallback, null);
            PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
        }

        /// <summary>
        /// 시작 & 완료처리 버튼 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnPdirEnd_Click(object sender, EventArgs e)
        {
            List<DataRow> EmpNoList = new List<DataRow>();
            EmpNoList = GlobalVar.EmpNoList;

            if (EmpNoList.GetNullToEmpty() == String.Empty)
            {
                ShowErrBox("작업자를 선택하여 주십시오.", true);
                Message = LogMessage(FuncEx.LogType.NORMAL, $"작업자를 선택하여 주십시오.");
                return;
            }

            if (btnPdirEnd.Text == "완료처리")      //완료처리 버튼 클릭할 때
            {
                string message = string.Empty;
                if (GlobalVar.selectedPdirCls == "30")
                {
                    if (mPdirNo == "")
                    {
                        ShowErrBox("지시번호 또는 발주번호를 먼저 선택하여 주십시오.", true);
                        return;
                    }

                    message = $"완료 후 더이상 해당 출고지시서를 조회 및 출고처리 할 수 없습니다.{Environment.NewLine}완료처리 하시겠습니까?";
                    if (ShowMsgResultBox(message) == DialogResult.Yes)
                    {
                        List<SendDataV2> list = new List<SendDataV2>();
                        list.Add(new SendDataV2("USP_PPU90110L10_A10", new DataTable().RowAdd()
                                              .DataTableColumnInputData("R_CRUD", "U10")
                                              .DataTableColumnInputData("V_EDIR_NO", mPdirNo)
                                              .DataTableColumnInputData("V_EDIR_SQ", mPdirSq)
                                            ));
                        ReturnData rtn = ProcCall(list);

                        if (rtn.success)
                        {
                            Message = LogMessage(FuncEx.LogType.NORMAL, $"출고지시서 {mPdirNo} 를 완료처리 하였습니다.");
                            ReceiveData("WorkPDIR", null, DataCallback, null);
                            PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
                            WorkEnd();
                        }
                    }
                }
                else if (GlobalVar.selectedPdirCls == "20")
                {
                    if (mPdirNo == "")
                    {
                        ShowErrBox("작업을 먼저 선택하여 주십시오.", true);
                        return;
                    }

                    message = $"완료 후 더이상 해당 작업지시를 조회 및 작업진행 할 수 없습니다.{Environment.NewLine}완료처리 하시겠습니까?";
                    if (ShowMsgResultBox(message) == DialogResult.Yes)
                    {

                        List<SendDataV2> list2 = new List<SendDataV2>();
                        list2.Add(new SendDataV2("USP_PPP90110L10_A10", new DataTable().RowAdd()
                                               .DataTableColumnInputData("R_CRUD", "U10")
                                               .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                               .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                                               .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                                               .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                               .DataTableColumnInputData("R_EMP_NO", EmpNoList[0].ItemArray[0])
                                               .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])//실적등록에 작업자 리더를 넣어준다.
                                             ));

                        ReturnData rtn2 = ProcCall(list2);

                        if (rtn2.success)
                        {
                            Message = LogMessage(FuncEx.LogType.NORMAL, $"지시번호 {mPdirNo} 를 완료처리 하였습니다.");

                            //TEMP TABLE 에 버튼 상태 COMPLETED로 INSERT
                            List<SendDataV2> list3 = new List<SendDataV2>();
                            list3.Add(new SendDataV2("USP_POP_PDIR_ST_BUTTON", new DataTable().RowAdd()
                                                   .DataTableColumnInputData("R_CRUD", "I10")
                                                   .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                                   .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                                   .DataTableColumnInputData("V_WORK_STATE", "C")
                                                   .DataTableColumnInputData("V_PDIR_EMP_NO", EmpNoList[0].ItemArray[0])
                                                   .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                                                   .DataTableColumnInputData("R_EMP_NO", EmpNoList[0].ItemArray[0])
                                                 ));

                            ReturnData rtn3 = ProcCall(list3);
                            if (!rtn3.success)
                            {
                                return;
                            }

                            var btnWoker = btnWorkers.Where(item => item.Tag.GetNullToEmpty() == GlobalVar.selectedPdirCls);
                            if (btnWoker.Any())
                            {
                                btnWoker.Take(1).First().PerformClick();
                            }
                        }
                        else
                        {
                            return;
                        }

                        ReceiveData("WorkPDIR", null, DataCallback, null);
                        PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
                        btnPdirEnd.Text = "시작";
                        WorkEnd();
                    }
                }
                else if (GlobalVar.selectedPdirCls == "10")
                {
                    if (mPdirNo == "")
                    {
                        ShowErrBox("발주내역을 먼저 선택하여 주십시오.", true);
                        return;
                    }

                    message = $"완료 후 더이상 해당 발주내역을 조회 및 입고처리 할 수 없습니다.{Environment.NewLine}완료처리 하시겠습니까?";
                    if (ShowMsgResultBox(message) == DialogResult.Yes)
                    {

                        List<SendDataV2> list = new List<SendDataV2>();
                        list.Add(new SendDataV2("USP_PPN90110L10_A10", new DataTable().RowAdd()
                                               .DataTableColumnInputData("R_CRUD", "U10")
                                               .DataTableColumnInputData("V_PORD_NO", mPdirNo)
                                               .DataTableColumnInputData("V_PORD_SQ", mPdirSq)
                                             ));

                        ReturnData rtn = ProcCall(list);
                        if (rtn.success)
                        {
                            Message = LogMessage(FuncEx.LogType.NORMAL, $"지시번호 {mPdirNo} 를 완료처리 하였습니다.");
                            var btnWoker = btnWorkers.Where(item => item.Tag.GetNullToEmpty() == GlobalVar.selectedPdirCls);
                            if (btnWoker.Any())
                            {
                                btnWoker.Take(1).First().PerformClick();
                            }
                        }
                        ReceiveData("WorkPDIR", null, DataCallback, null);
                        PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
                        WorkEnd();
                    }
                }
            }

            else        //시작버튼 클릭 할 때 
            {
                if (mPdirNo == "")
                {
                    ShowErrBox("작업을 먼저 선택하여 주십시오.", true);
                    return;
                }

                if (GlobalVar.selectedPdirCls == "20")      //생산일 때
                {
                    //1) RM3020M 에 없는 작지일 때 예외처리
                    //List<SendDataV2> list = new List<SendDataV2>();
                    //list.Add(new SendDataV2("USP_POP_PDIR_ST", new DataTable().RowAdd()
                    //    .DataTableColumnInputData("R_CRUD", "R10")
                    //    .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                    //    .DataTableColumnInputData("V_PROC_CD", mProcCd)
                    //                     ));


                    List<SendDataV2> list3 = new List<SendDataV2>();
                    list3.Add(new SendDataV2("USP_POP_PDIR_ST_BUTTON", new DataTable().RowAdd()
                                           .DataTableColumnInputData("R_CRUD", "I10")
                                           .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                           .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                           .DataTableColumnInputData("V_WORK_STATE", "S")
                                           .DataTableColumnInputData("R_EMP_NO", EmpNoList[0].ItemArray[0])
                                           .DataTableColumnInputData("V_PDIR_EMP_NO", EmpNoList[0].ItemArray[0])
                                           .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                                           .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                                           .DataTableColumnInputData("V_LINE_CLS", mLineCls)
                                         ));

                    ReturnData rtn3 = ProcCall(list3);
                    if (!rtn3.success)
                    {
                        return;
                    }

                    SetPdirST_YN("Y");

                    ////Lot Info가 있다면 
                    //if (rtn.data.GetData(0).Rows.Count > 0)
                    //{
                    //    DataTable dt = new DataTable();
                    //    //DataTable newDt = new DataTable();

                    //    dt = rtn.data.GetData(0);
                    //    //newDt = MakeLotListTable(dt);

                    //    List<ColumnInfo> listColumn = new List<ColumnInfo>();
                    //    foreach (DataColumn col in dt.Columns)
                    //    {
                    //        listColumn.Add(new ColumnInfo(col.ColumnName));
                    //    }

                    //    if (ShowForm(typeof(LotListForm), true, listColumn, dt, "Lot리스트", 120, 120, "LotList") == DialogResult.OK)
                    //    {
                    //        SetPdirST_YN("Y");
                    //    }

                    //Lot Info가 없다면
                    //    else
                    //    {
                    //        
                    //    }
                    //}

                }
            }

            //출고일 때
            if (GlobalVar.selectedPdirCls == "30")
            {

            }
        }

        private DataTable MakeLotListTable(DataTable dt)
        {
            DataTable newDt = new DataTable();
            newDt = dt.Clone();

            foreach (DataRow row in dt.Rows)
            {
                var qty = row["QTY"].GetNullToZero();
                for (int i = 0; i < qty; i++)
                {
                    newDt.Rows.Add(row.ItemArray);
                }
            }
            return newDt;
        }

        public void WorkEnd()
        {
            var childForms = Application.OpenForms.OfType<MainForm>();
            if (childForms.Any())
            {
                childForms.First().sWorkEnd();
            }
        }



        protected override void DataInit()
        {
            base.DataInit();

            if (!DesignMode)
            {
                DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1000", GlobalVar.CorpCd);

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        int index = (dt.Rows.IndexOf(row)) + 1;
                        var btnWorker = btnWorkers.Where(item => item.Name.ToUpper() == "BTNPDIRCLS" + index.ToString()).ToList();

                        if (btnWorker.Any())
                        {
                            btnWorker[0].Text = row["NM"].ToString();
                            btnWorker[0].Tag = row["CD_V1"].ToString();

                            lc.GetItemByControl(btnWorker[0]).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

                            if (btnWorker[0].Tag.Equals("40"))
                                lc.GetItemByControl(btnWorker[0]).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        }

                    }
                }
            }

            InitEquip();

            this.WindowState = FormWindowState.Maximized;



#if DEBUG
            // TODO : Kang 삭제할것
            if (System.Environment.GetEnvironmentVariable("COMPUTERNAME") == "POWERWEB-DEV"
                )
            {
                int screenNumber = 2;
                Screen[] screens = Screen.AllScreens;

                if (screenNumber >= 0 && screenNumber < screens.Length)
                {
                    bool maximised = false;
                    if (WindowState == FormWindowState.Maximized)
                    {
                        WindowState = FormWindowState.Normal;
                        maximised = true;
                    }
                    Location = screens[screenNumber].WorkingArea.Location;
                    if (maximised)
                    {
                        WindowState = FormWindowState.Maximized;
                    }
                }
            }
#endif
        }

        /// <summary>
        /// 지시구분변경 초기화
        /// </summary>
        private void PdirClsChangeInit()
        {
            //공정별 버튼 모두 숨김
            var btnPdirClsTypes = controls.OfType<ButtonEx>().Where(item => item.Name.ToUpper().Contains("BTNPDIRTYPE"));
            foreach (var item in btnPdirClsTypes)
            {
                lc.GetItemByControl(item).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (SplashScreenManager.Default != null)
                    SplashScreenManager.CloseForm();
            }
        }

        private void BtnSetConfig_Click(object sender, EventArgs e)
        {
            ShowForm(typeof(ConfigForm), true, title: "장비 && 환경 설정", widthPercent: 70, heightPercent: 80);
        }

        private void BtnAppExit_Click(object sender, EventArgs e)
        {
            if (ShowMsgResultBox("종료 하시겠습니까?") == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            digitalDisplayControl1.DigitText = DateTime.Now.ToString("HH:mm:ss");
        }

        private void lblBottomMessage_DoubleClick(object sender, EventArgs e)
        {
            ShowForm(typeof(LogForm), false);
        }

        private void AllRefreshCreateViewInfo()
        {
            foreach (ButtonEx control in btnWorkers)
            {
                control.ViewHot = View.Controls.ButtonEx.viewHot.Off;
                control.RefreshCreateViewInfo();
                control.Refresh();
            }
        }

        /// <summary>
        /// 왼쪽 버튼(지시구분 버큰) 클릭 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnWork_Click(object sender, EventArgs e)
        {
            AllRefreshCreateViewInfo();

            Application.OpenForms.OfType<MainForm>().First().WoringClear();

            ButtonEx btnWork = sender as ButtonEx;

            lc.GetItemByControl(btnPdirEnd).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            lc.GetItemByControl(btnPdirWeight).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            PdirClsChangeInit();
            BtnWeightSearch();
            if (btnWork != null)
            {
                btnWork.ViewHot = View.Controls.ButtonEx.viewHot.On;
                btnWork.RefreshCreateViewInfo();
                btnWork.Refresh();

                PdirClsChange(btnWork);

                GlobalVar.selectedPdirCls = btnWork.Tag.GetNullToEmpty();

                foreach (ButtonEx button in controls.OfType<ButtonEx>().Where(item => item.Name.ToUpper().Contains("BTNPDIRTYPE")).ToList())
                {
                    button.Tag = StringHandler.Right(button.Name, 1) + "0";
                }
                if (GlobalVar.selectedPdirCls == "10")
                {
                    GlobalVar.EmpNoList = null;

                    WorkOrOut = "IN";

                    btnPdirType7.Text = "불량 내역";
                    btnPdirType7.Tag = "70";
                    lc.GetItemByControl(btnPdirType7).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;


                    btnPdirEnd.Text = "완료처리";

                    ReceiveData("WorkPDIR", null, DataCallback, null);
                    PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
                }
                else if (GlobalVar.selectedPdirCls == "20") //생산 메뉴
                {
                    GlobalVar.EmpNoList = null;

                    WorkOrOut = "Work";
                    //DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
                    //dt = dt.AsEnumerable().Where(row => row["CD_V4"].GetNullToEmpty() != "").CopyToDataTable();
                    //if (dt != null)
                    //{
                    //    foreach (DataRow row in dt.Rows)
                    //    {
                    //        int index = (dt.Rows.IndexOf(row)) + 1;
                    //        var btnPdirClsTypes = controls.OfType<ButtonEx>().Where(item => item.Name.ToUpper() == "BTNPDIRTYPE" + index).ToList();

                    //        if (btnPdirClsTypes.Any())
                    //        {
                    //            foreach (var item in btnPdirClsTypes)
                    //            {
                    //                string name = row["CD_V4"].ToString();

                    //                //if (WindowsFormsSettings.TouchUIMode == TouchUIMode.True)
                    //                //{
                    //                //    name = name.Replace("/r/n", Environment.NewLine);
                    //                //}

                    //                name = name.Replace("/r/n", Environment.NewLine);

                    //                btnPdirClsTypes[0].Text = name;
                    //                btnPdirClsTypes[0].Tag = row["ID"].ToString();
                    //                //btnPdirClsTypes[0].Tag = row["CD_V1"].ToString(); //부서코드가 들어가는경우

                    //                lc.GetItemByControl(btnPdirClsTypes[0]).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    //            }
                    //        }
                    //    }
                    //}
                    //
                    btnPdirType6.Text = "전자저울";
                    lc.GetItemByControl(btnPdirType6).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    lc.GetItemByControl(btnLeafy).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    lc.GetItemByControl(btnBulbs).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    lc.GetItemByControl(btnPdirWeight).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    //
                    btnPdirType7.Text = "중단";
                    btnPdirType7.Tag = "70";

                    btnPdirEnd.Text = "시작";

                    lc.GetItemByControl(btnPdirType7).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    ReceiveData("WorkPDIR", null, DataCallback, null);
                    List<SendDataV2> list3 = new List<SendDataV2>();
                    list3.Add(new SendDataV2("USP_POP_WEIGHT", new DataTable().RowAdd()
                                            .DataTableColumnInputData("R_CRUD", "R11")
                                            ));
                    ReturnData rtn3 = ProcCall(list3);
                    PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
                }
                else if (GlobalVar.selectedPdirCls == "30")
                {
                    GlobalVar.EmpNoList = null;

                    WorkOrOut = "Out";

                    //출고방법지정 버튼 동적 생성
                    /*
                    DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1360", GlobalVar.CorpCd);

                    if (dt != null)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            int index = (dt.Rows.IndexOf(row)) + 1;
                            var btnPdirClsTypes = controls.OfType<ButtonEx>().Where(item => item.Name.ToUpper() == "BTNPDIRTYPE" + index).ToList();

                            if (btnPdirClsTypes.Any())
                            {
                                foreach (var item in btnPdirClsTypes)
                                {
                                    btnPdirClsTypes[0].Text = row["NM"].ToString();
                                    btnPdirClsTypes[0].Tag = row["CD_V1"].ToString();

                                    lc.GetItemByControl(btnPdirClsTypes[0]).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                }
                            }
                        }
                    }
                    */

                    btnPdirType7.Text = "출하";
                    btnPdirType7.Tag = "70";

                    btnPdirEnd.Text = "시작";

                    //임시
                    lc.GetItemByControl(this.btnPdirType7).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    ReceiveData("WorkPDIR", null, DataCallback, null);
                    PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
                }
                else if (GlobalVar.selectedPdirCls == "40")
                {
                    FactMES.Win.Utils.GlobalVar.WebServerMode = GlobalVar.WebServerMode;
                    FactMES.Win.Utils.GlobalVar.RealServerURI = GlobalVar.RealServerURI;
                    FactMES.Win.Utils.GlobalVar.DebugServerURI = GlobalVar.DebugServerURI;
                    FactMES.Win.Utils.GlobalVar.TestServerURI = GlobalVar.TestServerURI;
                    FactMES.Win.Utils.GlobalVar.CorpCd = GlobalVar.CorpCd;
                    FactMES.Win.Utils.GlobalVar.IsReal = GlobalVar.IsReal;

                    QD210130L10 frm = new QD210130L10();
                    frm.WindowState = FormWindowState.Maximized;
                    frm.ReferData = "POP";
                    frm.Controls.OfType<FactMES.View.Controls.LayoutControlEx>().First().Items.Where(item => item.Name == "lcGroupSearch").First().Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    frm.Controls.OfType<FactMES.View.Controls.LayoutControlEx>().First().Items.Where(item => item.Name == "lcItemDownLoad").First().Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    frm.Controls.OfType<FactMES.View.Controls.LayoutControlEx>().First().Items.Where(item => item.Name == "lcItemPreview").First().Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    frm.Show();
                }
            }
        }

        /// <summary>
        /// 지시구분 변경
        /// </summary>
        /// <param name="btnWork"></param>
        private void PdirClsChange(ButtonEx btnWork)
        {
            mPdirClsName = btnWork.Text;
            lastBarcode = string.Empty;
        }

        private void Scan(string data)
        {
            string reScanData = string.Empty;
            reScanData = data;
            GlobalVar.isscan = true;
            int rowcnt = 0;
            try
            {
                try
                {
                    List<DataRow> EmpNoList = new List<DataRow>();
                    EmpNoList = GlobalVar.EmpNoList;

                    if (EmpNoList.GetNullToEmpty() == String.Empty)
                    {
                        ShowErrBox("작업자를 선택하여 주십시오.", true);
                        Message = LogMessage(FuncEx.LogType.NORMAL, $"작업자를 선택하여 주십시오.");
                        return;
                    }

                    List<SendDataV2> list = new List<SendDataV2>();
                    list.Add(new SendDataV2("USP_PPU10010L10_R10", new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R10")
                            .DataTableColumnInputData("V_EDIR_NO", data)
                     ));

                    ReturnData rtn = ProcCall(list);
                    if (rtn.success)
                    {
                        rowcnt = rtn.data.Count;
                        if (rowcnt == 1)
                        {
                            PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
                            if (WorkOrOut == "Work")
                            {
                                for (var i = 0; i < rtn.data.GetData(0).Rows.Count; i++)
                                {
                                    //2022-08-23 소숫점으로 반영되도록 수정(주석)
                                    //rtn.data.GetData(0).Rows[i]["S_PRO_QTY"] = rtn.data.GetData(0).Rows[i]["S_GOD_QTY"].GetIntNullToZero() +
                                    //                                           rtn.data.GetData(0).Rows[i]["S_BAD_QTY"].GetIntNullToZero();

                                    //2022-08-23 소숫점으로 반영되도록 수정
                                    rtn.data.GetData(0).Rows[i]["S_PRO_QTY"] = rtn.data.GetData(0).Rows[i]["S_GOD_QTY"].GetDecimalNullToZero() +
                                                                               rtn.data.GetData(0).Rows[i]["S_BAD_QTY"].GetDecimalNullToZero();

                                }
                            }
                            if (WorkOrOut == "IN")
                            {
                                rtn.data.GetData(0).Columns.Add("J_QTY", typeof(int), "IIF(QTY - INP_QTY < 0, 0, QTY - INP_QTY)");
                            }
                            ReceiveData("WorkDataLoad", rtn.data.GetData(0), DataCallback, null);
                            string toWaCd = rtn.data.GetData(0).Rows[0]["WACD"].GetNullToEmpty();
                            mPdirNo = rtn.data.GetData(0).Rows[0]["EDIR_NO"].GetNullToEmpty();
                            DataTable dt1 = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mPd1370, GlobalVar.CorpCd, "PD1370", "70");
                            if (ShowForm(typeof(Out1000Form), true, title: $"출고처리", var1: toWaCd, data1: dt1) == DialogResult.OK)
                            {

                                //var selRows = rtn.data.GetData(0).Rows[0]["EDIR_NO"].GetNullToEmpty() == "70");

                                //if (selRows.Any())
                                //{
                                //    selectedIndex = Application.OpenForms.OfType<MainForm>().First().gridEx.DataTable.Rows.IndexOf(selRows.First());

                                //    //btnPdirCls3.Perform ();
                                //}
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowErrBox(ex);
                }



            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        public void Port1Rcv2(string data)
        {
            Scan(data);
        }

        #endregion

        /// <summary>
        ///  오른쪽 버튼(지시구분별 기능버튼) 클릭 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPdirType_Click(object sender, EventArgs e)
        {
            List<DataRow> EmpNoList = new List<DataRow>();
            EmpNoList = GlobalVar.EmpNoList;

            if (EmpNoList.GetNullToEmpty() == String.Empty)
            {
                ShowErrBox("작업자를 선택하여 주십시오.", true);
                Message = LogMessage(FuncEx.LogType.NORMAL, $"작업자를 선택하여 주십시오.");
                return;
            }



            ButtonEx button = (sender as ButtonEx);
            if (button != null)
            {
                string pdirType = button.Tag.GetNullToEmpty();
                GlobalVar.EmtCls = "";//납품방법
                GlobalVar.EmetsubCls = "";//납품방법상세
                GlobalVar.ReqTmCls = "";//오전,오후

                if (GlobalVar.selectedPdirCls == "30")
                {
                    if (pdirType == "10" || pdirType == "20" || pdirType == "30" || pdirType == "40" || pdirType == "50" || pdirType == "60")
                    {
                        DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mPd1370, GlobalVar.CorpCd, "PD1370", pdirType);
                        List<ColumnInfo> listColumn = new List<ColumnInfo>();
                        GlobalVar.EmtCls = pdirType;
                        if (dt.Rows.Count == 0)
                        {
                            ShowErrBox("공통코드에 저장된 기사가 없습니다.", true);
                            return;
                        }

                        foreach (DataColumn col in dt.Columns)
                        {
                            listColumn.Add(new ColumnInfo(col.ColumnName));
                        }
                        Title2 = $"{button.Text.GetNullToEmpty()}";
                        ShowForm(typeof(AllocationForm), true, listColumn, dt, "배차처리", 50, 70, "Allocation");

                    }

                    else if (pdirType == "70")
                    {
                        if (mPdirNo == "")
                        {
                            ShowErrBox("출고지시서를 선택하여 주십시오.", true);
                            return;
                        }

                        string toWaCd = Application.OpenForms.OfType<MainForm>().First().gridEx.GetValue(Application.OpenForms.OfType<MainForm>().First().gridEx.FocusedRowHandle, "WACD").GetNullToEmpty();
                        DataTable dt1 = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mPd1370, GlobalVar.CorpCd, "PD1370", pdirType);
                        if (ShowForm(typeof(Out1000Form), true, title: $"출고처리", var1: toWaCd, data1: dt1) == DialogResult.OK)
                        {

                            var selRows = Application.OpenForms.OfType<MainForm>().First().gridEx.DataTable.AsEnumerable().Where(row => row["EDIR_NO"].GetNullToEmpty() == mPdirNo);

                            if (selRows.Any())
                            {
                                selectedIndex = Application.OpenForms.OfType<MainForm>().First().gridEx.DataTable.Rows.IndexOf(selRows.First());

                                //btnPdirCls3.PerformClick();
                            }
                        }

                    }
                    else if (pdirType == "90")
                    {
                        DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mPd1370, GlobalVar.CorpCd, "PD1370", pdirType);
                        List<ColumnInfo> listColumn = new List<ColumnInfo>();
                        GlobalVar.EmtCls = pdirType;

                        foreach (DataColumn col in dt.Columns)
                        {
                            listColumn.Add(new ColumnInfo(col.ColumnName));
                        }

                        ShowForm(typeof(AllocationForm), true, listColumn, dt, "배차처리", 100, 100, "Allocation");
                    }
                }
                else if (GlobalVar.selectedPdirCls == "20")
                {
                    ButtonEx btnWork = sender as ButtonEx;

                    if (btnWork != null)
                    {
                        btnWork.ViewHot = View.Controls.ButtonEx.viewHot.On;
                        btnWork.RefreshCreateViewInfo();
                        btnWork.Refresh();

                        GlobalVar.selectedDepart = btnWork.Tag.GetNullToEmpty();

                        Title4 = "";

                        //ReceiveData("WorkPDIR", null, DataCallback, null);
                        //PRIRLoad(GlobalVar.selectedDepart, mProcCls);
                    }

                    //TO DO: 중단 버튼 기능
                    if (pdirType == "70")
                    {
                        if (btnPdirType7.Text == "중단")      //중단 버튼 일 때
                        {
                            try
                            {
                                //TODO : TEMP TABLE 에 버튼 상태 STOPPED로  INSERT
                                List<SendDataV2> list = new List<SendDataV2>();
                                list.Add(new SendDataV2("USP_POP_PDIR_ST_BUTTON", new DataTable().RowAdd()
                                                       .DataTableColumnInputData("R_CRUD", "I10")
                                                       .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                                       .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                                       .DataTableColumnInputData("V_WORK_STATE", "P")
                                                       .DataTableColumnInputData("R_EMP_NO", EmpNoList[0].ItemArray[0])
                                                       .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                                                       .DataTableColumnInputData("V_PDIR_EMP_NO", EmpNoList[0].ItemArray[0])
                                                     ));

                                ReturnData rtn = ProcCall(list);

                                if (rtn.success)
                                {
                                    Message = LogMessage(FuncEx.LogType.NORMAL, $"작업지시번호 {mPdirNo}가 중단처리 되었습니다." + Environment.NewLine);

                                    //중단시 버튼 세팅
                                    SetPdirCOM_YN("P");

                                    //중단 처리 시 작업자 해제
                                    GlobalVar.EmpNoList = null;
                                }
                                else
                                {
                                    throw new Exception("작업 중단 중 오류발생");
                                }
                            }
                            catch (Exception ex)
                            {
                                ShowErrBox(ex);
                                return;
                            }
                        }
                        else           //중단 해제 버튼 일 때 
                        {
                            try
                            {
                                //List<SendDataV2> list = new List<SendDataV2>();
                                //list.Add(new SendDataV2("USP_POP_PDIR_ST",new DataTable().RowAdd()
                                //    .DataTableColumnInputData("R_CRUD","U20")
                                //    .DataTableColumnInputData("V_COM_YN", "N")
                                //    .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                                //    .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                //    .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                //    .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                                //    .DataTableColumnInputData("V_LINE_CLS", mLineCls)
                                //    .DataTableColumnInputData("R_EMP_NO", EmpNoList[0].ItemArray[0])
                                //    ));

                                //TODO : TEMP TABLE 에 버튼 상태 RESTARTED로  INSERT
                                List<SendDataV2> list = new List<SendDataV2>();
                                list.Add(new SendDataV2("USP_POP_PDIR_ST_BUTTON", new DataTable().RowAdd()
                                                       .DataTableColumnInputData("R_CRUD", "I10")
                                                       .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                                                       .DataTableColumnInputData("V_PROC_CD", mProcCd)
                                                       .DataTableColumnInputData("V_WORK_STATE", "RES")
                                                       .DataTableColumnInputData("V_EQUI_CD", mEQInfo)
                                                       .DataTableColumnInputData("V_LINE_CLS", mLineCls)
                                                       .DataTableColumnInputData("R_EMP_NO", EmpNoList[0].ItemArray[0])
                                                       .DataTableColumnInputData("V_WORK_EMP_NO", EmpNoList[0].ItemArray[0])
                                                       .DataTableColumnInputData("V_PDIR_EMP_NO", EmpNoList[0].ItemArray[0])
                                                     ));

                                ReturnData rtn = ProcCall(list);

                                if (rtn.success)
                                {
                                    Message = LogMessage(FuncEx.LogType.NORMAL, $"작업지시번호 {mPdirNo}가 중단해제 되었습니다." + Environment.NewLine);

                                    SetPdirCOM_YN("N");
                                    SetPdirST_YN("N");
                                }
                                else
                                {
                                    throw new Exception("작업 중단 해제 중 오류발생");
                                }
                            }
                            catch (Exception ex)
                            {
                                ShowErrBox(ex);
                            }
                        }



                    }
                }
                else if (GlobalVar.selectedPdirCls == "10")
                {
                    if (pdirType == "70" && mPdirNo.GetNullToEmpty() != string.Empty)
                    {
                        DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetPopBadList, GlobalVar.CorpCd, mPdirNo);
                        List<ColumnInfo> columns = new List<ColumnInfo>();

                        foreach (DataColumn col in dt.Columns)
                        {
                            columns.Add(new ColumnInfo(col.ColumnName));
                        }
                        ShowForm(typeof(BadListForm), true, columns, dt, "불량내역", 40, 50, "BadList");
                    }

                    ReceiveData("WorkPDIR", null, DataCallback, null);
                    PRIRLoad(GlobalVar.selectedPdirOrgNo, mProcCls);
                }
            }
        }

        /// <summary>
        /// 작업지시 중단 여부에 따른 버튼 상태 셋팅
        /// </summary>
        /// <param name="com_yn"></param>
        public void SetPdirCOM_YN(string com_yn)
        {
            if (com_yn == "N")   //작업지시가 미완료일 때
            {
                this.btnPdirType7.Text = "중단";
                //중단된 작지가 아니기 때문에 시작, 완료처리 버튼 활성화
                lc.GetItemByControl(this.btnPdirEnd).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
            else                //작업지시가 중단일 때
            {
                this.btnPdirType7.Text = "중단해제";
                //중단해제 하기 전까지 시작, 완료처리 모두 불가
                lc.GetItemByControl(this.btnPdirEnd).Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
        }

        /// <summary>
        /// 자재 투입 여부에 따른 버튼 상태 세팅
        /// </summary>
        /// <param name="st_yn"></param>
        public void SetPdirST_YN(string st_yn)
        {
            if (st_yn == "Y")
            {
                this.btnPdirEnd.Text = "완료처리";
            }
            else
            {
                this.btnPdirEnd.Text = "시작";
            }
        }
        /// <summary>
        /// 시작 후 양품 OR 불량 등록 가능하도록
        /// 시작 전후 상태 확인
        /// </summary>
        /// <returns></returns>
        public bool GetBtnPdirEndState()
        {
            if (this.btnPdirEnd.Text == "시작")
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        /// <summary>
        /// 중단 상태일 때는 양품 OR 불량 등록 불가능 하도록
        /// 작업지시 중단 유무 확인
        /// </summary>
        /// <returns></returns>
        public bool GetPdirComState()
        {
            if (this.btnPdirType7.Text == "중단해제")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }


    public class ColumnInfo
    {
        public string columnName { get; set; }

        public HorzAlignment HorzAlignment { get; set; }

        public string columnCaption { get; set; }
        public FormatType FormatType { get; set; }

        public string Format { get; set; }

        public bool visible { get; set; } = true;

        public ColumnInfo(string columnName, HorzAlignment HorzAlignment = HorzAlignment.Default, string columnCaption = "", FormatType FormatType = FormatType.None, string Format = "", bool visible = true)
        {
            this.columnName = columnName;
            this.HorzAlignment = HorzAlignment;
            this.columnCaption = columnCaption;
            this.FormatType = FormatType;
            this.Format = Format;
            this.visible = visible;

        }

    }
}
