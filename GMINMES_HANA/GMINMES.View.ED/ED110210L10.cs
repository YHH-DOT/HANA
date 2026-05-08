#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : ED110210L10
// Description  : 금형상세현황 
// Created		: 2016.11.22 
// Author		: 안경은
//
///////////////////////////////////////////////////////////////////////////////
#endregion

#region // Using //////////////////////////////////////////////////////////////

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

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraGrid.Columns;

using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Util.Handler;
using GMINMES.Win.Utils;
using GMINMES.View.Bases;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.View.Upload;
using DevExpress.XtraEditors.Popup;
using DevExpress.Utils.Win;
using DevExpress.XtraEditors.Controls;

#endregion

namespace GMINMES.View.ED
{
    public partial class ED110210L10 : BaseForm
    {
        private int mFocusedRow = -1;
        public ED110210L10()
        {
            InitializeComponent();

            lcTabDstr.SelectedTabPageIndex = 0;

            gridList.RowClick += MainGrid_RowClick;
            GridM10.RowClick += gridDstrList_RowClick;

        }

        #region // 그리드로우클릭 // 
        void MainGrid_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                DtlDataLoad();
            }
        }

        void gridDstrList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                ShowEdit(GridM10.GetValue(e.RowHandle, "MOLD_CD"));
            }

        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                ED110110E10 form = new ED110110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region // 컨드롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(
                isNew: false, 
                isSave: false, 
                isDelete: false, 
                isRefresh: true, 
                isExport: true, 
                isPreview: true,
                isPrevious: false, 
                isPrint: true
                );
        }
        protected override void InitControls()
        {

            SetFieldNames();

            //금형분류
            lupMoldCls.SetDefault();
            lupMoldCls.SetNullText("선택");
            lupMoldCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "ED1010", GlobalVar.CorpCd);
            if (lupMoldCls.RowCount > 0) lupMoldCls.SelectedIndex = 0;

            //설치공장
            lupSetFactCls.SetDefault();
            lupSetFactCls.SetNullText("선택");
            lupSetFactCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "ED1080", GlobalVar.CorpCd);
            if (lupSetFactCls.RowCount > 0) lupSetFactCls.SelectedIndex = 0;

            //설치공정
            lupSetProcCls.SetDefault();
            lupSetProcCls.SetNullText("선택");
            lupSetProcCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1090", GlobalVar.CorpCd);
            if (lupSetProcCls.RowCount > 0) lupSetProcCls.SelectedIndex = 0;

            chkUseYn.EditValue = "Y";

        }
   
        protected override void InitGrid()
        {
            #region Top Grid
            gridList.Init();
            gridList.AddColumn("CORP_CD", "회사코드", false);
            gridList.AddColumn("MOLD_CD", "금형코드", HorzAlignment.Center);
            gridList.AddColumn("MOLD_NM", "금형명칭");
            gridList.AddColumn("SET_MOLD_CD", "동일금형코드", false);
            gridList.AddColumn("SET_MOLD_NM", "동일금형코드");
            gridList.AddColumn("MOLD_CLS_NM", "금형분류", HorzAlignment.Center);
            gridList.AddColumn("MOLD_SIZE", "금형규격");
            gridList.AddColumn("MOLD_SUB_SIZE", "하위규격");
            gridList.AddColumn("MOLD_WHT", "실물크기");
            gridList.AddColumn("PROC_SEQ", "공정순서");
            gridList.AddColumn("MOLD_MD", "모델");
            gridList.AddColumn("PB_QTY", "타수", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridList.AddColumn("STAT_CLS_NM", "금형상태", HorzAlignment.Center);

            gridList.AddColumn("CTR_DEPT_NM", "관리부서");
            gridList.AddColumn("CTR_EMP_NM", "관리담당자", HorzAlignment.Center);
            gridList.AddColumn("SET_FACT_CLS_NM", "설치공장");
            gridList.AddColumn("SET_PROC_CLS_NM", "설치공정");
            gridList.AddColumn("ACQ_CLS_NM", "취득구분");
            gridList.AddColumn("ACQ_VEND", "취득업체");
            gridList.AddColumn("ACQ_DT", "취득일자", HorzAlignment.Center);
            gridList.AddColumn("AMT", "취득금액", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridList.AddColumn("DCQ_DT", "폐기일자", HorzAlignment.Center);

            gridList.AddColumn("OWN_CLS_NM", "보유구분", HorzAlignment.Center);
            gridList.AddColumn("RNT_VEND_NM", "대여업체");
            gridList.AddColumn("CON_YY", "내용연수", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridList.AddColumn("CON_PB_QTY", "보증타발수", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridList.AddColumn("ACM_PB_QTY", "누적타발수", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridList.AddColumn("OLD_MOLD_CD", "기존코드", HorzAlignment.Center);
            gridList.AddColumn("MTBF", "MTBF", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridList.AddColumn("MTBF", "MTBF", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridList.AddColumn("MTTF", "MTTF", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridList.AddColumn("REMK", "비고");

            gridList.SetWidth("MOLD_CD", 150);
            gridList.SetWidth("MOLD_CLS_NM", 60);
            gridList.SetWidth("SET_MOLD_NM", 130);
            gridList.SetWidth("MOLD_SIZE", 130);
            gridList.SetWidth("MOLD_SUB_SIZE", 160);
            gridList.SetWidth("MOLD_NM", 100);
            gridList.SetWidth("ACQ_DT", 130);
            gridList.SetWidth("DCQ_DT", 130);
            gridList.SetWidth("MOLD_SIZE", 90);

            gridList.Columns["MOLD_CD"].Fixed = FixedStyle.Left;
            gridList.Columns["MOLD_NM"].Fixed = FixedStyle.Left;
            gridList.BestFitColumns();

            #endregion

            #region Bottom Grid
            GridM10.Init();
            GridM10.ShowFooter = true;

            GridM10.Init();
            GridM10.AddColumn("EHST_NO", "이력전표번호", HorzAlignment.Center);
            GridM10.AddColumn("MOLD_CD", "금형코드", HorzAlignment.Center);
            GridM10.AddColumn("EHST_DT", "이력일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            GridM10.AddColumn("HST_CLS_NM", "변동코드", HorzAlignment.Center);
            GridM10.AddColumn("HST_CONT", "변동항목");
            GridM10.AddColumn("HST_EMP_NO", "처리담당자", false);
            GridM10.AddColumn("HST_ORG_NO", "처리부서코드", false);
            GridM10.AddColumn("HST_EMP_NM", "처리담당자", HorzAlignment.Center);
            GridM10.AddColumn("HST_ORG_NM", "처리부서");
            GridM10.AddColumn("CTR_EMP_NO", "담당자", false);
            GridM10.AddColumn("CTR_ORG_NO", "부서코드", false);
            GridM10.AddColumn("CTR_EMP_NM", "담당자");
            GridM10.AddColumn("CTR_ORG_NM", "부서코드", HorzAlignment.Center);
            GridM10.AddColumn("REP_TM", "소요시간", HorzAlignment.Far, FormatType.Numeric, "n0");
            GridM10.AddColumn("CTR_VEND_NM", "거래처명");
            GridM10.AddColumn("CTR_VEND", "거래처코드", HorzAlignment.Center);
            GridM10.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2");
            GridM10.AddColumn("REMK", "비고");

            GridM10.SetWidth("HST_CONT", 100);
            GridM10.SetWidth("EHST_DT", 100);
            GridM10.SetWidth("CTR_VEND_NM", 120);
            GridM10.SetWidth("REMK", 120);

            GridM10.BestFitColumns();

            GridM11.Init();
            GridM11.AddColumn("MOLD_CD", "금형코드", HorzAlignment.Center);
            GridM11.AddColumn("MOLD_NM", "금형명칭");
            GridM11.AddColumn("OLD_MOLD_CD", "기존코드", HorzAlignment.Center);
            GridM11.AddColumn("ITEM_NM", "품목명");
            GridM11.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
            GridM11.AddColumn("ITEM_RV", "리비전");
            GridM11.AddColumn("ITEM_SIZE", "규격");
            GridM11.AddColumn("SUB_SIZE", "하위규격");
            GridM11.AddColumn("REMK", "비고");
            GridM11.AddColumn("BTNGU", "버튼구분", false);

            GridM12.Init();
            GridM12.ShowFooter = true;
           
            GridM12.Init();
            GridM12.AddColumn("MOLD_CD", "금형코드", HorzAlignment.Center);
            GridM12.AddColumn("SHOT_NO", "타수전표번호", HorzAlignment.Center);
            GridM12.AddColumn("SHOT_DT", "타수일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            GridM12.AddColumn("SHOT_EMP_NO", "담당자코드", false);
            GridM12.AddColumn("SHOT_EMP_NM", "담당자");
            GridM12.AddColumn("SHOT_ORG_NO", "부서코드", false);
            GridM12.AddColumn("SHOT_ORG_NM", "부서코드", HorzAlignment.Center);
            GridM12.AddColumn("SHOT_CLS", "타수구분",false);
            GridM12.AddColumn("SHOT_CLS_NM", "타수구분");
            GridM12.AddColumn("SHOT_CNT", "타수", HorzAlignment.Far, FormatType.Numeric, "n0");
            GridM12.AddColumn("PDIR_NO", "작업지시번호", HorzAlignment.Center);
            GridM12.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center);
            GridM12.AddColumn("PSQ", "실적번호", false);
            GridM12.AddColumn("REMK", "비고");

            GridM12.SetWidth("SHOT_CLS", 100);
            GridM12.SetWidth("SHOT_NO", 120);
            GridM12.SetWidth("SHOT_DT", 100);
            GridM12.SetWidth("SHOT_CNT", 100);
            GridM12.SetWidth("PDIR_NO", 120);
            GridM12.SetWidth("PDIR_SQ", 50);
            GridM12.SetWidth("SHOT_EMP_NM", 80);
            GridM12.SetWidth("SHOT_ORG_NM", 100);
            GridM12.SetWidth("REMK", 200);

            GridM12.BestFitColumns();

            GridM13.AddColumn("CORP_CD", false);
            GridM13.AddColumn("EQUI_CD", "설비코드");
            GridM13.AddColumn("EQUI_NM", "설비명");

            GridM13.BestFitColumns();
            #endregion

        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_USE_YN", chkUseYn.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_ED110210L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);
                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridList.BestFitColumns();
                    SetRecords(gridList.TotalRecords, gridList.CurrentRecords);

                    GridM10.DataSource = res.GetData(1);
                    GridM10.BestFitColumns();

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
            }
        }

        private void DtlDataLoad()
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                object templateId = gridList.GetValue(gridList.FocusedRowHandle, "MOLD_CD");
                if (templateId == null)
                    return;

                DataTable dtParams = (new DataParam() { { "MOLD_CD", templateId } }).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_ED110110E10_A20 = dtParams;
                sendValue.USP_ED110110E10_A30 = dtParams;
                sendValue.USP_ED110110E10_A40 = dtParams;
                sendValue.USP_ED110110E10_A50 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    GridM10.DataSource = res.GetData(0);
                    GridM10.BestFitColumns();
                    GridM11.DataSource = res.GetData(1);
                    GridM11.BestFitColumns();
                    GridM12.DataSource = res.GetData(2);
                    GridM12.BestFitColumns();
                    GridM13.DataSource = res.GetData(3);
                    GridM13.BestFitColumns();
                    SetRecords(GridM10.RecordCount);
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


        #endregion
    }
}