using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;

using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using System.Windows.Forms;
using GMINMES.Models;
using DevExpress.XtraEditors;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Drawing;

namespace GMINMES.View.GridControls
{
    partial class GridEx
    {
        //---------------------------------------------------------------------        
        // RepositoryItem 추가
        //---------------------------------------------------------------------
        public void SetRepositoryItem(string fieldName, RepositoryItem item)
        {
            MainGrid.RepositoryItems.Add(item);
            Columns[fieldName].ColumnEdit = item;
            Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }

        public void SetRespositoryItemTextEdit(string fieldName)
        {
            RepositoryItemTextEdit text = new RepositoryItemTextEdit();
            text.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
            text.EditValueChanged += text_EditValueChanged;
            SetRepositoryItem(fieldName, text);
        }

		void text_EditValueChanged(object sender, EventArgs e)
		{
			MainView.PostEditor();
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

        void spin_EditValueChanged(object sender, EventArgs e)
        {
            MainView.PostEditor();
        }

        public void SetRepositoryItemLookUpEdit(string fieldName, string valueMember, string displayMember)
        {
            RepositoryItemLookUpEdit lookup = new RepositoryItemLookUpEdit()
            {
                ValueMember = valueMember,
                DisplayMember = displayMember
            };

            lookup.NullText = "선택";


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

        public void SetRepositoryItemRadioGroup(string fieldName, DataParam param)
        {
            try
            {
                RepositoryItemRadioGroup radio = new RepositoryItemRadioGroup();

                foreach (KeyValuePair<string, object> item in param)
                {
                    RadioGroupItem radioItem = new RadioGroupItem();

                    radioItem.Value = item.Key;
                    radioItem.Description = item.Value.GetNullToEmpty();

                    radio.Items.Add(radioItem);
                }
                SetRepositoryItem(fieldName, radio);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public void SetRepositoryItemLookUpEdit(string fieldName, string valueMember, string displayMember, LookUpColumnInfo[] columns)
        {
            RepositoryItemLookUpEdit lookup = new RepositoryItemLookUpEdit()
            {
                ValueMember = valueMember,
                DisplayMember = displayMember
            };
            lookup.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
            lookup.Columns.AddRange(columns);
            lookup.EditValueChanged += lookup_EditValueChanged;
            Columns[fieldName].ColumnEdit = lookup;
            Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }

        public void SetRepositoryItemButtonEdit(string fieldName, bool isOnlyButton = false, string caption = "", Image buttonImage = null)
        {
            RepositoryItemButtonEdit button = new RepositoryItemButtonEdit();
            Columns[fieldName].ColumnEdit = button;
            Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;

            if (isOnlyButton)
            {
                button.TextEditStyle = TextEditStyles.HideTextEditor;

                if (buttonImage != null)
                {
                    button.Buttons[0].Kind = ButtonPredefines.Glyph;
                    button.Buttons[0].Image = buttonImage;
                    button.Buttons[0].Caption = caption;
                    button.Buttons[0].ToolTip = caption;
                }
                else if (!string.IsNullOrEmpty(caption))
                {
                    button.Buttons[0].Kind = ButtonPredefines.Search;
                    button.Buttons[0].Caption = caption;
                    button.Buttons[0].ToolTip = caption;
                }
            }


            if (buttonImage != null)
            {
                button.Buttons[0].Kind = ButtonPredefines.Glyph;
                button.Buttons[0].Image = buttonImage;
                button.Buttons[0].Caption = caption;
                button.Buttons[0].ToolTip = caption;
            }
        }



        public void SetRepositoryItemButtonEdit(string fieldName, string columnCode, string columnName, string dataCode, string dataName, CodeHelpTypeEnum codeHelpTypeEnum, List<object> list = null)
        {
            RepositoryItemButtonEdit button = new RepositoryItemButtonEdit();
            button.EditValueChangedFiringMode = EditValueChangedFiringMode.Default;
            List<object> parameter = new List<object>();

            button.ButtonClick += delegate(object sender, ButtonPressedEventArgs e)
            {
                parameter.Clear();
                view.PostEditor();
                if (list != null)
				{
					foreach (var item in list)
					{
						parameter.Add(item);
					}
				}
                else
                {
                    if (codeHelpTypeEnum == CodeHelpTypeEnum.GetEmployeesAll)
                    {
                        parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
                    }
					else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetEmployees)
					{
						parameter.Add(GlobalVar.CorpCd);
						parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
					}
                    else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetCustVendor)
                    {
                        parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
                    }
                    else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetDepartments)
                    {
                        parameter.Add(GlobalVar.CorpCd);
                        parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
                    }
                    else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetWarehouses)
                    {
                        parameter.Add(GlobalVar.CorpCd);
                    }
                    else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetWarehousesFind)
                    {
                        parameter.Add(GlobalVar.CorpCd);
                        parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
                    }
                    else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetPd1000m_Rm1000m)
                    {
                        parameter.Add(GlobalVar.CorpCd);
                        parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
                    }
                }

                DataParam param = (DataParam)CodeHelp.FindData(codeHelpTypeEnum, parameter);
                if (param != null)
                {
                    view.SetRowCellValue(view.FocusedRowHandle, columnCode, param[dataCode]);
                    view.SetRowCellValue(view.FocusedRowHandle, columnName, param[dataName]);
                }
            };
            button.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    parameter.Clear();
                    view.PostEditor();
					if (list != null)
					{
						foreach (var item in list)
						{
							parameter.Add(item);
						}
					}
                    else
                    {
                        if (codeHelpTypeEnum == CodeHelpTypeEnum.GetEmployeesAll)
                        {
                            parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
                        }
						else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetEmployees)
						{
							parameter.Add(GlobalVar.CorpCd);
							parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
						}
                        else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetCustVendor)
                        {
                            parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
                        }
                        else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetDepartments)
                        {
                            parameter.Add(GlobalVar.CorpCd);
                            parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
                        }
                        else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetWarehouses)
                        {
                            parameter.Add(GlobalVar.CorpCd);
                        }
                        else if (codeHelpTypeEnum == CodeHelpTypeEnum.GetWarehousesFind)
                        {
                            parameter.Add(GlobalVar.CorpCd);
                            parameter.Add(view.GetRowCellValue(view.FocusedRowHandle, columnName));
                        }
                    }

                    DataParam param = (DataParam)CodeHelp.FindData(codeHelpTypeEnum, parameter);
                    if (param != null)
                    {
                        view.SetRowCellValue(view.FocusedRowHandle, columnCode, param[dataCode]);
                        view.SetRowCellValue(view.FocusedRowHandle, columnName, param[dataName]);
                    }
                }
            };


            Columns[fieldName].ColumnEdit = button;
        }

        void lookup_EditValueChanged(object sender, EventArgs e)
        {
            MainView.PostEditor();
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

        public void SetRepositoryItemProgressBar(string fieldName)
        {
            RepositoryItemProgressBar bar = new RepositoryItemProgressBar();
            bar.ShowTitle = true;
            bar.PercentView = false;
            SetRepositoryItem(fieldName, bar);
        }


        public void SetRepositoryItemImage(string fieldName)
        {
            RepositoryItemImageEdit edit = new RepositoryItemImageEdit();
            edit.Buttons.Add(new SearchButton());
            edit.SizeMode = PictureSizeMode.Squeeze;
            SetRepositoryItem(fieldName, edit);
        }

        public void SetRepositoryItemImageNoSearch(string fieldName)
        {
            RepositoryItemImageEdit edit = new RepositoryItemImageEdit();
            edit.SizeMode = PictureSizeMode.Squeeze;
            SetRepositoryItem(fieldName, edit);
        }

        void check_EditValueChanged(object sender, EventArgs e)
        {
            MainView.PostEditor();
        }
    }
}
