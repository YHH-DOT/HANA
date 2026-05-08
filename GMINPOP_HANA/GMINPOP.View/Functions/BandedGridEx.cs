
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils;
using DevExpress.Data;

using GMINPOP.View.Handler;
using DevExpress.XtraGrid;
using System.Drawing;
using DevExpress.XtraBars.Docking2010.Views;

namespace GMINPOP.View
{
	public static class BandedGridEx
	{
		public static void InitEx(this AdvBandedGridView view)
		{
			view.OptionsBehavior.ReadOnly = true;
			view.OptionsBehavior.Editable = false;
			view.OptionsView.ColumnAutoWidth = false;
			view.OptionsSelection.MultiSelect = true;
			view.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CellSelect;
			view.OptionsSelection.EnableAppearanceFocusedCell = true;
			view.OptionsSelection.EnableAppearanceFocusedRow = true;
			view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
			view.OptionsView.ShowFooter = false;
			view.OptionsView.ShowGroupPanel = false;
		}

		public static BandedGridColumn AddColumnEx(this BandedGridView view,
			string fieldName
		 , string caption = null
		 , HorzAlignment align = HorzAlignment.Near
		 , FormatType formatType = FormatType.None
		 , string formatString = null
		 , bool bVisible = true
		 , bool bReadonly = true
		 , bool bSummary = false
		 , SummaryItemType summaryType = SummaryItemType.Sum
		 , bool bGroup = false
		 , int width = 0)
		{
			try
			{
				BandedGridColumn col = new BandedGridColumn();

				col.Name = view.Name + "_" + fieldName;

				if (String.IsNullOrEmpty(caption))
				{
					caption = DomainResourceHandler.GetFieldName(fieldName.ToUpper()).Trim().Replace(" ", "");
				}

				col.AppearanceCell.Options.UseTextOptions = true;
				col.AppearanceCell.TextOptions.HAlignment = align;
				col.OptionsColumn.AllowMerge = DefaultBoolean.False;
				col.Caption = caption;
				col.CustomizationCaption = caption;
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


				if (bSummary)
				{
					col.SummaryItem.SummaryType = summaryType;
					col.SummaryItem.FieldName = fieldName;
					if (formatString != "")
					{
						if (formatString.IndexOf("{") > 0)
						{
							col.SummaryItem.DisplayFormat = formatString;
						}
						else
						{
							col.SummaryItem.DisplayFormat = "{0:" + formatString + "}";
						}
					}

					if (view.OptionsView.ShowGroupPanel && bGroup)
					{
						GridSummaryItem item = new GridSummaryItem();
						item.FieldName = fieldName;
						if (formatString != "")
						{
							if (formatString.IndexOf("{") > 0)
							{
								item.DisplayFormat = formatString;
							}
							else
							{
								item.DisplayFormat = "{0:" + formatString + "}";
							}
						}
						item.SummaryType = SummaryItemType.Sum;
					}
				}

				if (bReadonly || !view.OptionsBehavior.Editable || view.OptionsBehavior.ReadOnly)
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
					col.AppearanceCell.Options.UseBackColor = true;
					col.AppearanceCell.BackColor = Color.AntiqueWhite;
					col.AppearanceCell.BackColor2 = Color.AntiqueWhite;
				}

				if (width > 0)
				{
					col.OptionsColumn.AllowSize = false;
					col.Width = width;
				}

				col.Visible = bVisible;
				if (bVisible)
					col.VisibleIndex = view.Columns.Count;

				view.Columns.Add(col);
				return col;
			}
			catch (Exception ex)
			{
				throw (ex);
			}
		}

		public static BandedGridColumn AddColumnEx(this AdvBandedGridView view,
			string fieldName
		 , string caption=null
		 , HorzAlignment align= HorzAlignment.Near
		 , FormatType formatType = FormatType.None
		 , string formatString = null
		 , bool bVisible = true
		 , bool bReadonly = true
		 , bool bSummary = false
		 , SummaryItemType summaryType = SummaryItemType.Sum
		 , bool bGroup = false
		 , int width = 0)
		{
			try
			{
				BandedGridColumn col = new BandedGridColumn();

				col.Name = view.Name + "_" + fieldName;

				if (String.IsNullOrEmpty(caption))
				{
					caption = DomainResourceHandler.GetFieldName(fieldName.ToUpper()).Trim().Replace(" ", "");
				}

				col.AppearanceCell.Options.UseTextOptions = true;
				col.AppearanceCell.TextOptions.HAlignment = align;
				col.OptionsColumn.AllowMerge = DefaultBoolean.False;
				col.Caption = caption;
				col.CustomizationCaption = caption;
				col.FieldName = fieldName;

				if (formatString != "")
				{
					col.DisplayFormat.FormatString = formatString;
					col.GroupFormat.FormatString = formatString;
				}
				col.DisplayFormat.FormatType = formatType;
				col.GroupFormat.FormatType = formatType;

				if (bSummary)
				{
					col.SummaryItem.SummaryType = summaryType;
					col.SummaryItem.FieldName = fieldName;
					if (formatString != "")
					{
						if (formatString.IndexOf("{") > 0)
						{
							col.SummaryItem.DisplayFormat = formatString;
						}
						else
						{
							col.SummaryItem.DisplayFormat = "{0:" + formatString + "}";
						}
					}

					if (view.OptionsView.ShowGroupPanel && bGroup)
					{
						GridSummaryItem item = new GridSummaryItem();
						item.FieldName = fieldName;
						if (formatString != "")
						{
							if (formatString.IndexOf("{") > 0)
							{
								item.DisplayFormat = formatString;
							}
							else
							{
								item.DisplayFormat = "{0:" + formatString + "}";
							}
						}
						item.SummaryType = SummaryItemType.Sum;
					}
				}

				if (bReadonly || !view.OptionsBehavior.Editable || view.OptionsBehavior.ReadOnly)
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
					col.AppearanceCell.Options.UseBackColor = true;
					col.AppearanceCell.BackColor = Color.AntiqueWhite;
					col.AppearanceCell.BackColor2 = Color.AntiqueWhite;
				}

				if (width > 0)
				{
					col.OptionsColumn.AllowSize = false;
					col.Width = width;
				}

				col.Visible = bVisible;
				if (bVisible)
					col.VisibleIndex = view.Columns.Count;

				view.Columns.Add(col);
				return col;
			}
			catch (Exception ex)
			{
				throw (ex);
			}
		}

		public static void SetMergeEx(this AdvBandedGridView view, params string[] columns)
		{
			foreach (string col in columns)
			{
				view.Columns[col].OptionsColumn.AllowMerge = DefaultBoolean.True;
			}
		}
		public static void SetMergeEx(this AdvBandedGridView view, params int[] columns)
		{
			foreach (int col in columns)
			{
				view.Columns[col].OptionsColumn.AllowMerge = DefaultBoolean.True;
			}
		}

		public static void SetGridBandEx(this AdvBandedGridView view, string bandCaption, params string[] columns)
		{
			var gridBand = new GridBand();
			gridBand.Caption = bandCaption;
			int nrOfColumns = columns.Length;
			BandedGridColumn[] bandedColumns = new BandedGridColumn[nrOfColumns];
			for (int i = 0; i < nrOfColumns; i++)
			{
				bandedColumns[i] = (BandedGridColumn)view.Columns.AddField(columns[i]);
				bandedColumns[i].OwnerBand = gridBand;
				bandedColumns[i].Visible = true;
			}
		}

		public static void SetGridBandAddedEx(this AdvBandedGridView view, string bandCaption, params string[] columns)
		{
			GridBand firstBand = null;
			
			for (int i = 0; i < columns.Length; i++)
			{
				if (i == 0)
				{
					firstBand = view.Columns[columns[i]].OwnerBand;
				}
				else
				{
					view.Columns[columns[i]].OwnerBand.Visible = false;
				}
			}
			firstBand.Caption = bandCaption;
			firstBand.OptionsBand.ShowCaption = true;
			firstBand.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
			foreach (string fieldName in columns)
			{
				view.Columns[fieldName].OwnerBand = firstBand;
				view.Columns[fieldName].Visible = true;
			}
		}

		public static void SetGridBandAddedEx(this GridView baseView, string bandCaption, string bandName = "", params string[] columns)
		{
			if (baseView is AdvBandedGridView)
			{
				AdvBandedGridView view = baseView as AdvBandedGridView;
				GridBand firstBand = null;
				for (int i = 0; i < columns.Length; i++)
				{
					if (i == 0)
					{
						firstBand = view.Columns[columns[i]].OwnerBand;
					}
					else
					{
						view.Columns[columns[i]].OwnerBand.Visible = false;
					}
				}
				firstBand.Name = bandName;
				firstBand.Caption = bandCaption;
				firstBand.OptionsBand.ShowCaption = true;
				firstBand.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
				foreach (string fieldName in columns)
				{
					view.Columns[fieldName].OwnerBand = firstBand;
				}
			}
			else if (baseView is BandedGridView)
			{
				BandedGridView view = baseView as BandedGridView;
				GridBand firstBand = null;

				for (int i = 0; i < columns.Length; i++)
				{
					if (i == 0)
					{
						firstBand = view.Columns[columns[i]].OwnerBand;
					}
					else
					{
						view.Columns[columns[i]].OwnerBand.Visible = false;
					}
				}
				firstBand.Name = bandName;
				firstBand.Caption = bandCaption;
				firstBand.OptionsBand.ShowCaption = true;
				firstBand.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
				foreach (string fieldName in columns)
				{
					view.Columns[fieldName].OwnerBand = firstBand;
				}
			}
			
		}
	}
}
