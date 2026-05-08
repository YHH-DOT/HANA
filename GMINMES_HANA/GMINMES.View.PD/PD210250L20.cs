#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD210250L20
// Description  : 발주상세조회
// Create By    : 2017.11.30 안 경 은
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
using GMINMES.Win.Reports;

namespace GMINMES.View.PD
{
    public partial class PD210250L20 : BaseForm
    {
        public object returnValue = new object();
        #region Constructor
        public PD210250L20()
        {
            InitializeComponent();
            btnCom_Y.Click += btnComY_Click;
            btnCom_N.Click += btnComN_Click;

            //전체체크
            chkSelect.Click += chkSelect_Click;
        }
        #endregion

        //---------------------------------------------------------------------
        // 초기화
		//---------------------------------------------------------------------
		#region InitButtons
		protected override void InitButtons()
		{
			SetToolbarButtons(new Models.ToolbarButtons()
			{
                New = false,
				Save = false,
				SaveAndClose = false,
				SaveAndNew = false,
				Cancel = false,
				Delete = false,
				Confirm = false,
				Next = true,
				Previous = false,
				Download = false,
                Export = true,
                Print = true,
                Preview = true
            });
		}
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //발주구분
                lupPordCls.SetDefault();
                lupPordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1180", GlobalVar.CorpCd);
                //발주사급구분
                lupPsagCls.SetDefault();
                lupPsagCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1450", GlobalVar.CorpCd);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
			try
			{
                SetFieldNames();
                //발주업체
                txtPordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, new List<object> { GlobalVar.CorpCd, txtPordVendNo.CodeName });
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
            //발주기간
            datPordDt.EditFrValue = DateTime.Now.AddDays(-7);
            datPordDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
            //완료여부(전체)
            chkComYn.EditValue = "";
        }
        #endregion

        #region 체크박스 클릭 이벤트

        //전체선택 클릭이벤트
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
            }

            for (int i = 0; i < gridM10.RecordCount; i++)
            {
                gridM10.SetValue(i, "CHK", CHK);
            }

        }

        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
			try
            {
                gridM10.Init();
                gridM10.AddColumn("NO", "NO", false);
                gridM10.AddColumn("CHK", HorzAlignment.Center);
                gridM10.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridM10.AddColumn("PORD_DT", "발주일자", HorzAlignment.Center);
                gridM10.AddColumn("PORD_CLS", "발주구분", false);
                gridM10.AddColumn("PORD_CLS_NM", "발주구분", HorzAlignment.Center);
                gridM10.AddColumn("PORD_NM", "발주명칭",false);
                gridM10.AddColumn("PORD_SQ", "순번", HorzAlignment.Center);
                gridM10.AddColumn("ITEM_CD", "품목코드");
                gridM10.AddColumn("ITEM_NM", "품목코드명");
                gridM10.AddColumn("ITEM_RV", "품목리비전",false);
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("UNIT_CD", "단위코드", false);
                gridM10.AddColumn("UNIT_NM", "단위");                
                gridM10.AddColumn("PSAG_CLS", "발주사급구분", false);
                gridM10.AddColumn("PSAG_CLS_NM", "발주사급구분", HorzAlignment.Center);
                gridM10.AddColumn("PSAG_WACD", "사급창고코드", false);
                gridM10.AddColumn("PSAG_WACD_NM", "사급창고");
                gridM10.AddColumn("QTY", "발주수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                //gridM10.AddColumn("EXC_QTY", "발주환산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("IQTY", "입고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("JQTY", "잔량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("PORD_ORG_NO", "발주부서코드", false);
                gridM10.AddColumn("PORD_ORG_NM", "발주부서코드");
                gridM10.AddColumn("PORD_EMP_NO", "발주담당", false);
                gridM10.AddColumn("PORD_EMP_NM", "발주담당", HorzAlignment.Center);
                gridM10.AddColumn("PORD_VEND_NO", "발주업체코드", false);
                gridM10.AddColumn("PORD_VEND_NM", "발주업체");
                gridM10.AddColumn("VEND_REPR", "업체담당자", HorzAlignment.Center);
                gridM10.AddColumn("REQ_DT", "납품요구일자", HorzAlignment.Center);
                gridM10.AddColumn("REQ_POSI", "납품장소");
                gridM10.AddColumn("REMK", "비고");
                gridM10.AddColumn("COM_YN", "완료여부", false);
                gridM10.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);
                gridM10.AddColumn("DATA_REGDT", "등록(수정)일시", HorzAlignment.Center, FormatType.DateTime, "yyyy.MM.dd HH:mm");
                gridM10.AddColumn("COM_DATE", "완료(수정)일시", HorzAlignment.Center, FormatType.DateTime, "yyyy.MM.dd HH:mm");

                gridM10.SetRepositoryItemCheckEdit("CHK");
                gridM10.SetEditable("CHK");

                gridM10.SetWidth("PORD_DT", 100);
                gridM10.SetWidth("PORD_NM", 130);
                gridM10.SetWidth("PORD_CLS_NM", 80);
                gridM10.SetWidth("QTY", 80);
                gridM10.SetWidth("UPR", 80);
                gridM10.SetWidth("AMT", 80);

                gridM10.Columns["CHK"].Fixed = FixedStyle.Left;
                gridM10.Columns["PORD_NO"].Fixed = FixedStyle.Left;
                gridM10.Columns["PORD_DT"].Fixed = FixedStyle.Left;
                gridM10.Columns["PORD_CLS_NM"].Fixed = FixedStyle.Left;

                gridM10.SetMerge(new List<string> { "PORD_NO", "PORD_DT", "PORD_CLS_NM", "PORD_NM" });

                gridM10.ShowFooter = true;
                gridM10.BestFitColumns();
            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion


        #region 입고등록화면 Jump  20.11.09 GHR 추가
        protected override void ActNext()
        {
            //체크가 된것만 저장
            List<DataRow> selectedRows = null;
            selectedRows = gridM10.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").ToList();
          
            if (selectedRows.Any())
            {
                DataTable dtTemp = new DataTable();
                bool chkCls = false;            
                               
                foreach (DataRow row in selectedRows)
                {
                    //발주구분이 '구매발주'인 것만 입고 진행
                    if (row["PORD_CLS_NM"].ToString() != "구매발주")
                    {
                        chkCls = true;
                        ShowMsgBox("구매발주 건이 아닌 항목이 선택되었습니다.");

                        ////gridM10 CHK 초기화
                        foreach (DataRow row2 in selectedRows)
                        {
                            gridM10.SetValue(row2["NO"].GetIntNullToZero() - 1, "CHK", "N");
                        }
                        dtTemp = null;
                        selectedRows = null;
                        return;
                    }
                    //gridM10 CHK 초기화
                    foreach (DataRow row2 in selectedRows)
                    {
                        if (row["PORD_VEND_NO"].ToString() != row2["PORD_VEND_NO"].ToString())
                        {
                            chkCls = true;
                            ShowMsgBox("동일한 발주업체 건으로 선택하시기 바랍니다.");
                            dtTemp = null;
                            selectedRows = null;
                            return;
                        }
                    }
                }                
                PD210250E10 form = new PD210250E10(); //입고 화면 Jump
                string chkForm = "N"; //기존 입고 화면 CHK
                foreach (Form childform in ParentForm.MdiChildren)
                {
                    if (childform.Name == form.Name)
                    {
                        chkForm = "Y";
                    }
                }
                if (chkForm == "N" && chkCls == false)
                {
                    dtTemp = selectedRows.CopyToDataTable();
                    dtTemp.Columns.Add("OK_QTY", typeof(Decimal));
                    dtTemp.Columns.Add("BUTTON");
                    dtTemp.Columns.Add("BAD_QTY", typeof(Decimal));
                    dtTemp.Columns.Add("INP_QTY", typeof(Decimal));
                    dtTemp.Columns.Add("INP_AMT", typeof(Decimal));
                    dtTemp.Columns.Add("INP_NO", typeof(String));
                    dtTemp.Columns.Add("LOT_NO", typeof(String));
                    dtTemp.Columns.Add("PBAD_CLS", typeof(String));
                    dtTemp.Columns.Add("TEMPERATURE", typeof(Decimal));
                    dtTemp.Columns.Add("TRANS_CD", typeof(String));
                    dtTemp.Columns.Add("WACD2", typeof(String));
                    //dtTemp.Columns.Add("UNIT_CD", typeof(String));

                    returnValue = selectedRows; //List<DataRow> => object
                    form.SetOpenFormSub(this, false, true, EditModeEnum.New, dtTemp, returnValue);
                    //this.FormClose();
                    form.Show();
                }
                else
                {
                    ShowMsgBox("기존 발주입고등록 화면 종료 후 다시 시도해주세요.");
                    return;
                }
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
        }
    
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            // ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            { 
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue.GetNullToEmpty());

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210250L20_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    res.GetData(0).Columns.Add("JQTY", typeof(decimal), "QTY -IQTY");
                    gridM10.DataSource = res.GetData(0);

                    gridM10.MainView.ExpandAllGroups();
                    gridM10.BestFitColumns();
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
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

        #region // 완료, 미완료버튼 //
        void gridM10_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName.Equals("CHK"))
            {
                ((DataView)gridM10.MainGrid.MainView.DataSource).Table
                    .Select("PORD_NO=" + gridM10.GetValue(e.RowHandle, "PORD_NO").GetNullToEmpty() + "AND PORD_SQ=" + gridM10.GetValue(e.RowHandle, "PORD_SQ").GetNullToEmpty()).ToList<DataRow>()
                    .ForEach(r => r["CHK"] = gridM10.GetValue(e.RowHandle, "CHK").GetNullToEmpty());
            }
        }

        void btnComY_Click(object sender, EventArgs e)  //완료처리
        {
            ComYNUpdate("Y");
        }
        void btnComN_Click(object sender, EventArgs e)  //미완료처리
        {
            ComYNUpdate("N");
        }
        private void ComYNUpdate(string pram)
        {
            if (gridM10.FocusedRowHandle < 0)
                return;

            gridM10.MainView.PostEditor();
            gridM10.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            var chekedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
            try
            {
                req = new DataRequest();

                DataTable comYnUpdate = chekedRows.CopyToDataTable().SetParaRename()
                                 //체크된로우의 복사된 데이터 테이블의 파라미터 이름을 설정해준다
                                 .DataTableColumnInputData("R_CRUD", "U10")
                                 .DataTableColumnInputData("V_COM_YN", pram);    //완료구분에 pram 데이터 전달

                //DataTable dtMenus = gridM10.DataTable.GetStateAddToDataTable().SetParaRename()
                //    .DataTableColumnInputData("R_CRUD", "U10")
                //    .DataTableColumnInputData("V_COM_YN", pram);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210250L20_A10 = comYnUpdate;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (res.GetData(0).Rows.Count == 0)
                {
                    MsgBox.Show("처리할 발주번호를 체크해주세요.");
                    return;
                }

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
                    }
                    else
                    {
                        ShowMsgBox(res.GetErrorMessage());
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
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
        #endregion
    }
}