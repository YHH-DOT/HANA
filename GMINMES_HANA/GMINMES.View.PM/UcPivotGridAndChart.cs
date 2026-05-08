using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraPivotGrid;
using DevExpress.Utils;

namespace GMINMES.View.PM
{
    public partial class UcPivotGridAndChart : UserControl
    {
        public UcPivotGridAndChart()
        {
            InitializeComponent();

            PivotGridField fieldPlanStDate0 = grdList.AddField("ITEM_NM", "제품명", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate0.AreaIndex = 0;
            fieldPlanStDate0.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate0.Options.AllowExpand = DefaultBoolean.False;
            
            PivotGridField fieldPlanStDate1 = grdList.AddField("ITEM_CD", "제품코드", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate1.AreaIndex = 1;
            fieldPlanStDate1.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate1.Options.AllowExpand = DefaultBoolean.False;

            PivotGridField fieldPlanStDate2 = grdList.AddField("SERIAL_LOT_NO", "로트번호", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate2.AreaIndex = 2;
            fieldPlanStDate2.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate2.Options.AllowExpand = DefaultBoolean.False;

            PivotGridField fieldPlanStDate3 = grdList.AddField("CHK_QTY", "검사수량", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate3.AreaIndex = 3;
            fieldPlanStDate3.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate3.Options.AllowExpand = DefaultBoolean.False;

            PivotGridField fieldPlanStDate4 = grdList.AddField("BAD_RATE", "불량률(%)", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate4.AreaIndex = 4;
            fieldPlanStDate4.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate4.Options.AllowExpand = DefaultBoolean.False;

            PivotGridField fieldTaskWeek = grdList.AddField("BAD_NM", "불량사유", DevExpress.XtraPivotGrid.PivotArea.ColumnArea);
            fieldTaskWeek.Caption = "불량사유";
            fieldTaskWeek.AreaIndex = 5;
            fieldTaskWeek.TotalsVisibility = PivotTotalsVisibility.None;
            fieldTaskWeek.Options.AllowExpand = DefaultBoolean.False;

            PivotGridField fieldValue = grdList.AddField("BAD_QTY", "불량수량", DevExpress.XtraPivotGrid.PivotArea.DataArea);
            fieldValue.AreaIndex = 0;

            grdList.OptionsView.ShowColumnGrandTotals = false;
            grdList.OptionsView.ShowRowGrandTotals = false;

            grdList.CustomDrawFieldValue += pivotGridControl1_CustomDrawFieldValue;
           

        }


        private void pivotGridControl1_CustomDrawFieldValue(object sender, PivotCustomDrawFieldValueEventArgs e)
        {
            if (e.ValueType != PivotGridValueType.Value)
                return;

            if (e.Field.FieldName != "SERIAL_LOT_NO")
            {
                if (e.Area == PivotArea.RowArea)
                {

                    int xTop = FindTopMostEqualCell(e, (PivotGridControl)sender);
                    int xBottom = FindBottomMostEqualCell(e, ((PivotGridControl)sender).Cells.RowCount, (PivotGridControl)sender);
                    if (xTop == -1 || xBottom == -1)
                        return;
                    else
                    {
                        if (xTop == e.MinIndex && xBottom > e.MaxIndex)
                        {

                            int top = ((PivotGridControl)sender).Cells.GetCellInfo(0, xTop).Bounds.Top;// - heihgt * (e.ColumnIndex - xl);
                            int bottom = ((PivotGridControl)sender).Cells.GetCellInfo(0, xBottom).Bounds.Bottom;// + width * (xr - e.ColumnIndex) - 1;
                            Rectangle rec = new Rectangle(e.Bounds.Left, top, e.Bounds.Width, bottom - top);

                            e.Graphics.FillRectangle(e.Appearance.GetBackBrush(e.GraphicsCache), rec);
                            StringFormat sf = new StringFormat();
                            sf.Alignment = StringAlignment.Center;
                            sf.LineAlignment = StringAlignment.Center;

                            e.Info.Bounds = rec;
                            e.Painter.DrawObject(e.Info);
                            e.Handled = true;
                        }
                        if (xTop < e.MinIndex && xBottom >= e.MaxIndex)
                            e.Handled = true;
                    }


                }
                else if (e.Area == PivotArea.ColumnArea)
                {
                    int xLeft = FindLeftMostEqualCell(e, (PivotGridControl)sender);
                    int xRight = FindRightMostEqualCell(e, ((PivotGridControl)sender).Cells.ColumnCount, (PivotGridControl)sender);
                    if (xLeft == -1 || xRight == -1)
                        return;
                    else
                    {
                        if (xLeft == e.MinIndex && xRight > e.MaxIndex)
                        {

                            int left = ((PivotGridControl)sender).Cells.GetCellInfo(xLeft, 0).Bounds.Left;// - heihgt * (e.ColumnIndex - xl);
                            int right = ((PivotGridControl)sender).Cells.GetCellInfo(xRight, 0).Bounds.Right;// + width * (xr - e.ColumnIndex) - 1;
                            Rectangle rec = new Rectangle(e.Bounds.Left, e.Bounds.Top, right - left, e.Bounds.Height);

                            e.Graphics.FillRectangle(e.Appearance.GetBackBrush(e.GraphicsCache), rec);
                            StringFormat sf = new StringFormat();
                            sf.Alignment = StringAlignment.Center;
                            sf.LineAlignment = StringAlignment.Center;

                            e.Info.Bounds = rec;
                            e.Painter.DrawObject(e.Info);
                            e.Handled = true;
                        }
                        if (xLeft < e.MinIndex && xRight >= e.MaxIndex)
                            e.Handled = true;
                    }
                }
            }
  
        }

        private int FindBottomMostEqualCell(DevExpress.XtraPivotGrid.PivotCustomDrawFieldValueEventArgs e, int rowCount, PivotGridControl pivot)
        {
            if (e.Value == null)
                return -1;
            int x = e.MaxIndex;
            for (int i = e.MaxIndex + 1; i < rowCount; i++)
            {
                if (pivot.Cells.GetCellInfo(0, i).RowValueType == PivotGridValueType.Value && e.Value.Equals(e.GetFieldValue(e.Field, i)))
                    x = i;
                else
                    return x;
            }
            return x;
        }

        private int FindTopMostEqualCell(DevExpress.XtraPivotGrid.PivotCustomDrawFieldValueEventArgs e, PivotGridControl pivot)
        {
            if (e.Value == null)
                return -1;
            int x = e.MinIndex;
            for (int i = e.MinIndex - 1; i >= 0; i--)
            {
                if (pivot.Cells.GetCellInfo(0, i).ColumnValueType == PivotGridValueType.Value && e.Value.Equals(e.GetFieldValue(e.Field, i)))
                    x = i;
                else
                    return x;
            }
            return x;
        }

        private int FindRightMostEqualCell(DevExpress.XtraPivotGrid.PivotCustomDrawFieldValueEventArgs e, int colCount, PivotGridControl pivot)
        {
            if (e.Value == null)
                return -1;
            int x = e.MaxIndex;
            for (int i = e.MaxIndex + 1; i < colCount; i++)
            {
                if (pivot.Cells.GetCellInfo(i, 0).ColumnValueType == PivotGridValueType.Value && e.Value.Equals(e.GetFieldValue(e.Field, i)))
                    x = i;
                else
                    return x;
            }
            return x;
        }

        private int FindLeftMostEqualCell(DevExpress.XtraPivotGrid.PivotCustomDrawFieldValueEventArgs e, PivotGridControl pivot)
        {
            if (e.Value == null)
                return -1;
            int x = e.MinIndex;
            for (int i = e.MinIndex - 1; i >= 0; i--)
            {
                if (pivot.Cells.GetCellInfo(i, 0).RowValueType == PivotGridValueType.Value && e.Value.Equals(e.GetFieldValue(e.Field, i)))
                    x = i;
                else
                    return x;
            }
            return x;
        }
    }
}
