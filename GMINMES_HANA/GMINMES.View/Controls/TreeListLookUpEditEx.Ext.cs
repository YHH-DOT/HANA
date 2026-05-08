
using System;
using System.Collections.Generic;
using DevExpress.XtraTreeList.Columns;
using GMINMES.Util.Handler;
using DevExpress.XtraTreeList.Nodes;
using System.Data;

namespace GMINMES.View.Controls
{
    public partial class TreeListLookUpEditEx
    {
		private string mNullText = String.Empty;

        //-----------------------------------------------------------------------------------
        // 속성정의
        //-----------------------------------------------------------------------------------
        #region Extended Properties
        public string ParentFieldName
        {
            get { return this.Properties.TreeList.ParentFieldName; }
            set { this.Properties.TreeList.ParentFieldName = value; }
        }

        public string KeyFieldName
        {
            get { return this.Properties.TreeList.KeyFieldName; }
            set { this.Properties.TreeList.KeyFieldName = value; }
        }

        public string DisplayMember
        {
            get { return this.Properties.DisplayMember; }
            set { this.Properties.DisplayMember = value; }
        }

        public string ValueMember
        {
            get { return this.Properties.ValueMember; }
            set { this.Properties.ValueMember = value; }
        }

        public object DataSource
        {
            get { return this.Properties.TreeList.DataSource; }
            set
            {
                this.Properties.TreeList.DataSource = value;
                if (value != null)
                {
					if (!String.IsNullOrEmpty(this.mNullText) && value.GetType() == typeof(DataTable))
					{
						DataTable dt = (DataTable)value;
						if (dt.Columns.Contains(ValueMember) && dt.Columns.Contains(DisplayMember))
						{
							DataRow firstRow = dt.NewRow();							
							firstRow[DisplayMember] = this.mNullText;
							dt.Rows.InsertAt(firstRow, 0);
						}
					}

                    BestFitColumns();
					ExpandLevel(1);
                }
            }
        }

		public object EditRef1Value
		{
			get
			{
				if (((DataTable)this.DataSource).Columns.Contains("REF1"))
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
				else
					return null;
			}
		}

		public object EditRef2Value
		{
			get
			{
				if (((DataTable)this.DataSource).Columns.Contains("REF2"))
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
				else
					return null;
			}
		}

		public object EditRef3Value
		{
			get
			{
				if (((DataTable)this.DataSource).Columns.Contains("REF3"))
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
				else
					return null;
			}
		}

        public bool ShowColumns
        {
            get { return this.Properties.TreeList.OptionsView.ShowColumns; }
            set { this.Properties.TreeList.OptionsView.ShowColumns = value; }
        }
        public TreeListColumnCollection Columns
        {
            get { return this.Properties.TreeList.Columns; }
        }
        #endregion

        //-----------------------------------------------------------------------------------
        // 초기화
        //---------------------------------------------------------------------------------
        #region Initialize
        private void Initialize()
        {
            this.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            this.Properties.NullText = "All";
            this.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit;
            this.Properties.TreeList.OptionsView.ShowColumns = false;
			this.Properties.TreeList.OptionsView.ShowHorzLines = false;
			this.Properties.TreeList.OptionsView.ShowVertLines = false;			
        }
        #endregion

        //-----------------------------------------------------------------------------------
        // 컬럼추가
        //-----------------------------------------------------------------------------------
        public void AddColumn(string fieldName)
        {
            AddColumn(fieldName, ResourceHandler.GetColumnCaption(fieldName), true);
        }
        public void AddColumn(string fieldName, bool visible)
        {
            AddColumn(fieldName, ResourceHandler.GetColumnCaption(fieldName), visible);
        }
        public void AddColumn(string fieldName, string caption)
        {
            AddColumn(fieldName, caption, true);
        }
        public void AddColumn(string fieldName, string caption, bool visible)
        {
            TreeListColumn col = this.Properties.TreeList.Columns.AddField(fieldName);
            col.Caption = caption;
            col.Visible = visible;
        }

        public void BestFitColumns()
        {
            this.Properties.TreeList.BestFitColumns();
        }

        public void ExpandAll()
        {
            this.Properties.TreeList.ExpandAll();
        }

		public void SetDefault()
		{
			Initialize();			
			AddColumn("NM");
			AddColumn("ID", false);
			AddColumn("PID", false);
			AddColumn("REF1", false);
			AddColumn("REF2", false);
			AddColumn("REF3", false);
			ValueMember = "ID";
			DisplayMember = "NM";
			ParentFieldName = "PID";
			KeyFieldName = "ID";
		}

		public void SetNullText(string text)
		{
			Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
			Properties.NullText = text;
			this.mNullText = text;
		}

		public void ExpandLevel(int level)
		{
			foreach (TreeListNode node in this.Properties.TreeList.Nodes)
			{
				if (node.Level < level)
				{
					node.Expanded = true;
					if (node.HasChildren)
					{
						ExpandLowLevel(node, level);
					}
				}
				else
				{
					node.Expanded = false;
				}
			}
		}
		private void ExpandLowLevel(TreeListNode uNode, int level)
		{
			foreach (TreeListNode node in uNode.Nodes)
			{
				if (node.Level < level)
				{
					node.Expanded = true;
					if (node.HasChildren)
					{
						ExpandLowLevel(node, level);
					}
				}
				else
				{
					node.Expanded = false;
				}
			}
		}
    }
}
