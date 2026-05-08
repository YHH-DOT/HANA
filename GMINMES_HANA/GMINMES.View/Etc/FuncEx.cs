using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraLayout;
using DevExpress.XtraReports.UI;
using DevExpress.XtraScheduler;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Util.Handler;
using GMINMES.Util.Resources;
using GMINMES.View.Bases;
using GMINMES.View.Controls;
using GMINMES.View.GridControls;
using GMINMES.View.Handler;
using GMINMES.View.Helper;
using GMINMES.View.UserControls;
using GMINMES.View.ZipCode;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Win.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Windows.Forms;

namespace GMINMES.View
{
    public static class FuncEx
    {

        #region LayoutControlGroup To DataTable

        public static DataTable lcGroupToDataTable(string prefix = "V_", params LayoutControlGroup[] lcgs)
        {

            DataTable dt = new DataTable();
            DataRow newRow = dt.NewRow();

            foreach (LayoutControlGroup lcg in lcgs)
            {
                foreach (LayoutControlItem item in lcg.Items.OfType<LayoutControlItem>().ToList())
                {
                    if (item.Control != null)
                    {
                        string columnName = string.Empty;
                        object value = null;
                        columnName = item.Control.Name;
                        Match m = Regex.Match(columnName, "^[a-z]+([A-Z].+)$");

                        if (m.Groups.Count > 1)
                        {
                            columnName = m.Groups[1].ToString();
                            columnName = StringHandler.UpperToUnderBarByPattern(columnName);

                            if (!string.IsNullOrEmpty(prefix))
                            {
                                columnName = prefix + columnName;
                            }
                        }
                        else
                            columnName = string.Empty;

                        if (!string.IsNullOrEmpty(columnName))
                        {
                            if (item.Control.GetType() == typeof(TextEditEx)
                            && ((TextEditEx)item.Control).EditValue != null
                            )
                            {
                                value = ((TextEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(LookUpEditEx)
                                && ((LookUpEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((LookUpEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
                                 && ((TreeListLookUpEditEx)item.Control).EditValue != null
                                 )
                            {
                                value = ((TreeListLookUpEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(SpinEditEx)
                                && ((SpinEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((SpinEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(MemoEditEx)
                                && ((MemoEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((MemoEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(DateEditEx)
                                && (((DateEditEx)item.Control).EditValue != null)
                                && (((DateEditEx)item.Control).EditValueChar10Dash != "")
                                )
                            {
                                value = ((DateEditEx)item.Control).EditValueChar10Dash;
                            }
                            else if (item.Control.GetType() == typeof(RadioGroupEx)
                               && ((RadioGroupEx)item.Control).EditValue != null
                           )
                            {
                                value = ((RadioGroupEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(CheckEditEx)
                                && ((CheckEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((CheckEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(ZipCodeFindEx)
                                && ((ZipCodeFindEx)item.Control).EditValue != null
                                )
                            {
                                value = ((ZipCodeFindEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(ButtonEditEx)
                            && ((ButtonEditEx)item.Control).EditValue != null
                            )
                            {
                                value = ((ButtonEditEx)item.Control).EditValue;
                            }

                            if (item.Control.GetType() != typeof(FindTextEdit))
                            {
                                dt.Columns.Add(columnName, typeof(Object));
                                newRow[columnName] = value ?? "";
                            }
                            else
                            {
                                dt.Columns.Add(columnName, typeof(Object));
                                value = ((FindTextEdit)item.Control).CodeId;
                                newRow[columnName] = value ?? "";
                            }
                        }
                    }
                }
            }

            dt.Rows.Add(newRow);
            return dt;
        }

        /// <summary>
        /// LayoutControlGroup 배열로 각각의 Control EditValue 값을 DataTable 로 변환하여 줍니다.
        /// </summary>
        /// <param name="lcg">LayoutControlGroup</param>
        /// <returns>DataTable</returns>
        public static DataTable lcGroupToDataTable(params LayoutControlGroup[] lcgs)
        {
            DataTable dt = new DataTable();
            DataRow newRow = dt.NewRow();

            foreach (LayoutControlGroup lcg in lcgs)
            {
                foreach (LayoutControlItem item in lcg.Items.OfType<LayoutControlItem>().ToList())
                {
                    if (item.Control != null)
                    {
                        string columnName = string.Empty;
                        object value = null;
                        columnName = item.Control.Name;
                        Match m = Regex.Match(columnName, "^[a-z]+([A-Z].+)$");

                        if (m.Groups.Count > 1)
                        {
                            columnName = m.Groups[1].ToString();
                            columnName = StringHandler.UpperToUnderBarByPattern(columnName);
                        }
                        else
                            columnName = string.Empty;

                        if (!string.IsNullOrEmpty(columnName))
                        {
                            if (item.Control.GetType() == typeof(TextEditEx)
                            && ((TextEditEx)item.Control).EditValue != null
                            )
                            {
                                value = ((TextEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(LookUpEditEx)
                                && ((LookUpEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((LookUpEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
                                 && ((TreeListLookUpEditEx)item.Control).EditValue != null
                                 )
                            {
                                value = ((TreeListLookUpEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(SpinEditEx)
                                && ((SpinEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((SpinEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(MemoEditEx)
                                && ((MemoEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((MemoEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(DateEditEx)
                                && (((DateEditEx)item.Control).EditValue != null)
                                && (((DateEditEx)item.Control).EditValueChar10Dash != "")
                                )
                            {
                                value = ((DateEditEx)item.Control).EditValueChar10Dash;
                            }
                            else if (item.Control.GetType() == typeof(RadioGroupEx)
                               && ((RadioGroupEx)item.Control).EditValue != null
                           )
                            {
                                value = ((RadioGroupEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(CheckEditEx)
                                && ((CheckEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((CheckEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(ZipCodeFindEx)
                                && ((ZipCodeFindEx)item.Control).EditValue != null
                                )
                            {
                                value = ((ZipCodeFindEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(ButtonEditEx)
                            && ((ButtonEditEx)item.Control).EditValue != null
                            )
                            {
                                value = ((ButtonEditEx)item.Control).EditValue;
                            }

                            if (item.Control.GetType() != typeof(FindTextEdit))
                            {
                                dt.Columns.Add(columnName, typeof(Object));
                                newRow[columnName] = value ?? "";
                            }
                            else
                            {
                                dt.Columns.Add(columnName, typeof(Object));
                                value = ((FindTextEdit)item.Control).CodeId;
                                newRow[columnName] = value ?? "";
                            }
                        }
                    }
                }
            }

            dt.Rows.Add(newRow);
            return dt;

        }

        /// <summary>
        /// <para>LayoutControlGroup 배열로 각각의 Control EditValue 값을 DataTable 로 변환하여 줍니다.</para>
        /// <para>FindTextEdit Control은 CodeField, NameField 으로부터 컬럼을 만듭니다.</para>
        /// </summary>
        /// <param name="lcg">LayoutControlGroup</param>
        /// <returns>DataTable</returns>
        public static DataTable lcGroupToDataTableInnerColumn(params LayoutControlGroup[] lcgs)
        {
            DataTable dt = new DataTable();
            DataRow newRow = dt.NewRow();

            foreach (LayoutControlGroup lcg in lcgs)
            {
                foreach (LayoutControlItem item in lcg.Items.OfType<LayoutControlItem>().ToList())
                {
                    if (item.Control != null)
                    {
                        string columnName = string.Empty;
                        object value = null;
                        columnName = item.Control.Name;
                        Match m = Regex.Match(columnName, "^[a-z]+([A-Z].+)$");

                        if (m.Groups.Count > 1)
                        {
                            columnName = m.Groups[1].ToString();
                            columnName = StringHandler.UpperToUnderBarByPattern(columnName);
                        }
                        else
                            columnName = string.Empty;

                        if (!string.IsNullOrEmpty(columnName))
                        {
                            if (item.Control.GetType() == typeof(TextEditEx)
                            && ((TextEditEx)item.Control).EditValue != null
                            )
                            {
                                value = ((TextEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(LookUpEditEx)
                                && ((LookUpEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((LookUpEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
                            && ((TreeListLookUpEditEx)item.Control).EditValue != null
                            )
                            {
                                value = ((TreeListLookUpEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(SpinEditEx)
                                && ((SpinEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((SpinEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(MemoEditEx)
                                && ((MemoEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((MemoEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(RadioGroupEx)
                               && ((RadioGroupEx)item.Control).EditValue != null
                           )
                            {
                                value = ((RadioGroupEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(DateEditEx)
                                && (((DateEditEx)item.Control).EditValueChar10Dash != "")
                                )
                            {
                                value = ((DateEditEx)item.Control).EditValueChar10Dash;
                            }
                            else if (item.Control.GetType() == typeof(CheckEditEx)
                                && ((CheckEditEx)item.Control).EditValue != null
                                )
                            {
                                value = ((CheckEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(ZipCodeFindEx)
                                && ((ZipCodeFindEx)item.Control).EditValue != null
                                )
                            {
                                value = ((ZipCodeFindEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(ButtonEditEx)
                            && ((ButtonEditEx)item.Control).EditValue != null
                            )
                            {
                                value = ((ButtonEditEx)item.Control).EditValue;
                            }

                            if (item.Control.GetType() != typeof(FindTextEdit))
                            {
                                dt.Columns.Add(columnName, typeof(Object));
                                newRow[columnName] = value ?? "";
                            }
                            else
                            {
                                dt.Columns.Add(((FindTextEdit)item.Control).CodeField, typeof(Object));
                                newRow[((FindTextEdit)item.Control).CodeField] = ((FindTextEdit)item.Control).CodeId;

                                dt.Columns.Add(((FindTextEdit)item.Control).NameField, typeof(Object));
                                newRow[((FindTextEdit)item.Control).NameField] = ((FindTextEdit)item.Control).CodeName;
                            }
                        }
                    }
                }
            }

            dt.Rows.Add(newRow);
            return dt;

        }

        /// <summary>
        /// LayoutControlGroup 각각의 Control EditValue 값을 DataTable 로 변환하여 줍니다.
        /// </summary>
        /// <param name="lcg">LayoutControlGroup</param>
        /// <returns>DataTable</returns>
        public static DataTable lcGroupToDataTable(LayoutControlGroup lcg, string prefix = "V_")
        {
            DataTable dt = new DataTable();
            DataRow newRow = dt.NewRow();

            foreach (LayoutControlItem item in lcg.Items.OfType<LayoutControlItem>().ToList())
            {
                if (item.Control != null)
                {
                    string columnName = string.Empty;
                    object value = null;
                    columnName = item.Control.Name;
                    Match m = Regex.Match(columnName, "^[a-z]+([A-Z].+)$");

                    if (m.Groups.Count > 1)
                    {
                        columnName = m.Groups[1].ToString();
                        columnName = StringHandler.UpperToUnderBarByPattern(columnName);

                        if (!string.IsNullOrEmpty(prefix))
                        {
                            columnName = prefix + columnName;
                        }
                    }
                    else
                        columnName = string.Empty;

                    if (!string.IsNullOrEmpty(columnName))
                    {
                        if (item.Control.GetType() == typeof(TextEditEx)
                        && ((TextEditEx)item.Control).EditValue != null
                        )
                        {
                            value = ((TextEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(LookUpEditEx)
                            && ((LookUpEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((LookUpEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
                       && ((TreeListLookUpEditEx)item.Control).EditValue != null
                       )
                        {
                            value = ((TreeListLookUpEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(SpinEditEx)
                            && ((SpinEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((SpinEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(MemoEditEx)
                            && ((MemoEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((MemoEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(DateEditEx)
                            && (((DateEditEx)item.Control).EditValueChar10Dash != "")
                            )
                        {
                            value = ((DateEditEx)item.Control).EditValueChar10Dash;
                        }
                        else if (item.Control.GetType() == typeof(CheckEditEx)
                            && ((CheckEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((CheckEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(RadioGroupEx)
                           && ((RadioGroupEx)item.Control).EditValue != null
                           )
                        {
                            value = ((RadioGroupEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(ZipCodeFindEx)
                            && ((ZipCodeFindEx)item.Control).EditValue != null
                            )
                        {
                            value = ((ZipCodeFindEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(ButtonEditEx)
                            && ((ButtonEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((ButtonEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(TimeEdit)
                            && ((TimeEdit)item.Control).EditValue != null
                            )
                        {
                            value = ((TimeEdit)item.Control).EditValue.GetDateTimeConvert("HH:mm");
                        }


                        if (item.Control.GetType() != typeof(FindTextEdit) && item.Control.GetType() != typeof(DatePeriodEditEx))
                        {
                            dt.Columns.Add(columnName, typeof(Object));
                            newRow[columnName] = value ?? "";
                        }
                        else
                        {
                            if (item.Control.GetType() == typeof(FindTextEdit))
                            {
                                dt.Columns.Add(columnName, typeof(Object));
                                value = ((FindTextEdit)item.Control).CodeId;
                                newRow[columnName] = value ?? "";
                            }
                            else if (item.Control.GetType() == typeof(DatePeriodEditEx))
                            {
                                dt.Columns.Add(columnName + "_ST", typeof(Object));
                                //newRow[columnName + "_ST"] = ((DatePeriodEditEx)item.Control).EditFrValue.GetDateTimeConvert("yyyy-MM-dd");
                                newRow[columnName + "_ST"] = ((DatePeriodEditEx)item.Control).DateFrEdit.EditValueChar10Dash;

                                dt.Columns.Add(columnName + "_ED", typeof(Object));
                                //newRow[columnName + "_ED"] = ((DatePeriodEditEx)item.Control).EditToValue.GetDateTimeConvert("yyyy-MM-dd");
                                newRow[columnName + "_ED"] = ((DatePeriodEditEx)item.Control).DateToEdit.EditValueChar10Dash;
                            }
                        }
                    }

                }
            }
            dt.Rows.Add(newRow);
            return dt;

        }


        /// <summary>
        /// LayoutControlGroup 각각의 Control EditValue 값을 DataTable 로 변환하여 줍니다.
        /// </summary>
        /// <param name="lcg">LayoutControlGroup</param>
        /// <returns>DataTable</returns>
        public static DataTable lcGroupToDataTable(LayoutControlEx lc, string prefix = "V_")
        {
            DataTable dt = new DataTable();
            DataRow newRow = dt.NewRow();

            #region 묶
            foreach (LayoutControlItem item in lc.Items.OfType<LayoutControlItem>().ToList())
            {
                if (item.Control != null)
                {
                    string columnName = string.Empty;
                    object value = null;
                    columnName = item.Control.Name;
                    Match m = Regex.Match(columnName, "^[a-z]+([A-Z].+)$");

                    if (m.Groups.Count > 1)
                    {
                        columnName = m.Groups[1].ToString();
                        columnName = StringHandler.UpperToUnderBarByPattern(columnName);

                        if (!string.IsNullOrEmpty(prefix))
                        {
                            columnName = prefix + columnName;
                        }
                    }
                    else
                        columnName = string.Empty;

                    if (!string.IsNullOrEmpty(columnName))
                    {
                        if (item.Control.GetType() == typeof(TextEditEx)
                        && ((TextEditEx)item.Control).EditValue != null
                        && ((TextEditEx)item.Control).EditValue.ToString() != ""
                        )
                        {
                            value = ((TextEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(LookUpEditEx)
                            && ((LookUpEditEx)item.Control).EditValue != null
                            && ((LookUpEditEx)item.Control).EditValue.ToString() != ""
                            )
                        {
                            value = ((LookUpEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
                       && ((TreeListLookUpEditEx)item.Control).EditValue != null
                       && ((TreeListLookUpEditEx)item.Control).EditValue.ToString() != ""
                       )
                        {
                            value = ((TreeListLookUpEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(SpinEditEx)
                            && ((SpinEditEx)item.Control).EditValue != null
                            && ((SpinEditEx)item.Control).EditValue.ToString() != ""
                            )
                        {
                            value = ((SpinEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(MemoEditEx)
                            && ((MemoEditEx)item.Control).EditValue != null
                            && ((MemoEditEx)item.Control).EditValue.ToString() != ""
                            )
                        {
                            value = ((MemoEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(DateEditEx)
                            && (((DateEditEx)item.Control).EditValueChar10Dash != "")
                            )
                        {
                            value = ((DateEditEx)item.Control).EditValueChar10Dash;
                        }
                        else if (item.Control.GetType() == typeof(CheckEditEx)
                            && ((CheckEditEx)item.Control).EditValue != null
                            && ((CheckEditEx)item.Control).EditValue.ToString() != ""
                            )
                        {
                            value = ((CheckEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(CheckEditSearchEx)
                            && ((CheckEditSearchEx)item.Control).EditValue != null
                            && ((CheckEditSearchEx)item.Control).EditValue.ToString() != ""
                            )
                        {
                            value = ((CheckEditSearchEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(ZipCodeFindEx)
                            && ((ZipCodeFindEx)item.Control).EditValue != null
                            && ((ZipCodeFindEx)item.Control).EditValue.ToString() != ""
                            )
                        {
                            value = ((ZipCodeFindEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(RadioGroupEx)
                            && ((RadioGroupEx)item.Control).EditValue != null
                            && ((RadioGroupEx)item.Control).EditValue.ToString() != ""
                            )
                        {
                            value = ((RadioGroupEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(ButtonEditEx)
                            && ((ButtonEditEx)item.Control).EditValue != null
                            && ((ButtonEditEx)item.Control).EditValue.ToString() != ""
                            )
                        {
                            value = ((ButtonEditEx)item.Control).EditValue;
                        }

                        if (item.Control.GetType() != typeof(FindTextEdit) && item.Control.GetType() != typeof(DatePeriodEditEx))
                        {
                            dt.Columns.Add(columnName, typeof(Object));
                            newRow[columnName] = value;
                        }
                        else
                        {
                            if (item.Control.GetType() == typeof(FindTextEdit))
                            {
                                dt.Columns.Add(columnName, typeof(Object));
                                value = ((FindTextEdit)item.Control).CodeId;
                                newRow[columnName] = value;
                            }
                            else if (item.Control.GetType() == typeof(DatePeriodEditEx))
                            {
                                dt.Columns.Add(columnName + "_ST", typeof(Object));
                                //newRow[columnName + "_ST"] = ((DatePeriodEditEx)item.Control).EditFrValue.GetDateTimeConvert("yyyy-MM-dd");
                                newRow[columnName + "_ST"] = ((DatePeriodEditEx)item.Control).DateFrEdit.EditValueChar10Dash;

                                dt.Columns.Add(columnName + "_ED", typeof(Object));
                                //newRow[columnName + "_ED"] = ((DatePeriodEditEx)item.Control).EditToValue.GetDateTimeConvert("yyyy-MM-dd");
                                newRow[columnName + "_ED"] = ((DatePeriodEditEx)item.Control).DateToEdit.EditValueChar10Dash;
                            }


                            //if (item.Control.GetType() == typeof(FindTextEdit))
                            //{
                            //    dt.Columns.Add(((FindTextEdit)item.Control).CodeField, typeof(Object));
                            //    newRow[((FindTextEdit)item.Control).CodeField] = ((FindTextEdit)item.Control).CodeId;

                            //    dt.Columns.Add(((FindTextEdit)item.Control).NameField, typeof(Object));
                            //    newRow[((FindTextEdit)item.Control).NameField] = ((FindTextEdit)item.Control).CodeName;
                            //}
                            //else if (item.Control.GetType() == typeof(DatePeriodEditEx))
                            //{

                            //}

                        }
                    }

                }
            }
            #endregion

            dt.Rows.Add(newRow);
            return dt;
            
        }

        public static DataTable AppointmentToDataTable(Appointment apt)
        {
            DataTable dtAppointment = new DataTable();

            try
            {
                DataParam data = new DataParam();
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable();

                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_CD310410L10_A10", dtParams));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataTable dt = rtn.data.GetData(0);

                    dtAppointment = dt.Clone();
                    dtAppointment.RowAdd();

                    foreach (DataRow row in dtAppointment.Rows)
                    {
                        // 반복되는 일정인지 확인
                        if (apt.RecurrenceInfo != null)
                        {
                            row["RecurrenceInfo"] = apt.RecurrenceInfo.ToXml();
                        }
                        else
                        {
                            row["RecurrenceInfo"] = string.Empty;
                        }

                        //알림주기를 사용하는 일정인지 확인
                        if (apt.Reminder != null)
                        {
                            row["ReminderInfo"] = apt.Reminder.TimeBeforeStart;
                        }
                        else
                        {
                            row["ReminderInfo"] = string.Empty;
                        }

                        row["PLAN_NO"] = apt.StatusKey;
                        row["PLAN_ST_DT"] = apt.Start;
                        row["PLAN_ED_DT"] = apt.End;
                        row["TITLE"] = apt.Subject.GetNullToEmpty();
                        row["CONTENTS"] = apt.Location.GetNullToEmpty();
                        row["REMK"] = apt.Description;
                        row["LABEL"] = apt.LabelKey;
                        row["ALL_DAY_YN"] = apt.AllDay;

                    }
                }
                return dtAppointment;
            }
            catch (Exception ex)
            {
                throw;
            }
           
        }

        /// <summary>
        /// <para>LayoutControlGroup 각각의 Control EditValue 값을 DataTable 로 변환하여 줍니다.</para>
        /// <para>FindTextEdit Control은 CodeField, NameField 으로부터 컬럼을 만듭니다.</para>
        /// </summary>
        /// <param name="lcg">LayoutControlGroup</param>
        /// <returns>DataTable</returns>
        public static DataTable lcGroupToDataTableInnerColumn(LayoutControlGroup lcg)
        {
            DataTable dt = new DataTable();
            DataRow newRow = dt.NewRow();

            foreach (LayoutControlItem item in lcg.Items.OfType<LayoutControlItem>().ToList())
            {
                if (item.Control != null)
                {
                    string columnName = string.Empty;
                    object value = null;
                    columnName = item.Control.Name;
                    Match m = Regex.Match(columnName, "^[a-z]+([A-Z].+)$");

                    if (m.Groups.Count > 1)
                    {
                        columnName = m.Groups[1].ToString();
                        columnName = StringHandler.UpperToUnderBarByPattern(columnName);
                    }
                    else
                        columnName = string.Empty;

                    if (!string.IsNullOrEmpty(columnName))
                    {
                        if (item.Control.GetType() == typeof(TextEditEx)
                        && ((TextEditEx)item.Control).EditValue != null
                        )
                        {
                            value = ((TextEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(LookUpEditEx)
                            && ((LookUpEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((LookUpEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
                        && ((TreeListLookUpEditEx)item.Control).EditValue != null
                        )
                        {
                            value = ((TreeListLookUpEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(SpinEditEx)
                            && ((SpinEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((SpinEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(MemoEditEx)
                            && ((MemoEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((MemoEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(RadioGroupEx)
                           && ((RadioGroupEx)item.Control).EditValue != null
                           )
                        {
                            value = ((RadioGroupEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(DateEditEx)
                            && (((DateEditEx)item.Control).EditValueChar10Dash != "")
                            )
                        {
                            value = ((DateEditEx)item.Control).EditValueChar10Dash;
                        }
                        else if (item.Control.GetType() == typeof(CheckEditEx)
                            && ((CheckEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((CheckEditEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(ZipCodeFindEx)
                            && ((ZipCodeFindEx)item.Control).EditValue != null
                            )
                        {
                            value = ((ZipCodeFindEx)item.Control).EditValue;
                        }
                        else if (item.Control.GetType() == typeof(ButtonEditEx)
                            && ((ButtonEditEx)item.Control).EditValue != null
                            )
                        {
                            value = ((ButtonEditEx)item.Control).EditValue;
                        }

                        if (item.Control.GetType() != typeof(FindTextEdit))
                        {
                            dt.Columns.Add(columnName, typeof(Object));
                            newRow[columnName] = value ?? "";
                        }
                        else
                        {
                            dt.Columns.Add(((FindTextEdit)item.Control).CodeField, typeof(Object));
                            newRow[((FindTextEdit)item.Control).CodeField] = ((FindTextEdit)item.Control).CodeId;

                            dt.Columns.Add(((FindTextEdit)item.Control).NameField, typeof(Object));
                            newRow[((FindTextEdit)item.Control).NameField] = ((FindTextEdit)item.Control).CodeName;
                        }
                    }

                }
            }
            dt.Rows.Add(newRow);
            return dt;

        }
        #endregion

        /// <summary>
        /// DataRow 의 값을 각각의 LayoutControlItem 의 Control EditValue값에 채워 넣습니다.
        /// </summary>
        /// <param name="row">DataRow</param>
        /// <param name="lcgs">LayoutControlGroup 배열</param>
        public static void lcGroupBind(this DataRow row, params LayoutControlGroup[] lcgs)
        {
            foreach (LayoutControlGroup lcg in lcgs)
            {
                foreach (LayoutControlItem item in lcg.Items.OfType<LayoutControlItem>().ToList())
                {
                    if (item.Control != null)
                    {
                        string columnName = string.Empty;
                        columnName = item.Control.Name;
                        Match m = Regex.Match(columnName, "^[a-z]+([A-Z].+)$");

                        if (m.Groups.Count > 1)
                        {
                            columnName = m.Groups[1].ToString();
                            columnName = StringHandler.UpperToUnderBarByPattern(columnName);
                        }
                        else
                            columnName = string.Empty;

                        if (!string.IsNullOrEmpty(columnName))
                        {
                            if (item.Control.GetType() == typeof(TextEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((TextEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(LookUpEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((LookUpEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
                            )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((TreeListLookUpEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(SpinEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((SpinEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(MemoEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((MemoEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(DateEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((DateEditEx)item.Control).EditValueChar10Dash = row[columnName].ToString();
                            }
                            else if (item.Control.GetType() == typeof(CheckEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((CheckEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(RadioGroupEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((RadioGroupEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(ZipCodeFindEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((ZipCodeFindEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(ButtonEditEx)
                            )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((ButtonEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(FindTextEdit)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((FindTextEdit)item.Control).CodeId = row[columnName];

                                if (columnName.EndsWith("_CD") || columnName.EndsWith("_NO"))
                                {
                                    string nameColumnName = columnName.Substring(0, columnName.LastIndexOf('_')) + "_NM";

                                    if (row.Table.Columns.Contains(nameColumnName))
                                        ((FindTextEdit)item.Control).CodeName = row[nameColumnName];
                                }
                            }
                        }


                    }
                }
            }
        }

        public static void lcGroupBind(this DataRow row, params LayoutControlEx[] lcs)
        {
            foreach (LayoutControlEx lc in lcs)
            {
                foreach (LayoutControlItem item in lc.Items.OfType<LayoutControlItem>().ToList())
                {
                    if (item.Control != null)
                    {
                        string columnName = string.Empty;
                        columnName = item.Control.Name;
                        Match m = Regex.Match(columnName, "^[a-z]+([A-Z].+)$");

                        if (m.Groups.Count > 1)
                        {
                            columnName = m.Groups[1].ToString();
                            columnName = StringHandler.UpperToUnderBarByPattern(columnName);
                        }
                        else
                            columnName = string.Empty;

                        if (!string.IsNullOrEmpty(columnName))
                        {
                            if (item.Control.GetType() == typeof(TextEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((TextEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(LookUpEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((LookUpEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(TreeListLookUpEditEx)
                            )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((TreeListLookUpEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(SpinEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((SpinEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(MemoEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((MemoEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(DateEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((DateEditEx)item.Control).EditValueChar10Dash = row[columnName].ToString();
                            }
                            else if (item.Control.GetType() == typeof(CheckEditEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((CheckEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(RadioGroupEx)
                               )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((RadioGroupEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(ZipCodeFindEx)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((ZipCodeFindEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(ButtonEditEx)
                            )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((ButtonEditEx)item.Control).EditValue = row[columnName];
                            }
                            else if (item.Control.GetType() == typeof(FindTextEdit)
                                )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                {
                                    ((FindTextEdit)item.Control).CodeId = row[columnName];
                                }


                                if (!string.IsNullOrEmpty(((FindTextEdit)item.Control).mLoadCodeField))
                                {
                                    if (row.Table.Columns.Contains(((FindTextEdit)item.Control).mLoadCodeField))
                                        ((FindTextEdit)item.Control).CodeId = row[((FindTextEdit)item.Control).mLoadCodeField];
                                }

                                if (!string.IsNullOrEmpty(((FindTextEdit)item.Control).mLoadNameField))
                                {
                                    if (row.Table.Columns.Contains(((FindTextEdit)item.Control).mLoadNameField))
                                        ((FindTextEdit)item.Control).CodeName = row[((FindTextEdit)item.Control).mLoadNameField];
                                }

                                if (columnName.EndsWith("_CD") || columnName.EndsWith("_NO"))
                                {
                                    string nameColumnName = columnName.Substring(0, columnName.LastIndexOf('_')) + "_NM";

                                    if (row.Table.Columns.Contains(nameColumnName))
                                        ((FindTextEdit)item.Control).CodeName = row[nameColumnName];
                                }
                            }
                        }


                    }
                }
            }
        }

        public static void DEVlcGroupToDebugWriteLine(params LayoutControlGroup[] lcgs)
        {
            System.Diagnostics.Debug.WriteLine("############################### lcGroupToDebugWriteLine START ###############################");
            System.Diagnostics.Debug.WriteLine(DateTime.Now.ToString());
            System.Diagnostics.Debug.WriteLine("################################################################################################");

            string clear = string.Empty;

            foreach (LayoutControlGroup lcg in lcgs)
            {
                foreach (LayoutControlItem item in lcg.Items.OfType<LayoutControlItem>().ToList())
                {
                    if (item.Control != null)
                    {
                        string columnName = string.Empty;
                        columnName = item.Control.Name;

                        if (!string.IsNullOrEmpty(columnName))
                        {
                            if (item.Control.GetType() != typeof(LookUpEditEx))
                            {
                                clear += columnName + ".Clear();" + Environment.NewLine;
                            }

                        }
                    }
                }
            }

            System.Diagnostics.Debug.WriteLine(clear);

            System.Diagnostics.Debug.WriteLine("############################### lcGroupToDebugWriteLine END ###############################");

        }

        public static void DEVGridColumnToDebugWriteLine(string preFix, string procName, int tableIndex, bool isSetRepositoryItem = false)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("############################### GridColumnToDebugWriteLine START ###############################");
                System.Diagnostics.Debug.WriteLine(DateTime.Now.ToString() + " " + preFix);
                System.Diagnostics.Debug.WriteLine("PROCEDURE" + " : " + procName);
                System.Diagnostics.Debug.WriteLine("################################################################################################");

                string column = string.Empty;

                DataRequest req = null;
                try
                {
                    DataParam para1 = new DataParam();
                    para1.Add("PROCNAME", procName);

                    req = new DataRequest();
                    req.ServiceId = "ProcBDL";
                    req.ProcId = "Temp_ProcParaInfo";
                    req.SqlId = "Select";
                    req.Param = para1;

                    DataResult result1 = (new ProcHttpClient()).Execute(req);



                    DataParam para2 = new DataParam();

                    foreach (DataRow row in result1.GetData(0).Rows)
                    {
                        if (row["TYPE"].ToString().ToUpper() == "INT" || row["TYPE"].ToString().ToUpper() == "DECIMAL")
                        {
                            para2.Add(row["PARANAME"].ToString().Replace("@", ""), 1);
                        }
                        else
                        {
                            para2.Add(row["PARANAME"].ToString().Replace("@", ""), "");
                        }

                    }

                    req = new DataRequest();
                    req.ServiceId = "ProcBDL";
                    req.ProcId = procName;
                    req.SqlId = "Select";
                    req.Param = para2;

                    DataResult result2 = (new ProcHttpClient()).Execute(req);

                    foreach (DataColumn col in result2.GetData(tableIndex).Columns)
                    {
                        if (col.DataType == typeof(int) || col.DataType == typeof(Decimal))
                        {
                            column += string.Format(@"{0}.AddColumn(""{1}""{2});", preFix, col.ColumnName, ", HorzAlignment.Far, FormatType.Numeric, \"N0\"") + Environment.NewLine;
                        }
                        else if (col.ColumnName.ToUpper() != "REG_DTM" && col.ColumnName.ToUpper() != "UPD_DTM" && col.DataType == typeof(DateTime))
                        {
                            column += string.Format(@"{0}.AddColumn(""{1}""{2});", preFix, col.ColumnName, ", HorzAlignment.Center, FormatType.DateTime, \"d\"") + Environment.NewLine;
                        }
                        else
                        {
                            column += string.Format(@"{0}.AddColumn(""{1}"");", preFix, col.ColumnName) + Environment.NewLine;
                        }

                    }

                    if (isSetRepositoryItem)
                    {
                        column += Environment.NewLine;
                        column += "//SetRepositoryItem" + Environment.NewLine;

                        foreach (DataColumn col in result2.GetData(tableIndex).Columns)
                        {
                            if (col.ColumnName.EndsWith("_YN"))
                            {
                                column += string.Format(@"{0}.SetRepositoryItemCheckEdit(""{1}"");", preFix, col.ColumnName) + Environment.NewLine;
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    throw (ex);
                }
                finally
                {
                    if (req != null) { req.Dispose(); req = null; }
                }


                System.Diagnostics.Debug.WriteLine(column);

                System.Diagnostics.Debug.WriteLine("############################### GridColumnToDebugWriteLine END ###############################");
            }
            catch { }

        }

        public static void DEVViewColumnDebugWriteLine(GridEx grid)
        {
            System.Diagnostics.Debug.WriteLine("############################### DEVViewColumnDebugWriteLine START ###############################");
            System.Diagnostics.Debug.WriteLine(DateTime.Now.ToString());
            System.Diagnostics.Debug.WriteLine("################################################################################################");

            string clear = string.Empty;
            string clear2 = string.Empty;

            for (int i = 0; i < grid.MainView.Columns.Count; i++)
            {
                clear += string.Format("\"{0}\"{1}", grid.MainView.Columns[i].FieldName, i == grid.MainView.Columns.Count - 1 ? "" : ",") + Environment.NewLine;
                clear2 += string.Format(grid.MainView.Columns[i].FieldName) + Environment.NewLine;
            }

            System.Diagnostics.Debug.WriteLine(clear);
            System.Diagnostics.Debug.WriteLine(Environment.NewLine);
            System.Diagnostics.Debug.WriteLine(clear2);

            System.Diagnostics.Debug.WriteLine("############################### DEVViewColumnDebugWriteLine END ###############################");

        }

        public static void DEVDataTableColumnDebugWriteLine(DataTable dt, bool isFirstRowValue = true)
        {
            System.Diagnostics.Debug.WriteLine("############################### DEVDataTableColumnDebugWriteLine START ###############################");
            System.Diagnostics.Debug.WriteLine(DateTime.Now.ToString());
            System.Diagnostics.Debug.WriteLine("################################################################################################");

            string clear = string.Empty;
            string clear2 = string.Empty;

            if (isFirstRowValue)
            {
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        clear += string.Format("\"{0}\"{1}\t{2}", dt.Columns[i].ColumnName, i == dt.Columns.Count - 1 ? "" : ",", dt.Rows[0][dt.Columns[i].ColumnName].ToString()) + Environment.NewLine;
                        clear2 += string.Format("{0}\t{1}\t{2}", dt.Columns[i].ColumnName, dt.Columns[i].DataType, dt.Rows[0][dt.Columns[i].ColumnName].ToString()) + Environment.NewLine;
                    }
                }
                else
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        clear += string.Format("\"{0}\"{1}", dt.Columns[i].ColumnName, i == dt.Columns.Count - 1 ? "" : ",") + Environment.NewLine;
                        clear2 += string.Format("{0}\t{1}", dt.Columns[i].ColumnName, dt.Columns[i].DataType) + Environment.NewLine;
                    }
                }
            }
            else
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    clear += string.Format("\"{0}\"{1}", dt.Columns[i].ColumnName, i == dt.Columns.Count - 1 ? "" : ",") + Environment.NewLine;
                    clear2 += string.Format("{0}\t{1}", dt.Columns[i].ColumnName, dt.Columns[i].DataType) + Environment.NewLine;
                }
            }


            System.Diagnostics.Debug.WriteLine(clear);
            System.Diagnostics.Debug.WriteLine(Environment.NewLine);
            System.Diagnostics.Debug.WriteLine(clear2);

            System.Diagnostics.Debug.WriteLine("############################### DEVDataTableColumnDebugWriteLine END ###############################");

        }

        /// <summary>
        /// GridEx 의 fileName SUM 값을 가져 옵니다.
        /// </summary>
        /// <param name="grid">GridEx</param>
        /// <param name="fileName">필드명</param>
        /// <returns>Sum decimal</returns>
        public static decimal GetSumField(this GridEx grid, string fileName)
        {
            decimal re = 0;

            DataTable dt = (grid.MainView.DataSource as DataView).ToTable();

            List<KeyValuePair<string, Type>> custGrdInfoConvertColumn = new List<KeyValuePair<string, Type>>();
            custGrdInfoConvertColumn.Add(new KeyValuePair<string, Type>(fileName, typeof(decimal)));
            dt = dt.GetDataTableColumnConvert(custGrdInfoConvertColumn);
            if (dt != null)
            {
                re = Convert.ToDecimal(dt.Compute("SUM(" + fileName + ")", fileName + " IS NOT NULL"));
            }

            return re;
        }

        public static DataTable GetDicToTable(Dictionary<string, object> input)
        {
            DataTable dt = new DataTable();

            foreach (KeyValuePair<string, object> kv in input)
            {
                dt.Columns.Add(kv.Key, typeof(object));
            }

            DataRow newRow = dt.NewRow();

            foreach (KeyValuePair<string, object> kv in input)
            {
                newRow[kv.Key] = kv.Value;
            }

            dt.Rows.Add(newRow);
            return dt;
        }

        public static List<string> GetDataErrorMessage(this DataStore<DataTable> data, int? tableIndex = null, bool allRowMessage = false)
        {
            List<string> errorMessages = new List<string>();

            if (data != null)
            {
                if (tableIndex == null)
                {
                    foreach (KeyValuePair<string, DataTable> kv in data)
                    {
                        if (kv.Value != null && kv.Value.Rows.Count > 0 && kv.Value.Columns.Contains("ERR_NO") && kv.Value.Columns.Contains("ERR_MSG"))
                        {
                            if (allRowMessage == true)
                            {
                                foreach (DataRow row in kv.Value.Rows)
                                {
                                    if (Convert.ToInt32(row["ERR_NO"]) != 0)
                                    {
                                        errorMessages.Add(row["ERR_MSG"].ToString());
                                    }
                                }
                            }
                            else
                            {
                                if (kv.Value.Columns.Contains("ERR_NO"))
                                {
                                    errorMessages.Add(kv.Value.Rows[0]["ERR_MSG"].ToString());
                                }
                                else
                                {
                                    errorMessages.Add(kv.Value.Rows[0]["ERR_NO"].ToString());
                                }
                            }
                        }
                        else if (kv.Value != null && kv.Value.Rows.Count > 0 && (kv.Value.Columns.Contains("ERROR_NUMBER") || kv.Value.Columns.Contains("ERROR_CODE")) && kv.Value.Columns.Contains("ERROR_MESSAGE"))
                        {
                            if (allRowMessage == true)
                            {
                                foreach (DataRow row in kv.Value.Rows)
                                {
                                    if (kv.Value.Columns.Contains("ERROR_NUMBER"))
                                    {
                                        if (Convert.ToInt32(row["ERROR_NUMBER"]) != 0)
                                        {
                                            errorMessages.Add(row["ERROR_MESSAGE"].ToString());
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(row["ERROR_CODE"]) != 0)
                                        {
                                            errorMessages.Add(row["ERROR_MESSAGE"].ToString());
                                        }
                                    }

                                }
                            }
                            else
                            {
                                if (kv.Value.Columns.Contains("ERROR_NUMBER"))
                                {
                                    errorMessages.Add(kv.Value.Rows[0]["ERROR_MESSAGE"].ToString());
                                }
                                else
                                {
                                    errorMessages.Add(kv.Value.Rows[0]["ERROR_CODE"].ToString());
                                }
                            }

                        }
                    }
                }
                else
                {
                    int tIndex = (int)tableIndex;

                    DataTable dt = data[data.ElementAt(tIndex).Key];
                    if (dt.Columns.Contains("ERR_NO") && dt.Columns.Contains("ERR_MSG"))
                    {
                        if (allRowMessage)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                if (dt.Columns.Contains("ERR_NO"))
                                {
                                    if (Convert.ToInt32(row["ERR_NO"]) != 0)
                                    {
                                        errorMessages.Add(row["ERR_MSG"].ToString());
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (dt.Columns.Contains("ERR_NO"))
                            {
                                if (Convert.ToInt32(dt.Rows[0]["ERR_NO"]) != 0)
                                {
                                    errorMessages.Add(dt.Rows[0]["ERR_MSG"].ToString());
                                }
                            }
                        }
                    }
                    else if ((dt.Columns.Contains("ERROR_NUMBER") || dt.Columns.Contains("ERROR_CODE")) && dt.Columns.Contains("ERROR_MESSAGE"))
                    {
                        if (allRowMessage)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                if (dt.Columns.Contains("ERROR_NUMBER"))
                                {
                                    if (Convert.ToInt32(row["ERROR_NUMBER"]) != 0)
                                    {
                                        errorMessages.Add(row["ERROR_MESSAGE"].ToString());
                                    }
                                }
                                else
                                {
                                    if (Convert.ToInt32(row["ERROR_CODE"]) != 0)
                                    {
                                        errorMessages.Add(row["ERROR_MESSAGE"].ToString());
                                    }
                                }

                            }
                        }
                        else
                        {
                            if (dt.Columns.Contains("ERROR_NUMBER"))
                            {
                                if (Convert.ToInt32(dt.Rows[0]["ERROR_NUMBER"]) != 0)
                                {
                                    errorMessages.Add(dt.Rows[0]["ERROR_MESSAGE"].ToString());
                                }
                            }
                            else
                            {
                                if (Convert.ToInt32(dt.Rows[0]["ERROR_CODE"]) != 0)
                                {
                                    errorMessages.Add(dt.Rows[0]["ERROR_MESSAGE"].ToString());
                                }
                            }

                        }

                    }
                }
            }

#if DEBUG

            if (data != null)
            {
                foreach (var kv in data)
                {
                    DataTable dt = kv.Value;

                    if ((dt.Columns.Contains("ERROR_NUMBER") || dt.Columns.Contains("ERROR_CODE")) && dt.Columns.Contains("ERROR_POSITION"))
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (dt.Columns.Contains("ERROR_NUMBER"))
                            {
                                if (Convert.ToInt32(row["ERROR_NUMBER"]) != 0)
                                {
                                    errorMessages.Add(row["ERROR_POSITION"].ToString());
                                }
                            }
                            else
                            {
                                if (Convert.ToInt32(row["ERROR_CODE"]) != 0)
                                {
                                    errorMessages.Add(row["ERROR_POSITION"].ToString());
                                }
                            }
                        }
                    }
                }
            }
#endif
            return errorMessages;
        }

        public static int GetErrorNumber(this DataResult res)
        {
            if (res.Data == null || res.Data.Count == 0)
                return -1;

            int errNumber = 0;
            foreach (KeyValuePair<string, DataTable> kv in res.Data)
            {
                foreach (DataRow dr in kv.Value.Rows)
                {
                    if (kv.Value.Columns.Contains("ERROR_NUMBER") && Convert.ToInt32(((dr["ERROR_NUMBER"] == DBNull.Value || dr["ERROR_NUMBER"] == null) ? -1 : dr["ERROR_NUMBER"])) != 0)
                        errNumber++;
                    if (kv.Value.Columns.Contains("ERROR_CODE") && Convert.ToInt32(((dr["ERROR_CODE"] == DBNull.Value || dr["ERROR_CODE"] == null) ? -1 : dr["ERROR_CODE"])) != 0)
                        errNumber++;
                    if (kv.Value.Columns.Contains("ERR_NO") && ((dr["ERR_NO"] == DBNull.Value || dr["ERR_NO"] == null) ? "0" : dr["ERR_NO"].ToString()) != "0")
                    {
                        if (kv.Value.Columns.Contains("ERR_NO") && ((dr["ERR_NO"] == DBNull.Value || dr["ERR_NO"] == null) ? "00" : dr["ERR_NO"].ToString()) != "00")
                            errNumber++;
                    }
                }
            }
            return errNumber;
        }

        public static string GetErrorMessage(this DataResult res)
        {
            List<string> list = res.Data.GetDataErrorMessage(null, true);
            if (list == null || list.Count == 0)
            {
                return null;
            }
            else
            {
                string msg = String.Empty;
                foreach (string str in list)
                    msg += (str + Environment.NewLine);
                msg = msg.Replace("커밋할 수 없는 트랜잭션이 일괄 처리 맨 끝에서 검색되었습니다. 트랜잭션이 롤백됩니다.", "");
                return msg;
            }
        }

        public static object GetReturnValue(this DataResult res)
        {
            if (res.Data == null || res.Data.Count == 0)
                return null;

            //object returnValue = null;
            //for (int i = 0; i < res.Data.Count; i++)
            //{
            //	if (res.GetData(i).Columns.Contains("RETURN_VALUE"))
            //		returnValue = res.GetData(i).Rows[0]["RETURN_VALUE"];
            //}
            //return res.GetData(0).Rows[0]["RETURN_VALUE"];

            if (res.GetData(0).Columns.Contains("RTN_KEY"))
            {
                return res.GetData(0).Rows[0]["RTN_KEY"]; // 단일키 조회일경우 RTN_KEY 값으로 재조회
            }
            else
            {
                return res.GetData(0).Rows[0]["RETURN_VALUE"];
            }
        }

        /// <summary>
        /// LayoutControlItem Text를 도메인으로 부터 가져 옵니다.
        /// </summary>
        /// <param name="control">LayoutControlItem</param>
        /// <returns>도메인명</returns>
        public static string GetFieldName(this LayoutControlItem control)
        {
            string itemName = control.Name.Replace("lcItem", "").Replace("lcField", "");
            itemName = StringHandler.UpperToUnderBarByPattern(itemName);
            string itemText = DomainResourceHandler.GetFieldName(itemName);
            return itemText;
        }

        /// <summary>
        /// 지정한 컨트롤에 속하는 모든 컨트롤을 반환합니다.
        /// </summary>
        /// <param name="control">Control</param>
        /// <returns></returns>
        public static IEnumerable<Control> GetAllControls(this Control control, string methodName = null, Dictionary<Type, object> parameter = null, bool isRecursive = false)
        {
            var findControls = default(IEnumerable<Control>);
            if (isRecursive)
            {
                findControls = control.Controls.Cast<Control>().SelectMany(child => child.GetAllControls(methodName, parameter)).Where(con => con.GetType().ToString().ToUpper().Contains("GMINMES.VIEW"));
            }
            else
            {
                findControls = control.Controls.Cast<Control>();
            }

            if (methodName != null)
            {
                findControls.CallMethod(methodName, parameter);
            }

            return new[] { control }.Concat(findControls);
        }

        public static IEnumerable<Control> GetAllControlsv2(this Control control, string methodName = null, Dictionary<Type, object> parameter = null, bool isRecursive = false)
        {
            var findControls = default(IEnumerable<Control>);
            if (isRecursive)
            {
                findControls = control.Controls.Cast<Control>().SelectMany(child => child.GetAllControlsv2(methodName, parameter));
            }
            else
            {
                findControls = control.Controls.Cast<Control>();
            }

            if (methodName != null)
            {
                findControls.CallMethod(methodName, parameter);
            }

            return new[] { control }.Concat(findControls);
        }

        public static void CallMethod(this IEnumerable<Control> control, string methodName = null, Dictionary<Type, object> parameter = null)
        {
            if (control != null && methodName != null)
            {
                foreach (Control con in control)
                {
                    if (con != null)
                    {
                        if (parameter == null)
                        {
                            var namedMethod = con.GetType().GetMethods().Where(method => method.Name == methodName && method.GetParameters().All(para => para.Attributes == (System.Reflection.ParameterAttributes.Optional | System.Reflection.ParameterAttributes.HasDefault)));

                            if (namedMethod.Count() > 0)
                            {
                                namedMethod.First().Invoke(con, namedMethod.First().GetParameters().Select(p => p.DefaultValue).ToArray());
                            }
                        }
                        else
                        {
                            if (con.GetType().GetMethod(methodName, parameter.Select(kv => kv.Key).ToArray()) != null)
                            {
                                con.GetType().GetMethod(methodName, parameter.Select(kv => kv.Key).ToArray()).Invoke(con, parameter.Select(kv => kv.Value).ToArray());
                            }
                        }
                    }
                }
            }
        }

        public static Dictionary<Control, object> Getfield(this IEnumerable<Control> control, string fieleName = null)
        {
            Dictionary<Control, object> controlFieldInfo = new Dictionary<Control, object>();
            if (control != null && fieleName != null)
            {
                foreach (Control con in control)
                {
                    if (con != null)
                    {
                        System.Reflection.FieldInfo fieldInfo = con.GetType().GetField(fieleName);

                        if (fieldInfo != null)
                        {
                            object obj = fieldInfo.GetValue(con);
                            controlFieldInfo.Add(con, obj);
                        }
                    }

                }
            }

            return controlFieldInfo;
        }

        #region GridView
        #region AddColumn
        public static GridColumn AddColumn(this GridView view, string fieldName, string caption, HorzAlignment align, int width, FormatType formatType, string formatString, bool visible, bool readOnly, bool summary, SummaryItemType summaryType, bool group)
        {
            try
            {
                //------------------------------------------------------------------
                // 캡션값이 없다면 리소스에서 해당 필드명에 해당되는 캡션값을 읽어온다.
                //------------------------------------------------------------------
                if (String.IsNullOrEmpty(caption))
                    caption = DomainResourceHandler.GetFieldName(fieldName.ToUpper()).Trim().Replace(" ", "");
                //caption = ResourceHandler.GetColumnCaption(fieldName).Trim().Replace(" ","");

                //------------------------------------------------------------------
                // 그리드 컬럼 생성
                //------------------------------------------------------------------
                GridColumn col = view.Columns.Add();

                col.Name = "COL_" + fieldName.ToUpper();
                col.AppearanceCell.Options.UseTextOptions = true;
                col.AppearanceCell.TextOptions.HAlignment = align;
                col.OptionsColumn.AllowMerge = DefaultBoolean.False;
                col.Caption = caption;
                col.CustomizationCaption = caption;
                col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
                col.FieldName = fieldName;

                //------------------------------------------------------------------
                // Display Format 설정
                //------------------------------------------------------------------
                col.DisplayFormat.FormatType = formatType;
                col.GroupFormat.FormatType = formatType;
                if (!String.IsNullOrEmpty(formatString))
                {
                    col.DisplayFormat.FormatString = formatString;
                    col.GroupFormat.FormatString = formatString;
                }
                else
                {
                    //Display Format을 설정하지 않았다면 자동으로 설정한다.
                    //필드명 규칙에 따라 생성한다.
                    if (fieldName.EndsWith("_DTM"))
                    {
                        col.DisplayFormat.FormatType = FormatType.DateTime;
                        col.DisplayFormat.FormatString = "yyyy.MM.dd HH:mm";
                        col.GroupFormat.FormatType = FormatType.DateTime;
                        col.GroupFormat.FormatString = "yyyy.MM.dd HH:mm";
                        col.UnboundType = UnboundColumnType.DateTime;
                    }
                    else if (fieldName.EndsWith("_DATE"))
                    {
                        col.DisplayFormat.FormatType = FormatType.DateTime;
                        col.DisplayFormat.FormatString = "yyyy.MM.dd";
                        col.GroupFormat.FormatType = FormatType.DateTime;
                        col.GroupFormat.FormatString = "yyyy.MM.dd";
                        col.UnboundType = UnboundColumnType.DateTime;
                    }
                    else if (fieldName.EndsWith("_AMT"))
                    {
                        col.DisplayFormat.FormatType = FormatType.Numeric;
                        col.DisplayFormat.FormatString = "#,##0";
                        col.GroupFormat.FormatType = FormatType.DateTime;
                        col.GroupFormat.FormatString = "#,##0";
                    }
                    else if (fieldName.EndsWith("_CNT"))
                    {
                        col.DisplayFormat.FormatType = FormatType.Numeric;
                        col.DisplayFormat.FormatString = "#,##0";
                        col.GroupFormat.FormatType = FormatType.DateTime;
                        col.GroupFormat.FormatString = "#,##0";
                    }
                }
                if (summary)
                {
                    col.SummaryItem.SummaryType = summaryType;
                    col.SummaryItem.FieldName = fieldName;
                    if (!String.IsNullOrEmpty(formatString))
                    {
                        col.SummaryItem.DisplayFormat = String.Format("{{0:{0}}}", formatString);
                    }

                    if (view.OptionsView.ShowGroupPanel && group)
                    {
                        GridGroupSummaryItem item = new GridGroupSummaryItem()
                        {
                            FieldName = fieldName,
                            ShowInGroupColumnFooter = col,
                            ShowInGroupColumnFooterName = fieldName,
                            SummaryType = summaryType
                        };
                        if (!String.IsNullOrEmpty(formatString))
                            item.DisplayFormat = String.Format("{{0:{0}}}", formatString);

                        view.GroupSummary.Add(item);
                        col.OptionsColumn.AllowGroup = DefaultBoolean.True;
                    }
                }
                if (view.OptionsBehavior.ReadOnly || view.OptionsBehavior.Editable == false || readOnly)
                {
                    col.OptionsColumn.ReadOnly = true;
                    col.OptionsColumn.AllowEdit = false;
                    col.OptionsColumn.AllowFocus = false;
                }
                else
                {
                    col.OptionsColumn.ReadOnly = false;
                    col.OptionsColumn.AllowEdit = true;
                    col.OptionsColumn.AllowFocus = true;
                }
                if (width > 0)
                {
                    col.OptionsColumn.AllowSize = false;
                    col.Width = width;
                }
                col.Visible = visible;
                if (visible)
                    col.VisibleIndex = view.Columns.Count;

                return col;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public static GridColumn AddColumn(this GridView view, string fieldName)
        {
            return AddColumn(view, fieldName, null, HorzAlignment.Near, 0, FormatType.None, null, true, true, false, SummaryItemType.None, false);
        }
        public static GridColumn AddColumn(this GridView view, string fieldName, bool visible)
        {
            return AddColumn(view, fieldName, null, HorzAlignment.Near, 0, FormatType.None, null, visible, true, false, SummaryItemType.None, false);
        }
        public static GridColumn AddColumn(this GridView view, string fieldName, string caption)
        {
            return AddColumn(view, fieldName, caption, HorzAlignment.Near, 0, FormatType.None, null, true, true, false, SummaryItemType.None, false);
        }
        public static GridColumn AddColumn(this GridView view, string fieldName, HorzAlignment align)
        {
            return AddColumn(view, fieldName, null, align, 0, FormatType.None, null, true, true, false, SummaryItemType.None, false);
        }
        public static GridColumn AddColumn(this GridView view, string fieldName, HorzAlignment align, FormatType formatType, string formatString)
        {
            return AddColumn(view, fieldName, null, align, 0, formatType, formatString, true, true, false, SummaryItemType.None, false);
        }
        public static GridColumn AddColumn(this GridView view, string fieldName, string caption, bool visible)
        {
            return AddColumn(view, fieldName, caption, HorzAlignment.Near, 0, FormatType.None, null, visible, true, false, SummaryItemType.None, false);
        }
        public static GridColumn AddColumn(this GridView view, string fieldName, string caption, HorzAlignment align)
        {
            return AddColumn(view, fieldName, caption, align, 0, FormatType.None, null, true, true, false, SummaryItemType.None, false);
        }
        public static GridColumn AddColumn(this GridView view, string fieldName, string caption, HorzAlignment align, FormatType formatType, string formatString)
        {
            return AddColumn(view, fieldName, caption, align, 0, formatType, formatString, true, true, false, SummaryItemType.None, false);
        }
        public static GridColumn AddColumn(this GridView view, string fieldName, string caption, HorzAlignment align, FormatType formatType, string formatString, bool readOnly, bool summary, SummaryItemType summaryType)
        {
            return AddColumn(view, fieldName, caption, align, 0, formatType, formatString, true, readOnly, summary, summaryType, false);
        }
        public static GridColumn AddColumn(this GridView view, string fieldName, string caption, HorzAlignment align, FormatType formatType, string formatString, bool readOnly, bool summary, SummaryItemType summaryType, bool group)
        {
            return AddColumn(view, fieldName, caption, align, 0, formatType, formatString, true, readOnly, summary, summaryType, group);
        }
        #endregion

        public static void Init(this GridView view)
        {
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsView.EnableAppearanceOddRow = true;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowDetailButtons = false;

            view.OptionsSelection.EnableAppearanceFocusedRow = true;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
            view.OptionsSelection.MultiSelect = true;
            view.OptionsSelection.MultiSelectMode = GridMultiSelectMode.RowSelect;
            view.OptionsView.ColumnAutoWidth = false;
            view.OptionsView.ShowFooter = false;
            view.OptionsBehavior.ReadOnly = true;
            view.OptionsBehavior.Editable = false;
        }

        public static void SetMasterDetailOptionView(this GridView view)
        {
            view.OptionsDetail.SmartDetailExpand = true;
            view.OptionsDetail.AllowExpandEmptyDetails = false;
            view.OptionsDetail.EnableMasterViewMode = true;
            view.OptionsDetail.DetailMode = DetailMode.Embedded;
            view.OptionsDetail.ShowEmbeddedDetailIndent = DefaultBoolean.False;



            //view.OptionsDetail.SmartDetailExpand = true;
            //view.OptionsDetail.AllowExpandEmptyDetails = true;
            //view.OptionsDetail.AllowOnlyOneMasterRowExpanded = false;
            ////view.OptionsDetail.AutoZoomDetail = true;
            ////view.OptionsDetail.DetailMode = DetailMode.Embedded;
            //view.OptionsDetail.EnableDetailToolTip = true;
            ////view.OptionsDetail.ShowEmbeddedDetailIndent = DevExpress.Utils.DefaultBoolean.True;
            //view.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.AlwaysEnabled;
            //view.OptionsDetail.SmartDetailHeight = true;
            //view.OptionsDetail.ShowDetailTabs = true;
            //view.OptionsDetail.EnableMasterViewMode = true;

            //view.OptionsView.ShowDetailButtons = true;
            //view.OptionsView.AnimationType = DevExpress.XtraGrid.Views.Base.GridAnimationType.AnimateAllContent;
            //view.OptionsView.AutoCalcPreviewLineCount = true;
            ////view.OptionsView.ColumnAutoWidth = true;
            //view.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            //view.OptionsView.RowAutoHeight = true;
            ////view.OptionsView.ShowAutoFilterRow = false;
            //view.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
            //view.OptionsView.ShowChildrenInGroupPanel = true;
            ////view.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways;
            ////view.OptionsView.ShowFooter = true;
            ////view.OptionsView.ShowGroupPanel = true;
            ////view.OptionsView.ShowGroupPanelColumnsAsSingleRow = true;
            //view.OptionsView.ShowGroupedColumns = true;
            //view.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.True;
            //view.OptionsView.ShowViewCaption = false;
            //view.OptionsView.ShowPreview = true;
            //view.OptionsView.WaitAnimationOptions = WaitAnimationOptions.Indicator;

            //view.DetailVerticalIndent = 0;
        }

        public static void Init(this RepositoryItemLookUpEdit lookup, string valueMember, string displayMember, DataTable dt, string nullText = "")
        {
            try
            {
                lookup.ValueMember = valueMember;
                lookup.DisplayMember = displayMember;
                lookup.Columns.Add(new LookUpColumnInfo(displayMember));
                lookup.NullText = nullText;
                lookup.ShowHeader = false;
                lookup.DataSource = dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void SetColumnEditable(this GridView view, string fieldName, bool editable)
        {
            view.Columns[fieldName].OptionsColumn.ReadOnly = !editable;
            view.Columns[fieldName].OptionsColumn.AllowEdit = editable;
            view.Columns[fieldName].OptionsColumn.AllowFocus = editable;
        }

        public static void SetEditable(this GridView view, bool editable)
        {
            view.OptionsBehavior.Editable = editable;
            view.OptionsBehavior.ReadOnly = !editable;
        }

        public static void SetEditable(this GridView view, bool isEdit, params string[] columns)
        {
            if (columns != null && columns.Length > 0)
            {
                foreach (string col in columns)
                {
                    if (!String.IsNullOrEmpty(col))
                    {
                        view.SetColumnEditable(col, isEdit);

                        if (view.Columns[col].RealColumnEdit.GetType() == typeof(RepositoryItemLookUpEdit))
                        {
                            (view.Columns[col].RealColumnEdit as RepositoryItemLookUpEdit).Buttons.Clear();
                        }
                        else if (view.Columns[col].RealColumnEdit.GetType() == typeof(RepositoryItemSpinEdit))
                        {
                            (view.Columns[col].RealColumnEdit as RepositoryItemSpinEdit).Buttons.Clear();
                        }
                    }
                }
            }

            view.SetEditStyle();
        }

        private static void SetEditStyle(this GridView view)
        {
            bool bEditable = false;
            foreach (GridColumn col in view.Columns)
            {
                if (col.OptionsColumn.AllowEdit == true)
                {
                    bEditable = true;
                    break;
                }
            }
            view.OptionsSelection.EnableAppearanceFocusedCell = bEditable;
            view.Appearance.FocusedCell.BorderColor = Color.Red;
            view.Appearance.FocusedCell.BackColor = Color.Yellow;
            view.Appearance.FocusedCell.ForeColor = Color.Black;
            view.Appearance.FocusedCell.Options.UseBorderColor = bEditable;
            view.Appearance.FocusedCell.Options.UseBackColor = bEditable;
            view.FocusRectStyle = (bEditable) ? DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus : DrawFocusRectStyle.RowFocus;
        }

        public static void SetWidth(this GridView view, string fieldName, int width)
        {
            view.Columns[fieldName].Width = width;
            view.Columns[fieldName].OptionsColumn.FixedWidth = true;
        }

        #region RepositoryItem
        public static void SetRepositoryItem(this GridView view, string fieldName, RepositoryItem item)
        {
            view.GridControl.RepositoryItems.Add(item);
            view.Columns[fieldName].ColumnEdit = item;
            view.Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }

        public static void SetRespositoryItemTextEdit(this GridView view, string fieldName)
        {
            RepositoryItemTextEdit text = new RepositoryItemTextEdit();
            SetRepositoryItem(view, fieldName, text);
        }

        public static void SetRepositoryItemSpinEdit(this GridView view, string fieldName, int precision, int? bestFitWidth = null)
        {
            RepositoryItemSpinEdit spin = new RepositoryItemSpinEdit()
            {
                EditMask = (precision == 0) ? "D" : String.Format("F{0}", precision)
            };
            spin.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
            spin.DisplayFormat.FormatType = FormatType.Numeric;
            spin.DisplayFormat.FormatString = (precision == 0) ? "D" : String.Format("F{0}", precision);
            spin.EditFormat.FormatType = FormatType.Numeric;
            spin.EditFormat.FormatString = (precision == 0) ? "D" : String.Format("F{0}", precision);
            spin.Mask.UseMaskAsDisplayFormat = true;
            spin.AllowFocused = true;
            if (bestFitWidth != null)
                spin.BestFitWidth = (int)bestFitWidth;
            spin.EditValueChanged += delegate (object sender, EventArgs e)
            {
                view.PostEditor();
            };
            SetRepositoryItem(view, fieldName, spin);
        }

        public static void SetRepositoryItemSpinEdit(this GridView view, string fieldName, string formatString, int? bestFitWidth = null, bool isButtonHidden = false)
        {
            RepositoryItemSpinEdit spin = new RepositoryItemSpinEdit()
            {
                EditMask = formatString
            };

            if (isButtonHidden)
            {
                spin.Buttons.Clear();
            }
            spin.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
            spin.DisplayFormat.FormatType = FormatType.Numeric;
            spin.DisplayFormat.FormatString = formatString;
            spin.EditFormat.FormatType = FormatType.Numeric;
            spin.EditFormat.FormatString = formatString;
            spin.Mask.UseMaskAsDisplayFormat = true;
            spin.AllowFocused = true;
            if (bestFitWidth != null)
                spin.BestFitWidth = (int)bestFitWidth;
            spin.EditValueChanged += delegate (object sender, EventArgs e)
            {
                view.PostEditor();
            };
            SetRepositoryItem(view, fieldName, spin);
        }

        public static void SetRepositoryItemDateEdit(this GridView view, string fieldName, string formatString, int? bestFitWidth = 110)
        {
            RepositoryItemDateEdit date = new RepositoryItemDateEdit();
            date.DisplayFormat.FormatType = FormatType.DateTime;
            date.DisplayFormat.FormatString = formatString;
            date.EditFormat.FormatString = formatString;
            date.EditFormat.FormatType = FormatType.DateTime;
            date.EditMask = formatString;
            date.Mask.UseMaskAsDisplayFormat = true;
            if (bestFitWidth != null)
                date.BestFitWidth = (int)bestFitWidth;
            SetRepositoryItem(view, fieldName, date);
        }

        public static void SetRepositoryItemLookUpEdit(this GridView view, string fieldName, string valueMember, string displayMember)
        {
            RepositoryItemLookUpEdit lookup = new RepositoryItemLookUpEdit()
            {
                ValueMember = valueMember,
                DisplayMember = displayMember
            };
            lookup.Columns.Add(new LookUpColumnInfo(displayMember));
            lookup.EditValueChanged += delegate (object sender, EventArgs e)
            {
                view.PostEditor();
            };
            view.Columns[fieldName].ColumnEdit = lookup;
            view.Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }
        public static void SetRepositoryItemLookUpEdit(this GridView view, string fieldName, string valueMember, string displayMember, CodeHelpTypeEnum codeHelpTypeEnum, List<object> param, string nullText = "")
        {
            try
            {
                RepositoryItemLookUpEdit lookup = new RepositoryItemLookUpEdit()
                {
                    ValueMember = valueMember,
                    DisplayMember = displayMember
                };
                lookup.Columns.Add(new LookUpColumnInfo(displayMember));
                lookup.NullText = nullText;
                lookup.ShowHeader = false;
                lookup.EditValueChanged += delegate (object sender, EventArgs e)
                {
                    view.PostEditor();
                };
                view.Columns[fieldName].ColumnEdit = lookup;
                view.Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
                lookup.DataSource = CodeHelp.FindList(codeHelpTypeEnum, param);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public static void SetRepositoryItemLookUpEdit(this GridView view, string fieldName, string valueMember, string displayMember, LookUpColumnInfo[] columns)
        {
            RepositoryItemLookUpEdit lookup = new RepositoryItemLookUpEdit()
            {
                ValueMember = valueMember,
                DisplayMember = displayMember
            };
            lookup.Columns.AddRange(columns);
            lookup.EditValueChanged += delegate (object sender, EventArgs e)
            {
                view.PostEditor();
            };
            view.Columns[fieldName].ColumnEdit = lookup;
            view.Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }

        public static void SetRepositoryItemCheckEdit(this GridView view, string fieldName)
        {
            RepositoryItemCheckEdit check = new RepositoryItemCheckEdit() { ValueChecked = "Y", ValueUnchecked = "N" };
            SetRepositoryItem(view, fieldName, check);
        }
        #endregion

        #endregion


        public static GridDataRowInfo GetRowInfo(this GridView view, int rowHandle)
        {
            GridViewInfo viewInfo = view.GetViewInfo() as GridViewInfo;
            GridDataRowInfo rowInfo = viewInfo.RowsInfo.FindRow(rowHandle) as GridDataRowInfo;
            return rowInfo;
        }

        public static void SetEnable(this GridCellInfo cell, bool bEnable = false)
        {
            if (cell != null)
            {
                if (cell.Editor != null)
                {
                    cell.Editor.ReadOnly = !bEnable;
                    cell.Editor.AllowFocused = bEnable;

                }
            }
        }

        public static void SetEnable(this RepositoryItem edit, bool bEnable = false)
        {
            if (edit != null)
            {
                edit.ReadOnly = !bEnable;
                edit.AllowFocused = bEnable;
            }
        }


        public static RepositoryItem GetRepositoryItem(this GridEx grid, Type repositoryType, bool readOnly = true)
        {
            if (grid.MainView.GridControl.RepositoryItems.Cast<RepositoryItem>().Where(item => item.GetType() == repositoryType && item.ReadOnly == readOnly).Any())
            {
                return grid.MainView.GridControl.RepositoryItems.Cast<RepositoryItem>().Where(item => item.GetType() == repositoryType && item.ReadOnly == readOnly).First();
            }
            else
            {
                return new RepositoryItem();
            }

        }

        public static void SetFormat(this GridColumn col, HorzAlignment align, FormatType formatType, string formatString)
        {
            col.AppearanceCell.TextOptions.HAlignment = align;

            if (!String.IsNullOrEmpty(formatString))
            {
                col.DisplayFormat.FormatString = formatString;
                col.GroupFormat.FormatString = formatString;

                if (formatType == FormatType.Custom)
                {
                    RepositoryItemTextEdit editor = new RepositoryItemTextEdit();

                    editor.DisplayFormat.FormatType = FormatType.Custom;
                    editor.DisplayFormat.FormatString = formatString;
                    editor.EditFormat.FormatType = FormatType.Custom;
                    editor.EditFormat.FormatString = formatString;
                    editor.Mask.UseMaskAsDisplayFormat = true;
                    editor.Mask.EditMask = formatString;
                    editor.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Simple;
                    editor.Mask.SaveLiteral = false;
                    editor.Mask.ShowPlaceHolders = false;
                    editor.Mask.PlaceHolder = ' ';
                    col.ColumnEdit = editor;

                }
                if (formatType == FormatType.Numeric)
                {
                    RepositoryItemSpinEdit editor = new RepositoryItemSpinEdit();

                    editor.DisplayFormat.FormatType = FormatType.Numeric;
                    editor.DisplayFormat.FormatString = formatString;
                    editor.EditFormat.FormatType = FormatType.Custom;
                    editor.EditFormat.FormatString = formatString;
                    editor.Mask.UseMaskAsDisplayFormat = true;
                    editor.Mask.EditMask = formatString;
                    col.ColumnEdit = editor;
                }
            }

        }

        /// <summary>
        /// 웹서버 파일 업로드
        /// </summary>
        /// <param name="fileName">변경된 파일명(DB에 저장)</param>
        /// <param name="sendValue">기타 전송할 값</param>
        /// <returns>서버메세지(성공시:SUCCESS)</returns>
        public static string FileUploadToWebServer(string fileName, string formText, ref string newFileName, Dictionary<string, string> sendValue = null)
        {
            //var stackTrace = new StackTrace();
            //var methodBase = stackTrace.GetFrame(1).GetMethod();
            //var classType = methodBase.ReflectedType;
            //var namespaceName = classType.Namespace;
            //var className = classType.Name;

            WebClient wc = new WebClient();
            string newSaveFileName = String.Format("{0}_{1}_{2:yyyy-MM-dd HHmmss}", GlobalVar.EmpNo, Guid.NewGuid(), DateTime.Now) + Path.GetExtension(fileName);

            if (sendValue == null)
            {
                sendValue = new Dictionary<string, string>();
            }

            if (sendValue.ContainsKey("NEW_FILE_NAME"))
                sendValue["NEW_FILE_NAME"] = newSaveFileName;
            else
                sendValue.Add("NEW_FILE_NAME", newSaveFileName);

            if (sendValue.ContainsKey("REG_EMP_NO"))
                sendValue["REG_EMP_NO"] = GlobalVar.EmpNo;
            else
                sendValue.Add("REG_EMP_NO", GlobalVar.EmpNo);

            //if (sendValue.ContainsKey("NAMESPACE"))
            //	sendValue["NAMESPACE"] = namespaceName;
            //else
            //	sendValue.Add("NAMESPACE", namespaceName);

            //if (sendValue.ContainsKey("CLASSNAME"))
            //	sendValue["CLASSNAME"] = className;
            //else
            //	sendValue.Add("CLASSNAME", className);

            string yyyy = DateTime.Now.ToString("yyyy");

            string middlePath = yyyy + "\\" + formText
                .Replace(@"\", "")
                .Replace(@"/", "")
                .Replace(@":", "")
                .Replace(@"*", "")
                .Replace(@"?", "")
                .Replace("\"", "")
                .Replace(@"<", "")
                .Replace(@">", "")
                .Replace(@"|", "")
                .Replace(" Edit", "")
                ;

            if (sendValue.ContainsKey("MIDDLE_PATH"))
                sendValue["MIDDLE_PATH"] = middlePath;
            else
                sendValue.Add("MIDDLE_PATH", middlePath);

            foreach (var item in sendValue)
            {
                wc.QueryString.Add(item.Key, item.Value);
            }

            byte[] returnbyte = wc.UploadFile(GlobalVar.WebServerUrl + "/Etc/UploadFile.ashx", fileName);
            string returnString = Encoding.UTF8.GetString(returnbyte);

            if (returnString == "SUCCESS")
            {
                newFileName = "/Files/" + middlePath + "/" + newSaveFileName; ;
            }
            return returnString;
        }

        /// <summary>
        /// 웹서버 파일 삭제
        /// </summary>
        /// <param name="fileName">변경된(DB에 저장된, 서버에 저장되어 있는) 파일명</param>
        /// <param name="sendValue">기타 전송할 값</param>
        /// <returns>서버메세지(성공시:SUCCESS)</returns>
        public static string FileDeleteToWebServer(string fileName, string middlePath, Dictionary<string, string> sendValue = null)
        {
            //var stackTrace = new StackTrace();
            //var methodBase = stackTrace.GetFrame(1).GetMethod();
            //var classType = methodBase.ReflectedType;
            //var namespaceName = classType.Namespace;
            //var className = classType.Name;
            string postData = string.Empty;

            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(GlobalVar.WebServerUrl + "/Etc/DeleteFile.ashx");

            if (sendValue == null)
            {
                sendValue = new Dictionary<string, string>();
            }

            if (sendValue.ContainsKey("DELETE_FILE_NAME"))
                sendValue["DELETE_FILE_NAME"] = fileName;
            else
                sendValue.Add("DELETE_FILE_NAME", fileName);

            if (sendValue.ContainsKey("REG_EMP_NO"))
                sendValue["REG_EMP_NO"] = GlobalVar.EmpNo;
            else
                sendValue.Add("REG_EMP_NO", GlobalVar.EmpNo);

            //if (sendValue.ContainsKey("NAMESPACE"))
            //	sendValue["NAMESPACE"] = namespaceName;
            //else
            //	sendValue.Add("NAMESPACE", namespaceName);

            //if (sendValue.ContainsKey("CLASSNAME"))
            //	sendValue["CLASSNAME"] = className;
            //else
            //	sendValue.Add("CLASSNAME", className);

            if (sendValue.ContainsKey("MIDDLE_PATH"))
                sendValue["MIDDLE_PATH"] = middlePath;
            else
                sendValue.Add("MIDDLE_PATH", middlePath);

            foreach (string key in sendValue.Keys)
            {
                postData += HttpUtility.UrlEncode(key) + "="
                      + HttpUtility.UrlEncode(sendValue[key]) + "&";
            }

            request.Method = "POST";

            byte[] data = Encoding.UTF8.GetBytes(postData);

            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = data.Length;

            Stream requestStream = request.GetRequestStream();
            requestStream.Write(data, 0, data.Length);
            requestStream.Close();

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            Stream responseStream = response.GetResponseStream();

            StreamReader myStreamReader = new StreamReader(responseStream, Encoding.UTF8);

            string pageContent = myStreamReader.ReadToEnd();

            myStreamReader.Close();
            responseStream.Close();

            response.Close();

            return pageContent;
        }

        public static void FileDownloadFromWebServer(string webFilePath, string orgFileName)
        {
            using (SaveFileDialog savefile = new SaveFileDialog())
            {
                savefile.FileName = orgFileName;
                if (savefile.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        WebClient wc = new WebClient();
                        wc.DownloadFile(new Uri(GlobalVar.WebServerUrl + webFilePath.Replace("\\", "/")), savefile.FileName);
                        if (MsgBox.Show(MessageResource.파일을실행하겠습니까, "Confirm", MessageBoxButtons.OKCancel) == DialogResult.OK)
                        {
                            System.Diagnostics.Process.Start(savefile.FileName);
                        }
                    }
                    catch (System.Net.WebException ex)
                    {
                        MsgBox.Show(ex.Message);
                    }
                }
                savefile.Dispose();
            }
        }

        public static DataTable GetGridViewToEmptyDataTable(this GridView view)
        {
            DataTable dt = new DataTable();

            foreach (var col in view.Columns.Cast<GridColumn>().ToList())
            {
                dt.Columns.Add(col.FieldName);
            }

            return dt;
        }

        public static void SetGridValue(this GridEx grid, DataTable dtValue)
        {
            try
            {
                grid.MainView.BeginUpdate();
                int rowHandle = grid.MainView.RowCount;
                foreach (DataRow row in dtValue.Rows)
                {
                    grid.MainView.AddNewRow();
                    grid.MainView.UpdateCurrentRow();
                    foreach (GridColumn col in grid.MainView.Columns)
                    {
                        if (dtValue.Columns.Contains(col.FieldName))
                        {
                            if (col.DisplayFormat.FormatType == FormatType.Numeric)
                            {
                                grid.MainView.SetRowCellValue(rowHandle, col, row[col.FieldName].GetNullToZero());
                            }
                            else
                            {
                                grid.MainView.SetRowCellValue(rowHandle, col, row[col.FieldName].ToString());
                            }
                        }
                    }

                    rowHandle++;
                }

                grid.MainView.EndUpdate();
                grid.BestFitColumns();
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
            }
        }

        public static void ExportToXlsx(this LayoutControlEx lc)
        {
            try
            {
                if (lc == null)
                {
                    MsgBox.Show("엑셀 내보내기할 내용이 없습니다.");
                    return;
                }

                string fileName = lc.ParentForm.Text + "_" + String.Format("{0:yyyyMMdd}", DateTime.Now);

                fileName = fileName
                    .Replace(@"\", "")
                    .Replace(@"/", "")
                    .Replace(@":", "")
                    .Replace(@"*", "")
                    .Replace(@"?", "")
                    .Replace("\"", "")
                    .Replace(@"<", "")
                    .Replace(@">", "")
                    .Replace(@"|", "")
                ;

                using (SaveFileDialog savefile = new SaveFileDialog())
                {
                    savefile.InitialDirectory = @"C:\";
                    savefile.Title = "Save Grid Excel File";
                    savefile.DefaultExt = "xlsx";
                    savefile.Filter = "xlsx files (*.xlsx)|*.xlsx|xls files (*.xls)|*.xls|All files (*.*)|*.*";
                    savefile.FileName = fileName;
                    if (savefile.ShowDialog() != DialogResult.OK)
                        return;
                    fileName = savefile.FileName;
                    savefile.Dispose();
                }

                lc.ExportToXlsx(fileName);

                if (File.Exists(fileName))
                    StartProcess(fileName);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        private static void StartProcess(string path)
        {
            Process process = new Process();
            try
            {
                process.StartInfo.FileName = path;
                process.Start();
                process.WaitForInputIdle();
            }
            catch { }
        }

        public static void ExpandAllRows(this GridView view)
        {
            view.BeginUpdate();
            try
            {
                int dataRowCount = view.DataRowCount;
                for (int rHandle = 0; rHandle < dataRowCount; rHandle++)
                    view.SetMasterRowExpanded(rHandle, true);
            }
            finally
            {
                view.EndUpdate();
            }
        }


        #region String <-> Image
        public static string ImageToString(Image image)
        {

            //Image im = Image.FromFile(path);

            MemoryStream ms = new MemoryStream();

            image.Save(ms, image.RawFormat);

            byte[] array = ms.ToArray();

            return Convert.ToBase64String(array);

        }

        public static Image StringToImage(string imageString)
        {

            if (imageString == null)
                throw new ArgumentNullException("StringToImage");

            byte[] array = Convert.FromBase64String(imageString);

            Image image = Image.FromStream(new MemoryStream(array));

            return image;

        }
        #endregion

        public enum FileMiddlePath
        {
            /// <summary>
            /// 레포트(출력물)
            /// </summary>
            [Description("Report")]
            Report,
            /// <summary>
            /// 연간거래현황
            /// </summary>
            [Description("연간거래현황")]
            YearSaleStatus,
            /// <summary>
            /// 구매발주서
            /// </summary>
            [Description("구매발주서")]
            PurchaseOrderDraft,
            /// <summary>
            /// 출고요청
            /// </summary>
            [Description("출고요청")]
            OutRequest,
            /// <summary>
            /// 기타출력물
            /// </summary>
            [Description("기타출력물")]
            Etc

        }


        public static string GetFileName(FileMiddlePath middlePath, FileMiddlePath lastPath, string fileName, bool addDateToFileName = false)
        {
            try
            {
                DateTime now = DateTime.Now;
                string filePath = $"{Consts.FileRoot}\\{EnumHandler.GetDescriptionFromEnumValue(middlePath)}\\{EnumHandler.GetDescriptionFromEnumValue(lastPath)}\\{now.ToString("yyyy")}\\{now.ToString("MM")}\\{now.ToString("dd")}\\";
                string fileFullPath = string.Empty;

                if (addDateToFileName)
                {
                    fileFullPath = filePath + $"{Path.GetFileNameWithoutExtension(fileName)}_{now.ToString("yyyyMMddHHmmss")}{Path.GetExtension(fileName)}";
                }
                else
                {
                    fileFullPath = filePath + fileName;
                }

                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }

                return fileFullPath;
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static List<DataRow> AddRowsEx(this DataTable dt, List<DataRow> addRow, DataParam addValue = null)
        {
            List<DataRow> returnRows = new List<DataRow>();

            foreach (DataRow row in addRow)
            {
                DataRow newRow = dt.NewRow();

                foreach (DataColumn col in dt.Columns)
                {
                    if (row.Table.Columns.Contains(col.ColumnName))
                    {
                        newRow[col.ColumnName] = row[col.ColumnName];
                    }
                }

                if (addValue != null)
                {
                    foreach (KeyValuePair<string, object> kv in addValue)
                    {
                        if (dt.Columns.Contains(kv.Key))
                        {
                            newRow[kv.Key] = kv.Value;
                        }
                    }
                }

                dt.Rows.Add(newRow);

                returnRows.Add(newRow);
            }

            return returnRows;
        }

        public static string GetLayoutControlXML(this LayoutControlEx lc)
        {
            string xml;
            using (MemoryStream ms = new MemoryStream())
            {
                lc.SaveLayoutToStream(ms);
                byte[] array = ms.ToArray();
                xml = Encoding.UTF8.GetString(array, 0, array.Length);
            }
            return xml;
        }

        public static Stream GetStreamFromString(string s)
        {
            MemoryStream stream = new MemoryStream();
            StreamWriter writer = new StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }

        public static string CompressString(string text)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(text);
            var memoryStream = new MemoryStream();
            using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
            {
                gZipStream.Write(buffer, 0, buffer.Length);
            }

            memoryStream.Position = 0;

            var compressedData = new byte[memoryStream.Length];
            memoryStream.Read(compressedData, 0, compressedData.Length);

            var gZipBuffer = new byte[compressedData.Length + 4];
            Buffer.BlockCopy(compressedData, 0, gZipBuffer, 4, compressedData.Length);
            Buffer.BlockCopy(BitConverter.GetBytes(buffer.Length), 0, gZipBuffer, 0, 4);
            return Convert.ToBase64String(gZipBuffer);
        }

        public static string DecompressString(string compressedText)
        {
            byte[] gZipBuffer = Convert.FromBase64String(compressedText);
            using (var memoryStream = new MemoryStream())
            {
                int dataLength = BitConverter.ToInt32(gZipBuffer, 0);
                memoryStream.Write(gZipBuffer, 4, gZipBuffer.Length - 4);

                var buffer = new byte[dataLength];

                memoryStream.Position = 0;
                using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
                {
                    gZipStream.Read(buffer, 0, buffer.Length);
                }

                return Encoding.UTF8.GetString(buffer);
            }
        }

        public static DataTable CopyToDataTableEx(this EnumerableRowCollection<DataRow> obj)
        {
            DataTable dt = new DataTable();

            //obj.GetType().GetMember("Table")

            return dt;
        }

        public static void SafeInvoke(this XtraForm form, Action act, bool forceSynchronous = true)
        {
            if (form == null)
            {
                throw new ArgumentNullException("XtraForm");
            }

            if (form.InvokeRequired)
            {
                if (forceSynchronous)
                {
                    form.Invoke((Action)delegate { SafeInvoke(form, act, forceSynchronous); });
                }
                else
                {
                    form.BeginInvoke((Action)delegate { SafeInvoke(form, act, forceSynchronous); });
                }
            }
            else
            {
                if (form.IsDisposed)
                {
                    throw new ObjectDisposedException("XtraForm is already disposed.");
                }

                act();
            }
        }

        /// <summary>
        /// 출력물 View
        /// </summary>
        /// <param name="rpt">XtraReport 출력물</param>
        /// <param name="faxTitle">팩스제목 기본값</param>
        /// <param name="faxNo">팩스번호 기본값</param>
        /// <param name="faxRcvNm">팩스수신자명 기본값</param>
        /// <param name="middlePath">팩스파일저장경로 기본값(Etc)</param>
        /// <param name="noType">전표종류(10:발주서, 20 :출고지시서), 팩스 전송시 이력을 추적하기 위해서 필수. 값 없을때 이력데이터 등록 안됨</param>
        /// <param name="key1">전표번호, 팩스 전송시 이력을 추적하기 위해서 필수. 팩스 전송시 이력을 추적하기 위해서 필수. 값 없을때 이력데이터 등록 안됨</param>
        public static void ShowPreview(this XtraReport rpt, string faxTitle = "", string faxNo = "", string faxRcvNm = "", FuncEx.FileMiddlePath middlePath = FileMiddlePath.Etc, string noType = "", string key1 = "")
        {
            DocViewerRibbon view = new DocViewerRibbon();
            view.FaxTitle = faxTitle;
            view.FaxNo = faxNo;
            view.FileMiddlePath = middlePath;
            view.FaxRcvNm = faxRcvNm;
            view.NoType = noType;
            view.Key1 = key1;

            view.Source = rpt;
            view.Show();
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
    }


}
