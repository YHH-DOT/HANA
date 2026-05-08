#region DocumentInfomation
/*
 * File			: SearchLookUpEditEx
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 검색룩업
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

using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraEditors.Controls;

using GMINMES.Util.Handler;

namespace GMINMES.View.Controls
{
	[ToolboxItem(true)]
    public partial class SearchLookUpEditEx : SearchLookUpEdit
    {
		public bool mIsEnable = true;
        public SearchLookUpEditEx()
        {
            InitializeComponent();
            this.EnterMoveNextControl = true;
            Initialize();
        }

		//public SearchLookUpEditEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();
		//	Initialize();
		//}

        public void Initialize()
        {
            this.Properties.AddNewValue += Properties_AddNewValue;
        }

        //New Button Click Event Delegate
        void Properties_AddNewValue(object sender, AddNewValueEventArgs e)
        {
            if (NewButtonClicked != null)
                NewButtonClicked(sender, e);
        }
        public event AddNewValueEventHandler NewButtonClicked;

        //---------------------------------------------------------------------
        // Properties    : 추가 속성
        //---------------------------------------------------------------------
        public object DataSource
        {
            get { return this.Properties.DataSource; }
            set { this.Properties.DataSource = value; }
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

        public GridColumnCollection Columns
        {
            get { return this.Properties.View.Columns; }
        }

        public string NullText
        {
            get { return this.Properties.NullText; }
            set { this.Properties.NullText = value; }
        }

        public bool ShowNewButton
        {
            get { return this.Properties.ShowAddNewButton; }
            set { this.Properties.ShowAddNewButton = value; }
        }

        //---------------------------------------------------------------------
        // Init    : 초기화
        //---------------------------------------------------------------------
        public void Init()
        {
            Properties.BestFitMode = BestFitMode.BestFit;
            NullText = "[NONE]";
        }

        //---------------------------------------------------------------------
        // AddColumn    : 필드 추가
        //---------------------------------------------------------------------
        public void AddColumn(string fieldName)
        {
            AddColumn(fieldName, ResourceHandler.GetColumnCaption(fieldName));
        }
        public void AddColumn(string fieldName, string caption)
        {
            this.Properties.View.Columns.Add(new GridColumn() 
            { 
                FieldName = fieldName,
                Caption = caption
            });
        }

        //---------------------------------------------------------------------
        // AddColumns   : 필드배열 추가
        //---------------------------------------------------------------------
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

        //---------------------------------------------------------------------
        // BindData     : 데이터 바인딩
        //---------------------------------------------------------------------
        public void BindData()
        {
            return;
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
    }
}
