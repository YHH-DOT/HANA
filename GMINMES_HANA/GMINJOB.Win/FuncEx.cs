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
using System.ComponentModel;
using System.Threading;
using System.Security.Cryptography;

namespace GMINJOB.Win
{
	public static class FuncEx
	{
        //public static EventWaitHandle _waitHandle = new AutoResetEvent(true);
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

		//public static void Init(this GridView view)
		//{
		//	view.OptionsView.EnableAppearanceEvenRow = true;
		//	view.OptionsView.EnableAppearanceOddRow = true;
		//	view.OptionsView.ShowGroupPanel = false;
		//	view.OptionsView.ShowDetailButtons = false;

		//	view.OptionsSelection.EnableAppearanceFocusedRow = true;
		//	view.OptionsSelection.EnableAppearanceFocusedCell = false;
		//	view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
		//	view.OptionsSelection.MultiSelect = true;
		//	view.OptionsSelection.MultiSelectMode = GridMultiSelectMode.RowSelect;
		//	view.OptionsView.ColumnAutoWidth = false;
		//	view.OptionsView.ShowFooter = false;
		//	view.OptionsBehavior.ReadOnly = true;
		//	view.OptionsBehavior.Editable = false;
		//}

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


		public static RepositoryItem GetRepositoryItem(this GridControl grid, Type repositoryType, bool readOnly = true)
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

		public static DataTable GetGridViewToEmptyDataTable(this GridView view)
		{
			DataTable dt = new DataTable();

			foreach (var col in view.Columns.Cast<GridColumn>().ToList())
			{
				dt.Columns.Add(col.FieldName);
			}

			return dt;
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
            /// 연동
            /// </summary>
            [Description("INF")]
            INF


        }
        public static void Log(LogType logType, string message)
        {
            DateTime now = DateTime.Now;
            string filePath = Application.StartupPath + "\\Log\\" + now.ToString("yyyy") + "\\";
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
        public static string GetString(this object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return string.Empty;
            }
            else
            {
                return obj.ToString();
            }
        }

	    public static int GetIntNullToZero(this object obj)
	    {
	        if (obj == null || obj == DBNull.Value || obj.ToString() == "")
	        {
	            return 0;
	        }
	        else
	        {
	            return Convert.ToInt32(obj);
	        }
	    }

        public static bool GetBool(this object obj)
        {
            if (obj.GetType() == typeof(bool))
            {
                return (bool)obj;
            }
            else
            {
                return false;
            }
        }

        public static int GetInt(this object obj)
        {
            if (obj == null || obj == DBNull.Value || obj.ToString() == "")
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(obj);
            }
        }

        public static string ConvertDataSetToString(this DataSet dataSet)
        {
            List<string> reList = new List<string>();

            foreach (DataTable dt in dataSet.Tables)
            {
                reList.Add(dt.ConvertDataTableToString());
            }

            return string.Join(Environment.NewLine, reList.ToArray());
        }
        public static string ConvertDataTableToString(this DataTable dataTable)
        {
            var output = new StringBuilder();

            var columnsWidths = new int[dataTable.Columns.Count];

            // Get column widths
            foreach (DataRow row in dataTable.Rows)
            {
                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    var length = row[i].ToString().Length;
                    if (columnsWidths[i] < length)
                        columnsWidths[i] = length;
                }
            }

            // Get Column Titles
            for (int i = 0; i < dataTable.Columns.Count; i++)
            {
                var length = dataTable.Columns[i].ColumnName.Length;
                if (columnsWidths[i] < length)
                    columnsWidths[i] = length;
            }

            // Write Column titles
            for (int i = 0; i < dataTable.Columns.Count; i++)
            {
                var text = dataTable.Columns[i].ColumnName;
                output.Append("|" + PadCenter(text, columnsWidths[i] + 2));
            }
            output.Append("|\n" + new string('=', output.Length) + "\n");

            // Write Rows
            foreach (DataRow row in dataTable.Rows)
            {
                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    var text = row[i].ToString();
                    output.Append("|" + PadCenter(text, columnsWidths[i] + 2));
                }
                output.Append("|\n");
            }
            return output.ToString();
        }


        private static string PadCenter(string text, int maxLength)
        {
            int diff = maxLength - text.Length;
            return new string(' ', diff / 2) + text + new string(' ', (int)(diff / 2.0 + 0.5));

        }

        public static ushort ReadStartAdr(this string input)
        {
            // Convert hex numbers into decimal
            if (input.IndexOf("0x", 0, input.Length) == 0)
            {
                string str = input.Replace("0x", "");
                ushort hex = Convert.ToUInt16(str, 16);
                return hex;
            }
            else
            {
                return Convert.ToUInt16(input);
            }
        }

        public static void Init(this GridView view)
        {
            view.OptionsBehavior.Editable = false;
            view.OptionsSelection.MultiSelect = true;
            view.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CellSelect;
        }

        public static string ToHex(this byte[] the_bytes, char separator)
        {
            return BitConverter.ToString(
                the_bytes, 0).Replace('-', separator);
        }

    }

    public static class Base64CoderUtil
    {
        private static char[] map1 = new char[64];
        private static byte[] map2 = new byte[128];

        static Base64CoderUtil()
        {
            int i1 = 0;
            for (char c = 'A'; c <= 'Z'; c++)
                map1[i1++] = c;
            for (char c = 'a'; c <= 'z'; c++)
                map1[i1++] = c;
            for (char c = '0'; c <= '9'; c++)
                map1[i1++] = c;
            map1[i1++] = '+';
            map1[i1++] = '/';


            unchecked
            {
                for (int i = 0; i < map2.Length; i++)
                    map2[i] = (byte)-1;
            }

            for (int i = 0; i < 64; i++)
                map2[map1[i]] = (byte)i;
        }

        public static byte[] decode(byte[] input)
        {
            return decode(input, 0, input.Length);
        }

        public static byte[] decode(byte[] input, int iOff, int iLen)
        {
            if (iLen % 4 != 0) throw new Exception("Length of Base64 encoded input string is not a multiple of 4.");
            while (iLen > 0 && input[iOff + iLen - 1] == '=')
                iLen--;
            int oLen = (iLen * 3) / 4;
            byte[] outValue = new byte[oLen];
            int ip = iOff;
            int iEnd = iOff + iLen;
            int op = 0;
            while (ip < iEnd)
            {
                int i0 = input[ip++];
                int i1 = input[ip++];
                int i2 = ip < iEnd ? input[ip++] : Convert.ToInt32('A');
                int i3 = ip < iEnd ? input[ip++] : Convert.ToInt32('A');
                if (i0 > 127 || i1 > 127 || i2 > 127 || i3 > 127) throw new Exception("Illegal character input Base64 encoded data.");
                int b0 = map2[i0];
                int b1 = map2[i1];
                int b2 = map2[i2];
                int b3 = map2[i3];
                if (b0 < 0 || b1 < 0 || b2 < 0 || b3 < 0) throw new Exception("Illegal character input Base64 encoded data.");

                //int o0 = (b0 << 2) | ((int)((uint)b1 >> 4));
                //int o1 = ((b1 & 0xf) << 4) | ((int)((uint)b2 >> 2));

                //int o0 = (b0 << 2) | (b1 >>> 4);
                //int o1 = ((b1 & 0xf) << 4) | (b2 >>> 2);

                int o0 = (b0 << 2) | getUnsignedRightShift(b1, 4);
                int o1 = ((b1 & 0xf) << 4) | getUnsignedRightShift(b2, 2);

                int o2 = ((b2 & 3) << 6) | b3;
                outValue[op++] = (byte)o0;
                if (op < oLen) outValue[op++] = (byte)o1;
                if (op < oLen) outValue[op++] = (byte)o2;
            }
            return outValue;
        }

        private static int getUnsignedRightShift(long value, int s)
        {
            return (int)((ulong)value >> s);
        }

        private static int getUnsignedRightShift2(int value, int pos)
        {
            if (pos != 0)
            {
                int mask = 0x7fffffff;
                value >>= 1;
                value &= mask;
                value >>= pos - 1;
            }
            return value;
        }


        public static string GetDecrypt(string input)
        {
            string returnValue = string.Empty;
            string keyValue = "8bbb5b39b29dc524908e01f24f2381cb";
            returnValue = Decrypt(keyValue, input);

            return returnValue;
        }

        public static RijndaelManaged GetRijndaelManaged(String secretKey)
        {
            var keyBytes = new byte[16];
            var secretKeyBytes = Encoding.UTF8.GetBytes(secretKey);
            Array.Copy(secretKeyBytes, keyBytes, Math.Min(keyBytes.Length, secretKeyBytes.Length));
            return new RijndaelManaged
            {
                Mode = CipherMode.CBC,
                Padding = System.Security.Cryptography.PaddingMode.PKCS7,
                KeySize = 128,
                BlockSize = 128,
                Key = secretKeyBytes,
                IV = keyBytes
            };
        }
        public static byte[] Encrypt(byte[] plainBytes, RijndaelManaged rijndaelManaged)
        {
            return rijndaelManaged.CreateEncryptor().TransformFinalBlock(plainBytes, 0, plainBytes.Length);
        }

        public static byte[] Decrypt(byte[] encryptedData, RijndaelManaged rijndaelManaged)
        {
            return rijndaelManaged.CreateDecryptor().TransformFinalBlock(encryptedData, 0, encryptedData.Length);
        }

        /// <summary>        
        /// Encrypts plaintext using AES 128bit key and a Chain Block Cipher and returns a base64 encoded string        
        /// </summary>        
        /// <param name="plainText">Plain text to encrypt</param>        
        /// <param name="key">Secret key</param>        
        /// <returns>Base64 encoded string</returns>        
        /// 
        public static String Encrypt(String key, String plainText)
        {
            var plainBytes = Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(Encrypt(plainBytes, GetRijndaelManaged(key)));
        }

        /// <summary>        
        /// Decrypts a base64 encoded string using the given key (AES 128bit key and a Chain Block Cipher)        
        /// </summary>        
        /// <param name="encryptedText">Base64 Encoded String</param>        
        /// <param name="key">Secret Key</param>        
        /// <returns>Decrypted String</returns>     
        /// 
        public static String Decrypt(String key, String encryptedText)
        {
            var encryptedBytes = decode(Encoding.UTF8.GetBytes(encryptedText));
            return Encoding.UTF8.GetString(Decrypt(encryptedBytes, GetRijndaelManaged(key)));
        }


    }


}
