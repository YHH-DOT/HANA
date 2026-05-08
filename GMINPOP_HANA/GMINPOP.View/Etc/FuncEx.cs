using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Diagnostics;
using System.IO;
using System.Web;

using DevExpress.XtraGrid.Columns;
using DevExpress.Utils;
using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINPOP.Models;
using GMINPOP.Util.Handler;
using GMINPOP.View.Controls;
using GMINPOP.View.GridControls;
using GMINPOP.View.Handler;
using GMINPOP.View.UserControls;
using GMINPOP.Win.Comm.HttpClients;
using GMINPOP.Util;
using GMINPOP.Win.Utils;
using GMINPOP.View.Helper;
using GMINPOP.Util.Resources;
using System.ComponentModel;
using GMINPOP.View.Bases;
using System.Drawing;
using DevExpress.XtraEditors;

namespace GMINPOP.View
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
                                && (((DateEditEx)item.Control).EditValue != null)
                                && (((DateEditEx)item.Control).EditValueChar10Dash != "")
                                )
                            {
                                value = ((DateEditEx)item.Control).EditValueChar10Dash;
                            }
                            else if (item.Control.GetType() == typeof(RadioGroupEx)
                               && ((RadioGroupEx)item.Control).EditValue != null
                               && ((RadioGroupEx)item.Control).EditValue.ToString() != ""
                           )
                            {
                                value = ((RadioGroupEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(CheckEditEx)
                                && ((CheckEditEx)item.Control).EditValue != null
                                && ((CheckEditEx)item.Control).EditValue.ToString() != ""
                                )
                            {
                                value = ((CheckEditEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(ButtonEditEx)
                            && ((ButtonEditEx)item.Control).EditValue != null
                            && ((ButtonEditEx)item.Control).EditValue.ToString() != ""
                            )
                            {
                                value = ((ButtonEditEx)item.Control).EditValue;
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
								&& (((DateEditEx)item.Control).EditValue != null)
								&& (((DateEditEx)item.Control).EditValueChar10Dash != "")
								)
							{
								value = ((DateEditEx)item.Control).EditValueChar10Dash;
							}
                            else if (item.Control.GetType() == typeof(RadioGroupEx)
                               && ((RadioGroupEx)item.Control).EditValue != null
                               && ((RadioGroupEx)item.Control).EditValue.ToString() != ""
                           )
                            {
                                value = ((RadioGroupEx)item.Control).EditValue;
                            }
                            else if (item.Control.GetType() == typeof(CheckEditEx)
								&& ((CheckEditEx)item.Control).EditValue != null
								&& ((CheckEditEx)item.Control).EditValue.ToString() != ""
								)
							{
								value = ((CheckEditEx)item.Control).EditValue;
							}
							else if (item.Control.GetType() == typeof(ButtonEditEx)
							&& ((ButtonEditEx)item.Control).EditValue != null
							&& ((ButtonEditEx)item.Control).EditValue.ToString() != ""
							)
							{
								value = ((ButtonEditEx)item.Control).EditValue;
							}

                            dt.Columns.Add(columnName, typeof(Object));
                            newRow[columnName] = value;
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
                            else if (item.Control.GetType() == typeof(RadioGroupEx)
                               && ((RadioGroupEx)item.Control).EditValue != null
                               && ((RadioGroupEx)item.Control).EditValue.ToString() != ""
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
								&& ((CheckEditEx)item.Control).EditValue.ToString() != ""
								)
							{
								value = ((CheckEditEx)item.Control).EditValue;
							}
							else if (item.Control.GetType() == typeof(ButtonEditEx)
							&& ((ButtonEditEx)item.Control).EditValue != null
							&& ((ButtonEditEx)item.Control).EditValue.ToString() != ""
							)
							{
								value = ((ButtonEditEx)item.Control).EditValue;
							}

                            dt.Columns.Add(columnName, typeof(Object));
                            newRow[columnName] = value;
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

                        if (item.Control.GetType() == typeof(DatePeriodEditEx))
                        {
                            dt.Columns.Add(columnName + "_ST", typeof(Object));
                            newRow[columnName + "_ST"] = ((DatePeriodEditEx)item.Control).EditFrValue.GetDateTimeConvert("yyyy-MM-dd");

                            dt.Columns.Add(columnName + "_ED", typeof(Object));
                            newRow[columnName + "_ED"] = ((DatePeriodEditEx)item.Control).EditToValue.GetDateTimeConvert("yyyy-MM-dd");
                        }
                        else
                        {
                            dt.Columns.Add(columnName, typeof(Object));
                            newRow[columnName] = value;
                        }
					}

				}
			}
			#endregion

			dt.Rows.Add(newRow);
			return dt;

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
                        else if (item.Control.GetType() == typeof(RadioGroupEx)
                           && ((RadioGroupEx)item.Control).EditValue != null
                           && ((RadioGroupEx)item.Control).EditValue.ToString() != ""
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
							&& ((CheckEditEx)item.Control).EditValue.ToString() != ""
							)
						{
							value = ((CheckEditEx)item.Control).EditValue;
						}
						else if (item.Control.GetType() == typeof(ButtonEditEx)
							&& ((ButtonEditEx)item.Control).EditValue != null
							&& ((ButtonEditEx)item.Control).EditValue.ToString() != ""
							)
						{
							value = ((ButtonEditEx)item.Control).EditValue;
						}

                        dt.Columns.Add(columnName, typeof(Object));
                        newRow[columnName] = value;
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
							else if (item.Control.GetType() == typeof(ButtonEditEx)
							)
							{
								if (row.Table.Columns.Contains(columnName))
									((ButtonEditEx)item.Control).EditValue = row[columnName];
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
                                {
                                    if (row[columnName].ToString() == "")
                                    {
                                        ((DateEditEx)item.Control).Clear();
                                    }
                                    else
                                    {
                                        ((DateEditEx)item.Control).EditValueChar10Dash = row[columnName].ToString();
                                    }
									
                                }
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
							else if (item.Control.GetType() == typeof(ButtonEditEx)
							)
							{
								if (row.Table.Columns.Contains(columnName))
									((ButtonEditEx)item.Control).EditValue = row[columnName];
							}
							
						}


					}
				}
			}
		}

        public static void lcGroupBindGroup(this DataRow row, params LayoutControlGroup[] lcs)
        {
            foreach (LayoutControlGroup lc in lcs)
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
                                {
                                    if (row[columnName].ToString() == "")
                                    {
                                        ((DateEditEx)item.Control).Clear();
                                    }
                                    else
                                    {
                                        ((DateEditEx)item.Control).EditValueChar10Dash = row[columnName].ToString();
                                    }

                                }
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
                            else if (item.Control.GetType() == typeof(ButtonEditEx)
                            )
                            {
                                if (row.Table.Columns.Contains(columnName))
                                    ((ButtonEditEx)item.Control).EditValue = row[columnName];
                            }

                        }


                    }
                }
            }
        }

        public static bool isLot(GMINPOP.View.GridControls.GridEx GE)
        {
            DataTable dt = ((DataView)GE.MainGrid.MainView.DataSource).Table;
            DataRow dx = dt.Rows[GE.FocusedRowHandle];

            object lotYn = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000mLot, new List<object> { GlobalVar.CorpCd, dx["ITEM_CD"].GetNullToEmpty(), dx["ITEM_RV"].GetNullToEmpty() });
            bool islot;
            if (((DataParam)lotYn).GetValue("LOT_YN").Equals("Y"))
            {
                islot = true;
            }
            else
            {
                islot = false;
            }

            return islot;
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
						if (row["TYPE"].ToString().ToUpper() == "INT")
						{
							para2.Add(row["PARANAME"].ToString().Replace("@", ""), 1);
						}
						else
						{
							para2.Add(row["PARANAME"].ToString().Replace("@", ""), DBNull.Value);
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

        public static List<string> GetDataErrorMessage(this BaseForm form, int? tableIndex = null, bool allRowMessage = false, params DataTable[] datas)
        {
            List<string> errorMessages = new List<string>();

            DataStore<DataTable> data = new DataStore<DataTable>();

            foreach (var item in datas)
            {
                data.Add(item.TableName, item);
            }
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
			return errorMessages.Distinct().ToList();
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
            if (control.GetType() == typeof(PanelControlEx))
            {

            }
			var findControls = default(IEnumerable<Control>);
			if (isRecursive)
			{
				findControls = control.Controls.Cast<Control>().SelectMany(child => child.GetAllControls(methodName, parameter, isRecursive));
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
			spin.EditValueChanged += delegate(object sender, EventArgs e)
			{
				view.PostEditor();
			};
			SetRepositoryItem(view, fieldName, spin);
		}

		public static void SetRepositoryItemSpinEdit(this GridView view, string fieldName, string formatString, int? bestFitWidth = null)
		{
			RepositoryItemSpinEdit spin = new RepositoryItemSpinEdit()
			{
				EditMask = formatString
			};
			spin.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
			spin.DisplayFormat.FormatType = FormatType.Numeric;
			spin.DisplayFormat.FormatString = formatString;
			spin.EditFormat.FormatType = FormatType.Numeric;
			spin.EditFormat.FormatString = formatString;
			spin.Mask.UseMaskAsDisplayFormat = true;
			spin.AllowFocused = true;
			if (bestFitWidth != null)
				spin.BestFitWidth = (int)bestFitWidth;
			spin.EditValueChanged += delegate(object sender, EventArgs e)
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
			lookup.EditValueChanged += delegate(object sender, EventArgs e)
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
				lookup.EditValueChanged += delegate(object sender, EventArgs e)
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
			lookup.EditValueChanged += delegate(object sender, EventArgs e)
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
				newFileName = "/Files/" + middlePath + "/" + newSaveFileName;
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
                if (lc == null )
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

        public enum LogType
        {
            /// <summary>
            /// 장비로그
            /// </summary>
            [Description("EQU")]
            EQUIP,
            /// <summary>
            /// 일반로그
            /// </summary>
            [Description("NOR")]
            NORMAL,
            /// <summary>
            /// 데이터로그
            /// </summary>
            [Description("DAT")]
            DATA,
            /// <summary>
            /// 예외사항
            /// </summary>
            [Description("ERR")]
            ERROR,
            /// <summary>
            /// 장비수신
            /// </summary>
            [Description("RCV")]
            PORTRCV,
            /// <summary>
            /// 장비송신
            /// </summary>
            [Description("SEN")]
            PORTSEND


        }
        public static void Log(LogType logType, string message)
        {
            DateTime now = DateTime.Now;
            string filePath = Consts.LogRootPath + now.ToString("yyyy") + "\\";
            string fileFullPath = filePath + now.ToString("yyyy-MM-dd") + "_log.txt";
            string cls = string.Empty;
            string inputMessage = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}\t{EnumHandler.GetDescriptionFromEnumValue(logType)}\t{message}{Environment.NewLine}";

            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }

            try
            {
                File.AppendAllText(fileFullPath, inputMessage);
            }
            catch { }

        }


        public static Image StringToImage(string imageString)
        {

            if (imageString == null)
                throw new ArgumentNullException("StringToImage");

            byte[] array = Convert.FromBase64String(imageString);

            Image image = Image.FromStream(new MemoryStream(array));

            return image;

        }

	    public static void SafeInvoke(this XtraForm uiElement, Action updater, bool forceSynchronous)
	    {
            try
            {
                if (uiElement == null)
                {
                    throw new ArgumentNullException("uiElement");
                }

                if (uiElement.InvokeRequired)
                {
                    if (forceSynchronous)
                    {
                        uiElement.Invoke((Action)delegate { SafeInvoke(uiElement, updater, forceSynchronous); });
                    }
                    else
                    {
                        uiElement.BeginInvoke((Action)delegate { SafeInvoke(uiElement, updater, forceSynchronous); });
                    }
                }
                else
                {
                    if (uiElement.IsDisposed)
                    {
                        throw new ObjectDisposedException("Control is already disposed.");
                    }

                    updater();
                }
            }
            catch { }
	    }

    }


}
