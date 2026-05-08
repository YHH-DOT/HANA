#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PM710110E10
// Description  : 창고이동 등록/수정 
// Create By    : 2017-07-13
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
using System.Globalization;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid;
using DevExpress.XtraBars;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.View.Controls;
using GMINMES.View.ZipCode;
using GMINMES.View.Handler;
using GMINMES.View.GridControls;
using GMINMES.Util;
using GMINMES.Util.Resources;
using System.IO;

namespace GMINMES.View.PM
{
    public partial class PM710110E10 : BaseForm
    {

        #region Member
        Control[] controls = null;
        #endregion
        #region Constructor
        public PM710110E10()
        {
            InitializeComponent();

            gridEx.ActAddClicked += (object sender, ItemClickEventArgs e) =>
            {
                gridEx.MainGrid.AddNewRowEx();
            };

            gridEx.ActDeleteClicked += (object sender, ItemClickEventArgs e) =>
            {
                gridEx.MainGrid.MainView.DeleteRow(gridEx.MainGrid.FocusedRowHandle);
            };
            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            RepositoryItemLookUpEdit lupPdWa = new RepositoryItemLookUpEdit();
            lupPdWa.Init("ID", "NM", CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd), "선택");

            RepositoryItemLookUpEdit lupRmWa = new RepositoryItemLookUpEdit();
            lupRmWa.Init("ID", "NM", CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "RM1200", GlobalVar.CorpCd), "선택");

            gridEx.MainGrid.MainView.CustomRowCellEdit += (object sender, CustomRowCellEditEventArgs e) =>
            {
                string fieldName = gridEx.MainGrid.MainView.GetRowCellValue(e.RowHandle, gridEx.MainGrid.MainView.Columns["PROD_CLS"]).GetNullToEmpty();
                if (e.Column.FieldName == "FR_WACD" || e.Column.FieldName == "TO_WACD")
                {
                    if (fieldName == "10")
                    {
                        e.RepositoryItem = lupPdWa;
                    }
                    else if (fieldName == "50")
                    {
                        e.RepositoryItem = lupRmWa;
                    }

                }
            };

        }

        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Confirm = false,
                Refresh = false,
                Next = false,
                Previous = false,
                Download = false,
                Cancel = false,
                Delete = false,
                Export = true,
                Print = true,
                Preview = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            SetFieldNames(true);

            txtMowaNo.SetEnable();
            txtDataRegdt.SetEnable();
            txtDataRegntNm.SetEnable();

        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        protected override void InitGrid()
        {
            try
            {
                gridEx.MainGrid.Init();
                gridEx.ButtonLinkVisible = false;
                gridEx.ButtonUnlinkVisible = false;

                gridEx.MainGrid.AddColumn("MOWA_NO");
                gridEx.MainGrid.AddColumn("MOWA_SQ");
                gridEx.MainGrid.AddColumn("ITEM_PART");
                gridEx.MainGrid.AddColumn("ITEM_PART_CD");
                gridEx.MainGrid.AddColumn("FR_WACD");
                gridEx.MainGrid.AddColumn("TO_WACD");
                gridEx.MainGrid.AddColumn("ITEM_CD");
                gridEx.MainGrid.AddColumn("PART_CD");
                gridEx.MainGrid.AddColumn("QTY", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridEx.MainGrid.AddColumn("PROD_CLS");
                gridEx.MainGrid.AddColumn("AIOB_NO");
                gridEx.MainGrid.AddColumn("REMK");
                gridEx.MainGrid.AddColumn("DATA_REGDT");
                gridEx.MainGrid.AddColumn("DATA_REGNT_NM");


                //SetRepositoryItem
                gridEx.MainGrid.SetRepositoryItemSpinEdit("QTY", "n0", null, true);
                gridEx.MainGrid.SetRepositoryItemLookUpEdit("PROD_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "CD1110", GlobalVar.CorpCd, gridEx.MainGrid.GetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "PROD_CLS") });
                gridEx.MainGrid.SetRepositoryItemLookUpEdit("FR_WACD", "ID", "NM", CodeHelpTypeEnum.None, null);
                gridEx.MainGrid.SetRepositoryItemLookUpEdit("TO_WACD", "ID", "NM", CodeHelpTypeEnum.None, null);
                gridEx.MainGrid.SetRepositoryItem("ITEM_PART", new RepositoryItemButtonEdit());
                gridEx.MainGrid.Columns["ITEM_PART"].ColumnEdit.KeyDown += (object sender, KeyEventArgs e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        SelectedItem();
                    }
                };
                ((RepositoryItemButtonEdit)gridEx.MainGrid.Columns["ITEM_PART"].ColumnEdit).ButtonClick += (object sender, ButtonPressedEventArgs e) =>
                {
                    if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
                    {
                        SelectedItem();
                    }

                };
                gridEx.MainGrid.Columns["ITEM_PART"].ColumnEdit.EditValueChanged += (object sender, EventArgs e) =>
                {
                    if (string.IsNullOrEmpty((sender as ButtonEdit).EditValue.GetNullToEmpty()))
                    {
                        SetItem(gridEx.MainGrid.FocusedRowHandle, null, true);
                    }
                };

                // Etc
                gridEx.MainGrid.SetEditable("FR_WACD"
                    , "TO_WACD"
                    , "ITEM_PART"
                    , "QTY"
                    , "REMK"
                    );

                gridEx.MainGrid.SetVisible(false,
                    "MOWA_NO"
                   , "MOWA_SQ"
                   , "ITEM_CD"
                   , "PART_CD"
                   , "AIOB_NO"
                   );


                //Validate
                gridEx.MainGrid.MainView.Columns["ITEM_PART"].Tag = ValiType.Require;
                gridEx.MainGrid.MainView.Columns["FR_WACD"].Tag = ValiType.Require;
                gridEx.MainGrid.MainView.Columns["TO_WACD"].Tag = ValiType.Require;
                gridEx.MainGrid.MainView.Columns["QTY"].Tag = ValiType.NotZero;

                gridEx.MainGrid.SetWidth("ITEM_PART", 160);
                gridEx.MainGrid.SetWidth("ITEM_PART_CD", 120);
                gridEx.MainGrid.SetWidth("REMK", 200);
                gridEx.MainGrid.SetWidth("FR_WACD", 120);
                gridEx.MainGrid.SetWidth("TO_WACD", 120);

                gridEx.MainGrid.EmptyDataTableBinding();
                gridEx.MainGrid.BestFitColumns();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void SelectedItem()
        {
            try
            {
                gridEx.MainGrid.MainView.PostEditor();
                int rowHandle = gridEx.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetPd1000m_Rm1000m, new List<object> { GlobalVar.CorpCd, gridEx.MainGrid.GetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "ITEM_PART") });

                if (data != null)
                {

                    if (data.GetType() == typeof(DataParam))
                    {

                        SetItem(rowHandle, (DataParam)data);
                    }

                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;


                        SetItem(rowHandle, listDataParam.First());

                        gridEx.MainGrid.MainView.UpdateCurrentRow();

                        gridEx.MainGrid.Focus();

                        if (listDataParam.Count > 1)
                        {
                            foreach (var item in listDataParam.Skip(1))
                            {
                                rowHandle = gridEx.MainGrid.AddNewRowEx();

                                SetItem(rowHandle, item);

                                gridEx.MainGrid.MainView.UpdateCurrentRow();

                                gridEx.MainGrid.Focus();
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void SetItem(int rowHandle, DataParam data, bool isClear = false)
        {
            if (isClear)
            {
                gridEx.MainGrid.SetValue(rowHandle, "ITEM_PART", "");
                gridEx.MainGrid.SetValue(rowHandle, "ITEM_PART_CD", "");
                gridEx.MainGrid.SetValue(rowHandle, "PROD_CLS", "");

                gridEx.MainGrid.SetValue(rowHandle, "FR_WACD", "");
                gridEx.MainGrid.SetValue(rowHandle, "TO_WACD", "");
            }
            else
            {
                gridEx.MainGrid.SetValue(rowHandle, "ITEM_PART", data.GetValue("ITEM_NM"));
                gridEx.MainGrid.SetValue(rowHandle, "ITEM_PART_CD", data.GetValue("ITEM_CD"));
                gridEx.MainGrid.SetValue(rowHandle, "PROD_CLS", data.GetValue("IP_FLAG").GetNullToEmpty() == "I" ? "10" : "50");

                gridEx.MainGrid.SetValue(rowHandle, "FR_WACD", "");
                gridEx.MainGrid.SetValue(rowHandle, "TO_WACD", "");
            }
        }

        #region DataInit
        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            this.EditMode = Enums.EditModeEnum.New;
            memRemk.Focus();
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            

        }
        #endregion

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridEx.MainGrid.MainView.PostEditor();
            gridEx.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DataValidate(gridEx.MainGrid) == false) return;

            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PM710110L10_A10", 
                                    FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                                    , "RTN_KEY", "USP_PM710110L10_A20", "V_MOWA_NO"
                                ));

            list.Add(new SendDataV2("USP_PM710110L10_A20",
                                  gridEx.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                               ));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                callback(arg, rtn.data.GetData(0).Rows[0]["RTN_KEY"].ToString());

            }
            else
            {
                ShowErrBox(rtn.errorMessage);
            }
        }
        #endregion

        #region DataDelete
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            
        }
        #endregion
    }
}