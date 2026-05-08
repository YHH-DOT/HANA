#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD410110L10
// Description  : 출고조회
// Create By    : 2017.03.31 강상규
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

namespace GMINMES.View.PD
{
    public partial class PD410110L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Constructor
        public PD410110L10()
        {
            InitializeComponent();


            gridList.MainGrid.UseEmbeddedNavigator = false;

            gridList.RowClick += gridList_RowClick;

            mDomainDetail.Add("PART_CD", "CUST_PART_CD_RE1");
            mDomainDetail.Add("SERIAL_NO", "SERIAL_NO_RE1");
            mDomainDetail.Add("PSERI_NO", "PSERI_NO_RE1");

            //gridList.MainView.MasterRowExpanded += (object sender, CustomMasterRowEventArgs e) =>
            //{
            //    GridView view = (sender as GridView);
            //    view.DetailHeight = Int32.MaxValue;
            //    view.TopRowIndex = view.GetVisibleIndex(e.RowHandle);
            //};

            gridList.MainGrid.ViewRegistered += (object sender, DevExpress.XtraGrid.ViewOperationEventArgs e) =>
            {

                GridView view = e.View as GridView;

                if (view.LevelName == "출고시리얼")
                {
                    gridList.SetVisible(view, false,
                              "CORP_CD"
                              , "EDIR_NO"
                              , "EDIR_SQ"
                              , "PDIR_NO"
                              , "PSQ"
                              );

                }
                else if (view.LevelName == "출고박스")
                {
                    gridList.SetVisible(view, false,
                               "CORP_CD"
                               , "EDIR_NO"
                               , "EDIR_SQ"
                               , "PDIR_NO"
                               , "BSERIAL_NO"
                               );



                    view.ExpandAllRows();

                }
                else if (view.LevelName == "출고상세")
                {
                    gridList.SetVisible(view, false,
                               "CORP_CD"
                               , "IP_FLAG"
                               );

                    view.ExpandAllRows();
                }


                foreach (GridColumn item in view.Columns)
                {
                    if (item.ColumnType == typeof(Decimal) || item.ColumnType == typeof(int))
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

                //gridList.SetVisible(view, false,
                //           "CORP_CD"
                //           , "PSQ"
                //           , "SSQ"
                //           , "PDIR_NO"
                //           , "SPART_CD"
                //           , "DATA_REGNT"
                //           , "REMK"
                //           , "SITEM_CD"
                //           , "SITEM_CD_NM"
                //           );

                GridViewInfo viewInfo = view.GetViewInfo() as GridViewInfo;
                int height = viewInfo.CalcRealViewHeight(new Rectangle(0, 0, int.MaxValue, int.MaxValue));
                view.DetailHeight = height;


                //gridList.Height = CalcGridHeight();
                //gridList.Height = 5000;
                //view.DetailHeight = 5000;

                view.MasterRowExpanded += new CustomMasterRowEventHandler(view_MasterRowExpanded);

                gridList.SetMasterDetailOptionView(view);

                view.BestFitColumns();
            };
        }
        #endregion

        void view_MasterRowExpanded(object sender, CustomMasterRowEventArgs e)
        {
            GridView view = (sender as GridView);
            view.DetailHeight = Int32.MaxValue;
            view.TopRowIndex = view.GetVisibleIndex(e.RowHandle);


            //gridList.Height = 2000;
            //gridList.MainView.DetailHeight = 2000;

            //gridList.AutoScrollMinSize = new Size(0, 2000);


        }

        private int CalcGridHeight()
        {
            int height = 0;


            foreach (GridView view in gridList.MainGrid.Views)
            {
                if (view.ParentView != null)
                {
                    //if ((view.ParentView as GridView).DetailTabHeaderLocation = DevExpress.XtraTab.TabHeaderLocation.top)
                    //{

                    //}

                    height += 25;

                    GridViewInfo viewInfo = view.GetViewInfo() as GridViewInfo;

                    if (view.OptionsView.ShowColumnHeaders)
                    {
                        height += viewInfo.ViewRects.ColumnPanel.Height;
                    }

                    if (view.OptionsView.ShowGroupPanel)
                    {
                        height += viewInfo.ViewRects.GroupPanel.Height;
                    }

                    if (view.OptionsView.ShowFooter)
                    {
                        height += viewInfo.ViewRects.Footer.Height;
                    }

                    if (view.OptionsView.ShowViewCaption)
                    {
                        height += viewInfo.ViewRects.ViewCaption.Height;
                    }

                    int rowHeight = Math.Max(viewInfo.MinRowHeight, view.RowHeight);

                    height += view.RowCount * (rowHeight + 2);

                }
            }

            return height;
        }


        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Preview = false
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

                //txtPdirNo.mCodeBoxVisible = false;
                //txtPdirNo.txtCodeNm.Properties.Buttons[0].Kind = ButtonPredefines.Search;
                //txtPdirNo.txtCodeNm.ButtonClick += (object sender, ButtonPressedEventArgs e) =>
                //{
                //    if (e.Button.Index == 0)
                //    {
                //        //PM150110L10 form = new PM150110L10();
                //        //form.SetOpenFormSub(this, false, EditModeEnum.New, null);
                //        //if (form.ShowDialog() == DialogResult.OK)
                //        //{
                //        //    DataParam returnValue = form.ReturnData as DataParam;

                //        //    if (returnValue != null)
                //        //    {
                //        //        txtPdirNo.CodeName = returnValue["PDIR_NO"].GetNullToEmpty();
                //        //        txtPdirNo.CodeId = returnValue["PDIR_NO"].GetNullToEmpty();
                //        //    }
                //        //}
                //    }
                //};
                //제품
                txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });

                ////지시구성원코드, 지시조직코드
                //txtPdirEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, txtPdirEmpNo.CodeName });
                //txtPdirEmpNo.EditValueChanged += (object value) =>
                //{
                //    DataParam param = value as DataParam;
                //    if (param != null)
                //    {
                //        txtPdirEmpNo.CodeId = param["EMP_NO"].ToString();
                //        txtPdirEmpNo.CodeName = param["EMP_NAME"].ToString();
                //    }
                //};

                SetFieldNames();

                datEdirDt.EditFrValue = DateTime.Now.AddDays(-7);
                datEdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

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


                DataRequest req = null;
                DataResult res = null;

                try
                {
                    req = new DataRequest();

                    DataTable dtParams = new DataTable().RowAdd()
                                            .DataTableColumnInputData("R_DUMMY", "INIT")
                                            ;

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_PD410110L10_R10 = dtParams;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        gridList.Init();

                        gridList.SetMasterDetailOption();

                        DataTable dtMst = res.GetData(0).Copy();

                        foreach (DataColumn col in dtMst.Columns)
                        {
                            if (col.DataType == typeof(Decimal))
                            {
                                gridList.AddColumn(col.ColumnName, HorzAlignment.Far, FormatType.Numeric, "N0");
                            }
                            else
                            {
                                gridList.AddColumn(col.ColumnName);
                            }

                        }

                        //gridList.SetVisible(false,
                        //    "CORP_CD"
                        //    , "EDIR_CLS"
                        //    , "WACD"
                        //    , "RWACD"
                        //    , "EDIR_ORG_NO"
                        //    , "EDIR_EMP_NO"
                        //    , "TRNS_EMP_NO"
                        //    , "EDIR_CLS_NM"
                        //    , "WACD_NM"
                        //    , "RWACD_NM"
                        //    , "EDIR_VEND_NO"
                        //    , "REGN_CLS"
                        //    , "EMET_CLS"
                        //    , "RORD_NO"
                        //    , "RORD_SQ"
                        //    , "DEL_YN"
                        //    , "TOTAL_CNT"
                        //    );

                        gridList.EmptyDataTableBinding(true);
                        gridList.BestFitColumns();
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
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 로우클릭 //
        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (gridList.MainView.GetDetailView(e.RowHandle, 0) == null)
                {
                    gridList.MainView.SetMasterRowExpanded(e.RowHandle, true);
                }
                else
                {
                    gridList.MainView.SetMasterRowExpanded(e.RowHandle, false);
                }

            }
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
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

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "")
                                        ;

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD410110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataTable dtMst = res.GetData(0).Copy();
                    DataTable dtSub = res.GetData(1).Copy();
                    DataTable dtBox = res.GetData(2).Copy();
                    //DataTable dtSerial = res.GetData(3).Copy();

                    DataSet ds = new DataSet();

                    ds.Tables.Add(dtMst);
                    ds.Tables.Add(dtSub);
                    ds.Tables.Add(dtBox);
                    //ds.Tables.Add(dtSerial);

                    ds.Relations.Add(new DataRelation("출고상세"
                        , new DataColumn[] { ds.Tables[0].Columns["CORP_CD"], ds.Tables[0].Columns["EDIR_NO"] }
                        , new DataColumn[] { ds.Tables[1].Columns["CORP_CD"], ds.Tables[1].Columns["EDIR_NO"] }
                    ));

                    ds.Relations.Add(new DataRelation("출고박스"
                      , new DataColumn[] { ds.Tables[1].Columns["CORP_CD"], ds.Tables[1].Columns["EDIR_NO"], ds.Tables[1].Columns["EDIR_SQ"] }
                      , new DataColumn[] { ds.Tables[2].Columns["CORP_CD"], ds.Tables[2].Columns["EDIR_NO"], ds.Tables[2].Columns["EDIR_SQ"] }
                    ));


                    //ds.Relations.Add(new DataRelation("출고시리얼"
                    //    , new DataColumn[] { ds.Tables[2].Columns["CORP_CD"], ds.Tables[2].Columns["PDIR_NO"], ds.Tables[2].Columns["PSQ"] }
                    //    , new DataColumn[] { ds.Tables[3].Columns["CORP_CD"], ds.Tables[3].Columns["PDIR_NO"], ds.Tables[3].Columns["PSQ"] }
                    //));

                    gridList.DataSource = ds.Tables[1];
                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridList.BestFitColumns();
                    SetRecords(gridList.TotalRecords, gridList.CurrentRecords);

                    gridList.ExpandAllRows();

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

        #endregion

        #region // 버튼핸들링 //
        protected override void ActExport()
        {
            gridList.ExportToXlsx(true);
        }
        protected override void ActPreview()
        {
            gridList.PrintPreview();
        }
        protected override void ActPrint()
        {
            gridList.MainView.Print();
        }
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion
    }
}