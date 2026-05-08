#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD710410L10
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
using System.Drawing;

#endregion

namespace GMINMES.View.PD
{
    public partial class PD710410L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public PD710410L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridEx.PagingChanged += gridEx_PagingChanged;
            btnB.Click += btnB_Click;

            //재고 색깔표시
            this.gridEx.MainView.CustomDrawCell += (object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e) =>
            {
                if (e.Column.FieldName == "JQTY")
                {
                    if (this.gridEx.GetValue(e.RowHandle, "CHK").GetNullToEmpty() == "Y")
                    {
                        e.Appearance.ForeColor = Color.Red;
                        e.Appearance.BackColor = Color.Yellow;
                    }
                }
            };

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
                lcItemInvnDt.Tag = true;
                lcItemItemmCls.Tag = true;
                lcItemTeamCls.Tag = true;
                //레이블 명칭 설정
                SetFieldNames();

                dteInvnDt.EditFrValue = DateTime.Now.AddDays(-1);
                dteInvnDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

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

                //공장구분 
                lupTeamCls.SetDefault();
                lupTeamCls.SetNullText("선택");
                lupTeamCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
                if (lupTeamCls.RowCount > 0) lupTeamCls.SelectedIndex = 0;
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
            dteInvnDt.EditFrValue = DateTime.Now.AddDays(-1);
            dteInvnDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.SetPageSize(10000);
            gridEx.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_NM","품목명");
            gridEx.AddColumn("ITEM_RV","품목리비전",false);
            gridEx.AddColumn("ITEMM_CLS_NM", "품목구분", HorzAlignment.Center);
            gridEx.AddColumn("TEAM_CLS_NM", "공장구분", HorzAlignment.Center);
            gridEx.AddColumn("ITEM1_CLS_NM", "대분류");
            gridEx.AddColumn("ITEM2_CLS_NM", "중분류");
            gridEx.AddColumn("ITEM3_CLS_NM", "소분류");
            gridEx.AddColumn("ITEM_SIZE", "규격");
            gridEx.AddColumn("UNIT_CLS_NM", "단위", HorzAlignment.Center);
            gridEx.AddColumn("UPRI", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("SAFE_QTY", "안전재고", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("JJQTY", "전재고", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("IJQTY", "입고", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("OJQTY", "출고", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("GJQTY", "조정", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("RJQTY", "현재고", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("JJPRI", "전재고", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("IJPRI", "입고", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("OJPRI", "출고", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("GJPRI", "조정", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("RJPRI", "현재고", HorzAlignment.Far, FormatType.Numeric, "n1");
            gridEx.AddColumn("SUB_SIZE", "하위규격(비고)");

            gridEx.BandedView.Bands.Cast<GridBand>().ToList().ForEach(delegate (GridBand band) { band.Caption = ""; });
            gridEx.BandedView.SetGridBandAddedEx("재고수량", "QTY",
                "JJQTY",
                "IJQTY",
                "OJQTY",
                "GJQTY",
                "RJQTY"
                );
            gridEx.BandedView.SetGridBandAddedEx("재고금액", "PRI",
                    "JJPRI",
                    "IJPRI",
                    "OJPRI",
                    "GJPRI",
                    "RJPRI"
                    );

            gridEx.SetWidth("ITEM_CD", 90);
            gridEx.SetWidth("ITEM_NM", 280);
            gridEx.SetWidth("ITEM1_CLS_NM", 80);
            gridEx.SetWidth("ITEM2_CLS_NM", 80);
            gridEx.SetWidth("ITEM3_CLS_NM", 80);
            gridEx.SetWidth("ITEM_SIZE", 150);
            gridEx.SetWidth("SUB_SIZE", 150);
            gridEx.SetWidth("JJQTY", 80);
            gridEx.SetWidth("IJQTY", 80);
            gridEx.SetWidth("OJQTY", 80);
            gridEx.SetWidth("GJQTY", 80);
            gridEx.SetWidth("RJQTY", 80);
            gridEx.SetWidth("JJPRI", 80);
            gridEx.SetWidth("IJPRI", 80);
            gridEx.SetWidth("OJPRI", 80);
            gridEx.SetWidth("GJPRI", 80);
            gridEx.SetWidth("RJPRI", 80);

            gridEx.ShowFooter = true;
            gridEx.BestFitColumns();

            // 최종정리
            gridEx.EmptyDataTableBinding(true);
            gridEx.BestFitColumns();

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

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {

                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("V_PAGE_NO", gridEx.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridEx.PageSize)
                    .DataTableColumnInputData("R_CRUD", "R10");


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD710410L10_R10 = dtMst;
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

        //재고현황 출력
        void btnB_Click(object sender, EventArgs e)
        {
            int Rowcnt = gridEx.RecordCount.GetIntNullToZero();
            string ItemmCls = lupItemmCls.EditValue.GetNullToEmpty();
            string TeamCls = lupTeamCls.EditValue.GetNullToEmpty();
            if (Rowcnt == 0)
            {
                MsgBox.Show("조회된 데이터가 존재하지 않습니다.");
                return;
            }
            if (ItemmCls == "" || TeamCls == "")
            {
                MsgBox.Show("품목구분과 사업부구분은 필수항목 입니다.");
                return;
            }
            DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R10");

            new PD710410T10(dtMst);
        }


        private void fnProcess(string strCRUD)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lcGroupSearch).DataTableColumnInputData("R_CRUD", strCRUD);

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