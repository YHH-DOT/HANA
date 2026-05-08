using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraLayout;
using DevExpress.XtraSplashScreen;
using GMINPOP.Models;
using GMINPOP.Util;
using GMINPOP.Util.Handler;
using GMINPOP.View.Controls;
using GMINPOP.View.GridControls;
using GMINPOP.View.Handler;
using GMINPOP.View.Helper;
using GMINPOP.View.POP;
using GMINPOP.View.UserControls;
using GMINPOP.Win.Comm.HttpClients;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace GMINPOP.View.Bases
{
    public partial class BaseForm : XtraForm
    {
        #region Member
        /// <summary>
        /// 스캐너로 스캔한 바코드 데이터 (끊어짐 때문에 생성)
        /// </summary>
        [Description("스캐너 데이터")]
        public string ReceivedBarcodeData;

        [Description("구근류 전자저울")]
        public string Received3StageWeight;

        [Description("엽체류 전자저울")]
        public string ReceivedLeekWeight;

        public Screen mainScreen
        {
            get
            {
                if (Application.OpenForms.OfType<MainForm>().Any())
                {
                    return Screen.FromControl(Application.OpenForms.OfType<MainForm>().FirstOrDefault());
                }
                else
                {
                    return Screen.AllScreens[0];
                }
            }
        }

        #region 기본값
        /// <summary>
        /// 기본 양품 수량
        /// </summary>
        #endregion

        public Keypad keypad = new Keypad();
        protected Skin currentSkin = CommonSkins.GetSkin(UserLookAndFeel.Default);

        bool islot;

        //폼에 전달된 파라미터 데이터
        private object mParamData = null;

        /// <summary>
        /// 폼에 전달된 파라미터 데이터
        /// </summary>
        [Browsable(false)]
        public object ParamData
        {
            get { return this.mParamData; }
            set { this.mParamData = value; }
        }

        //폼에 전달된 참조 데이터
        private object mReferData = null;
        /// <summary>
        /// 폼에 전달된 참조 데이터
        /// </summary>
        [Browsable(false)]
        public object ReferData
        {
            get { return this.mReferData; }
            set { this.mReferData = value; }
        }

        private string mMainParent = null;
        [Browsable(false)]
        public string MainParent
        {
            get { return this.mMainParent; }
            set { this.mMainParent = value; }
        }

        public string Message
        {
            set
            {
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();
                foreach (var form in childForms)
                {
                    form.GetType().GetProperty("MainMessage").SetValue(form, value);
                }

                var popForms = Application.OpenForms.OfType<BasePOPForm>().ToList();
                foreach (var form in popForms)
                {
                    if (form.GetType().GetProperty("PopupMessage") != null)
                    {
                        form.GetType().GetProperty("PopupMessage").SetValue(form, value);
                    }
                }
            }
        }

        public DataParam TitleTotal
        {
            set
            {
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();

                foreach (var form in childForms)
                {
                    form.GetType().GetProperty("Title1").SetValue(form, value.GetValue("T1").GetNullToEmpty());
                    form.GetType().GetProperty("Title2").SetValue(form, value.GetValue("T2").GetNullToEmpty());
                    form.GetType().GetProperty("Title3").SetValue(form, value.GetValue("T3").GetNullToEmpty());
                    form.GetType().GetProperty("Title4").SetValue(form, value.GetValue("T4").GetNullToEmpty());
                }
            }

        }
        [Browsable(false)]
        /// <summary>
        public string Title1
        {
            get
            {
                List<string> message = new List<string>();
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();
                foreach (var form in childForms)
                {
                    message.Add(form.GetType().GetProperty("Title1").GetValue(form).GetNullToEmpty());
                }
                return string.Join(Environment.NewLine, message.ToArray());
            }
            set
            {
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();
                foreach (var form in childForms)
                {
                    form.GetType().GetProperty("Title1").SetValue(form, value);
                }
            }
        }
        [Browsable(false)]
        /// <summary>

        public string Title2
        {
            get
            {
                List<string> message = new List<string>();
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();
                foreach (var form in childForms)
                {
                    message.Add(form.GetType().GetProperty("Title2").GetValue(form).GetNullToEmpty());
                }
                return string.Join(Environment.NewLine, message.ToArray());
            }
            set
            {
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();
                foreach (var form in childForms)
                {
                    form.GetType().GetProperty("Title2").SetValue(form, value);
                }
            }

        }
        [Browsable(false)]
        /// <summary>

        public string Title3
        {
            get
            {
                List<string> message = new List<string>();
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();
                foreach (var form in childForms)
                {
                    message.Add(form.GetType().GetProperty("Title3").GetValue(form).GetNullToEmpty());
                }
                return string.Join(Environment.NewLine, message.ToArray());
            }
            set
            {
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();
                foreach (var form in childForms)
                {
                    form.GetType().GetProperty("Title3").SetValue(form, value);
                }
            }
        }
        [Browsable(false)]
        /// <summary>

        public string Title4
        {
            get
            {
                List<string> message = new List<string>();
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();
                foreach (var form in childForms)
                {
                    message.Add(form.GetType().GetProperty("Title4").GetValue(form).GetNullToEmpty());
                }
                return string.Join(Environment.NewLine, message.ToArray());
            }
            set
            {
                var childForms = Application.OpenForms.OfType<BaseUIForm>().ToList();
                foreach (var form in childForms)
                {
                    form.GetType().GetProperty("Title4").SetValue(form, value);
                }
            }
        }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 생산지시(Work) or 
        /// 지서(Out)
        /// </summary>
        public string WorkOrOut { get; set; } = "Work";

        public bool IsfirstLoad = false;

        /// <summary>
        /// 그리드 레이아웃 변경시점
        /// </summary>
        public bool IsGridLoad = false;

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 진행중인 제품코드와 리비전, Bom 코드, Bom 리비전
        /// </summary>
        public string mItemCd { get { return GlobalVar.ItemCd; } set { GlobalVar.ItemCd = value; } }
        [Browsable(false)]
        public string mItemRv { get { return GlobalVar.ItemRv; } set { GlobalVar.ItemRv = value; } }
        [Browsable(false)]
        public string mPartCd { get { return GlobalVar.PartCd; } set { GlobalVar.PartCd = value; } }
        public string mBomCd { get { return GlobalVar.BomCd; } set { GlobalVar.BomCd = value; } }
        [Browsable(false)]
        public string mBomRv { get { return GlobalVar.BomRv; } set { GlobalVar.BomRv = value; } }
        [Browsable(false)]
        public string mPbQty { get { return GlobalVar.PbQty; } set { GlobalVar.PbQty = value; } }
        [Browsable(false)]

        /// <summary>
        /// 스캐너1
        /// </summary>
        [Description("스캐너1")]
        public SerialPort portScan1 = new SerialPort();
        /// <summary>
        /// 스캐너2
        /// </summary>
        [Description("스캐너2")]
        public SerialPort portScan2 = new SerialPort();
        /// <summary>
        /// 프린터
        /// </summary>
        [Description("프린터")]
        public SerialPort portPrint = new SerialPort();
        /// <summary>
        /// 프린터
        /// </summary>
        [Description("엽채류")]
        public SerialPort portWeight1 = new SerialPort();
        /// <summary>
        /// 프린터
        /// </summary>
        [Description("구근류")]
        public SerialPort portWeight2 = new SerialPort();

        public void SetTitleAll()
        {
            string var1 = GlobalVar.PdirClsName.GetNullToNull() ?? "미선택";
            string var2 = GlobalVar.ProcClsName.GetNullToNull() ?? "미선택";
            string var3 = GlobalVar.EquipName.GetNullToNull() ?? "미선택";
            string var4 = GlobalVar.WorkerEmpName.GetNullToNull() ?? "미선택";
            string var5 = GlobalVar.ShifClsName.GetNullToNull() ?? "미선택";

            DataParam title = new DataParam();
            title.Add("T1", var1);
            title.Add("T2", var2);
            title.Add("T3", var3);
            title.Add("T4", var4);
            title.Add("T5", var5);

            TitleTotal = title;
        }


        #region 작업정보

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 지시구분
        /// </summary>
        public string mPdirCls { get { return GlobalVar.PdirCls; } set { GlobalVar.PdirCls = value; } }
        public string mEQInfo { get { return GlobalVar.EQInfo; } set { GlobalVar.EQInfo = value; } }
        public string mMDCode{ get { return GlobalVar.MDCode; } set { GlobalVar.MDCode = value; } }

        public string mLineCls { get { return GlobalVar.LineCls; } set { GlobalVar.LineCls = value; } }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 지시구분
        /// </summary>
        public string mPdirClsName
        {
            get
            {
                return GlobalVar.PdirClsName;
            }
            set
            {
                GlobalVar.PdirClsName = value;
                SetTitleAll();

            }
        }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 지시공정
        /// </summary>
        public string mProcCls { get { return GlobalVar.ProcCls; } set { GlobalVar.ProcCls = value; } }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 지시공정
        /// </summary>
        public string mProcClsName
        {
            get
            {
                return GlobalVar.ProcClsName;
            }
            set
            {
                GlobalVar.ProcClsName = value;
                SetTitleAll();
            }
        }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 설비
        /// </summary>
        public string mEquip { get { return GlobalVar.Equip; } set { GlobalVar.Equip = value; } }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 설비
        /// </summary>
        public string mEquipName
        {
            get
            {
                return GlobalVar.EquipName;
            }
            set
            {
                GlobalVar.EquipName = value;
                SetTitleAll();
            }
        }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 작업자
        /// </summary>
        public string mWorker { get { return GlobalVar.WorkerEmpNo; } set { GlobalVar.WorkerEmpNo = value; } }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 작업자
        /// </summary>
        public string mWorkerName
        {
            get
            {
                return GlobalVar.WorkerEmpName;
            }
            set
            {
                GlobalVar.WorkerEmpName = value;
                SetTitleAll();
            }
        }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 부서
        /// </summary>
        public string mOrgNo { get { return GlobalVar.WorkerOrgNo; } set { GlobalVar.WorkerOrgNo = value; } }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 작업조코드
        /// </summary> 
        public string mShifCls { get { return GlobalVar.ShifCls; } set { GlobalVar.ShifCls = value; } }

        [Browsable(false)]
        /// <summary>
        /// <summary>
        /// 주/야간
        /// </summary>
        public string mShifClsName
        {
            get
            {
                return GlobalVar.ShifClsName;
            }
            set
            {
                GlobalVar.ShifClsName = value;
                SetTitleAll();
            }
        }

        [Browsable(false)]
        /// <summary>
        public int DefautOKValue
        {
            get
            {
                return GlobalVar.DefautOKValue;
            }
            set
            {
                GlobalVar.DefautOKValue = value;
            }
        }

        [Browsable(false)]
        /// <summary>
        /// 지시번호
        /// </summary>
        public string mPdirNo { get { return GlobalVar.PdirNo; } set { GlobalVar.PdirNo = value; } }

        public string mPdirSq { get { return GlobalVar.PdirSq; } set { GlobalVar.PdirSq = value; } }

        public string mProcCd { get { return GlobalVar.ProcCd; } set { GlobalVar.ProcCd = value; } }
        
        [Browsable(false)]
        /// <summary>
        /// 출하일자
        /// </summary>
        public string mEdirDt { get { return GlobalVar.EdirDt; } set { GlobalVar.EdirDt = value; } }
        #endregion

        /// <summary>
        /// 마지막 스캔 바코드(CNC 불량 등록시 로트, 작업일자 등을 가져오기 위함)
        /// </summary>
        [Browsable(false)]

        /// <summary>
        public string lastBarcode { get { return GlobalVar.lastBarcode; } set { GlobalVar.lastBarcode = value; } }
        protected virtual void WorkDataLoad(DataTable param) { }
        protected virtual void WorkPDIR(object param) { }
        protected virtual void SelectedRow(object param, string codeCls) { }

        public delegate void Callback(string port, object data, object var1);

        #endregion

        #region 생성자
        public BaseForm()
        {
            InitializeComponent();

            portScan1.DataReceived += PortScan1_DataReceived;
            portScan2.DataReceived += PortScan2_DataReceived;
            portPrint.DataReceived += portPrint_DataReceived;
            portWeight1.DataReceived += PortWeight1_DataReceived;
            portWeight2.DataReceived += PortWeight2_DataReceived;
        }

        private void PortWeight1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //string rcvData = portPrint.ReadExisting();
            //LogMessage(FuncEx.LogType.PORTRCV, $"[PORT4] {rcvData}");
            //ReceiveData("PORT4", rcvData, DataCallback, null);
            string rcvData = string.Empty;
            rcvData = portWeight1.ReadExisting();
            Received3StageWeight += rcvData; //구근류 샘플
            if (Received3StageWeight.Contains("Weight") && Received3StageWeight.Contains("kg") && Received3StageWeight.Count() == 110) //조건 검토
            {
                Received3StageWeight = Received3StageWeight.Substring(81, 5);  //총 다섯자리만 계산해 봄
                double weight = Convert.ToDouble(Received3StageWeight);
                System.Threading.Thread T = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(ProcessData3Stage));
                T.Start(Received3StageWeight);
                Received3StageWeight = string.Empty;

                portWeight1.DiscardInBuffer(); //해당 포트로 변경 필요 4,5번
            }
            else
            {
                return;
            }
        }

        private void PortWeight2_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //string rcvData = portPrint.ReadExisting();
            //LogMessage(FuncEx.LogType.PORTRCV, $"[PORT4] {rcvData}");
            //ReceiveData("PORT4", rcvData, DataCallback, null);
            string rcvData = string.Empty;
            rcvData = portWeight2.ReadExisting();
            ReceivedLeekWeight += rcvData; //구근류 샘플
            if (ReceivedLeekWeight.Contains("Weight") && ReceivedLeekWeight.Contains("kg") && ReceivedLeekWeight.Count() == 110) //조건 검토
            {
                ReceivedLeekWeight = ReceivedLeekWeight.Substring(81, 5);  //총 다섯자리만 계산해 봄
                double weight = Convert.ToDouble(ReceivedLeekWeight);
                System.Threading.Thread T = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(ProcessDataLeek));
                T.Start(ReceivedLeekWeight);
                ReceivedLeekWeight = string.Empty;

                portWeight2.DiscardInBuffer(); //해당 포트로 변경 필요 4,5번
            }
            else
            {
                //ReceivedLeekWeight = string.Empty; 비워주면 에러남.. 2023.04.05
                return;
            }
        }

        public void ProcessData3Stage(Object rcvData)
        {
            LogMessage(FuncEx.LogType.PORTRCV, $"[PORT4] {rcvData.ToString()}");
            ReceiveData("PORT4", rcvData.ToString(), DataCallback, null);
        }

        public void ProcessDataLeek(Object rcvData)
        {
            LogMessage(FuncEx.LogType.PORTRCV, $"[PORT5] {rcvData.ToString()}");
            ReceiveData("PORT5", rcvData.ToString(), DataCallback, null);
        }

        //private void PortWeight2_DataReceived(object sender, SerialDataReceivedEventArgs e)
        //{
        //    string rcvData = portPrint.ReadExisting();
        //    LogMessage(FuncEx.LogType.PORTRCV, $"[PORT5] {rcvData}");
        //    ReceiveData("PORT5", rcvData, DataCallback, null);
        //}
        #endregion

        #region 이벤트

        protected override void OnLoad(EventArgs e)
        {
            try
            {
                //베이스 로드이벤트 수행
                base.OnLoad(e);
                //컨트롤설정 메소드 실행
                InitControls();
                // 그리드 초기화
                InitGrid();

                var gridControls = this.GetAllControls(isRecursive: true).OfType<GridEx>().ToList();
                foreach (var item in gridControls)
                {
                    if (item.ParentForm.GetType() != typeof(MainForm))
                    {
                        item.RestoreLayoutToRegistryV2();
                    }
                    if (item.mLayoutAutoSave)
                    {
                        item.MainView.ColumnWidthChanged += (object sender, ColumnEventArgs e2) =>
                        {
                            if (IsGridLoad)
                            {
                                item.SaveLayoutToRegistryV2(false);
                            }
                        };
                        item.MainView.ColumnPositionChanged += (object sender, EventArgs e2) =>
                        {
                            if (IsGridLoad)
                            {
                                item.SaveLayoutToRegistryV2(false);
                            }
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            this.Text = GlobalVar.CorpNm + " POP";

            // 데이터 초기화
            DataInit();
        }

        protected virtual void InitControls()
        {
            int minWidth = Math.Min(mainScreen.WorkingArea.Width, this.Size.Width);
            int minHeight = Math.Min(mainScreen.WorkingArea.Height, this.Size.Height);
            this.Size = new Size(minWidth, minHeight);
        }

        protected virtual void DataInit()
        {
        }

        protected virtual void InitGrid()
        {
        }

        #endregion


        #region DataCallback
        protected virtual void DataCallback(string arg, object data, object var1)
        {
            if (arg.ToString().Equals("PORT1"))
            {
                Action act = () =>
                {
                    foreach (var item in Application.OpenForms.OfType<BaseForm>().ToList())
                    {
                        //라벨발행인 경우
                        
                            MethodInfo addMethod = item.GetType().GetMethod("Port1Rcv");
                            if (addMethod != null)
                            {
                                object result = addMethod.Invoke(item, new object[] { data.ToString() });
                            }
                        
                        //출하지시인 경우
                        if(GlobalVar.selectedPdirCls == "30")
                        {
                            MethodInfo addMethod2 = item.GetType().GetMethod("Port1Rcv2");
                            if (addMethod2 != null)
                            {
                                object result2 = addMethod2.Invoke(item, new object[] { data.ToString() });
                            }
                        }
                        //출하인경우
                        if (GlobalVar.selectedPdirCls == "200")
                        {
                            MethodInfo addMethod3 = item.GetType().GetMethod("Port1Rcv3");
                            if (addMethod3 != null)
                            {
                                object result3 = addMethod3.Invoke(item, new object[] { data.ToString() });
                            }
                        }
                    }
                };
                //this.Invoke(act);
                this.SafeInvoke(act, true);
            }
            else if (arg.ToString().Equals("PORT2"))
            {
                Action act = () =>
                {
                    foreach (var item in Application.OpenForms)
                    {
                        MethodInfo addMethod = item.GetType().GetMethod("Port2Rcv");
                        if (addMethod != null)
                        {
                            object result = addMethod.Invoke(item, new object[] { data.ToString() });
                        }
                    }
                };
                //this.Invoke(act);
                this.SafeInvoke(act, true);
            }
            else if (arg.ToString().Equals("PORT3"))
            {
                Action act = () =>
                {
                    foreach (var item in Application.OpenForms)
                    {
                        MethodInfo addMethod = item.GetType().GetMethod("Port3Rcv");
                        if (addMethod != null)
                        {
                            object result = addMethod.Invoke(item, new object[] { data.ToString() });
                        }
                    }
                };
                this.Invoke(act);
            }
            else if (arg.ToString().Equals("PORT4"))    //나중에 5번 추가
            {
                Action act = () =>
                {
                    foreach (var item in Application.OpenForms)
                    {
                        MethodInfo addMethod = item.GetType().GetMethod("Port4Rcv");
                        if (addMethod != null)
                        {
                            object result = addMethod.Invoke(item, new object[] { data.ToString() });
                        }
                    }
                };
                this.SafeInvoke(act, true);
            }

            else if (arg.ToString().Equals("PORT5"))    //나중에 5번 추가
            {
                Action act = () =>
                {
                    foreach (var item in Application.OpenForms)
                    {
                        MethodInfo addMethod = item.GetType().GetMethod("Port5Rcv");
                        if (addMethod != null)
                        {
                            object result = addMethod.Invoke(item, new object[] { data.ToString() });
                        }
                    }
                };
                this.SafeInvoke(act, true);
            }

            else if (arg.ToString().Equals("WorkDataLoad"))
            {
                Action act = () =>
                {
                    if (this.GetType() == typeof(MainForm))
                    {
                        WorkDataLoad(data as DataTable);
                    }
                    else
                    {
                        Application.OpenForms.OfType<MainForm>().First().WorkDataLoadBind(data as DataTable);
                    }
                };
                this.Invoke(act);
            }
            else if (arg.ToString().Equals("WorkPDIR"))
            {
                Action act = () =>
                {
                    if (this.GetType() == typeof(MainForm))
                    {
                        WorkPDIR(data);
                    }
                    else
                    {
                        Application.OpenForms.OfType<MainForm>().First().PSetUI();
                    }
                };
                this.Invoke(act);
            }
            else if (arg.ToString().Equals("CommonRowClick"))
            {
                Action act = () =>
                {
                    string codeCls = var1.GetNullToEmpty();
                    if (codeCls == "PM1010")
                    {
                        DataRowView drv = data as DataRowView;
                        mProcCls = drv["ID"].GetNullToNull();
                        mProcClsName = drv["NM"].GetNullToNull();

                        Application.OpenForms.OfType<MainForm>().First().WoringClear();

                        ReceiveData("WorkPDIR", null, DataCallback, null);

                        //PRIRLoad(GlobalVar.selectedPdirCls, mProcCls);
                    }
                    else if (codeCls == "EM1000")
                    {
                        DataRowView drv = data as DataRowView;
                        mEquip = drv["EQUI_CD"].GetNullToNull();
                        mEquipName = drv["EQUI_NM"].GetNullToNull();
                    }
                    else if (codeCls == "WORKER")
                    {
                        DataParam param = data as DataParam;
                        DataRowView drv1 = param.GetValue("WORKER") as DataRowView;
                        DataRowView drv2 = param.GetValue("SHIFCLS") as DataRowView;

                        mWorker = drv1["EMP_NO"].GetNullToNull();
                        mWorkerName = drv1["EMP_NAME"].GetNullToNull();
                        mOrgNo = drv1["ORG_NO"].GetNullToNull();
                    }
                    SelectedRow(data.ToString(), codeCls);
                };
                this.Invoke(act);
            }
        }

        protected virtual void ReceiveData(string port, object rcvData, Callback callback, object var1)
        {
            if (callback != null)
                callback(port, rcvData, var1);
        }
        #endregion

        #region SerialPort 열기, 닫기, 송신, 수신
        private void PortScan1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string rcvData = string.Empty;
            rcvData = portScan1.ReadExisting();
            ReceivedBarcodeData += rcvData;
            if (rcvData.Contains((char)0x03))
            {
                ReceivedBarcodeData =  ReceivedBarcodeData.Remove(ReceivedBarcodeData.Count() - 1, 1);
                System.Threading.Thread T = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(ProcessData1));
                T.Start(ReceivedBarcodeData);
                ReceivedBarcodeData = string.Empty;
            }
            else
            {
                return;
            }
            


        }

        public void ProcessData1(Object rcvData)
        {
            LogMessage(FuncEx.LogType.PORTRCV, $"[PORT1] {rcvData.ToString()}");
            ReceiveData("PORT1", rcvData.ToString(), DataCallback, null);
            
        }

        public void ProcessData2(Object rcvData)
        {
            LogMessage(FuncEx.LogType.PORTRCV, $"[PORT2] {rcvData.ToString()}");
            ReceiveData("PORT2", rcvData.ToString(), DataCallback, null);
        }

        private void PortScan2_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string rcvData = string.Empty;
            rcvData = portScan2.ReadExisting();
            System.Threading.Thread T = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(ProcessData2));
            T.Start(rcvData);
        }

        private void portPrint_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string rcvData = portPrint.ReadExisting();
            LogMessage(FuncEx.LogType.PORTRCV, $"[PORT3] {rcvData}");
            ReceiveData("PORT3", rcvData, DataCallback, null);
        }
        protected string PortOpen(SerialPort port, string portName, int baud, int databit, decimal stopbit, string parity)
        {
            string returnMessage = string.Empty;
            string equipName = string.Empty;

            if (!DesignMode)
            {
                try
                {
                    if (port == portScan1)
                    {
                        equipName = "[" + (this.GetType().GetMember(nameof(portScan1))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                    }
                    else if (port == portScan2)
                    {
                        equipName = "[" + (this.GetType().GetMember(nameof(portScan2))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                    }
                    else if (port == portPrint)
                    {
                        equipName = "[" + (this.GetType().GetMember(nameof(portPrint))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                    }
                }
                catch (Exception ex)
                {
                    LogMessage(FuncEx.LogType.ERROR, ex.Message);
                }
                try
                {
                    if (port.IsOpen)
                    {
                        returnMessage = LogMessage(FuncEx.LogType.EQUIP, equipName + "이미 열려 있습니다.");
                    }
                    else
                    {
                        port.PortName = portName;
                        port.BaudRate = baud;
                        port.DataBits = databit;
                        decimal stop = stopbit;
                        if (stop == (decimal)1)
                        {
                            port.StopBits = StopBits.One;
                        }
                        else if (stop == (decimal)1.5)
                        {
                            port.StopBits = StopBits.OnePointFive;
                        }
                        else if (stop == (decimal)2)
                        {
                            port.StopBits = StopBits.Two;
                        }
                        else
                        {
                            port.StopBits = StopBits.None;
                        }

                        port.Parity = (Parity)Enum.Parse(typeof(Parity), parity);
                        port.Open();
                        if (!port.IsOpen)
                        {
                            returnMessage = LogMessage(FuncEx.LogType.EQUIP, equipName + "포트 열리지 않았습니다.");
                        }
                        else
                        {
                            returnMessage = LogMessage(FuncEx.LogType.EQUIP, equipName + "포트가 열렸습니다.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    returnMessage = LogMessage(FuncEx.LogType.ERROR, equipName + ex.Message);
                }
            }
            return returnMessage;
        }
        protected string PortOpen(SerialPort port, params Control[] portControl)
        {
            string returnMessage = string.Empty;
            string equipName = string.Empty;
            try
            {
                if (port == portScan1)
                {
                    equipName = "[" + (this.GetType().GetMember(nameof(portScan1))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                }
                else if (port == portScan2)
                {
                    equipName = "[" + (this.GetType().GetMember(nameof(portScan2))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                }
                else if (port == portPrint)
                {
                    equipName = "[" + (this.GetType().GetMember(nameof(portPrint))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                }
                else if (port == portWeight1)
                {
                    equipName = "[" + (this.GetType().GetMember(nameof(portWeight1))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                }
                else if (port == portWeight2)
                {
                    equipName = "[" + (this.GetType().GetMember(nameof(portWeight2))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                }
            }
            catch (Exception ex)
            {
                LogMessage(FuncEx.LogType.ERROR, ex.Message);
            }

            try
            {
                if (port.IsOpen)
                {
                    returnMessage = LogMessage(FuncEx.LogType.EQUIP, equipName + "이미 열려 있습니다.");
                }
                else
                {
                    port.PortName = portControl.Where(item => item.Tag.GetNullToEmpty() == "PORT").OfType<ComboBoxEditEx>().FirstOrDefault().Text;
                    port.BaudRate = portControl.Where(item => item.Tag.GetNullToEmpty() == "BAUD RATE").OfType<ComboBoxEditEx>().FirstOrDefault().SelectedItem.GetIntNullToZero();
                    port.DataBits = portControl.Where(item => item.Tag.GetNullToEmpty() == "DATA BITS").OfType<ComboBoxEditEx>().FirstOrDefault().SelectedItem.GetIntNullToZero();
                    decimal stop = portControl.Where(item => item.Tag.GetNullToEmpty() == "STOP BITS").OfType<ComboBoxEditEx>().FirstOrDefault().SelectedItem.GetNullToZero();
                    if (stop == (decimal)1)
                    {
                        port.StopBits = StopBits.One;
                    }
                    else if (stop == (decimal)1.5)
                    {
                        port.StopBits = StopBits.OnePointFive;
                    }
                    else if (stop == (decimal)2)
                    {
                        port.StopBits = StopBits.Two;
                    }
                    else
                    {
                        port.StopBits = StopBits.None;
                    }

                    port.Parity = (Parity)Enum.Parse(typeof(Parity), portControl.Where(item => item.Tag.GetNullToEmpty() == "PARITY").OfType<ComboBoxEditEx>().FirstOrDefault().SelectedItem.GetNullToEmpty());

                    port.Open();

                    if (!port.IsOpen)
                    {
                        returnMessage = LogMessage(FuncEx.LogType.EQUIP, equipName + "포트 열리지 않았습니다.");
                    }
                    else
                    {
                        returnMessage = LogMessage(FuncEx.LogType.EQUIP, equipName + "포트가 열렸습니다.");
                    }
                }
            }
            catch (Exception ex)
            {
                returnMessage = LogMessage(FuncEx.LogType.ERROR, equipName + ex.Message);
            }
            return returnMessage;
        }
        protected string PortClose(SerialPort port)
        {
            string returnMessage = string.Empty;
            string equipName = string.Empty;
            try
            {
                if (port == portScan1)
                {
                    equipName = "[" + (this.GetType().GetMember(nameof(portScan1))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                }
                else if (port == portScan2)
                {
                    equipName = "[" + (this.GetType().GetMember(nameof(portScan2))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                }
                else if (port == portPrint)
                {
                    equipName = "[" + (this.GetType().GetMember(nameof(portPrint))[0].CustomAttributes.ToList()[0]).ConstructorArguments[0].Value + "] ";
                }
            }
            catch (Exception ex)
            {
                LogMessage(FuncEx.LogType.ERROR, equipName + ex.Message);
            }

            try
            {
                port.Close();

                returnMessage = LogMessage(FuncEx.LogType.EQUIP, equipName + "포트를 닫았습니다.");
            }
            catch (Exception ex)
            {
                returnMessage = LogMessage(FuncEx.LogType.ERROR, equipName + ex.Message);
            }

            return returnMessage;
        }

        protected string PortWrite(SerialPort pPort, string data)
        {
            string returnMessage = string.Empty;
            SerialPort port = new SerialPort();
            if (pPort == portScan1)
            {
                port = Application.OpenForms.OfType<MainForm>().First().portScan1;
            }
            else if (pPort == portScan2)
            {
                port = Application.OpenForms.OfType<MainForm>().First().portScan2;
            }
            else if (pPort == portPrint)
            {
                port = Application.OpenForms.OfType<MainForm>().First().portPrint;
            }

            try
            {
                if (port.IsOpen)
                {
                    string sendPort = string.Empty;
                    if (port == portScan1)
                    {
                        sendPort = "PORT1";
                    }
                    else if (port == portScan2)
                    {
                        sendPort = "PORT2";
                    }
                    else if (port == portPrint)
                    {
                        sendPort = "PORT3";
                    }
                    LogMessage(FuncEx.LogType.PORTSEND, $"[{sendPort}] {data}");
                    port.Encoding = Encoding.Default;
                    port.Write(data);
                }
                else
                {
                    returnMessage = LogMessage(FuncEx.LogType.EQUIP, "포트가 열리지 않았습니다.");
                }
            }
            catch (Exception ex)
            {
                returnMessage = LogMessage(FuncEx.LogType.ERROR, ex.Message);
            }
            return returnMessage;
        }

        protected void InitEquip()
        {
            if (GlobalVar.Port1Port != "None" && GlobalVar.Port1Port != "")
            {
                Message = PortOpen(portScan1, GlobalVar.Port1Port, GlobalVar.Port1Baud, GlobalVar.Port1DataBit, GlobalVar.Port1StopBit, GlobalVar.Port1Parity);
            }

            if (GlobalVar.Port2Port != "None" && GlobalVar.Port2Port != "")
            {
                Message = PortOpen(portScan2, GlobalVar.Port2Port, GlobalVar.Port2Baud, GlobalVar.Port2DataBit, GlobalVar.Port2StopBit, GlobalVar.Port2Parity);
            }

            if (GlobalVar.Port3Port != "None" && GlobalVar.Port3Port != "")
            {
                Message = PortOpen(portPrint, GlobalVar.Port3Port, GlobalVar.Port3Baud, GlobalVar.Port3DataBit, GlobalVar.Port3StopBit, GlobalVar.Port3Parity);
            }

            if (GlobalVar.Port4Port != "None" && GlobalVar.Port4Port != "")
            {
                Message = PortOpen(portWeight1, GlobalVar.Port4Port, GlobalVar.Port4Baud, GlobalVar.Port4DataBit, GlobalVar.Port4StopBit, GlobalVar.Port4Parity);
            }

            if (GlobalVar.Port5Port != "None" && GlobalVar.Port5Port != "")
            {
                Message = PortOpen(portWeight2, GlobalVar.Port5Port, GlobalVar.Port5Baud, GlobalVar.Port5DataBit, GlobalVar.Port5StopBit, GlobalVar.Port5Parity);
            }
        }
        #endregion

        #region 화면내장메시지박스 연결함수

        /// <summary>
        /// 메시지박스 보이기
        /// </summary>
        /// <param name="msg"></param>
        public void ShowMsgBox(string msg, string caption = "확인")
        {
            MsgBox.Show(msg, caption);
        }

        public DialogResult ShowMsgResultBox(string msg, string caption = "확인", MessageBoxButtons buttons = MessageBoxButtons.YesNo)
        {
            return MsgBox.Show(msg, caption, buttons);
        }

        /// <summary>
        /// 에러 메시지박스 보이기(오류객체)
        /// </summary>
        /// <param name="ex"></param>
        public string ShowErrBox(Exception ex)
        {
            string returnMessage = string.Empty;
            returnMessage = Message = LogMessage(FuncEx.LogType.ERROR, ex.Message);
            return returnMessage;
        }

        /// <summary>
        /// 에러 메시지박스 보이기(문자열)
        /// </summary>
        /// <param name="msg"></param>
        public string ShowErrBox(string msg, bool isMessageWindow = false)
        {
            string returnMessage = string.Empty;
            returnMessage = Message = LogMessage(FuncEx.LogType.ERROR, msg);

            if (isMessageWindow)
            {
                ShowMsgBox(msg);
            }
            return returnMessage;
        }

        public void ShowErrBox(string msg, Exception ex)
        {
            Message = LogMessage(FuncEx.LogType.ERROR, msg + Environment.NewLine + ex.Message);
        }
        #endregion

        #region WaitWindow Show & Hide
        public void ShowWait()
        {
            ShowWait(null);
        }
        public void ShowWait(string msg)
        {
            try
            {
                if (SplashScreenManager.Default == null)
                {
                    SplashScreenManager.ShowForm(typeof(WaitWindow), true, false);
                }
                else
                {
                    if (!SplashScreenManager.Default.IsSplashFormVisible)
                        SplashScreenManager.Default.ShowWaitForm();
                }
                SetWaitMessage(msg);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        public void SetWaitMessage(string msg)
        {
            try
            {
                if (msg != null && SplashScreenManager.Default != null)
                    SplashScreenManager.Default.SetWaitFormDescription(msg);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        public void CloseWait()
        {
            try
            {
                if (SplashScreenManager.Default != null)
                {
                    SplashScreenManager.CloseForm(false);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region SetOpenFormSub
        public void SetOpenFormSub(Form parentForm, bool isDialog, object data)
        {
            SetOpenFormSub(parentForm, isDialog, data, null);
        }

        public void SetOpenFormSub(Form parentForm, bool isDialog, object data, object refData)
        {
            ParamData = data;
            ReferData = refData;
            MainParent = parentForm.Name;
            this.Owner = parentForm;
            this.CenterToParent();
        }
        #endregion

        #region 필드명을 자동으로 설정하는 메소드
        protected virtual void SetFieldNames()
        {
            try
            {
                this.SuspendLayout();
                if (this.Controls.Count > 0)
                {
                    foreach (Control control in this.Controls)
                    {
                        if (control.GetType() == typeof(LayoutControl) || control.GetType() == typeof(GMINPOP.View.Controls.LayoutControlEx))
                        {
                            LayoutControl lc = (LayoutControl)control;
                            lc.BeginUpdate();
                            SetFieldNames(lc);
                            lc.EndUpdate();
                        }
                    }
                }
                this.ResumeLayout(true);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        private void SetFieldNames(LayoutControl control)
        {
            try
            {
                if (control.Items.Count > 0)
                {
                    foreach (var item in control.Items)
                    {
                        if (item.GetType() == typeof(LayoutControlItem) && (((LayoutControlItem)item).Name.ToLower().Contains("lcitem") || ((LayoutControlItem)item).Name.ToLower().Contains("lcfield")))
                        {
                            ((LayoutControlItem)item).AppearanceItemCaption.TextOptions.HAlignment = HorzAlignment.Far;
                            ((LayoutControlItem)item).AppearanceItemCaption.TextOptions.VAlignment = VertAlignment.Center;

                            string itemName = ((LayoutControlItem)item).Name.Replace("lcItem", "").Replace("lcField", "");
                            itemName = StringHandler.UpperToUnderBarByPattern(itemName);
                            //string itemText = ResourceHandler.GetColumnCaption(itemName);
                            string itemText = DomainResourceHandler.GetFieldName(itemName);
                            if (String.IsNullOrEmpty(itemText))
                                itemText = itemName;

                            if (((LayoutControlItem)item).Tag != null && ((LayoutControlItem)item).Tag.GetType() == typeof(bool) && (bool)((LayoutControlItem)item).Tag == true)
                            {
                                ((LayoutControlItem)item).Text = "*" + itemText + ":";
                                ((LayoutControlItem)item).AppearanceItemCaption.ForeColor = Color.Red;
                                ((LayoutControlItem)item).AppearanceItemCaption.Options.UseForeColor = true;
                            }
                            else
                            {
                                ((LayoutControlItem)item).Text = itemText + ":";
                                ((LayoutControlItem)item).AppearanceItemCaption.Options.UseForeColor = false;
                            }
                        }
                        else if (item.GetType() == typeof(SimpleLabelItem) && (((SimpleLabelItem)item).Name.ToLower().Contains("lcitem") || ((SimpleLabelItem)item).Name.ToLower().Contains("lcfield")))
                        {
                            ((SimpleLabelItem)item).AppearanceItemCaption.TextOptions.HAlignment = HorzAlignment.Far;
                            ((SimpleLabelItem)item).AppearanceItemCaption.TextOptions.VAlignment = VertAlignment.Center;

                            string itemName = ((SimpleLabelItem)item).Name.Replace("lcItem", "").Replace("lcField", "");
                            itemName = StringHandler.UpperToUnderBarByPattern(itemName);
                            //string itemText = ResourceHandler.GetColumnCaption(itemName);
                            string itemText = DomainResourceHandler.GetFieldName(itemName);
                            if (String.IsNullOrEmpty(itemText))
                                itemText = itemName;

                            if (((SimpleLabelItem)item).Tag != null && ((SimpleLabelItem)item).Tag.GetType() == typeof(bool) && (bool)((SimpleLabelItem)item).Tag == true)
                            {
                                ((SimpleLabelItem)item).Text = "*" + itemText;
                                ((SimpleLabelItem)item).AppearanceItemCaption.ForeColor = Color.Red;
                                ((SimpleLabelItem)item).AppearanceItemCaption.Options.UseForeColor = true;
                            }
                            else
                            {
                                ((SimpleLabelItem)item).Text = itemText;
                                ((SimpleLabelItem)item).AppearanceItemCaption.Options.UseForeColor = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region ServerRequest : HttpClient를 통한 서버요청 공통 메서드
        protected virtual DataResult ServerRequest(DataRequest request)
        {
            try
            {
                return (new HttpClientMain()).Execute(request);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        protected virtual DataResult ServerRequest(string serviceId, string procId, string sqlId, DataParam param)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest()
                {
                    ServiceId = serviceId,
                    ProcId = procId,
                    SqlId = sqlId,
                    Param = param
                };
                return ServerRequest(req);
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
        protected virtual DataResult ServerProcRequest(DataRequest request)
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
        protected virtual DataResult ServerProcRequest(string spName, DataParam param)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.Param = param;
                return (new ProcHttpClient()).Execute(req);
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
        protected virtual DataTable ServerProcRequestToDataTable(string spName, DataParam param, int tableIndex = 0)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.Param = param;
                DataResult result = (new ProcHttpClient()).Execute(req);
                return result.GetData(tableIndex);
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

        protected virtual DataTable ServerProcRequestToDataTable(string spName, DataParam param, ref DataResult res, int tableIndex = 0)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.Param = param;
                DataResult result = (new ProcHttpClient()).Execute(req);
                res = result;
                return result.GetData(tableIndex);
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

        protected virtual DataSet ServerProcRequestToDataSet(string spName, DataParam param)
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

        protected virtual DataResult ServerProcRequest(string spName, DataParam param, int pageNo, int pageSize)
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ServiceId = "ProcBDL";
                req.ProcId = spName;
                req.SqlId = "Select";
                req.PageNo = pageNo;
                req.PageSize = pageSize;
                req.Param = param;
                req.Param.SetValue("PAGE_NO", pageNo);
                req.Param.SetValue("PAGE_SIZE", pageSize);
                return (new ProcHttpClient()).Execute(req);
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
        protected virtual DataTable ServerRequestAprvReqToDataTable(string docNo, string notes = "")
        {
            DataRequest req = null;
            try
            {
                req = new DataRequest();
                req.ProcId = "USP_APPROVAL_REQUEST";
                req.SetParam("DOC_CD", docNo.Substring(0, 2));
                req.SetParam("DOC_NO", docNo);
                req.SetParam("REQ_NOTES", notes);
                DataResult result = (new ProcHttpClient()).Execute(req);
                return result.GetData(0);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public ReturnData ProcCall(ExpandoObject para)
        {
            using (ReturnData returnData = new ReturnData())
            {
                ShowWait();

                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();

                    req.ProcParam.sendValue = para;
                    res = ServerProcRequest(req);
                    if (!res.IsError)
                    {
                        if (res.Data == null || res.Data.GetData(0) == null && res.Data.GetData(0).Rows.Count < 1)
                        {
                            returnData.success = false;
                            returnData.errorMessage = Message = LogMessage(FuncEx.LogType.ERROR, "데이터가 없습니다.");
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
                                returnData.errorMessage = Message = LogMessage(FuncEx.LogType.ERROR, string.Join(Environment.NewLine, returnData.errorMessages));
                            }
                        }
                    }
                    else
                    {
                        returnData.success = false;
                        returnData.errorMessage = Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                }
                catch (Exception ex)
                {
                    returnData.success = false;
                    returnData.errorMessage = ShowErrBox(ex);
                }
                finally
                {
                    if (req != null) { req.Dispose(); req = null; }
                    if (res != null) { res.Dispose(); res = null; }
                    CloseWait();
                }
                return returnData;
            }
        }

        public ReturnData ProcCall(List<SendDataV2> para)
        {
            using (ReturnData returnData = new ReturnData())
            {
                ShowWait();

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
                            returnData.errorMessage = Message = LogMessage(FuncEx.LogType.ERROR, "데이터가 없습니다.");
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
                                returnData.errorMessage = Message = LogMessage(FuncEx.LogType.ERROR, string.Join(Environment.NewLine, returnData.errorMessages));
                            }
                        }
                    }
                    else
                    {
                        returnData.success = false;
                        returnData.errorMessage = Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
                    }
                }
                catch (Exception ex)
                {
                    returnData.success = false;
                    returnData.errorMessage = ShowErrBox(ex);
                }
                finally
                {
                    if (req != null) { req.Dispose(); req = null; }
                    if (res != null) { res.Dispose(); res = null; }
                    CloseWait();
                }

                return returnData;
            }
        }

        #endregion

        #region 로그, ShowForm
        protected string LogMessage(FuncEx.LogType type, string message)
        {
            string messageInput = $"[{DateTime.Now.ToString("HH:mm:ss")}]{message}";
            FuncEx.Log(type, messageInput);
            if (type == FuncEx.LogType.ERROR)
            {
                ShowAlert("", message);
            }
            return messageInput;
        }

        protected DialogResult ShowForm(Type type, bool modal = true, List<ColumnInfo> columns = null, object data = null, string title = "", int widthPercent = 0, int heightPercent = 0, object var1 = null, object data1 = null)
        {
            var searchForm = Application.OpenForms.OfType<XtraForm>().Cast<XtraForm>().Where(item => item.GetType() == type);
            if (searchForm.Any())
            {
                if (searchForm.Any().GetType() == typeof(BaseUIPOPForm) && columns != null)
                {
                    BaseUIPOPForm basePOPForm = searchForm.First() as BaseUIPOPForm;
                    if (basePOPForm != null)
                    {
                        basePOPForm.Title = title;
                        basePOPForm.Grid.Init();
                        basePOPForm.Grid.ShowPaging = false;
                        basePOPForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            basePOPForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);
                        }

                        basePOPForm.Grid.EmptyDataTableBinding(true);
                        basePOPForm.Grid.BestFitColumns();
                        basePOPForm.Grid.DataSource = data;
                        basePOPForm.Grid.SetPaging();
                        basePOPForm.Grid.BestFitColumns();
                        basePOPForm.Grid.MainView.ClearSelection();
                    }
                }
                else if (searchForm.Any().GetType() == typeof(WorkerForm) && columns != null)
                {
                    WorkerForm workerForm = searchForm.First() as WorkerForm;

                    if (workerForm != null)
                    {
                        workerForm.Title = title;
                        workerForm.Grid.Init();
                        workerForm.Grid.ShowPaging = false;
                        workerForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            if (column.columnName == "EMP_NAME")
                                workerForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "작업자", formatType: column.FormatType, formatString: column.Format);
                            if (column.columnName == "ORG_NM")
                                workerForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "담당팀", formatType: column.FormatType, formatString: column.Format);
                            if (column.columnName == "LEADER")
                                workerForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "책임자", formatType: column.FormatType, formatString: column.Format);
                            if (column.columnName == "EMP_NO")
                                workerForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "작업자번호", formatType: column.FormatType, formatString: column.Format);
                        }

                        workerForm.Grid.EmptyDataTableBinding(true);
                        workerForm.Grid.BestFitColumns();
                        workerForm.Grid.DataSource = data;
                        workerForm.Grid.SetPaging();
                        workerForm.Grid.BestFitColumns();
                        workerForm.Grid.MainView.ClearSelection();
                        //작업자(소형 & 대형)
                        //workerForm.RadioGroup.DataSource = data1;
                    }
                }
                else if (type == typeof(StockForm))
                {
                    StockForm allocationForm = Activator.CreateInstance(type) as StockForm;
                    if (allocationForm != null)
                    {
                        allocationForm.Grid.Init();
                        allocationForm.Grid.ShowPaging = false;
                        allocationForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            if (column.columnName == "TEAM_CLS_NM")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "담당부서", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "ITEM_NM")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "품목", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "IQTY")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "재고수량", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "WQTY")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "계획수량", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "WORK_EMP_NM")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "작업자", formatType: column.FormatType, formatString: column.Format);
                            else
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);
                        }

                        allocationForm.Grid.MainView.BeginUpdate();
                        allocationForm.Grid.EmptyDataTableBinding(true);
                        allocationForm.Grid.DataSource = data;
                        allocationForm.Grid.SetPaging();
                        allocationForm.Grid.BestFitColumns();
                        allocationForm.Grid.MainView.EndUpdate();
                        //allocationForm.Grid.MainView.ClearSelection();
                        allocationForm.ShowDialog();
                    }
                    else
                    {
                        return DialogResult.OK;
                    }
                }
                foreach (var item in searchForm)
                {
                    item.BringToFront();
                }

                return DialogResult.OK;
            }
            else
            {
                if (type == typeof(BaseUIPOPForm))
                {
                    BaseUIPOPForm basePOPForm = Activator.CreateInstance(type) as BaseUIPOPForm;
                    int width = Math.Min(mainScreen.WorkingArea.Width, basePOPForm.Width);
                    int height = Math.Min(mainScreen.WorkingArea.Height, basePOPForm.Height);

                    if (widthPercent == 0)
                    {
                        width = (width / 3) * 2;
                    }
                    else
                    {
                        width = (width / 100) * widthPercent;
                    }

                    if (heightPercent == 0)
                    {
                        height = (height / 3) * 2;
                    }
                    else
                    {
                        height = (height / 100) * heightPercent;
                    }

                    basePOPForm.AutoScaleMode = GlobalVar.AutoScaleMode;
                    basePOPForm.Size = new Size(width, height);
                    basePOPForm.Title = title;

                    if (basePOPForm != null)
                    {
                        basePOPForm.Grid.Init();
                        basePOPForm.Grid.ShowPaging = false;
                        basePOPForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            basePOPForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);
                        }

                        basePOPForm.Grid.EmptyDataTableBinding(true);
                        basePOPForm.Grid.BestFitColumns();
                        basePOPForm.Grid.DataSource = data;
                        basePOPForm.Grid.SetPaging();
                        basePOPForm.Grid.BestFitColumns();
                        basePOPForm.Grid.MainView.ClearSelection();
                        basePOPForm.SetOpenFormSub(this, modal, var1);

                        if (modal)
                        {
                            return basePOPForm.ShowDialog();
                        }
                        else
                        {
                            basePOPForm.Show();
                            return DialogResult.OK;
                        }
                    }
                    else
                    {
                        return DialogResult.OK;
                    }
                }
                else if (type == typeof(WorkerForm))
                {
                    WorkerForm workerForm = Activator.CreateInstance(type) as WorkerForm;

                    int width = Math.Min(mainScreen.WorkingArea.Width, workerForm.Width);
                    int height = Math.Min(mainScreen.WorkingArea.Height, workerForm.Height);

                    if (widthPercent == 0)
                    {
                        width = (width / 3) * 2;
                    }
                    else
                    {
                        width = (width / 100) * widthPercent;
                    }

                    if (heightPercent == 0)
                    {
                        height = (height / 3) * 2;
                    }
                    else
                    {
                        height = (height / 100) * heightPercent;
                    }

                    workerForm.AutoScaleMode = GlobalVar.AutoScaleMode;
                    workerForm.Size = new Size(width, height);
                    workerForm.Title = title;

                    if (workerForm != null)
                    {
                        workerForm.Grid.Init();
                        new MultiSelectionHelper(workerForm.Grid.MainView);
                        workerForm.Grid.ShowPaging = false;
                        workerForm.Grid.SetPageSize(100);
                        foreach (var column in columns)
                        {
                            if (column.columnName == "EMP_NO")
                                workerForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "사원번호", formatType: column.FormatType, formatString: column.Format);
                            if (column.columnName == "EMP_NAME")
                                workerForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "작업자", formatType: column.FormatType, formatString: column.Format);
                            if (column.columnName == "ORG_NM")
                                workerForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "담당팀", formatType: column.FormatType, formatString: column.Format);
                            if (column.columnName == "LEADER")
                                workerForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "책임자", formatType: column.FormatType, formatString: column.Format);
                            if (column.columnName == "ORG_NO")
                                workerForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "담당팀코든", formatType: column.FormatType, formatString: column.Format);
                        }

                        workerForm.Grid.EmptyDataTableBinding(true);
                        workerForm.Grid.BestFitColumns();
                        workerForm.Grid.DataSource = data;
                        workerForm.Grid.SetPaging();
                        workerForm.Grid.BestFitColumns();
                        workerForm.Grid.MainView.ClearSelection();
                        //작업자(소형 & 대형)
                        workerForm.SetOpenFormSub(this, modal, var1);
                        if (modal)
                        {
                            return workerForm.ShowDialog();
                        }
                        else
                        {
                            workerForm.Show();
                            return DialogResult.OK;
                        }
                    }
                    else
                    {
                        return DialogResult.OK;
                    }
                }
                else if(type == typeof(LotListForm))
                {
                    LotListForm lotListForm = Activator.CreateInstance(type) as LotListForm;

                    int width = mainScreen.WorkingArea.Width;
                    int height = mainScreen.WorkingArea.Height;

                    if(widthPercent == 0)
                    {
                        width = (width / 3) * 2;
                    }
                    else
                    {
                        width = (width / 100) * widthPercent;
                    }

                    if (heightPercent == 0)
                    {
                        height = (height / 3) * 2;
                    }
                    else
                    {
                        height = (height / 100) * heightPercent;
                    }

                    lotListForm.AutoScaleMode = GlobalVar.AutoScaleMode;
                    lotListForm.Size = new Size(width, height);
                    lotListForm.Title = title;

                    if (lotListForm != null)
                    {
                        lotListForm.Grid.Init();
                        lotListForm.Grid.ShowPaging = false;
                        lotListForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            if (column.columnName == "LOT_NO")
                            {
                                lotListForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "로트번호", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "LOT_INFO")
                            {
                                lotListForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "로트정보", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "LOT_SIZE")
                            {
                                lotListForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "로트사이즈", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "QTY")
                            {
                                lotListForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "수량", formatType: column.FormatType, formatString: column.Format);
                            }

                            else if (column.columnName == "LOT_STDT")
                            {
                                lotListForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "생성일자", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "LOT_ENDT")
                            {
                                lotListForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "폐기일자", formatType: column.FormatType, formatString: column.Format);
                            }
                            else
                            {
                                lotListForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);
                            }
                        }

                        lotListForm.Grid.EmptyDataTableBinding(true);
                        lotListForm.Grid.DataSource = data;
                        lotListForm.Grid.SetPaging();
                        lotListForm.Grid.BestFitColumns();
                    }
                    lotListForm.SetOpenFormSub(this, modal, var1);
                    if (modal)
                    {
                        return lotListForm.ShowDialog();
                    }
                    else
                    {
                        lotListForm.Show();
                        return DialogResult.OK;
                    }
                }
                else if (type == typeof(BomForm))
                {
                    BomForm bomForm = Activator.CreateInstance(type) as BomForm;

                    int width = mainScreen.WorkingArea.Width;
                    int height = mainScreen.WorkingArea.Height;

                    //ShowMsgBox(mainScreen.WorkingArea.Width.ToString());
                    //ShowMsgBox(bomForm.Width.ToString());
                    //ShowMsgBox(height.ToString());

                    if (widthPercent == 0)
                    {
                        width = (width / 3) * 2;
                    }
                    else
                    {
                        width = (width / 100) * widthPercent;
                    }

                    if (heightPercent == 0)
                    {
                        height = (height / 3) * 2;
                    }
                    else
                    {
                        height = (height / 100) * heightPercent;
                    }

                    bomForm.AutoScaleMode = GlobalVar.AutoScaleMode;
                    bomForm.Size = new Size(width, height);
                    bomForm.Title = title;

                    if (bomForm != null)
                    {
                        bomForm.Grid.Init();
                        bomForm.Grid.ShowPaging = false;
                        bomForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            if (column.columnName == "PART_CD")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "자재코드", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "PART_NM")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "자재명", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "PART_RV")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "자재리비전", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "PART_SIZE")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "자재규격", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "REQ_QTY")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "대당소요량", formatType: FormatType.Numeric, formatString: "n8");
                            }
                            else if (column.columnName == "PROV_CLS_NM")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "사급구분", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "WORK_CLS_NM")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "자작구분", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "WACD_NM")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "창고", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "DEF_CLS_NM")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "구분", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "ITEMM_CLS")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "자재구분", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "PART_CLS_NM")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "자재구분명", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "BOM_CD")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "BOM코드", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "BOM_RV")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "BOM리비전", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "WORK_CLS")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "자작구분", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "INS_CLS")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "투입구분", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "INS_CLS_NM")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "투입구분명", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "ROUTE_CD")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "라우팅코드", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "ITEM_SIZE")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "규격", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "SUB_SIZE")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "하위규격", formatType: column.FormatType, formatString: column.Format);
                            }
                            else if (column.columnName == "OUT_PROC_CD_NM")
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "출고공정", formatType: column.FormatType, formatString: column.Format);
                            }
                            else
                            {
                                bomForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);
                            }
                        }

                        bomForm.Grid.EmptyDataTableBinding(true);
                        bomForm.Grid.DataSource = data;
                        bomForm.Grid.SetPaging();
                        bomForm.Grid.BestFitColumns();
                    }
                    bomForm.SetOpenFormSub(this, modal, var1);
                    if (modal)
                    {
                        return bomForm.ShowDialog();
                    }
                    else
                    {
                        bomForm.Show();
                        return DialogResult.OK;
                    }

                }
                else if (type == typeof(AllocationForm))
                {
                    AllocationForm allocationForm = Activator.CreateInstance(type) as AllocationForm;

                    int width = Math.Min(mainScreen.WorkingArea.Width, allocationForm.Width);
                    int height = Math.Min(mainScreen.WorkingArea.Height, allocationForm.Height);

                    if (widthPercent == 0)
                    {
                        width = (width / 3) * 2;
                    }
                    else
                    {
                        width = (width / 100) * widthPercent;
                    }

                    if (heightPercent == 0)
                    {
                        height = (height / 3) * 2;
                    }
                    else
                    {
                        height = (height / 100) * heightPercent;
                    }

                    allocationForm.AutoScaleMode = GlobalVar.AutoScaleMode;
                    allocationForm.Size = new Size(width, height);
                    allocationForm.Title = title;

                    if (allocationForm != null)
                    {
                        allocationForm.Grid.Init();
                        allocationForm.Grid.ShowPaging = false;
                        allocationForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            if (column.columnName == "NM")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "차량", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "CD_DS")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "비고", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "CD_V2")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "적재무게", formatType: column.FormatType, formatString: column.Format);
                            else
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);
                        }

                        allocationForm.Grid.EmptyDataTableBinding(false);
                        allocationForm.Grid.DataSource = data;
                        allocationForm.Grid.SetPaging();
                        allocationForm.Grid.BestFitColumns();

                        //allocationForm.Grid.MainView.ClearSelection();

                        allocationForm.SetOpenFormSub(this, modal, var1);

                        if (modal)
                        {
                            return allocationForm.ShowDialog();
                        }
                        else
                        {
                            allocationForm.Show();
                            return DialogResult.OK;
                        }
                    }
                    else
                    {
                        return DialogResult.OK;
                    }
                }
                else if (type == typeof(ProcCdForm))
                {
                    ProcCdForm allocationForm = Activator.CreateInstance(type) as ProcCdForm;

                    int width = Math.Min(mainScreen.WorkingArea.Width, allocationForm.Width);
                    int height = Math.Min(mainScreen.WorkingArea.Height, allocationForm.Height);

                    if (widthPercent == 0)
                    {
                        width = (width / 3) * 2;
                    }
                    else
                    {
                        width = (width / 100) * widthPercent;
                    }

                    if (heightPercent == 0)
                    {
                        height = (height / 3) * 2;
                    }
                    else
                    {
                        height = (height / 100) * heightPercent;
                    }

                    allocationForm.AutoScaleMode = GlobalVar.AutoScaleMode;
                    allocationForm.Size = new Size(width, height);
                    allocationForm.Title = title;

                    if (allocationForm != null)
                    {
                        allocationForm.Grid.Init();
                        allocationForm.Grid.ShowPaging = false;
                        allocationForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            if (column.columnName == "NM")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "공정", formatType: column.FormatType, formatString: column.Format);
                            else
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);

                            allocationForm.Grid.SetVisible(column.visible, column.columnName);


                        }

                        allocationForm.Grid.EmptyDataTableBinding(false);
                        allocationForm.Grid.DataSource = data;
                        allocationForm.Grid.SetPaging();
                        allocationForm.Grid.BestFitColumns();
                        //allocationForm.Grid.MainView.ClearSelection();
                        allocationForm.SetOpenFormSub(this, modal, var1);

                        if (modal)
                        {
                            return allocationForm.ShowDialog();
                        }
                        else
                        {
                            allocationForm.Show();
                            return DialogResult.OK;
                        }
                    }
                    else
                    {
                        return DialogResult.OK;
                    }
                }
                else if (type == typeof(BadListForm))
                {
                    BadListForm badlistForm = Activator.CreateInstance(type) as BadListForm;

                    int width = Math.Min(mainScreen.WorkingArea.Width, badlistForm.Width);
                    int height = Math.Min(mainScreen.WorkingArea.Height, badlistForm.Height);

                    if (widthPercent == 0)
                    {
                        width = (width / 3) * 2;
                    }
                    else
                    {
                        width = (width / 100) * widthPercent;
                    }

                    if (heightPercent == 0)
                    {
                        height = (height / 3) * 2;
                    }
                    else
                    {
                        height = (height / 100) * heightPercent;
                    }

                    badlistForm.AutoScaleMode = GlobalVar.AutoScaleMode;
                    badlistForm.Size = new Size(width, height);
                    badlistForm.Title = title;

                    if (badlistForm != null)
                    {
                        badlistForm.Grid.Init();
                        badlistForm.Grid.ShowPaging = false;
                        badlistForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            if (column.columnName == "BAD_NM")
                                badlistForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "불량명", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "BAD_QTY")
                                badlistForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "수량", formatType: column.FormatType, formatString: column.Format);
                            else
                                badlistForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);

                            badlistForm.Grid.SetVisible(column.visible, column.columnName);


                        }

                        badlistForm.Grid.EmptyDataTableBinding(false);
                        badlistForm.Grid.DataSource = data;
                        badlistForm.Grid.SetPaging();
                        badlistForm.Grid.BestFitColumns();
                        //allocationForm.Grid.MainView.ClearSelection();
                        badlistForm.SetOpenFormSub(this, modal, var1);

                        if (modal)
                        {
                            return badlistForm.ShowDialog();
                        }
                        else
                        {
                            badlistForm.Show();
                            return DialogResult.OK;
                        }
                    }
                    else
                    {
                        return DialogResult.OK;
                    }
                }
                else if (type == typeof(RmSerialForm))
                {
                    RmSerialForm rmSerialForm = Activator.CreateInstance(type) as RmSerialForm;

                    int width = Math.Min(mainScreen.WorkingArea.Width, rmSerialForm.Width);
                    int height = Math.Min(mainScreen.WorkingArea.Height, rmSerialForm.Height);

                    if (widthPercent == 0)
                    {
                        width = (width / 3) * 2;
                    }
                    else
                    {
                        width = (width / 100) * widthPercent;
                    }

                    if (heightPercent == 0)
                    {
                        height = (height / 3) * 2;
                    }
                    else
                    {
                        height = (height / 100) * heightPercent;
                    }

                    rmSerialForm.AutoScaleMode = GlobalVar.AutoScaleMode;
                    rmSerialForm.Size = new Size(width, height);
                    rmSerialForm.Title = title;

                    if (rmSerialForm != null)
                    {
                        rmSerialForm.Grid.Init();
                        rmSerialForm.Grid.ShowPaging = false;
                        rmSerialForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            if (column.columnName == "ESERI_NO")
                                rmSerialForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "자재관리번호", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "ESERI_QTY")
                                rmSerialForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "수량", formatType: column.FormatType, formatString: column.Format);
                            else
                                rmSerialForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);

                            rmSerialForm.Grid.SetVisible(column.visible, column.columnName);


                        }

                        rmSerialForm.Grid.EmptyDataTableBinding(false);
                        rmSerialForm.Grid.DataSource = data;
                        rmSerialForm.Grid.SetPaging();
                        rmSerialForm.Grid.BestFitColumns();
                        rmSerialForm.SetOpenFormSub(this, modal, var1);

                        if (modal)
                        {
                            return rmSerialForm.ShowDialog();
                        }
                        else
                        {
                            rmSerialForm.Show();
                            return DialogResult.OK;
                        }
                    }
                    else
                    {
                        return DialogResult.OK;
                    }
                }
                else if (type == typeof(StockForm))
                {
                    StockForm allocationForm = Activator.CreateInstance(type) as StockForm;

                    int width = Math.Min(mainScreen.WorkingArea.Width, allocationForm.Width);
                    int height = Math.Min(mainScreen.WorkingArea.Height, allocationForm.Height);

                    if (widthPercent == 0)
                    {
                        width = (width / 3) * 2;
                    }
                    else
                    {
                        width = (width / 100) * widthPercent;
                    }

                    if (heightPercent == 0)
                    {
                        height = (height / 3) * 2;
                    }
                    else
                    {
                        height = (height / 100) * heightPercent;
                    }

                    allocationForm.AutoScaleMode = GlobalVar.AutoScaleMode;
                    allocationForm.Size = new Size(width, height);
                    allocationForm.Title = title;

                    if (allocationForm != null)
                    {
                        allocationForm.Grid.Init();
                        allocationForm.Grid.ShowPaging = false;
                        allocationForm.Grid.SetPageSize(100);

                        foreach (var column in columns)
                        {
                            if (column.columnName == "TEAM_CLS_NM")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "담당부서", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "ITEM_NM")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "제품", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "IQTY")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "재고수량", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "WQTY")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "계획수량", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "WORK_EMP_NM")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "작업자", formatType: column.FormatType, formatString: column.Format);
                            else if (column.columnName == "ITEM_SIZE")
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: "규격", formatType: column.FormatType, formatString: column.Format);
                            else
                                allocationForm.Grid.AddColumn(column.columnName, align: column.HorzAlignment, caption: column.columnCaption, formatType: column.FormatType, formatString: column.Format);
                        }

                        allocationForm.Grid.EmptyDataTableBinding(false);
                        allocationForm.Grid.DataSource = data;
                        allocationForm.Grid.SetPaging();
                        allocationForm.Grid.BestFitColumns();
                        //allocationForm.Grid.MainView.ClearSelection();
                        allocationForm.SetOpenFormSub(this, modal, var1);

                        if (modal)
                        {
                            return allocationForm.ShowDialog();
                        }
                        else
                        {
                            allocationForm.Show();
                            return DialogResult.OK;
                        }
                    }
                    else
                    {
                        return DialogResult.OK;
                    }
                }
                else if (type.IsSubclassOf(typeof(BasePOPForm)))
                {
                    BasePOPForm instance = Activator.CreateInstance(type) as BasePOPForm;
                    instance.ParamData = var1;
                    if (type == typeof(Out1000Form))
                    {
                        int width = Math.Min(mainScreen.WorkingArea.Width, mainScreen.WorkingArea.Width);
                        int height = Math.Min(mainScreen.WorkingArea.Height, mainScreen.WorkingArea.Height);

                        width = (width / 100) * 90;
                        height = (height / 100) * 90;

                        islot = FuncEx.isLot(Application.OpenForms.OfType<MainForm>().First().gridEx);
                        

                        instance.Size = new Size(width, height);
                    }
                    else
                    {
                        int width = Math.Min(mainScreen.WorkingArea.Width, mainScreen.WorkingArea.Width);
                        int height = Math.Min(mainScreen.WorkingArea.Height, mainScreen.WorkingArea.Height);

                        if (widthPercent == 0)
                        {
                            width = Convert.ToInt32((Convert.ToDecimal(width) / 100) * 90);
                        }
                        else
                        {
                            width = Convert.ToInt32((Convert.ToDecimal(width) / 100) * widthPercent);
                        }

                        if (heightPercent == 0)
                        {
                            height = Convert.ToInt32((Convert.ToDecimal(height) / 100) * 90);
                        }
                        else
                        {
                            height = Convert.ToInt32((Convert.ToDecimal(height) / 100) * heightPercent);
                        }

                        instance.Size = new Size(width, height);
                    }
                    instance.AutoScaleMode = GlobalVar.AutoScaleMode;
                    instance.SetOpenFormSub(this, false, var1);
                    instance.Title = title;
                    instance.ParamData = islot;
                    instance.Owner = this;
                    

                    if (modal)
                    {
                        return instance.ShowDialog();
                    }
                    else
                    {
                        instance.Show();
                        return DialogResult.OK;
                    }

                }
                else
                {
                    BaseForm instance = Activator.CreateInstance(type) as BaseForm;
                    instance.AutoScaleMode = GlobalVar.AutoScaleMode;
                    instance.SetOpenFormSub(this, false, var1);

                    if (modal)
                    {
                        return instance.ShowDialog();
                    }
                    else
                    {
                        instance.Show();
                        return DialogResult.OK;
                    }
                }
            }
        }

        void Out1000Form_getLotEvent(bool islot)
        {

        }

        #endregion

        /// <summary>
        /// TODO : 입고,생산지시, 출고 조회
        /// </summary>
        protected void PRIRLoad(string selectedDepart, string procCls)
        {

            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                if (WorkOrOut == "Work")
                {
                    //생산지시서 조회
                    list.Add(new SendDataV2("USP_PPP10010L10_R10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "R10")
                        .DataTableColumnInputData("V_TEAM_CLS", selectedDepart)
                        .DataTableColumnInputData("V_PROC_CD", GlobalVar.ProcCdSet)
                        ));
                }
                else if (WorkOrOut == "IN")
                {
                    list.Add(new SendDataV2("USP_PPN10010L10_R10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "R10")));
                }
                else
                {
                    if (!GlobalVar.isscan)
                    {
                        
                        //출고지시서 조회시 배차 선택이 있냐 없냐에 따라서 로직 구분
                        if (GlobalVar.EmetsubCls.GetNullToEmpty() == "")
                        {
                            string searchEdirDt = Application.OpenForms.OfType<MainForm>().FirstOrDefault().DateEdirDt; //Mainform의 search 데이터로 정의

                            //출고지시서리스트 조회
                            list.Add(new SendDataV2("USP_PPU10010L10_R10", new DataTable().RowAdd()
                                .DataTableColumnInputData("R_CRUD", "R10")
                                //.DataTableColumnInputData("V_EDIR_DT",mEdirDt)
                                .DataTableColumnInputData("V_EDIR_DT", searchEdirDt) //Mainform의 search 데이터로 정의
                            ));
                        }
                        else
                        {
                            list.Add(new SendDataV2("USP_PPU10010L10_R10", new DataTable().RowAdd()
                                .DataTableColumnInputData("R_CRUD", "R20")
                                .DataTableColumnInputData("V_EMET_CLS", GlobalVar.EmtCls)
                                .DataTableColumnInputData("V_EDIR_TM_CLS", GlobalVar.ReqTmCls)
                                .DataTableColumnInputData("V_EMETSUB_CLS", GlobalVar.EmetsubCls)

                            ));
                        }
                       
                    }
                    else
                    {
                        GlobalVar.isscan = false;
                    }
                }

                ReturnData rtn = ProcCall(list);
                if (rtn.success)
                {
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
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        /// <summary>
        /// 생산수량 조회
        /// </summary>
        protected DataTable PRIRCountLoad(string pdirNo, string procCls)
        {
            ShowWait();

            DataTable dt = new DataTable();
            DataRequest req = null;
            DataResult res = null;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                if (GlobalVar.selectedPdirCls == "20")
                {
                    list.Add(new SendDataV2("USP_PPP10010L10_R10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "R10")
                        .DataTableColumnInputData("V_ALL_YN", "Y")
                        .DataTableColumnInputData("V_PDIR_NO", mPdirNo)
                        .DataTableColumnInputData("V_PDIR_SQ", mPdirSq)
                    ));
                }
                else if (GlobalVar.selectedPdirCls == "10")
                {
                    list.Add(new SendDataV2("USP_PPN10010L10_R10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "R10")
                        .DataTableColumnInputData("V_ALL_YN", "Y")
                        .DataTableColumnInputData("V_PORD_NO", mPdirNo)
                        .DataTableColumnInputData("V_PORD_SQ", mPdirSq)
                    ));
                }
                else if (GlobalVar.selectedPdirCls == "30")
                {
                    list.Add(new SendDataV2("USP_PPU10010L10_R10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "R10")
                    ));
                }


                ReturnData rtn = ProcCall(list);
                dynamic sendValue = new ExpandoObject();
                if (rtn.success)
                {
                    dt = rtn.data.GetData(0);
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
                CloseWait();
            }

            return dt;
        }

        public void ShowAlert(string caption, string text)
        {
            alertControl1.Show(this, caption, text);
        }
        private void alertControl1_BeforeFormShow(object sender, DevExpress.XtraBars.Alerter.AlertFormEventArgs e)
        {
            e.AlertForm.OpacityLevel = 1;

            try
            {
                Stream str = Properties.Resources.alarm;
                System.Media.SoundPlayer finishSoundPlayer = new System.Media.SoundPlayer(str);
                finishSoundPlayer.Play();
            }
            catch { }
        }
    }

    public class ReturnData : IDisposable
    {
        public List<string> errorMessages;
        //public string errorMessage { get { return string.Join(Environment.NewLine, errorMessages);  }  }
        public string errorMessage;
        public DataStore<DataTable> data;
        public bool success;

        void IDisposable.Dispose() { }
        public void Dispose() { }
    }


    public class BarcodeInfo
    {

        static char STX = (char)0x02;
        static char ETX = (char)0x03;

        /// <summary>
        /// 스캔된바코드
        /// </summary>
        public string BarCode = string.Empty;

        /// <summary>
        /// 바코드종류
        /// PO : 구매발주입고
        /// </summary>
        public string PreFix = string.Empty;

        /// <summary>
        /// 전표번호
        /// </summary>
        public string AIOB_NO = string.Empty;

        /// <summary>
        /// 로트넘버
        /// </summary>
        public string LOT_NO = string.Empty;
        /// <summary>
        /// 전표순번
        /// </summary>
        public int AIOB_SQ = 0;

        /// <summary>
        /// 바코드 정보
        /// </summary>
        public string BarcodeData = string.Empty;

        public BarcodeInfo(string barcode)
        {
            barcode = barcode.Replace(STX.ToString(), "").Replace(ETX.ToString(), "").Replace(Environment.NewLine, "").Replace("\r", "");
            BarCode = barcode;

            if (barcode.Substring(0, 2) == "PN")
            {
                if (barcode.Length != 16)
                {
                    throw new Exception("바코드가 16자리가 아닙니다.");
                }
                else
                {
                    PreFix = barcode.Substring(0, 2);
                    AIOB_NO = barcode.Substring(2, 12);
                    string temp_AIOB_SQ = barcode.Right(2);

                    bool isAiobSq = false;
                    isAiobSq = int.TryParse(temp_AIOB_SQ, out AIOB_SQ);
                    if (isAiobSq == false)
                    {
                        throw new Exception($"전표순번이 {temp_AIOB_SQ} 숫자형이 아닙니다.");
                    }
                }
            }
            else if (barcode.Substring(0, 2) == "PP")
            {
                if (barcode.Length != 14)
                {
                    throw new Exception("바코드가 14자리가 아닙니다.");
                }
                else
                {
                    PreFix = barcode.Substring(0, 2);
                    AIOB_NO = barcode.Substring(2, 12);
                }
            }
            else if (barcode.Substring(0, 2) == "IT")
            {
                PreFix = barcode.Substring(0, 2);
                AIOB_NO = barcode.Substring(2, barcode.Length - 2);
            }
            else if(barcode.Substring(0,2) == "PM")
            {
                PreFix = barcode.Substring(0, 2);
                BarcodeData = barcode;
            }
            else if(barcode.Substring(0,3) == "LOT")
            {
                BarcodeData = barcode;
                LOT_NO = barcode;
            }
            else
            {
                throw new Exception($"바코드 형식이 잘못 되었습니다.");
            }

        }
    }
}
