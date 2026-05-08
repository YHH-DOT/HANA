#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;

using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraEditors.Controls;

using GMINPOP.Win.Utils;
using System.Windows.Forms;
using DevExpress.XtraGrid;
using GMINPOP.Util;
using GMINPOP.View.Bases;
#endregion

namespace GMINPOP.View.GridControls
{
	partial class GridEx
	{
		#region // Variables ////////////////////////////////////////////////////////
		/// <summary>
		/// CellValueChanged 이벤트 UpdateCurrentRow 여부
		/// </summary>
		public bool isCellValueChangedUpdateCurrentRow = true;
		public bool isEditableRowCellStyle = true;

		#endregion

		private void InitializeEvents()
		{
			//View에 대한 이벤트 상속
			view.RowCellClick += new RowCellClickEventHandler(view_RowCellClick);
			view.RowClick += new RowClickEventHandler(view_RowClick);
			view.RowCellStyle += new RowCellStyleEventHandler(view_RowCellStyle);
			view.CellValueChanged += new CellValueChangedEventHandler(view_CellValueChanged);
			view.CellValueChanging += new CellValueChangedEventHandler(view_CellValueChanging);
			view.Click += new EventHandler(view_Click);
			view.CustomDrawCell += new RowCellCustomDrawEventHandler(view_CustomDrawCell);
			view.CustomRowCellEdit += new CustomRowCellEditEventHandler(view_CustomRowCellEdit);
			view.DataSourceChanged += new EventHandler(view_DataSourceChanged);
			view.FocusedColumnChanged += new FocusedColumnChangedEventHandler(view_FocusedColumnChanged);
			view.FocusedRowChanged += new FocusedRowChangedEventHandler(view_FocusedRowChanged);
			view.GridMenuItemClick += new GridMenuItemClickEventHandler(view_GridMenuItemClick);
			view.PrintExportProgress += new ProgressChangedEventHandler(view_PrintExportProgress);
			view.PrintInitialize += new PrintInitializeEventHandler(view_PrintInitialize);
			view.RowStyle += new RowStyleEventHandler(view_RowStyle);
			view.SelectionChanged += new SelectionChangedEventHandler(view_SelectionChanged);
			view.ValidateRow += new ValidateRowEventHandler(view_ValidateRow);
			view.MouseDown += view_MouseDown;

            //그리드에 대한 이벤트 상속
            grid.HandleCreated += new EventHandler(grid_HandleCreated);
			grid.HandleDestroyed += new EventHandler(grid_HandleDestroyed);
			grid.DataSourceChanged += new EventHandler(grid_DataSourceChanged);
		}

        #region // view_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        void view_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			GridView view = sender as GridView;
			GridHitInfo hi = view.CalcHitInfo(e.Location);

			if (hi.InRowCell)
			{
				if (hi.Column.RealColumnEdit.GetType() == typeof(RepositoryItemButtonEdit))
				{
					view.FocusedRowHandle = hi.RowHandle;
					view.FocusedColumn = hi.Column;
					view.ShowEditor();
					ButtonEdit edit = (view.ActiveEditor as ButtonEdit);
					if (edit == null)
						return;
					Point p = view.GridControl.PointToScreen(e.Location);
					p = edit.PointToClient(p);
					EditHitInfo ehi = (edit.GetViewInfo() as ButtonEditViewInfo).CalcHitInfo(p);
					if (ehi.HitTest == EditHitTest.Button)
					{
						EditorButtonObjectInfoArgs args = ehi.HitObject as EditorButtonObjectInfoArgs;
						MethodInfo PerformClickMethod = typeof(RepositoryItemButtonEdit).GetMethod("RaiseButtonClick", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
						PerformClickMethod.Invoke(hi.Column.RealColumnEdit, new object[] { new ButtonPressedEventArgs(args.Button) });
						((DevExpress.Utils.DXMouseEventArgs)e).Handled = true;
					}
				}
				else if (hi.Column.RealColumnEdit.GetType() == typeof(RepositoryItemLookUpEdit))
				{
					view.FocusedRowHandle = hi.RowHandle;
					view.FocusedColumn = hi.Column;
					view.ShowEditor();
					LookUpEdit edit = (view.ActiveEditor as LookUpEdit);
					if (edit == null)
						return;
					Point p = view.GridControl.PointToScreen(e.Location);
					p = edit.PointToClient(p);
					EditHitInfo ehi = (edit.GetViewInfo() as ButtonEditViewInfo).CalcHitInfo(p);
					if (ehi.HitTest == EditHitTest.Button)
					{
						edit.ShowPopup();
						((DevExpress.Utils.DXMouseEventArgs)e).Handled = true;
					}
				}
				else if (hi.Column.RealColumnEdit.GetType() == typeof(RepositoryItemDateEdit))
				{
					view.FocusedRowHandle = hi.RowHandle;
					view.FocusedColumn = hi.Column;
					view.ShowEditor();
					DateEdit edit = (view.ActiveEditor as DateEdit);
					if (edit == null)
						return;
					Point p = view.GridControl.PointToScreen(e.Location);
					p = edit.PointToClient(p);
					EditHitInfo ehi = (edit.GetViewInfo() as ButtonEditViewInfo).CalcHitInfo(p);
					if (ehi.HitTest == EditHitTest.Button)
					{
						edit.ShowPopup();
						((DevExpress.Utils.DXMouseEventArgs)e).Handled = true;
					}
				}
				else if (hi.Column.RealColumnEdit.GetType() == typeof(RepositoryItemSpinEdit))
				{
					view.FocusedRowHandle = hi.RowHandle;
					view.FocusedColumn = hi.Column;
					view.ShowEditor();
					SpinEdit edit = (view.ActiveEditor as SpinEdit);
					if (edit == null)
						return;
					Point p = view.GridControl.PointToScreen(e.Location);
					p = edit.PointToClient(p);
					EditHitInfo ehi = (edit.GetViewInfo() as ButtonEditViewInfo).CalcHitInfo(p);
					if (ehi.HitTest == EditHitTest.Button)
					{
						if ((ehi.HitObject as EditorButtonObjectInfoArgs).Button.Kind == ButtonPredefines.SpinUp)
						{
							edit.Value += edit.Properties.Increment;
						}
						else if ((ehi.HitObject as EditorButtonObjectInfoArgs).Button.Kind == ButtonPredefines.SpinDown)
						{
							edit.Value -= edit.Properties.Increment;
						}

						((DevExpress.Utils.DXMouseEventArgs)e).Handled = true;
					}
				}
                //else if (hi.Column.RealColumnEdit.GetType() == typeof(RepositoryItemTextEdit))
                //{
                //    view.FocusedRowHandle = hi.RowHandle;
                //    view.FocusedColumn = hi.Column;
                //    view.ShowEditor();

                //    if (hi.Column.ReadOnly == false)
                //    {
                //        RepositoryItemTextEdit editor = hi.Column.RealColumnEdit as RepositoryItemTextEdit;
                //        TextEdit edit = (view.ActiveEditor as TextEdit);
                //        //hi.Column.RealColumnEdit
                //        if (edit != null && editor != null && hi.Column.GroupFormat.FormatType == DevExpress.Utils.FormatType.Numeric && hi.Column.GroupFormat.FormatString.ToUpper() == "N0")
                //        {
                //            if (GlobalVar.isShowKeypad.GetNullToEmpty() == "Y")
                //            {
                //                if ((this.FindForm() as BaseForm) != null)
                //                {
                //                    Point p = view.GridControl.PointToScreen(e.Location);
                //                    //p = edit.PointToClient(p);

                //                    (this.FindForm() as BaseForm).keypad.Number = edit.EditValue.GetIntNullToZero();
                //                    (this.FindForm() as BaseForm).keypad.Owner = this.FindForm();
                //                    (this.FindForm() as BaseForm).keypad.popControl.ShowPopup(p);
                //                    (this.FindForm() as BaseForm).keypad.Focus();
                //                    (this.FindForm() as BaseForm).keypad.popControl.Focus();
                //                }
                //            }
                //        }
                //    }
                    
                //}
            }
		}
		#endregion

		#region // view_CustomDrawBandHeader Delegate ///////////////////////////////
		void view_CustomDrawBandHeader(object sender, BandHeaderCustomDrawEventArgs e)
		{
			if (CustomDrawBandHeader != null)
				CustomDrawBandHeader(sender, e);

            if (!DesignMode)
            {
                if (e.Band.Caption == "")
                {
                    Rectangle rect = e.Bounds;
                    rect.Height += 2;
                    e.Info.Bounds = rect;
                }
            }
		}
		public event BandHeaderCustomDrawEventHandler CustomDrawBandHeader;
		#endregion

		#region // grid_DataSourceChanged Delegate //////////////////////////////////
		void grid_DataSourceChanged(object sender, EventArgs e)
		{
			if (DataSourceChanged != null)
				DataSourceChanged(sender, e);

			if (grid.DataSource != null && grid.DataSource.GetType() == typeof(DataTable))
			{
				DataTable dt = (grid.DataSource as DataTable);
				if (Editable && misOrgAddColumn)
				{
					if (mOrgAddColumn != null && mOrgAddColumn.Length > 0)
					{
						foreach (string column in mOrgAddColumn)
						{
							if (dt.Columns.Contains(column))
							{
								dt.Columns.Add("ORG_" + column, dt.Columns[column].DataType);

								foreach (DataRow row in dt.Rows)
								{
									row["ORG_" + column] = row[column];
								}
							}
						}
					}
					else
					{
						List<DataColumn> columns = dt.Columns.Cast<DataColumn>().ToList();
						foreach (DataColumn column in columns)
						{
							dt.Columns.Add("ORG_" + column.ColumnName, column.DataType);

							foreach (DataRow row in dt.Rows)
							{
								row["ORG_" + column] = row[column];
							}
						}
					}
				}

				dt.AcceptChanges();
			}

		}
		public event EventHandler DataSourceChanged;
		#endregion

		#region // grid_HandleDestroyed Delegate //////////////////////////////
		void grid_HandleDestroyed(object sender, EventArgs e)
		{
			if (GridHandleDestroyed != null)
				GridHandleDestroyed(sender, e);
		}
		public event EventHandler GridHandleDestroyed;
		#endregion

		#region // grid_HandleCreated Delegate //////////////////////////////////////
		void grid_HandleCreated(object sender, EventArgs e)
		{
			if (GridHandleCreated != null)
				GridHandleCreated(sender, e);
		}
		public event EventHandler GridHandleCreated;
		#endregion

		#region // view_ValidateRow Delegate ////////////////////////////////////////
		void view_ValidateRow(object sender, ValidateRowEventArgs e)
		{
			if (ValidateRow != null)
				ValidateRow(sender, e);
		}
		public event ValidateRowEventHandler ValidateRow;
		#endregion

		#region // view_SelectionChanged Delegate ///////////////////////////////////
		void view_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (SelectionChanged != null)
				SelectionChanged(sender, e);
		}
		public event SelectionChangedEventHandler SelectionChanged;
		#endregion

		#region // view_RowStyle Delegate ///////////////////////////////////////////
		void view_RowStyle(object sender, RowStyleEventArgs e)
		{
			if (RowStyle != null)
				RowStyle(sender, e);
		}
		public event RowStyleEventHandler RowStyle;
		#endregion

		#region // view_PrintInitialize Delegate ////////////////////////////////////
		void view_PrintInitialize(object sender, PrintInitializeEventArgs e)
		{
			if (PrintInitialize != null)
				PrintInitialize(sender, e);
		}
		public event PrintInitializeEventHandler PrintInitialize;
		#endregion

		#region // view_PrintExportProgress Delegate ////////////////////////////////
		void view_PrintExportProgress(object sender, ProgressChangedEventArgs e)
		{
			if (PrintExportProgress != null)
				PrintExportProgress(sender, e);
		}
		public event ProgressChangedEventHandler PrintExportProgress;
		#endregion

		#region // view_GridMenuItemClick Delegate //////////////////////////////////
		void view_GridMenuItemClick(object sender, GridMenuItemClickEventArgs e)
		{
			if (GridMenuItemClick != null)
				GridMenuItemClick(sender, e);
		}
		public event GridMenuItemClickEventHandler GridMenuItemClick;
		#endregion

		#region // view_FocusedRowChanged Delegate //////////////////////////////////
		void view_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
		{
			if (ViewFocusedRowChanged != null)
				ViewFocusedRowChanged(sender, e);
		}
		public event FocusedRowChangedEventHandler ViewFocusedRowChanged;
		#endregion

		#region // view_FocusedColumnChanged Delegate ///////////////////////////////
		void view_FocusedColumnChanged(object sender, FocusedColumnChangedEventArgs e)
		{
			if (FocusedColumnChanged != null)
				FocusedColumnChanged(sender, e);
		}
		public event FocusedColumnChangedEventHandler FocusedColumnChanged;
		#endregion

		#region // view_DataSourceChanged Delegate //////////////////////////////////
		void view_DataSourceChanged(object sender, EventArgs e)
		{
			//이벤트 델리게이트
			if (ViewDataSourceChanged != null)
				ViewDataSourceChanged(sender, e);
		}
		public event EventHandler ViewDataSourceChanged;
		#endregion

		#region // view_CustomRowCellEdit Delegate //////////////////////////////////
		void view_CustomRowCellEdit(object sender, CustomRowCellEditEventArgs e)
		{
			if (CustomRowCellEdit != null)
				CustomRowCellEdit(sender, e);
		}
		public event CustomRowCellEditEventHandler CustomRowCellEdit;
		#endregion

		#region // view_CustomDrawCell //////////////////////////////////////////////
		void view_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
		{
			//그리드 머지가 허용된 경우에는 Highlight 색상을 설정한다.
			if (view.OptionsView.AllowCellMerge)
			{
				GridView gridView = (GridView)sender;
				if (e.RowHandle == gridView.FocusedRowHandle)
				{
					e.Appearance.BackColor = SkinLib.HighlightBackColor();
					e.Appearance.ForeColor = SkinLib.HighlightForeColor();
				}
			}

			if (CustomDrawCell != null)
				CustomDrawCell(sender, e);
		}
		public event RowCellCustomDrawEventHandler CustomDrawCell;
		#endregion

		#region // view_Click Delegate ////////////////////////////////////////
		void view_Click(object sender, EventArgs e)
		{
			if (ViewClick != null)
				ViewClick(sender, e);
		}
		public event EventHandler ViewClick;
		#endregion

		#region // view_CellValueChanging Delegate ////////////////////////////
		void view_CellValueChanging(object sender, CellValueChangedEventArgs e)
		{
			if (CellValueChanging != null)
				CellValueChanging(sender, e);
		}
		public event CellValueChangedEventHandler CellValueChanging;
		#endregion

		#region // view_CellValueChanged Delegate /////////////////////////////
		void view_CellValueChanged(object sender, CellValueChangedEventArgs e)
		{
			if (CellValueChanged != null)
				CellValueChanged(sender, e);

			if (isCellValueChangedUpdateCurrentRow)
				this.grid.MainView.UpdateCurrentRow();
		}
		public event CellValueChangedEventHandler CellValueChanged;
		#endregion

		#region // view_RowCellStyle Delegate ///////////////////////////////////////
		void view_RowCellStyle(object sender, RowCellStyleEventArgs e)
		{
			if (RowCellStyle != null)
				RowCellStyle(sender, e);

			if (isEditableRowCellStyle)
			{
				CellStyle(e);
			}
		}
		public event RowCellStyleEventHandler RowCellStyle;
		public void CellStyle(RowCellStyleEventArgs e)
		{
            try
            {
                #region 주석
                //if (!e.Column.OptionsColumn.ReadOnly)
                //{
                //	e.Appearance.BackColor = GlobalVar.GridEditBackColor;
                //	e.Appearance.ForeColor = SkinLib.GridEditForeColor;

                //	GridViewInfo vi = view.GetViewInfo() as GridViewInfo;
                //	GridDataRowInfo ri = vi.RowsInfo.FindRow(e.RowHandle) as GridDataRowInfo;

                //} 
                #endregion

                GridViewInfo viewInfo = view.GetViewInfo() as GridViewInfo;
                GridDataRowInfo rowInfo = viewInfo.RowsInfo.FindRow(e.RowHandle) as GridDataRowInfo;

                if (rowInfo != null)
                {
                    if (this.MainView.OptionsBehavior.ReadOnly)
                    {
                        if (rowInfo.Cells[e.Column] != null)
                        {

                            if (rowInfo.Cells[e.Column].Editor is RepositoryItemSpinEdit && (rowInfo.Cells[e.Column].Editor as RepositoryItemSpinEdit).Buttons.Count > 0)
                            {
                                (rowInfo.Cells[e.Column].Editor as RepositoryItemSpinEdit).Buttons[0].Visible = false;
                            }
                            else if (rowInfo.Cells[e.Column].Editor is RepositoryItemButtonEdit && (rowInfo.Cells[e.Column].Editor as RepositoryItemButtonEdit).Buttons.Count > 0)
                            {
                                (rowInfo.Cells[e.Column].Editor as RepositoryItemButtonEdit).Buttons[0].Visible = false;
                            }
                            else if (rowInfo.Cells[e.Column].Editor is RepositoryItemLookUpEdit && (rowInfo.Cells[e.Column].Editor as RepositoryItemLookUpEdit).Buttons.Count > 0)
                            {
                                (rowInfo.Cells[e.Column].Editor as RepositoryItemLookUpEdit).Buttons[0].Visible = false;
                            }
                        }
                    }
                    else
                    {
                        if (!e.Column.OptionsColumn.ReadOnly && rowInfo.Cells[e.Column] != null && rowInfo.Cells[e.Column].Editor != null && !rowInfo.Cells[e.Column].Editor.ReadOnly)
                        {
                            e.Appearance.BackColor = SkinLib.GridEditBackColor;
                            e.Appearance.ForeColor = SkinLib.GridEditForeColor;
                            //e.Appearance.BackColor2 = SkinLib.GridEditBorderColor;

                            if (rowInfo.Cells[e.Column] != null)
                            {
                                if (rowInfo.Cells[e.Column].Editor is RepositoryItemSpinEdit && (rowInfo.Cells[e.Column].Editor as RepositoryItemSpinEdit).Buttons.Count > 0)
                                {
                                    (rowInfo.Cells[e.Column].Editor as RepositoryItemSpinEdit).Buttons[0].Visible = true;
                                }
                                else if (rowInfo.Cells[e.Column].Editor is RepositoryItemButtonEdit && (rowInfo.Cells[e.Column].Editor as RepositoryItemButtonEdit).Buttons.Count > 0)
                                {
                                    (rowInfo.Cells[e.Column].Editor as RepositoryItemButtonEdit).Buttons[0].Visible = true;
                                }
                                else if (rowInfo.Cells[e.Column].Editor is RepositoryItemLookUpEdit && (rowInfo.Cells[e.Column].Editor as RepositoryItemLookUpEdit).Buttons.Count > 0)
                                {
                                    (rowInfo.Cells[e.Column].Editor as RepositoryItemLookUpEdit).Buttons[0].Visible = true;
                                }
                            }
                        }
                        else
                        {
                            if (rowInfo.Cells[e.Column] != null)
                            {
                                if (rowInfo.Cells[e.Column].Editor is RepositoryItemSpinEdit && (rowInfo.Cells[e.Column].Editor as RepositoryItemSpinEdit).Buttons.Count > 0)
                                {
                                    (rowInfo.Cells[e.Column].Editor as RepositoryItemSpinEdit).Buttons[0].Visible = false;
                                }
                                else if (rowInfo.Cells[e.Column].Editor is RepositoryItemButtonEdit && (rowInfo.Cells[e.Column].Editor as RepositoryItemButtonEdit).Buttons.Count > 0)
                                {
                                    (rowInfo.Cells[e.Column].Editor as RepositoryItemButtonEdit).Buttons[0].Visible = false;
                                }
                                else if (rowInfo.Cells[e.Column].Editor is RepositoryItemLookUpEdit && (rowInfo.Cells[e.Column].Editor as RepositoryItemLookUpEdit).Buttons.Count > 0)
                                {
                                    (rowInfo.Cells[e.Column].Editor as RepositoryItemLookUpEdit).Buttons[0].Visible = false;
                                }

                            }
                        }
                    }
                }
            }
            catch { }
		}
		#endregion

		#region // view_RowClick Delegate ///////////////////////////////////////////
		void view_RowClick(object sender, RowClickEventArgs e)
		{
			if (RowClick != null)
				RowClick(sender, e);
		}
		public event RowClickEventHandler RowClick;
		#endregion

		#region // view_RowCellClick Delegate ///////////////////////////////////////
		void view_RowCellClick(object sender, RowCellClickEventArgs e)
		{
			if (RowCellClick != null)
				RowCellClick(sender, e);
		}
		public event RowCellClickEventHandler RowCellClick;
		#endregion
	}
}
