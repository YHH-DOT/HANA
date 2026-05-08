#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : DataViewForm
// Description  : 데이터 조회
// Create By    : 2014.07.09. Kang Sang Kyu
//
//-----------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View;
using DevExpress.XtraGrid.Views.BandedGrid;
using GMINMES.View.Handler;
using DevExpress.XtraGrid.Columns;

namespace GMINMES.View
{
	public partial class DataViewForm : BaseForm
	{
		public DataViewForm()
		{
			InitializeComponent();

			gridEx.RowClick += delegate(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
			{
				if (e.RowHandle < 0)
					return;

				if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
				{
					try
					{
						if (gridEx.FocusedRowHandle < 0)
							return;

						DataParam returnValue = new DataParam();
						foreach (GridColumn col in gridEx.Columns)
						{
							returnValue.SetValue(col.FieldName, gridEx.GetValue(gridEx.FocusedRowHandle, col.FieldName));
						}
						this.ReturnData = returnValue;
						this.DialogResult = System.Windows.Forms.DialogResult.OK;
						Close();
					}
					catch (Exception ex)
					{
						ShowErrBox(ex);
					}
				}
			};

			this.Shown += delegate(object sender, EventArgs e)
			{
				this.CenterToScreen();
			};
		}


		public void SetData(DataTable dt)
		{
			foreach (DataColumn col in dt.Columns)
			{
				if (col.DataType == typeof(int) || col.DataType == typeof(decimal))
				{
					gridEx.AddColumn(col.ColumnName, HorzAlignment.Far, FormatType.Numeric, "N0");
				}
				else
				{
					gridEx.AddColumn(col.ColumnName);
				}
			}

			gridEx.DataSource = dt;
			gridEx.BestFitColumns();
		}
	}
}