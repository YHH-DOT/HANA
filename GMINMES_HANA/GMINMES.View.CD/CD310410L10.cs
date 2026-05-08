#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CD310410L10
// Description  : 일정관리리스트
// Create By    : 2021.01.28 PMJ
//
//---------------------------------------------------------------------------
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

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.TreeControls;
using GMINMES.View.Enums;
using DevExpress.XtraRichEdit;
using DevExpress.XtraScheduler;
using System.Data.SqlClient;

namespace GMINMES.View.CD
{
    public partial class CD310410L10 : BaseForm
    {
        #region Constructor
        DataTable dtCalender = new DataTable();
        #endregion

        public CD310410L10()
        {
            InitializeComponent();

            schedulerControl1.Start = System.DateTime.Now;

            this.schedulerDataStorage1.AppointmentsChanged += SchedulerDataStorage1_AppointmentsChanged;
            this.schedulerDataStorage1.AppointmentsDeleted += SchedulerDataStorage1_AppointmentsDeleted;

            DataLoad(null);
        }

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                New = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = true,
                Preview = true,
                Refresh = true
            });
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            if (schedulerDataStorage1.Appointments.Count > 0)
            {
                schedulerDataStorage1.Appointments.Clear();
            }

            try
            {
                DataTable dt = new DataTable();
                dt.RowAdd();

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_CD310410L10_A10", dt.DataTableColumnInputData("R_CRUD","R10")));

                ReturnData rtn = ProcCall(list);
                
                string recurrenceString = "";
                string recurrenceXmlString = "";

                this.dtCalender.Clear();
                this.dtCalender = rtn.data.GetData(0);

                foreach (DataRow row in rtn.data.GetData(0).Rows)
                {
                    if (row["RecurrenceInfo"].GetNullToEmpty() != string.Empty)
                    {
                        recurrenceString = row["RecurrenceInfo"].GetNullToEmpty();
                        recurrenceXmlString = recurrenceString.Replace("'", "\"");

                        Appointment apt = schedulerDataStorage1.CreateAppointment(AppointmentType.Pattern);

                        apt.StatusKey = row["PLAN_NO"].GetNullToEmpty();
                        apt.Start = Convert.ToDateTime(row["PLAN_ST_DT"]);
                        apt.End = Convert.ToDateTime(row["PLAN_ED_DT"]);
                        apt.Subject = row["TITLE"].GetNullToEmpty();
                        apt.Location = row["CONTENTS"].GetNullToEmpty();
                        apt.LabelKey = row["LABEL"].GetIntNullToZero();
                        apt.Description = row["REMK"].GetNullToEmpty();

                        if (row["ReminderInfo"].GetNullToEmpty() != string.Empty)
                        {
                            SetRiminder(apt, row["ReminderInfo"].GetNullToEmpty());
                        }

                        MapAppointmentData();

                        // Set appointment recurrence from XML.
                        apt.RecurrenceInfo.FromXml(recurrenceXmlString);
                        // Get recurrence info from XML.
                        IRecurrenceInfo rec = DevExpress.XtraScheduler.Xml.RecurrenceInfoXmlPersistenceHelper.ObjectFromXml(recurrenceXmlString);

                        apt.Description = recurrenceXmlString + Environment.NewLine + String.Format("Type: {0}", rec.Type);
                        schedulerDataStorage1.Appointments.Add(apt);
                    }
                    else
                    {
                        Appointment apt = schedulerDataStorage1.CreateAppointment(AppointmentType.Normal);

                        apt.StatusKey = row["PLAN_NO"].GetNullToEmpty();
                        apt.Start = Convert.ToDateTime(row["PLAN_ST_DT"]);
                        apt.End = Convert.ToDateTime(row["PLAN_ED_DT"]);
                        apt.Subject = row["TITLE"].GetNullToEmpty();
                        apt.Location = row["CONTENTS"].GetNullToEmpty();
                        apt.LabelKey = row["LABEL"].GetIntNullToZero();
                        apt.Description = row["REMK"].GetNullToEmpty();

                        if (row["ReminderInfo"].GetNullToEmpty() != string.Empty)
                        {
                            SetRiminder(apt, row["ReminderInfo"].GetNullToEmpty());
                        }

                        MapAppointmentData();

                        schedulerDataStorage1.Appointments.Add(apt);
                    }
                }
            }

            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void DataUpdate(DataTable dt)
        {
            try
            {
                DataTable dtParam = new DataTable();
                dtParam = dt.DataTableColumnInputData("R_CRUD", "U10").SetParaRename();

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_CD310410L10_A10", dtParam));

                ReturnData rtn = ProcCall(list);

                if(rtn.success)
                {
                    DataLoad(null);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void DataDelete(DataParam data)
        {
            try
            {
                DataTable dtParam = data.GetDictionaryToDataTable().DataTableColumnInputData("R_CRUD", "D10").SetParaRename();

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_CD310410L10_A10", dtParam));

                ReturnData rtn = ProcCall(list);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        /// <summary>
        /// Appointment 와 DataTable Columns 매핑
        /// </summary>
        private void MapAppointmentData()
        {
            //required mappings
            schedulerDataStorage1.Appointments.Mappings.Status = "PLAN_NO";
            schedulerDataStorage1.Appointments.Mappings.End = "PLAN_ED_DT";
            schedulerDataStorage1.Appointments.Mappings.Start = "PLAN_ST_DT";
            //optional mappings
            schedulerDataStorage1.Appointments.Mappings.AllDay = "ALL_DAY_YN";
            //. . .
            schedulerDataStorage1.Appointments.Mappings.Label = "LABEL";
            schedulerDataStorage1.Appointments.Mappings.Subject = "TITLE";
            schedulerDataStorage1.Appointments.Mappings.Location = "CONTENTS";
            schedulerDataStorage1.Appointments.Mappings.Description = "REMK";
            schedulerDataStorage1.Appointments.Mappings.RecurrenceInfo = "RecurrenceInfo";
            schedulerDataStorage1.Appointments.Mappings.ReminderInfo = "ReminderInfo";
        }

        /// <summary>
        /// 알림주기 세팅
        /// </summary>
        /// <param name="apt"></param>
        /// <param name="riminderInfo"></param>
        private void SetRiminder(Appointment apt, string riminderInfo)
        {
            Reminder reminder = apt.CreateNewReminder();
            reminder.TimeBeforeStart = TimeSpan.Parse(riminderInfo);
            apt.Reminders.Add(reminder);

            apt.Reminder.AlertTime = apt.Start - apt.Reminder.TimeBeforeStart;
        }

        #region ShowEdit
        private void schedulerControl1_EditAppointmentFormShowing(object sender, AppointmentFormEventArgs e)
        {
            DevExpress.XtraScheduler.SchedulerControl scheduler = ((DevExpress.XtraScheduler.SchedulerControl)(sender));
            GMINMES.View.CD.CD310410E10 form = new GMINMES.View.CD.CD310410E10(scheduler, e.Appointment, e.OpenRecurrenceForm);
            try
            {
                e.DialogResult = form.ShowDialog();
                e.Handled = true;
            }
            finally
            {
                form.Dispose();
            }
        }
        #endregion

        #region 이벤트 처리
        private void SchedulerDataStorage1_AppointmentsInserted(object sender, PersistentObjectsEventArgs e)
        {
        }

        private void SchedulerDataStorage1_AppointmentsDeleted(object sender, PersistentObjectsEventArgs e)
        {
        }
        
        private void SchedulerDataStorage1_AppointmentsChanged(object sender, PersistentObjectsEventArgs e)
        {
            DataTable dtParam = new DataTable();

            var aptCollection = (AppointmentBaseCollection)e.Objects;
            var aptList = aptCollection.ToList();
            foreach (var item in aptList)
            {
                dtParam = FuncEx.AppointmentToDataTable(item);
            }

            DataUpdate(dtParam);
        }

        private void deleteAppointmentsItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var selectedApt = this.schedulerControl1.SelectedAppointments;
            var plan_no = string.Empty;

            foreach (var item in selectedApt)
            {
                plan_no = item.StatusKey.GetNullToEmpty();
            }

            DataParam data = new DataParam();
            data.Add("PLAN_NO", plan_no);

            DataDelete(data);
        }
        #endregion
    }
}