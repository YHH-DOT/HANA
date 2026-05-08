#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD710110L10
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

#endregion

namespace GMINMES.View.PD
{
    public partial class PD710110L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public PD710110L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridEx.RowClick += gridEx_RowClick;
            gridEx.PagingChanged += gridEx_PagingChanged;
            btnA.Click += btnA_Click;
            btnB.Click += btnB_Click;

            //사업부 
            lupTeamCls.SetDefault();
            lupTeamCls.SetNullText("선택");
            lupTeamCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
            if (lupTeamCls.RowCount > 0) lupTeamCls.SelectedIndex = 0;

            lueItem1Cls.EditValueChanged += (object sender, EventArgs e) =>
            {
                lueItem2Cls.DataSource = null;

                if (lueItem1Cls.EditValue.GetNullToEmpty() == "")
                {
                    if (lueItem2Cls.Tag != null)
                    {
                        lueItem2Cls.DataSource = lueItem2Cls.Tag;
                    }
                }
                else
                {
                    DataTable dt = lueItem2Cls.Tag as DataTable;
                    if (dt != null)
                    {
                        var rowFilter = dt.AsEnumerable()
                            .Where(row => row["CD_V1"].GetNullToEmpty() == lueItem1Cls.EditValue.GetNullToEmpty());
                        if (rowFilter.Any())
                        {
                            lueItem2Cls.DataSource = rowFilter.CopyToDataTable();
                        }
                    }


                }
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
                Download = false,
                Export = true,
                Print = true,
                Preview = true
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

                //품목구분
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
                lueItem2Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1030", GlobalVar.CorpCd);
                lueItem2Cls.DataSource = (lueItem2Cls.Tag as DataTable).Copy();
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
            cboInvnYm.EditValue = System.DateTime.Today.Year;
            cboMm.EditValue = System.DateTime.Today.Month.ToString("00");
            rdoItemListCls.EditValue = "10";
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.SetPageSize(10000);
            gridEx.AddColumn("CORP_CD", false);
            gridEx.AddColumn("INVN_YM", false);
            gridEx.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_NM","품목명");
            gridEx.AddColumn("ITEM_RV", "품목리비전",false);
            gridEx.AddColumn("ITEM_SIZE", "규격");
            gridEx.AddColumn("SUB_SIZE", "하위규격");
            gridEx.AddColumn("WACD", "창고", false);
            gridEx.AddColumn("WACD_NM", "창고");
            gridEx.AddColumn("LOCA_NO", "보관위치");
            gridEx.AddColumn("TEAM_CLS", "품목관리팀", false);
            gridEx.AddColumn("TEAM_CLS_NM", "품목관리팀", HorzAlignment.Center);
            gridEx.AddColumn("ITEMM_CLS_NM", "품목구분", HorzAlignment.Center);

            gridEx.AddColumn("UPRI", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("SAFE_QTY", "안전재고", HorzAlignment.Far, FormatType.Numeric, "n2");

            gridEx.AddColumn("WQTY", "이월", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("IQTY", "입고", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("OQTY", "출고", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("JQTY", "재고", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);

            gridEx.AddColumn("WPRI", "이월", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("IPRI", "입고", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("OPRI", "출고", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("JPRI", "재고", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);

            #region Band
            gridEx.BandedView.Bands.Cast<GridBand>().ToList().ForEach(delegate (GridBand band) { band.Caption = ""; });
            gridEx.BandedView.SetGridBandAddedEx("재고수량", "QTY",
                "WQTY",
                "IQTY",
                "OQTY",
                "JQTY"
                );

            gridEx.BandedView.SetGridBandAddedEx("재고금액", "PRI",
                "WPRI",
                "IPRI",
                "OPRI",
                "JPRI"
                );

            gridEx.SetWidth("ITEM_CD", 80);
            gridEx.SetWidth("ITEM_NM", 110);
            gridEx.SetWidth("WACD_NM", 80);
            gridEx.SetWidth("LOCA_NO", 120);

            gridEx.SetWidth("UPRI", 100);
            gridEx.SetWidth("SAFE_QTY", 80);

            gridEx.SetWidth("WQTY", 80);
            gridEx.SetWidth("IQTY", 80);
            gridEx.SetWidth("OQTY", 80);
            gridEx.SetWidth("JQTY", 80);

            gridEx.SetWidth("WPRI", 100);
            gridEx.SetWidth("IPRI", 100);
            gridEx.SetWidth("OPRI", 100);
            gridEx.SetWidth("JPRI", 100);
          
            gridEx.ShowFooter = true;
            gridEx.BestFitColumns();
            #endregion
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

            string strYm = cboInvnYm.Text + "-" + cboMm.Text;
            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {

                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("V_INVN_YM", strYm)
                    .DataTableColumnInputData("V_PAGE_NO", gridEx.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridEx.PageSize)
                    .DataTableColumnInputData("V_DISPLAY", rdoItemListCls.EditValue)
                    .DataTableColumnInputData("R_CRUD", "R10");


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD710110L10_R10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridEx.DataSource = res.GetData(0);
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

        //전기이월
        void btnA_Click(object sender, EventArgs e)
        {
            fnProcess("R10");
        }

        //재고재계산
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