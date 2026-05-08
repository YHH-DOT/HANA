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

namespace GMINMES.View.EM
{
    public partial class UcDDPivotGrid : UserControl
    {
        private List<ModifyCar> listCar = new List<ModifyCar>();
        public UcDDPivotGrid()
        {
            InitializeComponent();

            PivotGridField fielEquiCd = Grid00.AddField("EQUI_CD", "설비코드", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fielEquiCd.AreaIndex = 0;
            fielEquiCd.TotalsVisibility = PivotTotalsVisibility.None;
            fielEquiCd.Options.AllowExpand = DefaultBoolean.False;
            fielEquiCd.MinWidth = 90;
            fielEquiCd.Width = 90;

            PivotGridField fieldPlanStDate0 = Grid00.AddField("EQUI_NM", "점검설비", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate0.AreaIndex = 1;
            fieldPlanStDate0.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate0.Options.AllowExpand = DefaultBoolean.False;
            fieldPlanStDate0.MinWidth = 200;
            fieldPlanStDate0.Width = 200;

            PivotGridField fieldPlanStDate1 = Grid00.AddField("CSEE_DT", "점검일시", DevExpress.XtraPivotGrid.PivotArea.ColumnArea);
            fieldPlanStDate1.AreaIndex = 2;
            fieldPlanStDate1.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate1.Options.AllowExpand = DefaultBoolean.False;

            //PivotGridField fieldPlanStDate2 = Grid00.AddField("CHEK_NO", "점검번호", DevExpress.XtraPivotGrid.PivotArea.ColumnArea);
            //fieldPlanStDate2.AreaIndex = 2;
            //fieldPlanStDate2.TotalsVisibility = PivotTotalsVisibility.None;
            //fieldPlanStDate2.Options.AllowExpand = DefaultBoolean.False;

            PivotGridField fieldPlanStDate3 = Grid00.AddField("CHEK_EMP_NM", "점검자명", DevExpress.XtraPivotGrid.PivotArea.ColumnArea);
            fieldPlanStDate3.AreaIndex = 3;
            fieldPlanStDate3.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate3.Options.AllowExpand = DefaultBoolean.False;

            PivotGridField fieldPlanStDate4 = Grid00.AddField("CHEK_ITEM_NM", "확인항목", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate4.AreaIndex = 4;
            fieldPlanStDate4.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate4.Options.AllowExpand = DefaultBoolean.False;
            fieldPlanStDate4.MinWidth = 200;
            fieldPlanStDate4.Width = 200;



            PivotGridField fieldPlanStDate5 = Grid00.AddField("CHEK_CY", "주기", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate5.AreaIndex = 5;
            fieldPlanStDate5.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate5.Options.AllowExpand = DefaultBoolean.False;
            fieldPlanStDate5.MinWidth = 65;
            fieldPlanStDate5.Width = 65;

            PivotGridField fieldPlanStDate6 = Grid00.AddField("CHEK_RUN", "운", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate6.AreaIndex = 6;
            fieldPlanStDate6.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate6.Options.AllowExpand = DefaultBoolean.False;
            fieldPlanStDate6.MinWidth = 50;
            fieldPlanStDate6.Width = 50;

            PivotGridField fieldPlanStDate7 = Grid00.AddField("CHEK_STOP", "휴", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate7.AreaIndex = 7;
            fieldPlanStDate7.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate7.Options.AllowExpand = DefaultBoolean.False;
            fieldPlanStDate7.MinWidth = 50;
            fieldPlanStDate7.Width = 50;

            PivotGridField fieldPlanStDate8 = Grid00.AddField("CHEK_METH", "점검방법", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate8.AreaIndex = 8;
            fieldPlanStDate8.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate8.Options.AllowExpand = DefaultBoolean.False;
            fieldPlanStDate8.MinWidth = 250;
            fieldPlanStDate8.Width = 250;

            PivotGridField fieldPlanStDate9 = Grid00.AddField("CHEK_BASI", "점검기준", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate9.AreaIndex = 9;
            fieldPlanStDate9.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate9.Options.AllowExpand = DefaultBoolean.False;
            fieldPlanStDate9.MinWidth = 250;
            fieldPlanStDate9.Width = 250;

            PivotGridField fieldPlanStDate10 = Grid00.AddField("CHEK_ACTI", "조치", DevExpress.XtraPivotGrid.PivotArea.RowArea);
            fieldPlanStDate10.AreaIndex = 10;
            fieldPlanStDate10.TotalsVisibility = PivotTotalsVisibility.None;
            fieldPlanStDate10.Options.AllowExpand = DefaultBoolean.False;

            PivotGridField fieldTaskWeek = Grid00.AddField("WORK_WJ", "주차", DevExpress.XtraPivotGrid.PivotArea.ColumnArea);
            fieldTaskWeek.Caption = "주차";
            fieldTaskWeek.AreaIndex = 11;
            fieldTaskWeek.TotalsVisibility = PivotTotalsVisibility.None;
            fieldTaskWeek.Options.AllowExpand = DefaultBoolean.False;

            PivotGridField fieldValue = Grid00.AddField("CSEE_SYM", "체크", DevExpress.XtraPivotGrid.PivotArea.DataArea);
            fieldValue.AreaIndex = 0;

            fieldValue.CellFormat.FormatType = FormatType.Custom;
            fieldValue.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Max;
            fieldValue.Options.AllowExpand = DefaultBoolean.False;

            Grid00.OptionsView.ShowColumnGrandTotals = false;
            Grid00.OptionsView.ShowRowGrandTotals = false;
            Grid00.ExportToXlsx("ActExport");

            Grid00.CustomDrawFieldValue += pivotGridControl1_CustomDrawFieldValue;
            Grid00.CellClick += Grid00_CellClick;
        }

        private void Grid00_CellClick(object sender, PivotCellEventArgs e)
        {
            //e.RowField.ToString();
            //e.DataField.ToString();
            //e.GetRowFields.ToString();
            //var temp = e.GetRowFields().AsEnumerable();

            //e.GetColumnFields().GetValue(e.RowIndex,"CSEE_DT");

            DataTable temp = new DataTable();
            List<DataRow> selectedMstList = new List<DataRow>();

            foreach (PivotGridField field in e.GetColumnFields())
            {
                object fieldValue = e.GetFieldValue(field);
                //selectedMstList.Add(e.Value);
                //str += string.Format("{0}: {1}\n", field.HeaderDisplayText, field.GetDisplayText(fieldValue));
                temp.Columns.Add(field.FieldName, typeof(string));
                //listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == field["EDIR_NO"].GetNullToEmpty()).First().EMET_CLS = "";


            }
            //foreach(PivotGridField field in e.GetColumnFields())
            //{
            //    object fieldValue = e.GetFieldValue(field);
            //    temp.Rows.Add(fieldValue, fieldValue, fieldValue);
            //}
        }

        private void pivotGridControl1_CustomDrawFieldValue(object sender, PivotCustomDrawFieldValueEventArgs e)
        {
            if (e.ValueType != PivotGridValueType.Value)
                return;

            if (e.Field.FieldName == "111")
            //if (e.Field.FieldName != "SERIAL_LOT_NO") 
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
    class ModifyCar
    {
        public string EDIR_NO { get; set; }
        public string EMET_CLS { get; set; }
        public string EMETSUB_CLS { get; set; }

    }
}
