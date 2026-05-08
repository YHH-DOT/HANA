using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraPrinting;
using DevExpress.XtraTreeList;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GMINMES.Models;
using System.Data;

namespace GMINMES.View.TreeControls
{
    partial class TreeListEx
    {
        //---------------------------------------------------------------------
        // RepositoryItem Extended
        //---------------------------------------------------------------------
        public void SetRepositoryItem(string fieldName, RepositoryItem item)
        {
            RepositoryItems.Add(item);
            Columns[fieldName].ColumnEdit = item;
            Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }

        public void SetRespositoryItemTextEdit(string fieldName)
        {
            RepositoryItemTextEdit text = new RepositoryItemTextEdit();
            SetRepositoryItem(fieldName, text);
        }

        public void SetRepositoryItemSpinEdit(string fieldName, int precision)
        {
            RepositoryItemSpinEdit spin = new RepositoryItemSpinEdit()
            {
                EditMask = (precision == 0) ? "D" : String.Format("F{0}", precision)
            };
            spin.DisplayFormat.FormatType = FormatType.Numeric;
            spin.DisplayFormat.FormatString = (precision == 0) ? "D" : String.Format("F{0}", precision);
            spin.AllowFocused = true;
            spin.EditValueChanged += new EventHandler(spin_EditValueChanged);
            SetRepositoryItem(fieldName, spin);
        }

        void spin_EditValueChanged(object sender, EventArgs e)
        {
            this.PostEditor();
            //BeginInvoke(new MethodInvoker(delegate
            //{
            //    PostEditor();
            //    EndCurrentEdit();
            //}));
        }

        public void SetRepositoryItemLookUpEdit(string fieldName, string valueMember, string displayMember, LookUpColumnInfo[] columns)
        {
            RepositoryItemLookUpEdit lookup = new RepositoryItemLookUpEdit()
            {
                ValueMember = valueMember,
                DisplayMember = displayMember
            };
            lookup.Columns.AddRange(columns);
            lookup.EditValueChanged += lookup_EditValueChanged;
            Columns[fieldName].ColumnEdit = lookup;
            Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }

        public void SetRepositoryItemLookUpEdit(string fieldName, string valueMember, string displayMember)
        {
            RepositoryItemLookUpEdit lookup = new RepositoryItemLookUpEdit()
            {
                ValueMember = valueMember,
                DisplayMember = displayMember
            };
            lookup.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
            lookup.Columns.Add(new LookUpColumnInfo(displayMember));
            lookup.EditValueChanged += lookup_EditValueChanged;
            Columns[fieldName].ColumnEdit = lookup;
            Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }
        public void SetRepositoryItemLookUpEdit(string fieldName, string valueMember, string displayMember, CodeHelpTypeEnum codeHelpTypeEnum, List<object> param, string nullText = "")
        {
            try
            {
                RepositoryItemLookUpEdit lookup = new RepositoryItemLookUpEdit()
                {
                    ValueMember = valueMember,
                    DisplayMember = displayMember
                };
                lookup.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
                lookup.Columns.Add(new LookUpColumnInfo(displayMember));
                lookup.NullText = nullText;
                lookup.ShowHeader = false;
                lookup.EditValueChanged += lookup_EditValueChanged;
                Columns[fieldName].ColumnEdit = lookup;
                Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
                if (codeHelpTypeEnum != CodeHelpTypeEnum.None)
                {
                    DataTable dt = CodeHelp.FindList(codeHelpTypeEnum, param);
                    if (!String.IsNullOrEmpty(nullText))
                    {
                        if (dt.Columns.Contains("ID") && dt.Columns.Contains("NM"))
                        {
                            DataRow newRow = dt.NewRow();
                            newRow["ID"] = "";
                            newRow["NM"] = nullText;
                            dt.Rows.InsertAt(newRow, 0);

                        }
                    }
                    lookup.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }


        public void SetRepositoryItemSpinEdit(string fieldName, int precision, int? bestFitWidth = null)
        {
            RepositoryItemSpinEdit spin = new RepositoryItemSpinEdit()
            {
                EditMask = (precision == 0) ? "D" : String.Format("F{0}", precision)
            };
            spin.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
            spin.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
            spin.DisplayFormat.FormatType = FormatType.Numeric;
            spin.DisplayFormat.FormatString = (precision == 0) ? "D" : String.Format("F{0}", precision);
            spin.EditFormat.FormatType = FormatType.Numeric;
            spin.EditFormat.FormatString = (precision == 0) ? "D" : String.Format("F{0}", precision);
            spin.Mask.UseMaskAsDisplayFormat = true;
            spin.AllowFocused = true;
            if (bestFitWidth != null)
                spin.BestFitWidth = (int)bestFitWidth;
            spin.EditValueChanged += new EventHandler(spin_EditValueChanged);
            SetRepositoryItem(fieldName, spin);
        }

        public void SetRepositoryItemSpinEdit(string fieldName, string formatString, int? bestFitWidth = null, bool buttonClear = false, bool zeroabove = false)
        {
            RepositoryItemSpinEdit spin = new RepositoryItemSpinEdit()
            {
                EditMask = formatString
            };

            if (zeroabove)
            {
                spin.MinValue = 0;

                spin.MaxValue = int.MaxValue;
            }
            spin.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
            spin.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
            spin.DisplayFormat.FormatType = FormatType.Numeric;
            spin.DisplayFormat.FormatString = formatString;
            spin.EditFormat.FormatType = FormatType.Numeric;
            spin.EditFormat.FormatString = formatString;
            spin.Mask.UseMaskAsDisplayFormat = true;
            spin.AllowFocused = true;
            if (bestFitWidth != null)
                spin.BestFitWidth = (int)bestFitWidth;
            spin.EditValueChanged += new EventHandler(spin_EditValueChanged);
            SetRepositoryItem(fieldName, spin);
            if (buttonClear)
                spin.Buttons.Clear();
        }

        public void SetRepositoryItemDateEdit(string fieldName, string formatString, int? bestFitWidth = 110)
        {
            RepositoryItemDateEdit date = new RepositoryItemDateEdit();
            date.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
            date.DisplayFormat.FormatType = FormatType.DateTime;
            date.DisplayFormat.FormatString = formatString;
            date.EditFormat.FormatString = formatString;
            date.EditFormat.FormatType = FormatType.DateTime;
            date.EditMask = formatString;
            date.Mask.UseMaskAsDisplayFormat = true;
            date.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;
            if (bestFitWidth != null)
                date.BestFitWidth = (int)bestFitWidth;

            if (formatString.Equals("yyyy.MM"))
            {
                date.VistaCalendarViewStyle = DevExpress.XtraEditors.VistaCalendarViewStyle.YearView | DevExpress.XtraEditors.VistaCalendarViewStyle.YearsGroupView | DevExpress.XtraEditors.VistaCalendarViewStyle.CenturyView;
            }

            SetRepositoryItem(fieldName, date);
        }

        void lookup_EditValueChanged(object sender, EventArgs e)
        {
            BeginInvoke(new MethodInvoker(delegate
            {
                PostEditor();
                EndCurrentEdit();
            }));
        }


        public void SetRepositoryItemButtonEdit(string fieldName, bool isOnlyButton = false, string caption = "")
        {
            RepositoryItemButtonEdit button = new RepositoryItemButtonEdit();
            button.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
            Columns[fieldName].ColumnEdit = button;

            if (isOnlyButton)
            {
                button.TextEditStyle = TextEditStyles.HideTextEditor;

                if (!string.IsNullOrEmpty(caption))
                {
                    button.Buttons[0].Kind = ButtonPredefines.Search;
                    button.Buttons[0].Caption = caption;
                    button.Buttons[0].ToolTip = caption;
                }
            }
        }

        public void SetRepositoryItemCheckEdit(string fieldName, string nullValue = null)
        {
            RepositoryItemCheckEdit check = new RepositoryItemCheckEdit() { ValueChecked = "Y", ValueUnchecked = "N" };
            if (nullValue != null)
            {
                check.NullStyle = StyleIndeterminate.Unchecked;
                check.NullText = nullValue;
            }
            check.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
            check.EditValueChanged += check_EditValueChanged;
            SetRepositoryItem(fieldName, check);
        }
        void check_EditValueChanged(object sender, EventArgs e)
        {
            PostEditor();
        }

        #region SetColumnEditable
        public void SetColumnEditable(int colIndex, bool editable)
        {
            Columns[colIndex].OptionsColumn.ReadOnly = !editable;
            Columns[colIndex].OptionsColumn.AllowEdit = editable;
            Columns[colIndex].OptionsColumn.AllowFocus = editable;
        }
        public void SetColumnEditable(string fieldName, bool editable)
        {
            Columns[fieldName].OptionsColumn.ReadOnly = !editable;
            Columns[fieldName].OptionsColumn.AllowEdit = editable;
            Columns[fieldName].OptionsColumn.AllowFocus = editable;
        }
        #endregion


        #region SetEditable

        public void SetEditable(params string[] columns)
        {
            if (columns != null && columns.Length > 0)
            {
                SetEditable(true);
                foreach (string col in columns)
                {
                    if (!String.IsNullOrEmpty(col))
                    {
                        SetColumnEditable(col, true);
                    }
                }
            }
        }
        public void SetEditable(bool isEdit, params string[] columns)
        {
            if (columns != null && columns.Length > 0)
            {
                SetEditable(true);
                foreach (string col in columns)
                {
                    if (!String.IsNullOrEmpty(col))
                    {
                        SetColumnEditable(col, isEdit);
                    }
                }
            }
        }
        public void SetEditable(params int[] columns)
        {
            if (columns != null && columns.Length > 0)
            {
                SetEditable(true);
                foreach (int col in columns)
                {
                    SetColumnEditable(col, true);
                }
            }
        }
        public void SetEditable(List<string> columns)
        {
            if (columns != null && columns.Count > 0)
            {
                SetEditable(true);
                foreach (string col in columns)
                {
                    if (!String.IsNullOrEmpty(col))
                    {
                        SetColumnEditable(col, true);
                    }
                }
            }
        }
        public void SetEditable(List<int> columns)
        {
            if (columns != null && columns.Count > 0)
            {
                SetEditable(true);
                foreach (int col in columns)
                {
                    SetColumnEditable(col, true);
                }
            }
        }
        #endregion

        #region Export
        public void Export()
		{
			Export(null);
		}
		public void Export(string fileName)
		{
			if (AllNodesCount == 0)
			{
				MsgBox.Show("내보내기할 데이터가 없습니다.");
				return;
			}

			try
			{
				string extName = String.Empty;
				string sheetName = this.FindForm().Text;
				bool isAutoWidth = true;
				bool isExpandAllNodes = false;
				bool isShowTreeButtons = false;
				
				if (String.IsNullOrEmpty(fileName))
				{
					using (TreeListExExportForm form = new TreeListExExportForm())
					{
						if (form.ShowDialog() != DialogResult.OK)
						{
							return;
						}

						fileName = form.ExportFileName;
						extName = form.ExportExtName;
						isAutoWidth = form.IsAutoWidth;
						isExpandAllNodes = form.IsExpandAllNodes;
						isShowTreeButtons = form.IsShowTreeButtons;
					}

					//using (SaveFileDialog savefile = new SaveFileDialog())
					//{
					//	savefile.InitialDirectory = @"C:\";
					//	savefile.Title = "Save Grid Excel File";
					//	savefile.DefaultExt = "xlsx";
					//	savefile.Filter = "xlsx files (*.xlsx)|*.xlsx|xls files (*.xls)|*.xls|pdf files (*.pdf)|*.pdf|All files (*.*)|*.*";
					//	if (savefile.ShowDialog() != DialogResult.OK)
					//		return;
					//	fileName = savefile.FileName;
					//	extName = Path.GetExtension(fileName).Replace(".","");
					//	savefile.Dispose();
					//}
				}
				else
				{
					extName = Path.GetExtension(fileName);
				}

				this.OptionsPrint.AutoWidth = isAutoWidth;
				this.OptionsPrint.PrintAllNodes = isExpandAllNodes;
				this.OptionsPrint.PrintTreeButtons = isShowTreeButtons;				

				if (extName.Equals("xls"))
				{
					
					this.ExportToXls(fileName, new XlsExportOptions()
					{
						ExportMode = XlsExportMode.SingleFile,
						SheetName = sheetName						
					});
				}
				else if (extName.Equals("xlsx"))
				{
					this.ExportToXlsx(fileName, new XlsxExportOptions()
					{
						ExportMode = XlsxExportMode.SingleFile,
						SheetName = sheetName
					});
				}
				else if (extName.Equals("pdf"))
				{
					PdfExportOptions pdfOptions = new PdfExportOptions();
					pdfOptions.Compressed = true;
					pdfOptions.ImageQuality = PdfJpegImageQuality.Highest;
					pdfOptions.DocumentOptions.Application = Application.ProductName;
					pdfOptions.DocumentOptions.Author = GlobalVar.UserName;
					pdfOptions.DocumentOptions.Keywords = this.FindForm().Text;
					pdfOptions.DocumentOptions.Subject = this.FindForm().Text;
					pdfOptions.DocumentOptions.Title = this.FindForm().Text;

					this.ExportToPdf(fileName, pdfOptions);

				}
				else
				{
					MsgBox.Show("파일변환할 파일 확장자가 정확하지 않습니다.");
				}

				if (File.Exists(fileName))
					StartProcess(fileName);

			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		private void StartProcess(string path)
		{
			Process process = new Process();
			try
			{
				process.StartInfo.FileName = path;
				process.Start();
				process.WaitForInputIdle();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
		#endregion
	}
}
