#region Header
//---------------------------------------------------------------------------
//
// Class Name   : SM450150L10
// Description  : 출고방법지정(김영회)
// Create By    : 2017-09-22
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Enums;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using DevExpress.XtraEditors.Controls;
using DevExpress.Data;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;

namespace GMINMES.View.SM
{
    public partial class SM450150L10 : BaseForm
    {
        private List<ModifyCar> listCar = new List<ModifyCar>();
        private DataTable dtLeftMst = new DataTable();
        private DataTable dtLeftSub1 = new DataTable();

        private DataTable dtRightMst = new DataTable();
        private DataTable dtRightSub1 = new DataTable();
        private DataTable dtRightSub2 = new DataTable();
        private int mFocusedRow = -1;
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();

        #region Constructor
        public SM450150L10()
        {
            InitializeComponent();

            gridM00.RowClick += gridM00_RowClick;
            gridM10.RowClick += gridM10_RowClick;

            //TODO : Young Relations 된 Grid Event
            gridM00.MainGrid.ViewRegistered += (object sender, DevExpress.XtraGrid.ViewOperationEventArgs e) =>
            {
                GridView view = e.View as GridView;
                view.Init();

                foreach (GridColumn item in view.Columns)
                {
                    if (item.ColumnType == typeof(Decimal))
                    {
                        item.SetFormat(HorzAlignment.Far, FormatType.Numeric, "n0");
                    }
                    if (mDomainDetail.ContainsKey(item.FieldName))
                    {
                        item.Caption = DomainResourceHandler.GetFieldName(mDomainDetail[item.FieldName]);
                    }
                    else
                    {
                        item.Caption = DomainResourceHandler.GetFieldName(item.FieldName.ToUpper()).Trim().Replace(" ", "");
                    }

                }

                gridM00.SetVisible(view, false,
                             "CORP_CD"
                           , "EDIR_NO"
                           , "EDIR_SQ"
                           , "ITEM_CD"
                           );
                //view.SetRepositoryItem("")
                view.SetRepositoryItemSpinEdit("CBM", "n2", isButtonHidden: true);
                view.BestFitColumns();
            };

            gridM10.MainGrid.ViewRegistered += (object sender, DevExpress.XtraGrid.ViewOperationEventArgs e) =>
            {
                GridView view = e.View as GridView;

                foreach (GridColumn item in view.Columns)
                {
                    if (item.ColumnType == typeof(Decimal))
                    {
                        item.SetFormat(HorzAlignment.Far, FormatType.Numeric, "n0");
                    }
                    if (mDomainDetail.ContainsKey(item.FieldName))
                    {
                        item.Caption = DomainResourceHandler.GetFieldName(mDomainDetail[item.FieldName]);
                    }
                    else
                    {
                        item.Caption = DomainResourceHandler.GetFieldName(item.FieldName.ToUpper()).Trim().Replace(" ", "");
                    }

                }


                view.SetEditable(false, view.Columns.Cast<GridColumn>().Select(col => col.FieldName).ToArray());
                if (e.View.LevelName == "상세조회")
                {
                    gridM10.SetVisible(view, false
                        , "CORP_CD"
                        , "EDIR_NO"
                        , "EDIR_SQ"
                        , "ITEM_CD"
                    );

                    view.SetRepositoryItemSpinEdit("CBM", "n2", isButtonHidden: true);
                    //view.setvi("CHK");
                }
                else
                {
                    view.SetEditable(true);
                    gridM10.SetVisible(view, false
                        , "CORP_CD"
                        , "EDIR_NO"
                        , "EMET_CLS"
                        , "EMETSUB_CLS"
                        , "EDIR_TM_CLS"
                        , "REGN_CLS"
                    );
                    view.Columns["REGN_CLS_NM"].AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
                    view.Columns["EDIR_DT"].AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
                    view.Columns["REQ_TM_CLS_NM"].AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
                    view.Columns["EIOB_NO_CLS"].AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
                    view.Columns["EMET_CLS_NM"].AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
                    view.SetRepositoryItemSpinEdit("CBM", "n2", isButtonHidden: true);
                    view.SetRepositoryItemCheckEdit("CHK");
                    view.SetEditable(true, "CHK");
                }

                view.SetMasterDetailOptionView();
                view.BestFitColumns();

                view.RowClick += (object sender2, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e2) =>
                {
                    if (e2.RowHandle < 0)
                        return;

                    if (e2.Button == System.Windows.Forms.MouseButtons.Left && e2.Clicks == 2)
                    {
                        if (view.GetDetailView(e2.RowHandle, 0) == null)
                        {
                            view.SetMasterRowExpanded(e2.RowHandle, true);
                        }
                        else
                        {
                            view.SetMasterRowExpanded(e2.RowHandle, false);
                        }

                    }


                };
            };

        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = true,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = true,
                Preview = true,
                New = false
            });
        }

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

        protected override void InitControls()
        {
            try
            {
                SetFieldNames();
                rdoReqTmCls.EditValue = "10";
                datEdirDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void InitGrid()
        {
            try
            {
                gridM00.Init();
                gridM00.MainView.SetMasterDetailOptionView();
                gridM00.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridM00.AddColumn("CORP_CD", false);
                gridM00.AddColumn("EDIR_NO", "출고지시번호", false);
                gridM00.AddColumn("EDIR_DT", "출고지시일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                gridM00.AddColumn("REQ_TM_CLS_NM", "출고시간", HorzAlignment.Center);
                gridM00.AddColumn("EDIR_CLS", "지시구분", false);
                gridM00.AddColumn("EDIR_CLS_NM", "지시구분", false);
                gridM00.AddColumn("WACD", "창고", false);
                gridM00.AddColumn("WACD_NM", "창고", false);
                gridM00.AddColumn("RWACD", "요청창고", false);
                gridM00.AddColumn("RWACD_NM", "요청창고", false);
                gridM00.AddColumn("EDIR_ORG_NO", "지시부서", false);
                gridM00.AddColumn("EDIR_ORG_NO_NM", "지시부서", false);
                gridM00.AddColumn("EDIR_EMP_NO", "지시담당자", false);
                gridM00.AddColumn("EDIR_EMP_NO_NM", "지시담당자", false);
                gridM00.AddColumn("EDIR_VEND_NO", "출고업체", false);
                gridM00.AddColumn("EDIR_VEND_NO_NM", "출고업체");
                gridM00.AddColumn("TRNS_EMP_NO", "출고담당자", false);
                gridM00.AddColumn("TRNS_EMP_NO_NM", "출고담당자", false);
                gridM00.AddColumn("REGN_CLS", "지역구분", false);
                gridM00.AddColumn("REGN_CLS_NM", "지역구분", HorzAlignment.Center);
                gridM00.AddColumn("EMET_CLS", "납품방법구분", false);
                gridM00.AddColumn("EMET_CLS_NM", "납품방법구분");
                gridM00.AddColumn("EMETSUB_CLS", "납품방법구분", false);
                gridM00.AddColumn("EMETSUB_CLS_NM", "납품방법상세구분");
                gridM00.AddColumn("CBM", "용적", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM00.AddColumn("REQ_POSI", "납품장소");
                gridM00.AddColumn("REMK", "비고");

                gridM00.SetVisible(false
                    , "EMET_CLS"
                    , "EMET_CLS_NM"
                    , "EMETSUB_CLS"
                    , "EMETSUB_CLS_NM"
                    );
                gridM00.ShowFooter = true;
                gridM00.BestFitColumns();

                gridM00.SetRepositoryItemCheckEdit("CHK");
                gridM00.SetEditable("CHK");

                gridM10.Init();
                gridM10.MainView.SetMasterDetailOptionView();
                gridM10.AddColumn("EMET_CLS", false);
                gridM10.AddColumn("EMET_CLS_NM", "납품방법");
                gridM10.AddColumn("EMETSUB_CLS", false);
                gridM10.AddColumn("EMETSUB_CLS_NM", "납품방법상세");
                gridM10.AddColumn("CBM", "차량용적", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("INCBM", "배차용적", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("CURCBM", "용적률", HorzAlignment.Far, FormatType.Numeric, "p0");

                gridM10.SetRepositoryItemProgressBar("CURCBM");
                gridM10.EmptyDataTableBinding(true);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
        protected override void DataSave(object arg, SaveCallback callback)
        {
            List<DataRow> selectedMstList = dtLeftMst.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").ToList();

            //Grid Validation 적용을 위한 구문
            gridM00.MainGrid.MainView.PostEditor();
            gridM00.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DataValidate(gridM00) == false) return;
            if (listCar.Count == 0)
            {
                ShowMsgBox("화살표 버튼을 눌러 차량을 지정해주세요.");

                return;
            }

            DataTable dtLeftMstSave = dtLeftMst.Copy().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "U10");

            DataTable dtRightSub1Save = dtRightSub1.Copy().SetParaRename()
                     .DataTableColumnInputData("R_CRUD", "U10");

            //gridM00Save.Columns.Add("V_PQTY", typeof(Decimal), "V_QTY");
            //gridM00Save.Columns.Add("V_DELV_TM_CLS", typeof(String), "V_REQ_TM_CLS");
            dtLeftMstSave.AcceptChanges();
            dtRightSub1Save.AcceptChanges();

            List<DataRow> addMstRows = dtRightSub1.AddRowsEx(selectedMstList, new DataParam()
            {
                { "EMET_CLS", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "EMET_CLS") }
                , { "EMETSUB_CLS", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "EMETSUB_CLS") }
                , { "CHK", "N" }
            });

            DataTable dtSave = new DataTable();
            foreach (DataRow row in addMstRows)
            {
                if (listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == row["EDIR_NO"].GetNullToEmpty()).Any())
                {
                    listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == row["EDIR_NO"].GetNullToEmpty()).First().EMET_CLS = row["EMET_CLS"].GetNullToEmpty(); //EMETSUB_CLS ->EMET_CLS
                    listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == row["EDIR_NO"].GetNullToEmpty()).First().EMETSUB_CLS = row["EMETSUB_CLS"].GetNullToEmpty();
                }
                else
                {
                    listCar.Add(new ModifyCar() { EDIR_NO = row["EDIR_NO"].GetNullToEmpty(), EMET_CLS = row["EMET_CLS"].GetNullToEmpty(), EMETSUB_CLS = row["EMETSUB_CLS"].GetNullToEmpty(), }); //EDIR_NO - > EMET_CLS
                }
            }

            dtSave.Columns.Add("EDIR_NO");
            dtSave.Columns.Add("EMET_CLS");
            dtSave.Columns.Add("EMETSUB_CLS");

            foreach (var car in listCar)
            {
                dtSave.Rows.Add(car.EDIR_NO, car.EMET_CLS, car.EMETSUB_CLS);
            }
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_SM450150L10_A10", dtSave.SetParaRename().DataTableColumnInputData("R_CRUD", "U10")));
            //list.Add(new SendDataV2("USP_SM450150L10_A10", dtRightSub1Save));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                ShowMsgBox("처리 되었습니다.");
                DataLoad(null);
            }
            else
            {
                ShowErrBox(rtn.errorMessage);
            }
        }

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            ShowWait();

            listCar.Clear();
            DataRequest req = null;
            DataResult res = null;

            gridM00.DataSource = null;
            //DtlDataLoad();

            try
            {
                req = new DataRequest();
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM450150L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    dtLeftMst = res.GetData(0).Copy();
                    dtLeftSub1 = res.GetData(1).Copy();

                    dtRightMst = res.GetData(4).Copy();

                    dtRightMst.Columns.Add("CURCBM", typeof(Decimal), "IIF(CBM = 0, 0, Convert(ISNULL(INCBM, 1), 'System.Decimal') / Convert(ISNULL(CBM,1), 'System.Decimal'))");
                    //dtRightMst.Columns.Add("CURCBM", typeof(int), "Convert(ISNULL(CBM, 0), 'System.Int32')");
                    dtRightSub1 = res.GetData(2).Copy();
                    dtRightSub2 = res.GetData(3).Copy();

                    DataSet dsLeft = new DataSet();
                    dsLeft.Tables.Add(dtLeftMst);
                    dsLeft.Tables.Add(dtLeftSub1);

                    dsLeft.Relations.Add(new DataRelation("상세조회"
                        , new DataColumn[] { dsLeft.Tables[0].Columns["CORP_CD"], dsLeft.Tables[0].Columns["EDIR_NO"] }
                        , new DataColumn[] { dsLeft.Tables[1].Columns["CORP_CD"], dsLeft.Tables[1].Columns["EDIR_NO"] }
                    ));

                    DataSet dsRight = new DataSet();

                    dsRight.Tables.Add(dtRightMst);
                    dsRight.Tables.Add(dtRightSub1);
                    dsRight.Tables.Add(dtRightSub2);

                    dsRight.Relations.Add(new DataRelation("출고지시서"
                        , new DataColumn[] { dsRight.Tables[0].Columns["EMET_CLS"], dsRight.Tables[0].Columns["EMETSUB_CLS"] }
                        , new DataColumn[] { dsRight.Tables[1].Columns["EMET_CLS"], dsRight.Tables[1].Columns["EMETSUB_CLS"] }
                    ));

                    dsRight.Relations.Add(new DataRelation("상세조회"
                        , new DataColumn[] { dsRight.Tables[1].Columns["EDIR_NO"] }
                        , new DataColumn[] { dsRight.Tables[2].Columns["EDIR_NO"] }
                    ));

                    gridM00.DataSource = dsLeft.Tables[0];
                    gridM00.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM00.BestFitColumns();
                    //SetRecords(gridM00.TotalRecords, gridM00.CurrentRecords);

                    gridM10.DataSource = dsRight.Tables[0];
                    //gridM10.MainView.ExpandAllRows();
                    gridM10.BestFitColumns();
                    //SetRecords(gridM00.TotalRecords, gridM00.CurrentRecords);
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }

        //private void DtlDataLoad()
        //{
        //    ShowWait();
        //    DataRequest req = null;
        //    DataResult res = null;

        //    try
        //    {
        //        req = new DataRequest();

        //        object templateId = gridM10.GetValue(gridM00.FocusedRowHandle, "EDIR_NO");
        //        if (templateId == null)
        //            return;

        //        DataParam data = new DataParam();
        //        data.Add("EDIR_NO", templateId);
        //        data.Add("R_CRUD", "R20");

        //        DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

        //        dynamic sendValue = new ExpandoObject();
        //        sendValue.USP_SM450110L10_A10 = dtParams;
        //        req.ProcParam.sendValue = sendValue;

        //        res = ServerProcRequest(req);
        //        if (!res.IsError)
        //        {
        //            gridM10.DataSource = res.GetData(0);
        //            gridM10.BestFitColumns();
        //        }
        //        else
        //        {
        //            ShowErrBox(res.Message, res.ErrorObject);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex);
        //    }
        //    finally
        //    {
        //        if (res != null) { res.Dispose(); res = null; }
        //        if (req != null) { req.Dispose(); req = null; }
        //        CloseWait();
        //    }
        //}
        void gridM00_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (gridM00.MainView.GetDetailView(e.RowHandle, 0) == null)
                {
                    gridM00.MainView.SetMasterRowExpanded(e.RowHandle, true);
                }
                else
                {
                    gridM00.MainView.SetMasterRowExpanded(e.RowHandle, false);
                }

            }
        }
        void gridM10_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (gridM10.MainView.GetDetailView(e.RowHandle, 0) == null)
                {
                    gridM10.MainView.SetMasterRowExpanded(e.RowHandle, true);
                }
                else
                {
                    gridM10.MainView.SetMasterRowExpanded(e.RowHandle, false);
                }

            }
        }
        #endregion

        //TODO : Young 2개의 Grid로 이루어진 RO
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                List<DataRow> selectedMstList = dtLeftMst.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").ToList();
                List<DataRow> selectedSubList = new List<DataRow>();

                foreach (DataRow row in selectedMstList)
                {
                    selectedSubList.AddRange(row.GetChildRows("상세조회"));
                }

                List<DataRow> addMstRows = dtRightSub1.AddRowsEx(selectedMstList, new DataParam()
                {
                    { "EMET_CLS", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "EMET_CLS") }
                    , { "EMETSUB_CLS", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "EMETSUB_CLS") }
                    , { "CHK", "N" }
                });


                foreach (DataRow row in addMstRows)
                {
                    if (listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == row["EDIR_NO"].GetNullToEmpty()).Any())
                    {
                        listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == row["EDIR_NO"].GetNullToEmpty()).First().EMET_CLS = row["EMET_CLS"].GetNullToEmpty();
                        listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == row["EDIR_NO"].GetNullToEmpty()).First().EMETSUB_CLS = row["EMETSUB_CLS"].GetNullToEmpty();
                    }
                    else
                    {
                        listCar.Add(new ModifyCar() { EDIR_NO = row["EDIR_NO"].GetNullToEmpty(), EMET_CLS = row["EMET_CLS"].GetNullToEmpty(), EMETSUB_CLS = row["EMETSUB_CLS"].GetNullToEmpty(), });
                    }
                }

                List<DataRow> addSubRows = dtRightSub2.AddRowsEx(selectedSubList);

                dtRightSub1.AcceptChanges();
                dtRightSub2.AcceptChanges();

                foreach (DataRow row in selectedMstList)
                {
                    row.Delete();
                }

                foreach (DataRow row in selectedSubList)
                {
                    row.Delete();
                }

                foreach (DataRow row in dtRightMst.Rows)
                {
                    row["INCBM"] = row.GetChildRows("출고지지서").Sum(tempRow => tempRow["CBM"].GetDecimalNullToZero());

                }

                dtLeftMst.AcceptChanges();
                dtLeftSub1.AcceptChanges();

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                List<DataRow> selectedMstList = dtRightSub1.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").ToList();
                List<DataRow> selectedSubList = new List<DataRow>();

                foreach (DataRow row in selectedMstList)
                {
                    selectedSubList.AddRange(row.GetChildRows("상세조회"));
                }

                List<DataRow> addMstRows = dtLeftMst.AddRowsEx(selectedMstList, new DataParam()
                {
                    { "CHK", "N" }
                });

                foreach (DataRow row in selectedMstList)
                {
                    if (listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == row["EDIR_NO"].GetNullToEmpty()).Any())
                    {
                        listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == row["EDIR_NO"].GetNullToEmpty()).First().EMET_CLS = "";
                        listCar.Cast<ModifyCar>().Where(item => item.EDIR_NO == row["EDIR_NO"].GetNullToEmpty()).First().EMETSUB_CLS = "";
                    }
                    else
                    {
                        listCar.Add(new ModifyCar() { EDIR_NO = row["EDIR_NO"].GetNullToEmpty(), EMET_CLS = "", EMETSUB_CLS = "", });
                    }
                }

                List<DataRow> addSubRows = dtLeftSub1.AddRowsEx(selectedSubList);

                dtLeftMst.AcceptChanges();
                dtLeftSub1.AcceptChanges();

                foreach (DataRow row in selectedMstList)
                {
                    row.Delete();
                }

                foreach (DataRow row in selectedSubList)
                {
                    row.Delete();
                }


                foreach (DataRow row in dtRightMst.Rows)
                {
                    row["INCBM"] = row.GetChildRows("출고지지서").Sum(tempRow => tempRow["CBM"].GetDecimalNullToZero());
                }

                foreach (DataRow row in dtLeftMst.Rows)
                {
                    row["EMET_CLS"] = "";
                    row["EMETSUB_CLS"] = "";
                }

                dtRightSub1.AcceptChanges();
                dtRightSub2.AcceptChanges();

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
    }

    class ModifyCar
    {
        public string EDIR_NO { get; set; }
        public string EMET_CLS { get; set; }
        public string EMETSUB_CLS { get; set; }

    }

}