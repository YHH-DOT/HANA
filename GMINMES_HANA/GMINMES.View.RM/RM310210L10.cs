#region Header
//---------------------------------------------------------------------------
//
// Class Name   : RM310210L10
// Description  : 수입검사현황(수입검사)
// Create By    : 2020.07.29 박민지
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
using DevExpress.XtraBars;
using System.IO;

namespace GMINMES.View.RM
{
    public partial class RM310210L10 : BaseForm
    {

        #region Constructor
        public RM310210L10()
        {
            InitializeComponent();

            gridM10.SelectionChanged += gridM10_SelectionChanged;
        }
        #endregion

        #region 이벤트
        private void gridM10_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            //TXTBOX에 값 대입
            txtPordNo.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PORD_NO");
            txtPordSq.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PORD_SQ");
            txtPordEmpNo.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PORD_EMP_NM");
            txtPordVendNo.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PORD_VEND_NM");

            try
            {
                req = new DataRequest();
                DataTable dtParams = new DataTable().RowAdd().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R11")
                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("V_INP_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "INP_NO"))
                    .DataTableColumnInputData("V_INP_SQ", gridM10.GetValue(gridM10.FocusedRowHandle, "INP_SQ"))
                    .DataTableColumnInputData("V_PORD_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "PORD_NO"))
                    .DataTableColumnInputData("V_PORD_SQ", gridM10.GetValue(gridM10.FocusedRowHandle, "PORD_SQ"))
                    .DataTableColumnInputData("V_ITEM_CD", gridM10.GetValue(gridM10.FocusedRowHandle, "ITEM_CD"));

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_RM310110L10_R20 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    //만약 불러온 데이터가 없다면, ActNew() 메서드 실행
                    if (res.GetData(0).Rows.Count <= 0)
                    {
                        gridM11.DataTable.Clear();
                    }
                    else
                    {
                        //Grid11에 데이터 바인딩
                        gridM11.DataSource = res.GetData(0);
                        gridM11.BestFitColumns();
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
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion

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
                New = false,
                Export = true,
                Print = true,
                Preview = true
                
            });
		}

        protected override void InitCombo()
        {
            try
            {
                //발주구분
                lupPordCls.SetDefault();
                lupPordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv3, "PD1180", GlobalVar.CorpCd, "1");

                //제품구분
                lupItemmCls.SetDefault();
                lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);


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
                chkComYn.EditValue = "";
                datPordDt.EditFrValue = DateTime.Now.AddDays(-7);
                datPordDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                chkComYn.EditValue = "";
                txtPordNo.SetEnable(false);
                txtPordSq.SetEnable(false);
                txtPordVendNo.SetEnable(false);
                txtPordEmpNo.SetEnable(false);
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
                gridM10.Init();
                gridM10.AddColumn("INP_NO", "입고번호", HorzAlignment.Center);
                gridM10.AddColumn("INP_SQ", "입고순번", HorzAlignment.Center);
                gridM10.AddColumn("INP_DT", "입고일자", HorzAlignment.Center);
                gridM10.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridM10.AddColumn("PORD_SQ", "순번", HorzAlignment.Center);
                gridM10.AddColumn("PORD_CLS", "발주구분", false);
                gridM10.AddColumn("PORD_CLS_NM", "발주구분", HorzAlignment.Center);
                gridM10.AddColumn("PORD_NM", "발주명칭");                
                gridM10.AddColumn("ITEM_CD", "품목코드");
                gridM10.AddColumn("ITEM_NM", "품목코드명");
                //gridM10.AddColumn("ITEM_RV", "품목리비전");
                gridM10.AddColumn("ITEM_SIZE", "규격");
                //gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("UNIT_CLS_NM", "단위");
                gridM10.AddColumn("PSAG_CLS", "발주사급구분", false);
                gridM10.AddColumn("PSAG_CLS_NM", "발주사급구분", HorzAlignment.Center);
                gridM10.AddColumn("PSAG_WACD", "사급창고코드", false);
                gridM10.AddColumn("PSAG_WACD_NM", "사급창고");
                gridM10.AddColumn("QTY", "발주수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("IQTY", "입고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridM10.AddColumn("JQTY", "잔량", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridM10.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridM10.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridM10.AddColumn("PORD_ORG_NO", "발주부서코드", false);
                //gridM10.AddColumn("PORD_ORG_NM", "발주부서코드");
                //gridM10.AddColumn("PORD_EMP_NO", "발주담당", false);
                //gridM10.AddColumn("PORD_EMP_NM", "발주담당", HorzAlignment.Center);
                gridM10.AddColumn("VEND_NO", "입고업체코드", false);
                gridM10.AddColumn("VEND_NM", "입고업체");
                gridM10.AddColumn("PORD_VEND_NO", "발주업체코드", false);
                gridM10.AddColumn("PORD_VEND_NM", "발주업체");
                //gridM10.AddColumn("VEND_REPR", "업체담당자", HorzAlignment.Center);
                //gridM10.AddColumn("REQ_DT", "납품요구일자", HorzAlignment.Center);
                //gridM10.AddColumn("REQ_POSI", "납품장소");
                gridM10.AddColumn("LOT_NO", "LOT번호");
                gridM10.AddColumn("REMK", "비고");
                gridM10.AddColumn("COM_YN", "완료여부", false);
                gridM10.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);
                gridM10.AddColumn("DATA_REGDT", "등록(수정)일시", HorzAlignment.Center, FormatType.DateTime, "yyyy.MM.dd HH:mm");

                //gridM10.SetWidth("PORD_DT", 100);
                //gridM10.SetWidth("PORD_NM", 130);
                //gridM10.SetWidth("PORD_CLS_NM", 80);
                //gridM10.SetWidth("QTY", 80);
                //gridM10.SetWidth("UPR", 80);
                //gridM10.SetWidth("AMT", 80);

                //gridM10.Columns["PORD_NO"].Fixed = FixedStyle.Left;
                //gridM10.Columns["PORD_DT"].Fixed = FixedStyle.Left;
                //gridM10.Columns["PORD_CLS_NM"].Fixed = FixedStyle.Left;

                //gridM10.SetMerge(new List<string> { "PORD_NO", "PORD_DT", "PORD_CLS_NM", "PORD_NM" });

                gridM10.BestFitColumns();

                ////좌측 공정품질확인사항 리스트 영역
                gridM11.AddColumn("INP_NO", "발주전표번호", false);
                gridM11.AddColumn("INP_SQ", "발주전표순번", false);
                gridM11.AddColumn("ISQ", "검사순번", HorzAlignment.Center, FormatType.Numeric, "0");
                gridM11.AddColumn("ITEM_CD", "품목코드");
                gridM11.AddColumn("ITEM_NM", "품목명");
                //gridM11.AddColumn("ITEM_RV", "리비전");
                gridM11.AddColumn("INP_QTY", "입고수량",false);
                gridM11.AddColumn("GOD_QTY", "양품수량",false);
                gridM11.AddColumn("PBAD_CLS", "불량코드",false);
                gridM11.AddColumn("PBAD_CLS_NM", "불량코드명");
                gridM11.AddColumn("BAD_QTY", "불량수량");
                gridM11.AddColumn("WACD2", "표시사항");
                gridM11.AddColumn("TRANS_CD", "온도구분");
                gridM11.AddColumn("TEMPERATURE", "온도");
                gridM11.AddColumn("INS_EMP_NO", "검사자코드", false);
                gridM11.AddColumn("INS_EMP_NM", "검사자");
                gridM11.AddColumn("INS_DT", "검사일자");

                //표시사항
                gridM11.SetRepositoryItemLookUpEdit("TRANS_CD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD5120", GlobalVar.CorpCd });

                gridM11.SetEnable(false);

                gridM11.BestFitColumns();
            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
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
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_RM310110L10_R20 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetData(0).Rows.Count <= 0)
                    {
                        ShowMsgBox("조회 결과가 없습니다.");
                        gridM11.Clear();
                        txtPordNo.EditValue = "";
                        txtPordSq.EditValue = "";
                    }
                    gridM10.DataSource = res.GetData(0);
                    gridM10.BestFitColumns();

                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;

                    SetRecords(gridM10.TotalRecords, gridM10.CurrentRecords);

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
           
    }
}