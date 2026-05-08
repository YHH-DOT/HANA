using DevExpress.XtraEditors.Repository;
using GMINPOP.Models;
using GMINPOP.Util;
using GMINPOP.View.Bases;
using GMINPOP.View.GridControls;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace GMINPOP.View.POP
{
    public partial class WorkerForm : BasePOPForm
    {
        #region Member
        public GridEx Grid { get { return gridEx; } }
        //작업자(소형 & 대형)
        //public RadioGroupEx RadioGroup { get { return rdoShifCls; } }
        //protected virtual void SelectedRow(object param) { }

        #endregion


        public WorkerForm()
        {
            InitializeComponent();

            btnOK.Click += BtnOK_Click;
            btnClose.Click += BtnClose_Click;
            gridEx.MainView.CustomRowCellEdit += MainView_CustomRowCellEdit;
            gridEx.MainView.SelectionChanged += MainView_SelectionChanged;

            this.Shown += WorkerForm_Shown;

        }

        private void MainView_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            gridEx.MainView.BeginUpdate();

            foreach (DataRow row in gridEx.DataTable.Rows)
            {
                row["LEADER"] = "N";
                row["ISEDIT"] = "N";
            }

            foreach (int index in gridEx.SelectedRows)
            {
                gridEx.MainView.GetDataRow(index)["ISEDIT"] = "Y";
            }

            gridEx.MainView.EndUpdate();
        }

        private void MainView_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            if (e.Column.FieldName.Equals("LEADER"))
            {
                object txnAprvYn = gridEx.GetValue(e.RowHandle, "ISEDIT");
                if (txnAprvYn == null || txnAprvYn == DBNull.Value)
                    txnAprvYn = "N";

                if (txnAprvYn.ToString().Equals("N"))
                {
                    e.RepositoryItem = gridEx.GetEmptyRepositoryItem();
                    e.RepositoryItem.ReadOnly = false;


                }
                else
                {
                    System.Diagnostics.Debug.WriteLine(DateTime.Now.ToString() + " " + e.RowHandle);
                    if (gridEx.GetValue(e.RowHandle, "LEADER").GetNullToEmpty() == "Y")
                    {
                        e.RepositoryItem = gridEx.GetRepositoryItemButtonEdit();

                        (e.RepositoryItem as RepositoryItemButtonEdit).Buttons[0].Click += WorkerForm_Click;

                    }
                    else
                    {
                        e.RepositoryItem = gridEx.GetRepositoryItemButtonEditEmpty();

                        (e.RepositoryItem as RepositoryItemButtonEdit).Buttons[0].Click += WorkerForm_Click;
                    }
                }
            }
        }

        private void WorkerForm_Shown(object sender, EventArgs e)
        {
            gridEx.MainView.ClearSelection();
        }
        protected override void InitControls()
        {
            base.InitControls();

            gridEx.MainView.OptionsSelection.CheckBoxSelectorColumnWidth = 40;
            gridEx.MainView.OptionsSelection.MultiSelect = true;
            gridEx.MainView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            gridEx.MainView.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;

            gridEx.SetRepositoryItemOnlyButtonEdit("LEADER");

            gridEx.SetVisible(false,
                "ORG_NO",
                "LEADER"
                );

            gridEx.SetEditable(new List<string>
            {
                "LEADER"
            });

        }
        private void WorkerForm_Click(object sender, EventArgs e)
        {
            gridEx.MainView.BeginUpdate();
            foreach (DataRow row in gridEx.DataTable.Rows)
            {
                row["LEADER"] = "N";
            }

            gridEx.MainView.GetDataRow(gridEx.FocusedRowHandle)["LEADER"] = "Y";
            gridEx.MainView.EndUpdate();

            gridEx.PostEditor();

        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (gridEx.MainView.FocusedRowHandle > -1)
            {
                DataParam returnParam = new DataParam();
                int[] selectedIndex = gridEx.SelectedRows;

                var dataRows = gridEx.DataTable.AsEnumerable();
                DataTable dtScan = new DataTable();
                DataTable EmpNoList = new DataTable();
                dtScan = gridEx.DataTable;
                List<DataRow> selectedRows = new List<DataRow>();
                foreach (int index in selectedIndex)
                {
                    selectedRows.Add((gridEx.MainView.GetRow(index) as DataRowView).Row);
                }

                if (selectedRows.Count > 0)
                {
                    if (selectedRows[0].ItemArray[4].GetNullToEmpty() != "Y")
                    {
                        for (int index = 0; index < selectedRows.Count(); index++)
                        {
                            DataRow temp = selectedRows[0];
                            if (selectedRows[index].ItemArray[4].GetNullToEmpty() == "Y")
                            {
                                selectedRows[0] = selectedRows[index];
                                selectedRows[index] = temp;
                            }
                        }
                    }

                    GlobalVar.EmpNoList = selectedRows;
                    if (selectedIndex.Count().GetIntNullToZero() == 1)
                    {
                        Title4 = $"{selectedRows[0].ItemArray[3]}";
                    }
                    else
                    {

                        Title4 = $"{selectedRows[0].ItemArray[3]} 외 { selectedIndex.Count() - 1}명";
                    }
                }

            }

            if (this.Modal)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.Close();
            }

        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (this.Modal)
            {
                this.DialogResult = DialogResult.Cancel;
            }
            else
            {
                this.Close();
            }

        }

    }
}
