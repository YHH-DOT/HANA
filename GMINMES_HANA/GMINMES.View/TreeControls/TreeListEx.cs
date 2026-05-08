
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Columns;
using DevExpress.XtraTreeList.Nodes;
using GMINMES.Util.Handler;
using GMINMES.View.Handler;

namespace GMINMES.View.TreeControls
{
	[ToolboxItem(true)]
    public partial class TreeListEx : TreeList
    {
		
        //------------------------------------------------------------------------------
        // Constructor
        //------------------------------------------------------------------------------
        #region Constructor
        public TreeListEx()
        {
            InitializeComponent();
            Initialize();
        }

        public TreeListEx(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
            Initialize();
        }
        #endregion

        //------------------------------------------------------------------------------
        // Initialize
        //------------------------------------------------------------------------------
        public void Initialize()
        {
			try
			{
				this.BeforeCheckNode += TreeListEx_BeforeCheckNode;

				OptionsView.EnableAppearanceEvenRow = true;
				OptionsView.EnableAppearanceOddRow = true;
				OptionsView.AutoWidth = false;
				OptionsBehavior.AllowExpandOnDblClick = false;
				OptionsBehavior.PopulateServiceColumns = true;
				OptionsSelection.EnableAppearanceFocusedRow = true;
				//SetFocusedRowBackColor(Color.Gold);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
        }

        public void SetColumnBackColor(string fieldName, Color color)
        {
            Columns[fieldName].AppearanceCell.Options.UseBackColor = true;
            Columns[fieldName].AppearanceCell.BackColor = color;
        }

        public void SetColumnForeColor(string fieldName, Color color)
        {
            Columns[fieldName].AppearanceCell.Options.UseForeColor = true;
            Columns[fieldName].AppearanceCell.ForeColor = color;
        }

        public void SetFocusedRowBackColor(Color color)
        {
            Appearance.FocusedRow.Options.UseBackColor = true;
            Appearance.FocusedRow.BackColor = color;
        }

        //------------------------------------------------------------------------------
        // Event
        //------------------------------------------------------------------------------
        void TreeListEx_BeforeCheckNode(object sender, CheckNodeEventArgs e)
        {
            //BeginUpdate();
            //ToggleChildren(e.Node, e.State);
            //EndUpdate();
        }
        private void ToggleChildren(TreeListNode parent, CheckState check)
        {
            foreach (var treeListNode in parent.Nodes.Cast<TreeListNode>())
            {
                this.SetNodeCheckState(treeListNode, check);
                if (treeListNode.HasChildren)
                    ToggleChildren(treeListNode, check);
            }
        }

        //------------------------------------------------------------------------------
        // AddColumn Method
        //------------------------------------------------------------------------------
        #region AddColumn
        public TreeListColumn AddColumn()
        {
            return Columns.Add();
        }
        public TreeListColumn AddColumn(string fieldName, string caption, HorzAlignment align, FormatType formatType, string formatString, bool visible, bool readOnly, int width)
        {
            try
            {
                //------------------------------------------------------------------
                // 캡션값이 없다면 리소스에서 해당 필드명에 해당되는 캡션값을 읽어온다.
                //------------------------------------------------------------------
                if (String.IsNullOrEmpty(caption))
                    caption = DomainResourceHandler.GetFieldName(fieldName.ToUpper()).Trim().Replace(" ", "");
				//caption = ResourceHandler.GetColumnCaption(fieldName).Trim().Replace(" ", "");

                //------------------------------------------------------------------
                // 그리드 컬럼 생성
                //------------------------------------------------------------------
                TreeListColumn col = AddColumn();

                col.Name = "COL_" + fieldName.ToUpper();
                col.AppearanceCell.Options.UseTextOptions = true;
                col.AppearanceCell.TextOptions.HAlignment = align;
                col.Caption = caption;
                col.CustomizationCaption = caption;
                col.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
                col.FieldName = fieldName;

                //------------------------------------------------------------------
                // Display Format 설정
                //------------------------------------------------------------------
                col.Format.FormatType = formatType;
                if (!String.IsNullOrEmpty(formatString))
                {
                    col.Format.FormatString = formatString;
                }
                else
                {
                    //Display Format을 설정하지 않았다면 자동으로 설정한다.
                    //필드명 규칙에 따라 생성한다.
                    if (fieldName.EndsWith("_DTM"))
                    {
                        col.Format.FormatType = FormatType.DateTime;
                        col.Format.FormatString = "yyyy.MM.dd HH:mm";
                    }
					else if (fieldName.EndsWith("_DATE"))
					{
						col.Format.FormatType = FormatType.DateTime;
						col.Format.FormatString = "yyyy.MM.dd";
					}
                    else if (fieldName.EndsWith("_AMT"))
                    {
                        col.Format.FormatType = FormatType.Numeric;
                        col.Format.FormatString = "#,##0";
                    }
                    else if (fieldName.EndsWith("_CNT"))
                    {
                        col.Format.FormatType = FormatType.Numeric;
                        col.Format.FormatString = "#,##0";
                    }
                }
                if (Editable == false || readOnly)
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
                    col.VisibleIndex = Columns.Count;

                return col;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
        public TreeListColumn AddColumn(string fieldName)
        {
            return AddColumn(fieldName, null, HorzAlignment.Near, FormatType.None, null, true, true, 0);
        }
        public TreeListColumn AddColumn(string fieldName, bool visible)
        {
            return AddColumn(fieldName, null, HorzAlignment.Near, FormatType.None, null, visible, true, 0);
        }
        public TreeListColumn AddColumn(string fieldName, string caption)
        {
            return AddColumn(fieldName, caption, HorzAlignment.Near, FormatType.None, null, true, true, 0);
        }
        public TreeListColumn AddColumn(string fieldName, HorzAlignment align)
        {
            return AddColumn(fieldName, null, align, FormatType.None, null, true, true, 0);
        }
        public TreeListColumn AddColumn(string fieldName, HorzAlignment align, bool readOnly)
        {
            return AddColumn(fieldName, null, align, FormatType.None, null, true, readOnly, 0);
        }
        public TreeListColumn AddColumn(string fieldName, HorzAlignment align, FormatType formatType, string formatString)
        {
            return AddColumn(fieldName, null, align, formatType, formatString, true, true, 0);
        }
        public TreeListColumn AddColumn(string fieldName, string caption, bool visible)
        {
            return AddColumn(fieldName, caption, HorzAlignment.Near, FormatType.None, null, visible, true, 0);
        }
        public TreeListColumn AddColumn(string fieldName, string caption, HorzAlignment align)
        {
            return AddColumn(fieldName, caption, align, FormatType.None, null, true, true, 0);
        }
        public TreeListColumn AddColumn(string fieldName, string caption, HorzAlignment align, FormatType formatType, string formatString)
        {
            return AddColumn(fieldName, caption, align, formatType, formatString, true, true, 0);
        }
        #endregion

		#region SetFormat
		public void SetFormat(int colIndex, FormatType formatType, string formatString)
		{
			Columns[colIndex].Format.FormatType = formatType;
			Columns[colIndex].Format.FormatString = formatString;
		}
		public void SetFormat(string fieldName, FormatType formatType, string formatString)
		{
			Columns[fieldName].Format.FormatType = formatType;
			Columns[fieldName].Format.FormatString = formatString;
		}
		#endregion

		#region SetWidth
		/// <summary>
		/// 컬럼의 Width를 조정합니다.
		/// </summary>
		/// <param name="colIndex">컬럼ID</param>
		/// <param name="width">Width</param>
		public void SetWidth(int colIndex, int width)
		{
			Columns[colIndex].Width = width;
			Columns[colIndex].OptionsColumn.FixedWidth = true;
		}
		/// <summary>
		/// 컬럼의 Width를 조정합니다.
		/// </summary>
		/// <param name="fieldName">필드명</param>
		/// <param name="width">Width</param>
		public void SetWidth(string fieldName, int width)
		{
			Columns[fieldName].Width = width;
			Columns[fieldName].OptionsColumn.FixedWidth = true;
		}
        #endregion

        #region SetVisible
        public void SetVisible(bool visible, params string[] columns)
        {
            foreach (string col in columns)
            {
                this.Columns[col].Visible = visible;
            }

        }
        public void SetVisible(bool visible, params int[] columns)
        {
            foreach (int col in columns)
            {
                this.Columns[col].Visible = visible;
            }
        }

        #endregion

        #region SetHorzAlign
        public void SetHorzAlign(int colIndex, HorzAlignment hAlign)
		{
			Columns[colIndex].AppearanceCell.Options.UseTextOptions = true;
			Columns[colIndex].AppearanceCell.TextOptions.HAlignment = hAlign;
		}
		public void SetHorzAlign(string fieldName, HorzAlignment hAlign)
		{
			Columns[fieldName].AppearanceCell.Options.UseTextOptions = true;
			Columns[fieldName].AppearanceCell.TextOptions.HAlignment = hAlign;
		}
		#endregion

		//------------------------------------------------------------------------------
        // SortOptions
        //------------------------------------------------------------------------------
        public void Sort(string[] columns, SortOrder[] sortOrder)
        {
            if (columns == null)
                return;

            this.BeginSort();

            for (int i = 0; i < columns.Length; i++)
            {
                if (sortOrder == null || sortOrder.Length < (i + 1))
                    this.Columns[columns[i]].SortOrder = SortOrder.Ascending;
                else
                    this.Columns[columns[i]].SortOrder = sortOrder[i];
            }

            this.EndSort();
        }

		//Node 레벨별로 확장하기
        public void ExpandLevel(int level)
        {
            foreach (TreeListNode node in this.Nodes)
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
