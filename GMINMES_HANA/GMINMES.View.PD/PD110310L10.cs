#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD110310L10
// Description  : BOM조회(김영회)
// Create By    : 2017-11-06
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
using DevExpress.XtraLayout.Utils;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;

namespace GMINMES.View.PD
{
    public partial class PD110310L10 : BaseForm
    {
        #region Constructor
        public PD110310L10()
        {
            InitializeComponent();

            this.Shown += SM110130L10_Shown;
            //좌측 그리드 클릭 이벤트
            gridM00.RowCellClick += GridM00_RowCellClick;
            //라디오 버튼 클릭 이벤트
            rdoDispCls.Click += RdoDispCls_Click;
            //수량 입력 후 엔터 이벤트
            spnWqty.KeyDown += SpnWqty_KeyDown;
            //R01 사업부 조회버튼
            btnInquire.Click += btnInquire_Click;

            lupBomRv.ButtonClick += LupBomRv_ButtonClick;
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
                lupWacd.SetDefault();
                lupWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
                lupWacd.EditValue = "10";

                lupTeamCls.SetDefault();
                lupTeamCls.SetNullText("전체");
                lupTeamCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
                if (lupTeamCls.RowCount > 0) lupTeamCls.SelectedIndex = 0;

                txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });

                lupBomRv.SetValueAndDisplayMember("BOM_RV", "BOM_RV");
                lupBomRv.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetSm3500_BOMRV, GlobalVar.CorpCd, txtItemCd.EditValue.GetNullToEmpty(), txtItemRv.EditValue.GetNullToEmpty());
                lupBomRv.AddColumn("BOM_RV");
                lupBomRv.NullText = "";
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
                //전개구분 Default 설정
                rdoDispCls.EditValue = "1";
                //Grid 내 마감년월 설정
                datApplYymm.Init();
                datApplYymm.SetMonthCalendar();
                datApplYymm.EditValue = DateTime.Now.ToString("yyyy-MM");
                //생산수량 Default 설정
                spnWqty.EditValue = 1;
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
                gridM00.AddColumn("ITEM_CD", "품목코드");
                gridM00.AddColumn("ITEM_NM", "품목명");
                gridM00.AddColumn("ITEM_RV", "품목리비전",false);
                gridM00.AddColumn("ITEMM_CLS_NM", "품목구분");
                gridM00.AddColumn("ITEM_SIZE", "규격");
                gridM00.AddColumn("SUB_SIZE", "하위규격", false);

                gridM00.MainView.Columns["ITEM_NM"].MinWidth = 100;
                gridM00.MainView.Columns["ITEM_NM"].MaxWidth = 130;
                gridM00.MainView.Columns["ITEM_SIZE"].MinWidth = 100;
                gridM00.MainView.Columns["ITEM_SIZE"].MaxWidth = 190;

                //검색조건 추가로 주석(요구할경우 사용)
                //gridM00.MainView.OptionsFind.AllowFindPanel = true;
                //gridM00.MainView.OptionsFind.AlwaysVisible = true;

                gridM00.ShowFooter = true;
                gridM00.BestFitColumns();

                gridM10.Initialize();

                gridM10.AddColumn("CORP_CD", false);
                gridM10.AddColumn("BOM_RV", "BOM리비전",false);
                gridM10.AddColumn("ITEM_CD", "품목코드");
                gridM10.AddColumn("ITEM_NM", "품목명");
                gridM10.AddColumn("ITEM_RV", "품목리비전", false);
                gridM10.AddColumn("WORK_CLS_NM", "자작구분", false);
                gridM10.AddColumn("PROV_CLS_NM", "사급구분", HorzAlignment.Center);
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("TEAM_CLS_NM", "관리팀", false);
                gridM10.AddColumn("REQ_QTY", "대당소요량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("TREQ_QTY", "소요량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("SFQTY", "안전재고", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("JJQTY", "재고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("SMQTY", "수주잔량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("IJQTY", "발주미입고", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("OJQTY", "작업지시잔량", HorzAlignment.Far, FormatType.Numeric, "n0");

                gridM10.KeyFieldName = "BKEY";
                gridM10.ParentFieldName = "UKEY";

                gridM10.BestFitColumns();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
        protected override void DataSave(object arg, SaveCallback callback)
        {
        }

        private void SM110130L10_Shown(object sender, EventArgs e)
        {
            SetData();
        }

        private void SetData()
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PD110310L10_R10", FuncEx.lcGroupToDataTable(lc)
                                  .DataTableColumnInputData("R_CRUD", "R01")
                                  .DataTableColumnInputData("V_TEAM_CLS", lupTeamCls.EditValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FIND_TEXT", txtFindText.EditValue.GetNullToEmpty())
                                ));
            ReturnData rtn = ProcCallAndBind(gridM00, list);

            //DataTable gridM10 = new DataTable();
            //gridM10.Rows.Clear();
        }

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            //팝업에  param 코드 값이 넘어 왔을 경우 셋팅
            if (param != null && param is DataParam)
            {
                lcGroupMst.Visibility = LayoutVisibility.Never;
                txtItemCd.CodeId = (param as DataParam).GetValue("ITEM_CD");
                txtItemCd.CodeName = (param as DataParam).GetValue("ITEM_NM");
                txtItemRv.EditValue = (param as DataParam).GetValue("ITEM_RV");
            }
            if (txtItemCd.CodeId.GetNullToEmpty() == "")
            {
                ShowMsgBox("검색할 제품을 선택하세요.");
            }
            if (spnWqty.EditValue.GetNullToEmpty() == "0")
            {
                ShowMsgBox("생산수량을 입력하세요.");
                return;
            }
            if (datApplYymm.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("적용년월을 입력하세요.");
                return;
            }
            if (lupWacd.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("창고를 선택해주세요.");
                return;
            }

            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "R10");
                data.Add("ITEM_CD", txtItemCd.EditValue.GetNullToEmpty());
                data.Add("ITEM_RV", txtItemRv.EditValue.GetNullToEmpty());
                data.Add("APPL_YYMM", datApplYymm.EditValue.GetNullToEmpty());
                data.Add("WQTY", spnWqty.EditValue.GetIntNullToZero());
                data.Add("WACD", lupWacd.EditValue.GetNullToEmpty());
                data.Add("DISP_CLS", rdoDispCls.EditValue.GetNullToEmpty());
                data.Add("BOM_RV", lupBomRv.EditValue.GetNullToEmpty());

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110310L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;


                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM10.DataSource = res.GetData(0);

                    DataTable dt = new DataTable();
                    dt = res.GetData(0);

                    gridM10.BeginSort();
                    gridM10.EndSort();
                    gridM10.ExpandAll();
                    gridM10.BestFitColumns();
                    SetRecords(gridM10.AllNodesCount);

                    ShowEdit(null);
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
        private void GridM00_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                if (e.RowHandle < 0)
                    return;
                txtItemCd.CodeId = gridM00.GetValue(gridM00.FocusedRowHandle, "ITEM_CD").GetNullToEmpty();
                txtItemCd.CodeName = gridM00.GetValue(gridM00.FocusedRowHandle, "ITEM_NM").GetNullToEmpty();
                txtItemRv.EditValue = gridM00.GetValue(gridM00.FocusedRowHandle, "ITEM_RV").GetNullToEmpty();
                lupBomRv.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetSm3500_BOMRV, GlobalVar.CorpCd, txtItemCd.EditValue.GetNullToEmpty(), txtItemRv.EditValue.GetNullToEmpty());
                if (lupBomRv.RowCount == 0)
                {
                    lupBomRv.DataSource = null;
                    lupBomRv.SelectedIndex = -1;
                }
                else
                {
                    lupBomRv.SelectedIndex = 0;
                }

                DataLoad(null);
            }
        }
        private void RdoDispCls_Click(object sender, EventArgs e)
        {
            if (rdoDispCls.EditValue.GetNullToEmpty() == "1") // 정전개
            {
                DataLoad(null);
            }
            else if (rdoDispCls.EditValue.GetNullToEmpty() == "2") // 역전개
            {
                DataLoad(null);
            }
        }
        private void SpnWqty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataLoad(null);
            }
        }
        private void btnInquire_Click(object sender, EventArgs e)
        {
            SetData();
        }

        private void lupBomRv_EditValueChanged(object sender, EventArgs e)
        {
            DataLoad(null);
        }

        private void LupBomRv_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Delete)
            {
                ((LookUpEdit)sender).EditValue = null;
            }
        }
    }
}