#region DocumentInfomation
/*
 * File			: LookUpEditEx
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Drawing;
using System.Data;
using System.Collections;

using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraEditors.Controls;

using GMINMES.Util.Handler;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
	public partial class LookUpEditEx : LookUpEdit
	{
		public bool mIsEnable = true;
		private int _recordCount = 0;
		private string _nullText = String.Empty;

		#region Constructor
		public LookUpEditEx()
		{
			InitializeComponent();

            this.EnterMoveNextControl = true;

            if (!this.DesignMode)
				this.Paint += LookUpEditEx_Paint;
			
		}

		void LookUpEditEx_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
		{
			if (Properties.ReadOnly == false)
			{
				if (!this.Properties.Buttons.Cast<EditorButton>().Any(btn => btn.Kind == ButtonPredefines.Combo))
				{
					this.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Combo));
				}
				if (!this.Properties.Buttons.Cast<EditorButton>().Any(btn => btn.Kind == ButtonPredefines.Delete))
				{
					this.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Delete));
				}
			}
			else
			{
				this.Properties.Buttons.Clear();
			}
		}

		#endregion

		#region Extended Properties
		public object DataSource
		{
			get { return this.Properties.DataSource; }
			set
			{
				this.BeginUpdate();
				this.Properties.DataSource = value;
				if (value != null)
				{
					if (value.GetType() == typeof(DataTable))
					{
						DataTable dt = (DataTable)value;
						_recordCount = dt.Rows.Count;

						if (dt.Rows.Count > 0 && dt.Columns.Contains(ValueMember) && dt.Columns.Contains(DisplayMember) && !string.IsNullOrEmpty(_nullText))
						{
							DataRow firstRow = dt.NewRow();
							firstRow[DisplayMember] = _nullText;
                            firstRow[ValueMember] = "";
                            dt.Rows.InsertAt(firstRow, 0);
						}

						if (Properties.ReadOnly && dt.Rows.Count > 0 && dt.Columns.Contains(ValueMember))
						{
							this.EditValue = dt.Rows[0][ValueMember];
						}
					}
					else if (value.GetType() == typeof(IList))
					{
						_recordCount = ((IList)value).Count;
					}
				}
				else
				{
					_recordCount = 0;
				}

				this.EndUpdate();
			}
		}

		public string ValueMember
		{
			get { return this.Properties.ValueMember; }
			set { this.Properties.ValueMember = value; }
		}

		public string DisplayMember
		{
			get { return this.Properties.DisplayMember; }
			set { this.Properties.DisplayMember = value; }
		}

		public LookUpColumnInfoCollection Columns
		{
			get { return this.Properties.Columns; }
		}

		public string NullText
		{
			get { return this.Properties.NullText; }
			set { this.Properties.NullText = value; }
		}

		public int RowCount
		{
			get { return this._recordCount; }
		}

		public int SelectedIndex
		{
			get { return this.ItemIndex; }
			set {
				DataTable dt = (DataTable)this.DataSource;
				if (dt != null)
				{
					this.ItemIndex = value;
					this.EditValue = dt.Rows[value][ValueMember];
				}				
			}
		}

		public object EditRef1Value
		{
			get
			{
				try
				{
					object data = this.GetSelectedDataRow();
					if (data == null || ((DataRowView)data).Row["REF1"] == null)
					{
						return null;
					}
					else
					{
						return ((DataRowView)data).Row["REF1"];
					}
				}
				catch
				{
					return null;
				}
			}
		}

		public object EditRef2Value
		{
			get
			{
				try
				{
					object data = this.GetSelectedDataRow();
					if (data == null || ((DataRowView)data).Row["REF2"] == null)
					{
						return null;
					}
					else
					{
						return ((DataRowView)data).Row["REF2"];
					}
				}
				catch
				{
					return null;
				}
			}
		}

		public object EditRef3Value
		{
			get
			{
				try
				{
					object data = this.GetSelectedDataRow();
					if (data == null || ((DataRowView)data).Row["REF3"] == null)
					{
						return null;
					}
					else
					{
						return ((DataRowView)data).Row["REF3"];
					}
				}
				catch
				{
					return null;
				}
			}
		}

		#endregion

		//---------------------------------------------------------------------
		// Init    : 초기화
		//---------------------------------------------------------------------
		public void Init()
		{
			Properties.BestFitMode = BestFitMode.BestFit;
			Properties.SearchMode = SearchMode.AutoComplete;
			Properties.AutoSearchColumnIndex = 1;
			Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
			NullText = "";
		}

		public void Clear()
		{
			this.EditValue = null;
		}
		
		public void ClearDeleteButton()
		{
			foreach (var item in this.Properties.Buttons.OfType<EditorButton>().ToList().Where(button => button.Kind == ButtonPredefines.Delete))
			{
				this.Properties.Buttons.RemoveAt(item.Index);
			}
		}

		private void AddDeleteButton()
		{
			foreach (var item in this.Properties.Buttons.OfType<EditorButton>().ToList().Where(button => button.Kind == ButtonPredefines.Delete))
			{
				this.Properties.Buttons.RemoveAt(item.Index);
			}

			this.Properties.Buttons.Add(new EditorButton() { Kind = ButtonPredefines.Delete });
			this.ButtonClick += LookUpEditEx_ButtonClick;
		}

		void LookUpEditEx_ButtonClick(object sender, ButtonPressedEventArgs e)
		{
			if (e.Button.Kind == ButtonPredefines.Delete)
			{
				this.EditValue = null;
			}
		}

		//---------------------------------------------------------------------
		// AddColumn    : 필드 추가
		//---------------------------------------------------------------------

		#region AddColumn
		public void AddColumn(string fieldName)
		{
			AddColumn(fieldName, ResourceHandler.GetColumnCaption(fieldName));
		}
		public void AddColumn(string fieldName, string caption)
		{
			this.Properties.Columns.Add(new LookUpColumnInfo()
			{
				FieldName = fieldName,
				Caption = caption
			});
		}
		#endregion

		//---------------------------------------------------------------------
		// AddColumns   : 필드배열 추가
		//---------------------------------------------------------------------
		#region AddColumns
		public void AddColumns(string[] columns)
		{
			if (columns != null)
			{
				foreach (string col in columns)
				{
					AddColumn(col);
				}
			}
		}
		#endregion

		//---------------------------------------------------------------------
		// Set ValueMember & DisplayMember
		//---------------------------------------------------------------------
		public void SetValueAndDisplayMember(string valueMember, string displayMember)
		{
			if (!String.IsNullOrEmpty(valueMember))
				ValueMember = valueMember;
			if (!String.IsNullOrEmpty(displayMember))
				DisplayMember = displayMember;
		}

		public void SetDefault(bool bDeleteButtonVisible = true)
		{
			Init();
			Columns.Clear();
			SetValueAndDisplayMember("ID", "NM");
			AddColumns(new string[] { "ID", "NM", "REF1", "REF2", "REF3" });
			Columns["ID"].Visible = false;
			Columns["REF1"].Visible = false;
			Columns["REF2"].Visible = false;
			Columns["REF3"].Visible = false;

			ClearDeleteButton();
			if (bDeleteButtonVisible)
				AddDeleteButton();
		}

		public void SetNullText(string text)
		{
			SetDefault();
			Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
			Properties.NullText = text;
			this._nullText = text;
		}
		public void SetNullText()
		{
			SetNullText("None");
		}

		//---------------------------------------------------------------------
		// BindData     : 데이터 바인딩
		//---------------------------------------------------------------------
		public void BindData()
		{
			return;
		}

		public int GetRowCount()
		{
			return this.Properties.DropDownRows;
		}

		public int GetSelectedIndex()
		{
			return this.ItemIndex;
		}

		public void SetSelectedIndex(int index)
		{
			this.ItemIndex = index;
		}

		public void SetForeColor(Color color)
		{
			Properties.Appearance.Options.UseForeColor = true;
			Properties.Appearance.ForeColor = color;
		}

		public void SetEnable(bool bEnable = false, Color? backColor = null)
		{
			mIsEnable = bEnable;
			Properties.AllowFocused = bEnable;
			Properties.ReadOnly = !bEnable;

			if (backColor != null)
			{
				Properties.Appearance.Options.UseBackColor = true;
				Properties.Appearance.BackColor = (Color)backColor;
			}

			if (bEnable == false)
			{
				Properties.Appearance.Options.UseBackColor = false;
				Properties.Appearance.Options.UseForeColor = false;
			}

			if (Properties.Buttons.Count > 0)
			{
				foreach (EditorButton btn in Properties.Buttons)
				{
					btn.Visible = bEnable;
				}
			}
		}

		protected override void OnEnter(EventArgs e)
		{
			if (!this.Properties.ReadOnly && this.Enabled)
				this.BackColor = SkinLib.HighlightBackColor();
			base.OnEnter(e);
		}
		protected override void OnLeave(EventArgs e)
		{
			if (!this.Properties.ReadOnly && this.Enabled)
				this.BackColor = SkinLib.BackColor();
			base.OnLeave(e);
		}
	}
}
