#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD210250L30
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
    public partial class PD210250L30 : BaseForm
    {
        public object returnValue = new object();
        private int mFocusedRow = -1;
      
        #region Constructor
        public PD210250L30()
        {
            InitializeComponent();
            gridM10.RowClick += gridM10_RowClick;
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
				Next = false,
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
                txtInpVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, new List<object> { GlobalVar.CorpCd, txtInpVendNo.CodeName });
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
            //입고기간
            datInpDt.EditFrValue = DateTime.Now.AddDays(-7);
            datInpDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
            //완료여부(전체)
            chkComYn.EditValue = "";
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
			try
            {
                gridM10.Init();
                //gridM10.AddColumn("NO", "NO", false);
                //gridM10.AddColumn("CHK", HorzAlignment.Center);
                gridM10.AddColumn("INP_NO", "입고번호", HorzAlignment.Center);
                gridM10.AddColumn("INP_DT", "입고일자", HorzAlignment.Center);
                gridM10.AddColumn("PORD_DT", "발주일자", HorzAlignment.Center);
                gridM10.AddColumn("INP_DT", "입고일자", HorzAlignment.Center);
                gridM10.AddColumn("INP_SQ", "입고순번", HorzAlignment.Center);
                gridM10.AddColumn("ITEM_CD", "품목코드");
                gridM10.AddColumn("ITEM_NM", "품목코드명");
                gridM10.AddColumn("UNIT_CD", "단위코드", false);
                gridM10.AddColumn("UNIT_NM", "단위");                
                gridM10.AddColumn("INP_WACD", "입고창고코드", false);
                gridM10.AddColumn("INP_WACD_NM", "입고창고");
                gridM10.AddColumn("QTY", "입고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("EXC_QTY", "입고환산수량", HorzAlignment.Far, FormatType.Numeric, "n2", false);                
                gridM10.AddColumn("OK_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("PBAD_CLS", "불량코드", false);
                gridM10.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("INP_AMT", "입고금액", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("INP_ORG_NO", "입고부서코드", false);
                gridM10.AddColumn("INP_ORG_NM", "입고부서");
                gridM10.AddColumn("INP_EMP_NO", "입고담당", false);
                gridM10.AddColumn("INP_EMP_NM", "입고담당", HorzAlignment.Center);
                gridM10.AddColumn("INP_VEND_NO", "입고업체코드", false);
                gridM10.AddColumn("INP_VEND_NM", "입고업체");
                gridM10.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridM10.AddColumn("PORD_SQ", "발주순번", HorzAlignment.Center);
                gridM10.AddColumn("WACD2", "표시사항");
                gridM10.AddColumn("TRANS_CD", "온도구분");
                gridM10.AddColumn("TEMPERATURE", "온도");
                gridM10.AddColumn("REMK", "비고");
                //gridM10.AddColumn("COM_YN", "완료여부", false);
                //gridM10.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);
                gridM10.AddColumn("DATA_REGDT", "등록(수정)일시", HorzAlignment.Center, FormatType.DateTime, "yyyy.MM.dd HH:mm");

                gridM10.SetRepositoryItemLookUpEdit("TRANS_CD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD5120", GlobalVar.CorpCd });

                gridM10.SetRepositoryItemLookUpEdit("WACD2", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD2060", GlobalVar.CorpCd });


                //gridM10.SetRepositoryItemCheckEdit("CHK");
                //gridM10.SetEditable("CHK");

                gridM10.SetWidth("INP_DT", 100);               
                gridM10.SetWidth("QTY", 80);
                gridM10.SetWidth("UPR", 80);
                gridM10.SetWidth("AMT", 80);

                
                gridM10.Columns["INP_NO"].Fixed = FixedStyle.Left;
                gridM10.Columns["INP_DT"].Fixed = FixedStyle.Left;
                gridM10.Columns["PORD_DT"].Fixed = FixedStyle.Left;

                gridM10.SetMerge(new List<string> { "INP_NO", "INP_DT", "INP_VEND_NM" });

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
                    //dtTemp.Columns.Add("UNIT_CD", typeof(String));

                    returnValue = selectedRows; //List<DataRow> => object
                    form.SetOpenFormSub(this, false, true, EditModeEnum.New, dtTemp, returnValue);
                    this.FormClose();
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
                sendValue.USP_PD210250L30_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    //res.GetData(0).Columns.Add("JQTY", typeof(int), "EXC_QTY -IQTY");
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

        void gridM10_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                ShowEdit(gridM10.GetValue(e.RowHandle, "INP_NO"));
            }

        }


        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                PD210250E10 form = new PD210250E10();
                form.SetOpenFormSub(this, false, true, EditModeEnum.Modify, data);
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 입고검사일지 버튼 이벤트
        private void btnInp_Click(object sender, EventArgs e)
        {
            DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                                                .DataTableColumnInputData("R_CRUD", "P10");

            new PD210250P20(new DataParam(), dtParams);
        }
        #endregion
    }
}