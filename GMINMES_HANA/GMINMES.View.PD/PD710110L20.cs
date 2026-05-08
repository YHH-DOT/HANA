#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD710110L20
// Description  : 재고목록조회
// Create By    : 2016.11.21 
//
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Dynamic;
using DevExpress.Utils;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;
using GMINMES.View.Controls;
using DevExpress.XtraGrid.Views.BandedGrid;
using GMINMES.View.Handler;
using Microsoft.VisualBasic;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using System.Drawing;
using GMINMES.Util.Handler;


#endregion

namespace GMINMES.View.PD
{
    public partial class PD710110L20 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public PD710110L20()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridEx.RowClick += gridEx_RowClick;
            gridEx.PagingChanged += gridEx_PagingChanged;
            this.gridEx.MainView.CustomDrawCell += (object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)=>
            {
                if (this.gridEx.GetValue(e.RowHandle, "SAFE_ST").GetNullToEmpty() == "N")
                {
                    e.Appearance.ForeColor = Color.Red;
                    e.Appearance.BackColor = Color.Yellow;
                }
            };
            btnA.Click += btnA_Click;
            btnB.Click += btnB_Click;

            Dictionary<string, string> disSubFiels = new Dictionary<string, string>();
            disSubFiels.Add("ITEM_CD", "제품코드");
            disSubFiels.Add("PART_CD", "품목코드");
            disSubFiels.Add("PART_CD_NM", "품목명");
            disSubFiels.Add("WQTY", "이월수량");
            disSubFiels.Add("IQTY", "입고수량");
            disSubFiels.Add("OQTY", "출고수량");
            disSubFiels.Add("JQTY", "재고수량");
            disSubFiels.Add("PART_DAY", "자재소요일");

            gridEx.MainGrid.ViewRegistered += (object sender, DevExpress.XtraGrid.ViewOperationEventArgs e) =>
            {
                GridView view = e.View as GridView;
                foreach (GridColumn col in view.Columns)
                {
                    if (disSubFiels.ContainsKey(col.FieldName))
                    {
                        col.Caption = disSubFiels[col.FieldName];
                    }
                }

                view.CustomDrawCell += (object sender2, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e2) =>
                {
                    if (view.GetRowCellValue(e2.RowHandle, "SAFE_ST").GetNullToEmpty() == "N")
                    {
                        e2.Appearance.ForeColor = Color.Red;
                        e2.Appearance.BackColor = Color.Yellow;
                    }
                };

            };

            gridEx.MainView.MasterRowExpanded += (object sender, CustomMasterRowEventArgs e)=>
            {
                GridView view = sender as GridView;
                GridView detailView = view.GetDetailView(e.RowHandle, e.RelationIndex) as GridView;

                detailView.Columns["SAFE_ST"].Visible = false;
                
                detailView.BestFitColumns();
            };
            

        }
        #endregion
        
        //---------------------------------------------------------------------
        // 초기화
        //---------------------------------------------------------------------
        #region InitButtons
        protected override void InitButtons()
        {
            //가용버튼 설정
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            try
            {
                lcItemInvnYm.Tag = true;
                lcItemMm.Tag = true;
                //lcItemWacd.Tag = true;
                //lcItemItemmCls.Tag = true;


                //레이블 명칭 설정
                SetFieldNames();

                fteItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", "ITEM_CD", "ITEM_CD_NM",  new List<object> { GlobalVar.CorpCd, fteItemCd.CodeName });

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                DataTable tb = new DataTable();
                //tb.Columns.Add("id", typeof(string));
                tb.Columns.Add("code", typeof(string));
                tb.Columns.Add("name", typeof(string));

                DataRow dr = tb.NewRow();
                dr["code"] = "";
                dr["name"] = "선택";
                tb.Rows.Add(dr);

                for (int i = 2015; i < 2041; i++)
                {
                    dr = tb.NewRow();
                    dr["code"] = i.ToString();
                    dr["name"] = i.ToString();
                    tb.Rows.Add(dr);
                }

                cboInvnYm.DisplayMember = "name";
                cboInvnYm.ValueMember = "code";
                cboInvnYm.DataSource = tb;
                //cboInvnYm.EditValue = System.DateTime.Today.Year;
                ///////////////

                DataTable tb2 = new DataTable();
                tb2.Columns.Add("code", typeof(string));
                tb2.Columns.Add("name", typeof(string));

                DataRow dr2 = tb2.NewRow();
                dr2["code"] = "";
                dr2["name"] = "선택";
                tb2.Rows.Add(dr2);

                for (int i = 1; i < 13; i++)
                {
                    string strMm = "0" + i.ToString();
                    strMm = strMm.Substring(strMm.Length - 2, 2);

                    dr2 = tb2.NewRow();
                    dr2["code"] = strMm;
                    dr2["name"] = strMm;            // i.ToString();
                    tb2.Rows.Add(dr2);
                }

                cboMm.Init();
                cboMm.DisplayMember = "name";
                cboMm.ValueMember = "code";
                cboMm.DataSource = tb2;

                //제품구분
                lupItemmCls.SetDefault();
                lupItemmCls.SetNullText("선택");
                lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                if (lupItemmCls.RowCount > 0) lupItemmCls.SelectedIndex = 0;


                //대분류
                lueItem1Cls.SetDefault();
                lueItem1Cls.SetNullText("선택");
                lueItem1Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1020", GlobalVar.CorpCd);
                if (lueItem1Cls.RowCount > 0) lueItem1Cls.SelectedIndex = 0;

                //중분류
                lueItem2Cls.SetDefault();
                lueItem2Cls.SetNullText("선택");
                lueItem2Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1030", GlobalVar.CorpCd);
                if (lueItem2Cls.RowCount > 0) lueItem2Cls.SelectedIndex = 0;

                //소분류
                lueItem3Cls.SetDefault();
                lueItem3Cls.SetNullText("선택");
                lueItem3Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1040", GlobalVar.CorpCd);
                if (lueItem3Cls.RowCount > 0) lueItem3Cls.SelectedIndex = 0;


                //창고
                lueWacd.SetDefault();
                lueWacd.SetNullText("선택");
                lueWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
                if (lueWacd.RowCount > 0) lueWacd.SelectedIndex = 0;

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            //controls.CallMethod("Clear");

            cboInvnYm.EditValue = System.DateTime.Today.Year;
            cboMm.EditValue = System.DateTime.Today.Month.ToString("00");

        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.SetMasterDetailOption();
            gridEx.SetPageSize(10000);
            gridEx.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_NM", "제품명");
            gridEx.AddColumn("D_PRO_CNT", "금일생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("D_CHK_CNT", "금일검사수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("M_PRO_CNT", "월생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("M_CHK_CNT", "월검사수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("R_BAD_QTY", "월릴불량수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("WQTY", "이월수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("IQTY", "입고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("OQTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("JQTY", "재고수량", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridEx.BestFitColumns();

            /*
            #region Band
            gridEx.BandedView.Bands.Cast<GridBand>().ToList().ForEach(delegate (GridBand band) { band.Caption = ""; });
            gridEx.BandedView.SetGridBandAddedEx("생산&검사", "QTY",
                "D_PRO_CNT",
                "D_CHK_CNT",
                "M_PRO_CNT",
                "M_CHK_CNT"
                );

            gridEx.SetWidth("ITEM_CD", 80);
            gridEx.SetWidth("ITEM_NM", 110);

            gridEx.SetWidth("D_PRO_CNT", 80);
            gridEx.SetWidth("D_CHK_CNT", 80);
            gridEx.SetWidth("M_PRO_CNT", 80);
            gridEx.SetWidth("M_CHK_CNT", 80);

            gridEx.SetWidth("WQTY", 80);
            gridEx.SetWidth("IQTY", 80);
            gridEx.SetWidth("OQTY", 80);
            gridEx.SetWidth("JQTY", 80);

            gridEx.ShowFooter = true;
            
            gridEx.BestFitColumns();
            #endregion
            */




        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        #region gridEx_RowClick
        void gridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                object cd = gridEx.GetValue(e.RowHandle, "EDIR_NO");
                if (cd != null)
                {
                    ShowEdit(cd);
                }
            }
        }
        #endregion

        #region gridEx_PagingChanged
        void gridEx_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                PD210110E10 form = new PD210110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 툴바버튼 핸들링
        //---------------------------------------------------------------------
        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        //---------------------------------------------------------------------
        // 데이터 핸들링
        //---------------------------------------------------------------------
        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (DataValidate(lc) == false) return;

            string strINVN_YM = cboInvnYm.Text + "-" + cboMm.Text;

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_INVN_YM", strINVN_YM); 
                DataTable dtDtl = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R20")
                    .DataTableColumnInputData("V_INVN_YM", strINVN_YM);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD710110L20_R10 = dtMst;
               
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataTable dtTable = res.GetData(0);

                    sendValue.USP_PD710110L20_R10 = dtDtl;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    DataTable dtColumn = res.GetData(0);

                    DataSet dsTablesAndColumn = new DataSet();

                    dsTablesAndColumn.Tables.Add(dtTable);
                    dsTablesAndColumn.Tables.Add(dtColumn);
                    dsTablesAndColumn.Relations.Add(new DataRelation("상세조회"
                        , dsTablesAndColumn.Tables[0].Columns["ITEM_CD"]
                        , dsTablesAndColumn.Tables[1].Columns["ITEM_CD"]));
                    
                    gridEx.DataSource = dsTablesAndColumn.Tables[0];

                    gridEx.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridEx.BestFitColumns();
                    SetRecords(gridEx.TotalRecords, gridEx.CurrentRecords);

                    gridEx.BestFitColumns();

                    
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // Export & Print
        //---------------------------------------------------------------------
        #region Export & Print
        protected override void ActExport()
        {
            gridEx.ExportToXlsx(true);
        }
        protected override void ActPreview()
        {
            gridEx.PrintPreview();
        }
        protected override void ActPrint()
        {
            gridEx.MainGrid.Print();
        }
        #endregion

        void btnA_Click(object sender, EventArgs e)
        {
            fnProcess("R10");
        }

        void btnB_Click(object sender, EventArgs e)
        {
            fnProcess("R20");
        }


        private void fnProcess(string strCRUD)
        {
            string strINVN_YM = cboInvnYm.Text + "-" + cboMm.Text;

            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lcGroupSearch).DataTableColumnInputData("R_CRUD", strCRUD)
                                                                          .DataTableColumnInputData("V_INVN_YM", strINVN_YM);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD000010P10_A20 = dtMst;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

                        DataLoad(null);
                    }
                    else
                    {
                        ShowErrBox(res.GetErrorMessage());
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }

        }
    }
}