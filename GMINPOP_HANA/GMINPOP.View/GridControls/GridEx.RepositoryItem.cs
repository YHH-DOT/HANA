using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;

using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using System.Windows.Forms;
using GMINPOP.Models;
using DevExpress.XtraEditors;
using GMINPOP.Win.Utils;
using GMINPOP.Util;
using GMINPOP.View.Bases;
using System.Drawing;

namespace GMINPOP.View.GridControls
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

        public void SetRepositoryItemSpinEdit(string fieldName, string formatString, int? bestFitWidth = null, bool buttonClear = false)
        {
            RepositoryItemSpinEdit spin = new RepositoryItemSpinEdit()
            {
                EditMask = formatString
            };
            spin.Click += Spin_Click;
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

        private void Spin_Click(object sender, EventArgs e)
        {
            SpinEdit edit = sender as SpinEdit;

            if (GlobalVar.isShowKeypad.GetNullToEmpty() == "Y")
            {
                if ((this.FindForm() as BaseForm) != null)
                {
                    Point p = Control.MousePosition;
                    //p = edit.PointToClient(p);

                    (this.FindForm() as BaseForm).keypad.Number = edit.EditValue.GetIntNullToZero();
                    (this.FindForm() as BaseForm).keypad.Owner = edit;
                    (this.FindForm() as BaseForm).keypad.popControl.ShowPopup(p);
                    (this.FindForm() as BaseForm).keypad.Focus();
                    (this.FindForm() as BaseForm).keypad.popControl.Focus();
                }
            }
        }

        public void SetRepositoryItemDateEdit(string fieldName, string formatString, int? bestFitWidth = 110)
        {
            RepositoryItemDateEdit date = new RepositoryItemDateEdit();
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
                lookup.Columns.Add(new LookUpColumnInfo(displayMember));
                lookup.NullText = nullText;
                lookup.ShowHeader = false;
                lookup.EditValueChanged += lookup_EditValueChanged;
                Columns[fieldName].ColumnEdit = lookup;
                Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
                lookup.DataSource = CodeHelp.FindList(codeHelpTypeEnum, param);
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
            lookup.Columns.AddRange(columns);
            lookup.EditValueChanged += lookup_EditValueChanged;
            Columns[fieldName].ColumnEdit = lookup;
            Columns[fieldName].ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        }

        public void SetRepositoryItemButtonEdit(string fieldName)
        {
            RepositoryItemButtonEdit button = new RepositoryItemButtonEdit();
            Columns[fieldName].ColumnEdit = button;
        }

        public void SetRepositoryItemOnlyButtonEdit(string fieldName)
        {
            RepositoryItemButtonEdit button = new RepositoryItemButtonEdit();
            button.TextEditStyle = TextEditStyles.HideTextEditor;
            button.Buttons.Clear();
            EditorButton eButton = new EditorButton();
            //EditorButton eButton1 = new EditorButton();
            eButton.Appearance.BorderColor = Color.Transparent;
            eButton.Kind = ButtonPredefines.Glyph;
            eButton.ImageOptions.Image = DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/apply_32x32.png");
            //eButton1.Appearance.BorderColor = Color.Transparent;
            //eButton1.Kind = ButtonPredefines.Glyph;
            //eButton1.ImageOptions.Image = DevExpress.Images.ImageResourceCache.Default.GetImage("");
            //button.Buttons.Add(eButton1);
            button.Buttons.Add(eButton);
            button.BorderStyle = BorderStyles.NoBorder;
            Columns[fieldName].ColumnEdit = button;
        }


        public void SetRepositoryItemButtonEdit(string fieldName, string columnCode, string columnName, string dataCode, string dataName, CodeHelpTypeEnum codeHelpTypeEnum, List<object> list = null)
        {
            RepositoryItemButtonEdit button = new RepositoryItemButtonEdit();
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

        public RepositoryItemButtonEdit GetRepositoryItemButtonEdit()
        {
            RepositoryItemButtonEdit button = new RepositoryItemButtonEdit();
            button.TextEditStyle = TextEditStyles.HideTextEditor;
            button.Buttons.Clear();
            EditorButton eButton = new EditorButton();
            eButton.Appearance.BorderColor = Color.Transparent;
            eButton.Kind = ButtonPredefines.Glyph;
            eButton.ImageOptions.Image = DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/apply_32x32.png");
            button.Buttons.Add(eButton);
            button.BorderStyle = BorderStyles.NoBorder;
            return button;
        }

        public RepositoryItemButtonEdit GetRepositoryItemButtonEditEmpty()
        {
            RepositoryItemButtonEdit button = new RepositoryItemButtonEdit();
            button.TextEditStyle = TextEditStyles.HideTextEditor;
            button.Buttons.Clear();
            EditorButton eButton = new EditorButton();
            eButton.Appearance.BorderColor = Color.Transparent;
            eButton.Kind = ButtonPredefines.Glyph;
            eButton.ImageOptions.Image = DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/actions_cancel_32x32office2013");
            button.Buttons.Add(eButton);
            button.BorderStyle = BorderStyles.NoBorder;
            return button;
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
            check.EditValueChanged += check_EditValueChanged;
            SetRepositoryItem(fieldName, check);
        }

        void check_EditValueChanged(object sender, EventArgs e)
        {
            MainView.PostEditor();
        }
    }
}
