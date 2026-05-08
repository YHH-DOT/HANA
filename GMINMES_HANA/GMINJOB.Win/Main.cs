using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraBars;
using DevExpress.XtraDataLayout;
using DevExpress.XtraLayout.Helpers;
using DevExpress.XtraLayout;
using System.IO;
using System.Threading;
using Quartz;
using Quartz.Impl;
using System.Net;
using System.Xml;
using System.Diagnostics;
using System.Data.SqlClient;
using DevExpress.XtraGrid.Views.Grid;
using System.Net.Sockets;
using DevExpress.XtraBars.Alerter;
using GMINMES.Models;
using GMINMES.View;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Functions;
using GMINMES.Win.Utils;
using Popbill.Fax;

namespace GMINJOB.Win
{
    public partial class Main : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        ISchedulerFactory factory = new StdSchedulerFactory();
        IScheduler scheduler = null;

        string curDate = string.Empty;

        public string Message
        {
            set
            {

                barItemLog.Caption = value;

                if (notifyIcon.Visible)
                {
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        AlertInfo info = new AlertInfo("", value);
                        //alertControl.Show(this, info);
                    }));
                }

                //SetBarStaticItemValue(null, barItemLog, value, null);
            }
        }

        public Main()
        {
            InitializeComponent();

            CheckForIllegalCrossThreadCalls = false;

            try
            {
                lc.SetDefaultLayout();

                DataTable dt = new DataTable();

                if (File.Exists("Settings.xml"))
                {

                    LogMessage(FuncEx.LogType.NORMAL, "설정값을 불러 왔습니다.");

                    dt.ReadXml("Settings.xml");
                }

                if (File.Exists("lc.xml"))
                {
                    LogMessage(FuncEx.LogType.NORMAL, "화면 레이아웃을 불러 왔습니다.");

                    lc.RestoreLayoutFromXml("lc.xml");
                }

                if (dt != null && dt.Columns.Count > 0)
                {
                    var items = new FlatItemsList().GetItemsList(lc.Root).OfType<LayoutControlItem>();

                    if (items.Any())
                    {
                        foreach (var item in items)
                        {
                            BaseEdit edit = item.Control as BaseEdit;

                            if (edit != null)
                            {
                                var controlRow = dt.AsEnumerable().Where(row => row["Name"].ToString() == edit.Name);

                                if (controlRow.Any())
                                {
                                    edit.EditValue = controlRow.First()["Value"];
                                }

                                if (edit.GetType() == typeof(SpinEdit))
                                {
                                    (edit as SpinEdit).Properties.DisplayFormat.FormatString = "n0";
                                    (edit as SpinEdit).Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
                                    (edit as SpinEdit).Properties.EditFormat.FormatString = "n0";
                                    (edit as SpinEdit).Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage(FuncEx.LogType.ERROR, ex.Message);
            }

            Thread.CurrentThread.Name = "MainThread";

            LogMessage(FuncEx.LogType.NORMAL, $"Application Start");
            LogMessage(FuncEx.LogType.NORMAL, $"Thread Name {Thread.CurrentThread.Name}: , Thread ID : {Thread.CurrentThread.ManagedThreadId}");
        }

        public void JobStart()
        {
            scheduler = factory.GetScheduler();

            Action<string, string, string, DataSet, object> action = (logBoxNum, dataText, dataVar1, ds, obj) =>
            {
                bool nextDate = false;

                string thisDate = DateTime.Now.ToString("yyyy-MM-dd");

                if (curDate != thisDate)
                {
                    nextDate = true;
                }

                curDate = thisDate;

                if (logBoxNum == "Log1")
                {
                    Action act = () =>
                    {
                        if (nextDate)
                        {
                            memLog1.Text = "";
                        }

                        if (spnConfigLogTextLength.EditValue.GetIntNullToZero() > 0 && memLog1.Text.Length > spnConfigLogTextLength.EditValue.GetIntNullToZero())
                        {
                            memLog1.Text = $"로그 메세지가 로그박스 텍스트 제한(글자수) {spnConfigLogTextLength.EditValue.GetIntNullToZero()} 보다 많아 초기화 되었습니다.{Environment.NewLine}자세한 로그메세지를 보시려면 프로그램 하단 메세지 표시줄을 더블클릭하여 로그창을 띄우십시오.{Environment.NewLine}";
                        }

                        memLog1.MaskBox.AppendText(dataText + Environment.NewLine);
                        memLog1.SelectionStart = memLog1.Text.Length;
                        memLog1.ScrollToCaret();

                        if (notifyIcon.Visible)
                        {
                            AlertInfo info = new AlertInfo("Log1", dataText);
                            alertControl.Show(this, info);
                        }
                    };
                    this.SafeInvoke(act);

                }
            };
            var data = new JobDataMap();
            data.Add("action", action);
            data.Add("Form", this);
            
            AddJob(data, typeof(Job1), txtJobCron11, tgsJobEnable11);

            scheduler.Start();
        }

        private void AddJob(JobDataMap data, Type type, TextEdit txtCron, ToggleSwitch tgSwitch)
        {
            if (data.ContainsKey("SchName"))
            {
                data["SchName"] = txtCron.Tag.GetNullToEmpty();
            }
            else
            {
                data.Add("SchName", txtCron.Tag.GetNullToEmpty());
            }
            
            if (tgSwitch.EditValue.GetBool())
            {
                IJobDetail job = JobBuilder.Create(type)
                    .WithIdentity($"{txtCron.Name}", $"group{txtCron.Name}")
                    .SetJobData(data)
                    .StoreDurably(true)
                    .Build();

                ITrigger trigger = TriggerBuilder.Create()
                    .WithIdentity($"trigger{txtCron.Name}", $"group{txtCron.Name}")
                    .StartNow()
                    .WithCronSchedule(txtCron.EditValue.GetString())
                    .Build();

                //LogMessage(FuncEx.LogType.NORMAL, $"스케줄 주기 값(Cron) : {barEditItemCron.EditValue.GetString()}");

                scheduler.ScheduleJob(job, trigger); 
            }

        }

        #region 툴바 버튼 이벤트
        private void barItemSetSave_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();

                if (File.Exists("Settings.xml"))
                {
                    dt.ReadXml("Settings.xml");
                }

                if (dt == null || dt.Columns.Count < 1)
                {
                    dt.Columns.Add("Name", typeof(string));
                    dt.Columns.Add("Value", typeof(object));
                    dt.Columns.Add("Var1", typeof(object));
                    dt.Columns.Add("Var2", typeof(object));
                }

                var items = new FlatItemsList().GetItemsList(lc.Root).OfType<LayoutControlItem>();

                if (items.Any())
                {
                    foreach (var item in items)
                    {
                        BaseEdit edit = item.Control as BaseEdit;
                        if (edit != null)
                        {
                            var orgControls = dt.AsEnumerable().Where(row => row["Name"].ToString() == edit.Name);
                            if (orgControls.Any())
                            {
                                orgControls.First()["Value"] = edit.EditValue;
                                orgControls.First()["Var1"] = null;
                                orgControls.First()["Var2"] = null;
                            }
                            else
                            {
                                dt.Rows.Add(edit.Name, edit.EditValue);
                            }

                        }
                    }
                }

                //object[] etcControls = new object[] { barEditItemCron };

                //foreach (var obj in etcControls)
                //{
                //    if (obj.GetType() == typeof(BarEditItem))
                //    {
                //        BarEditItem edit = obj as BarEditItem;

                //        var orgControls = dt.AsEnumerable().Where(row => row["Name"].ToString() == edit.Name);
                //        if (orgControls.Any())
                //        {
                //            orgControls.First()["Value"] = edit.EditValue;
                //            orgControls.First()["Var1"] = null;
                //            orgControls.First()["Var2"] = null;
                //        }
                //        else
                //        {
                //            dt.Rows.Add(edit.Name, edit.EditValue);
                //        }
                //    }
                //}

                if (dt.TableName == "")
                {
                    dt.TableName = "Settings";
                }
                dt.WriteXml("Settings.xml", XmlWriteMode.WriteSchema);


                LogMessage(FuncEx.LogType.NORMAL, "저장 하였습니다.");
            }
            catch (Exception ex)
            {

                LogMessage(FuncEx.LogType.ERROR, ex.Message);
            }
        }

        private void barItemSetClear_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                if (File.Exists("Settings.xml"))
                {
                    File.Delete("Settings.xml");
                }

                LogMessage(FuncEx.LogType.NORMAL, "삭제 하였습니다.");
            }
            catch (Exception ex)
            {

                LogMessage(FuncEx.LogType.ERROR, ex.Message);
            }

        }

        private void barItemLayoutSave_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                lc.SaveLayoutToXml("lc.xml");

                LogMessage(FuncEx.LogType.NORMAL, "저장 하였습니다.");
            }
            catch (Exception ex)
            {

                LogMessage(FuncEx.LogType.ERROR, ex.Message);
            }

        }

        private void barItemLayoutDelete_ItemClick(object sender, ItemClickEventArgs e)
        {

            try
            {
                if (File.Exists("lc.xml"))
                {
                    File.Delete("lc.xml");
                }

                lc.RestoreDefaultLayout();
                LogMessage(FuncEx.LogType.NORMAL, "삭제 하였습니다.");
            }
            catch (Exception ex)
            {

                LogMessage(FuncEx.LogType.ERROR, ex.Message);
            }
        }

        private void barItemLog_ItemDoubleClick(object sender, ItemClickEventArgs e)
        {
            Log frm = new Log();
            frm.Show();
        }

        private void barEditItemToggleProbe_EditValueChanged(object sender, EventArgs e)
        {
            if (barEditItemToggleProbe.EditValue.GetBool())
            {
                LogMessage(FuncEx.LogType.NORMAL, $"스케줄 활성");
                JobStart();
            }
            else
            {
                if (scheduler.IsShutdown)
                {
                    LogMessage(FuncEx.LogType.NORMAL, $"스케줄 활성");
                    JobStart();
                }
                else
                {
                    LogMessage(FuncEx.LogType.NORMAL, $"스케줄 비활성");
                    scheduler.Clear();
                    scheduler.Shutdown();
                }
            }
        }

        #endregion

        public string LogMessage(FuncEx.LogType type, string message)
        {

            string messageInput = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}]{message}";
            Message = messageInput;
            FuncEx.Log(type, messageInput);

            if (type == FuncEx.LogType.ERROR)
            {
                barItemLog.ItemAppearance.Normal.ForeColor = Color.Red;
            }
            else if (type == FuncEx.LogType.INF)
            {
                barItemLog.ItemAppearance.Normal.ForeColor = Color.Blue;
            }
            else
            {
                barItemLog.ItemAppearance.Normal.ForeColor = Color.Black;
            }
            return messageInput;
        }

        private void Probe_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                notifyIcon.Visible = true;
                notifyIcon.ShowBalloonTip(1000, notifyIcon.Text, "GMINJOB 스케줄러 실행 중 입니다.", ToolTipIcon.Info);
                Hide();
            }
            //if (scheduler != null)
            //{
            //    scheduler.Shutdown();
            //}
        }
        private void notifyIcon_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                popupMenu.ShowPopup(Control.MousePosition);
            }
        }

        private void barButtonItemAppOpen_ItemClick(object sender, ItemClickEventArgs e)
        {
            notifyIcon.Visible = false;
            this.Show();

        }

        private void barButtonItemAppClose_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (MessageBox.Show($"프로그램 종료시 데이터 스케줄가 중단 됩니다.{Environment.NewLine}종료 하시겠습니다.", "종료확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }


    public class Job1 : IJob
    {
        private string CorpCd = ConfigurationManager.AppSettings["CorpCd"];
        private string IsReal = ConfigurationManager.AppSettings["IsReal"];
        private string WebServerMode = ConfigurationManager.AppSettings["WebServerMode"];
        private string RealServerURI = ConfigurationManager.AppSettings["RealServerURI"];
        private string TestServerURI = ConfigurationManager.AppSettings["TestServerURI"];
        private string DebugServerURI = ConfigurationManager.AppSettings["DebugServerURI"];

        public void Execute(IJobExecutionContext context)
        {
            if (context.ScheduledFireTimeUtc != null)
            {
                var action = context.MergedJobDataMap["action"] as Action<string, string, string, DataSet, object>;
                Main form = context.MergedJobDataMap["Form"] as Main;
                string schName = context.MergedJobDataMap["SchName"] as string;

                try
                {
                    DateTimeOffset dateTimeOffset = (DateTimeOffset)context.ScheduledFireTimeUtc;

                    DateTime dtThis = dateTimeOffset.LocalDateTime;

                    #region 주석
                    //ManualResetEvent _waitHandle = new ManualResetEvent(true);

                    //string yyyy = dtThis.ToString("yyyy");
                    //string MM = dtThis.ToString("MM");
                    //string dd = dtThis.ToString("dd");
                    //string HH = dtThis.ToString("HH");
                    //string mm = dtThis.ToString("mm");
                    //string ss = dtThis.ToString("ss");
                    //string totalDate = $"{yyyy}-{MM}-{dd} {HH}:{mm}:{ss}";

                    //form.LogMessage(FuncEx.LogType.NORMAL, $"Job 시작 : {totalDate}");

                    //Debug.WriteLine(context.JobDetail.Key.Name);
                    //Debug.WriteLine(dtThis);
                    //Debug.WriteLine(schName); 
                    #endregion

                    GlobalVar.CorpCd = CorpCd;
                    GlobalVar.IsReal = IsReal;
                    GlobalVar.WebServerMode = WebServerMode;
                    GlobalVar.RealServerURI = RealServerURI;
                    GlobalVar.TestServerURI = TestServerURI;
                    GlobalVar.DebugServerURI = DebugServerURI;

                    if (context.JobDetail.Key.Name == "txtJobCron11") // Job1. 팩스 API 상태 처리
                    {
                        action("Log1", form.LogMessage(FuncEx.LogType.NORMAL, $"###### {schName} 스케줄 시작 ######"), "", null, null);

                        List<SendDataV2> list = new List<SendDataV2>();

                        list.Add(new SendDataV2("USP_CD6010M0000_A10", new DataTable().RowAdd()
                            .DataTableColumnInputData("R_CRUD", "R10")
                        ));

                        ReturnData rtn = CommonDataLoad.ProcCall(list);

                        if (rtn.success)
                        {
                            if (rtn.data.GetData(0).Rows.Count > 0)
                            {
                                action("Log1", form.LogMessage(FuncEx.LogType.NORMAL, $"처리안된 데이터 {rtn.data.GetData(0).Rows.Count} 건 조회"), "", null, null);
                            }
                            else
                            {
                                action("Log1", form.LogMessage(FuncEx.LogType.NORMAL, $"처리안된 데이터 없음"), "", null, null);
                            }
                            

                            foreach (DataRow row in rtn.data.GetData(0).Rows)
                            {
                                string cls = row["CLS"].GetNullToEmpty();
                                string noType = row["NO_TYPE"].GetNullToEmpty();
                                string key1 = row["KEY1"].GetNullToEmpty();
                                string key2 = row["KEY2"].GetNullToEmpty();
                                string key3 = row["KEY3"].GetNullToEmpty();
                                string seq = row["SEQ"].GetNullToEmpty();
                                string apiKey1 = row["API_KEY1"].GetNullToEmpty();

                                List<FaxResult> results = APIPopbill.GetFaxResult(row["API_KEY1"].GetNullToEmpty());

                                foreach (FaxResult result in results)
                                {
                                    list.Clear();

                                    list.Add(new SendDataV2("USP_CD6010M0000_A10", new DataTable().RowAdd()
                                        .DataTableColumnInputData("R_CRUD", "I20")
                                        .DataTableColumnInputData("V_CLS", cls)
                                        .DataTableColumnInputData("V_NO_TYPE", noType)
                                        .DataTableColumnInputData("V_KEY1", key1)
                                        .DataTableColumnInputData("V_KEY2", key2)
                                        .DataTableColumnInputData("V_KEY3", key3)
                                        .DataTableColumnInputData("V_SEQ", seq)
                                        .DataTableColumnInputData("V_API_KEY1", apiKey1)
                                        .DataTableColumnInputData("V_STATE", result.state)
                                        .DataTableColumnInputData("V_RESULT", result.result)
                                        .DataTableColumnInputData("V_RECEIPTNUM", apiKey1)
                                        .DataTableColumnInputData("V_SENDERNUM", result.sendNum)
                                        .DataTableColumnInputData("V_SENDERNAME", result.senderName)
                                        .DataTableColumnInputData("V_RECEIVENUM", result.receiveNum)
                                        .DataTableColumnInputData("V_RECEIVENNAME", result.receiveName)
                                        .DataTableColumnInputData("V_TITLE", result.title)
                                        .DataTableColumnInputData("V_SENDPAGECNT", result.sendPageCnt)
                                        .DataTableColumnInputData("V_SUCCESSPAGECNT", result.successPageCnt)
                                        .DataTableColumnInputData("V_FAILPAGECNT", result.failPageCnt)
                                        .DataTableColumnInputData("V_REFUNDPAGECNT", result.refundPageCnt)
                                        .DataTableColumnInputData("V_CANCELPAGECNT", result.cancelPageCnt)
                                        .DataTableColumnInputData("V_RESERVEDT", result.reserveDT)
                                        .DataTableColumnInputData("V_RECEIPTDT", result.receiptDT)
                                        .DataTableColumnInputData("V_SENDDT", result.sendDT)
                                        .DataTableColumnInputData("V_RESULTDT", result.resultDT)
                                        .DataTableColumnInputData("V_FILENAMES", string.Join("/", result.fileNames))
                                    ));


                                    ReturnData rtnReg = CommonDataLoad.ProcCall(list);

                                    if (rtnReg.success)
                                    {
                                        action("Log1", form.LogMessage(FuncEx.LogType.ERROR, $"전표번호 : {key1}, 접수번호 : {apiKey1}등록성공{Environment.NewLine}STATE : {result.state}, RESULT : {result.result}"), "", null, null);
                                    }
                                    else
                                    {
                                        action("Log1", form.LogMessage(FuncEx.LogType.ERROR, $"전표번호 : {key1}, 접수번호 : {apiKey1}{Environment.NewLine}{rtnReg.errorMessage}"), "", null, null);
                                    }
                                }

                            }
                        }
                        else
                        {
                            action("Log1", form.LogMessage(FuncEx.LogType.ERROR, rtn.errorMessage), "", null, null);
                        }

                        action("Log1", form.LogMessage(FuncEx.LogType.NORMAL, $"###### {schName} 스케줄 종료 ######"), "", null, null);
                    }
                }
                catch (Exception ex)
                {
                    action("Log1", form.LogMessage(FuncEx.LogType.ERROR, ex.Message), "", null, null);
                }
                
            }

        }

    }


}