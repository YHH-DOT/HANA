#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM150110L10
// Description  : 생산지시 리스트
// Create By    : 2016.12.01 안경은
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
using GMINMES.View.PD;
using GMINMES.Win.Reports;

namespace GMINMES.View.PM
{
    public partial class PM150110L10 : BaseForm
    {
        private int mFocusedRow = -1;

        #region Constructor
        public PM150110L10()
        {
            InitializeComponent();                

            gridM10.RowClick += gridM10_RowClick;
            btnPdirPrint.Click += BtnPdirPrint_Click;
        }


        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()       
        {
            if (this.MainParent != null && (
                this.MainParent.Contains("PM410110L10") ||
                this.MainParent.Contains("PM410210L10")))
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
            else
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
                    Preview = true
                });
            }
        }

        protected override void InitCombo()        
        {
            try
            {
                //지시구분
                lupPdirCls.SetDefault();   
                lupPdirCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1020", GlobalVar.CorpCd);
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
                datPdirDt.EditFrValue = DateTime.Now.AddDays(-7);                
                datPdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");     
                chkComYn.EditValue = "";                                         
                rdoBomYn.EditValue = "Y";                                        

                txtDPdirNo.SetEnable(false);                                    
                datDPdirDt.SetEnable(false);                                    
                datDPdirDt1.SetEnable(false);                                   
                datDPdirDt2.SetEnable(false);                                   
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
             
                gridM10.AddColumn("PDIR_NO", "지시번호", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_DT", "지시일자", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_TM_CLS_NM", "시간", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_CLS_NM", "지시구분", HorzAlignment.Center);
                gridM10.AddColumn("LINE_CLS_NM", "지시라인", true);
                gridM10.AddColumn("ITEM_CD", "품목코드");
                gridM10.AddColumn("ITEM_NM", "품목명");
                gridM10.AddColumn("ITEM_RV", "리비전",false);
                gridM10.AddColumn("BOM_RV", "BOM리비전",false);
                gridM10.AddColumn("BOM_CD", "BOM코드",false);
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("TEAM_CLS_NM", "관리팀명",false);
                gridM10.AddColumn("ITEMM_CLS_NM", "제품구분명", HorzAlignment.Center);
                gridM10.AddColumn("ROUTE_CD", "라우팅코드", false);
                gridM10.AddColumn("ROUTE_NM", "라우팅명", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("S_PRO_QTY", "생산수량", false);
                gridM10.AddColumn("S_GOD_QTY", "양품수량", false);
                gridM10.AddColumn("S_BAD_QTY", "불량수량", false);
                gridM10.AddColumn("SOUR_CLS_NM", "근거구분", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_EMP_NM", "지시담당자", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_ORG_NM", "지시부서");
                gridM10.AddColumn("PD_STDT", "생산시작일자", HorzAlignment.Center);
                gridM10.AddColumn("PD_ENDT", "생산종료일자", HorzAlignment.Center);
                gridM10.AddColumn("CPLAN_NO", "생산의뢰번호", HorzAlignment.Center);
                gridM10.AddColumn("PLAN_NO", "생산계획번호", HorzAlignment.Center);
                gridM10.AddColumn("REMK", "비고");
                gridM10.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);
               
                gridM10.SetWidth("PDIR_DT", 120);
                gridM10.SetWidth("ITEM_NM", 150);
                gridM10.SetWidth("ROUTE_NM", 150);
                gridM10.SetWidth("PDIR_ORG_NM", 150);
                gridM10.SetWidth("PDIR_QTY", 80);
                gridM10.SetWidth("REMK", 180);
        
                gridM10.BestFitColumns();
                gridM10.EmptyDataTableBinding(true);

                gridM10.Columns["PDIR_NO"].Fixed = FixedStyle.Left;         
                gridM10.Columns["PDIR_DT"].Fixed = FixedStyle.Left;         
                gridM10.Columns["PDIR_TM_CLS_NM"].Fixed = FixedStyle.Left;  

                gridM11.MainGrid.Init();
          
                gridM11.MainGrid.AddColumn("PDIR_NO", "지시번호", false);
                gridM11.MainGrid.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center);
                gridM11.MainGrid.AddColumn("PROC_CD", "지시공정코드", false);
                gridM11.MainGrid.AddColumn("PROC_NM", "지시공정", HorzAlignment.Center);
                gridM11.MainGrid.AddColumn("WORK_CLS", "자작외주구분", false);
                gridM11.MainGrid.AddColumn("WORK_CLS_NM", "구분", HorzAlignment.Center);
                gridM11.MainGrid.AddColumn("PORD_VEND_NM", "외주거래처명");
                gridM11.MainGrid.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridM11.MainGrid.AddColumn("PORD_SQ", "발주순번", HorzAlignment.Center);
    
                gridM11.MainGrid.AddColumn("PORD_QTY", "발주", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("PDIR_QTY", "지시", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("SPRO_QTY", "생산", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("SGOD_QTY", "양품", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("SBAD_QTY", "불량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("PINP_QTY", "발주입고", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("GINP_QTY", "기타입고", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("POUT_QTY", "생산출고", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("GOUT_QTY", "기타출고", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("JWRK_QTY", "가용수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM11.MainGrid.AddColumn("REMK", "비고", false);
                gridM11.MainGrid.AddColumn("LPR_YN_NM", "최종공정", HorzAlignment.Center);
                gridM11.MainGrid.AddColumn("COM_YN_NM", "완료여부", HorzAlignment.Center);
             
                gridM11.MainGrid.AddColumn("PORD_BTN", "발주처리", HorzAlignment.Center);
                gridM11.MainGrid.AddColumn("RECP_BTN", "인수증출력", HorzAlignment.Center);
            
                gridM11.MainGrid.SetRepositoryItemButtonEdit("PORD_BTN", true, "발주처리");
                gridM11.MainGrid.SetEditable("PORD_BTN");
                gridM11.MainGrid.SetRepositoryItemButtonEdit("RECP_BTN", true, "인수증출력");
                gridM11.MainGrid.SetEditable("RECP_BTN");
        
                ((RepositoryItemButtonEdit)gridM11.MainGrid.Columns["PORD_BTN"].ColumnEdit).ButtonClick += PordButton_ButtonClick;
                ((RepositoryItemButtonEdit)gridM11.MainGrid.Columns["RECP_BTN"].ColumnEdit).ButtonClick += RecpButton_ButtonClick;

                gridM11.MainGrid.EmptyDataTableBinding();
                gridM11.MainGrid.BestFitColumns();
                //gridM11.SetToolbarVisible(false);
                //gridM11.MainGrid.Editable = false;
                gridM11.ButtonLinkVisible = false;
                gridM11.ButtonUnlinkVisible = false;
                gridM11.ButtonExportVisible = false;
                gridM11.ButtonAddVisible = false;
                gridM11.ButtonDeleteVisible = false;
                gridM11.MainGrid.MainView.OptionsFind.AllowFindPanel = false;
                gridM11.MainGrid.MainView.OptionsFind.AlwaysVisible = false;

                gridM11.MainGrid.SetWidth("PROC_NM", 80);
                gridM11.MainGrid.SetWidth("PDIR_QTY", 80);
                gridM11.MainGrid.SetWidth("SPRO_QTY", 80);
                gridM11.MainGrid.SetWidth("SGOD_QTY", 80);
                gridM11.MainGrid.SetWidth("SBAD_QTY", 80);
                gridM11.MainGrid.SetWidth("REMK", 200);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 로우클릭 //
        void gridM10_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)  
        {
            if (e.RowHandle < 0)     
                return;

            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)   
            {
                if (this.MainParent != null && (this.MainParent.Contains("PM410110L10") || this.MainParent.Contains("PM410210L10")))
                {
                    DataParam returnValue = new DataParam();
                    foreach (GridColumn col in gridM10.Columns)
                    {
                        returnValue.SetValue(col.FieldName, gridM10.GetValue(gridM10.FocusedRowHandle, col.FieldName));
                    }
                    this.ReturnData = returnValue;
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    ShowEdit(gridM10.GetValue(e.RowHandle, "PDIR_NO"));     
                }
            }
            else if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)   
            {
                AsDtldata();    
            }
        }
        #endregion

        #region // 작업지시서출력 //
        private void BtnPdirPrint_Click(object sender, EventArgs e)     
        {
            if (gridM10.GetValue(gridM10.FocusedRowHandle, "ITEM_CD").GetNullToEmpty() != "") 
            {
                DataParam dtParams = new DataParam();   
                dtParams.Add("PDIR_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO").GetNullToEmpty());
                dtParams.Add("DISP_CLS", "1");
                dtParams.Add("ITEM_CD", gridM10.GetValue(gridM10.FocusedRowHandle, "ITEM_CD").GetNullToEmpty());
                dtParams.Add("ITEM_RV", gridM10.GetValue(gridM10.FocusedRowHandle, "ITEM_RV").GetNullToEmpty());
                dtParams.Add("PDIR_QTY", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_QTY").GetDecimalNullToZero());
                dtParams.Add("BOM_RV", gridM10.GetValue(gridM10.FocusedRowHandle, "BOM_RV").GetNullToEmpty());
                dtParams.Add("BOM_CD", gridM10.GetValue(gridM10.FocusedRowHandle, "BOM_CD").GetNullToEmpty());
                dtParams.Add("BOM_YN", rdoBomYn.EditValue.GetNullToEmpty());
                ReportLib.PM150110P10(dtParams);
            }
            else
            {
                MsgBox.Show("작업지시서를 선택해주세요.");
            }
        }
        #endregion

        #region // 하단 작업지시서상세 데이터 불러오기 //
        private void AsDtldata()
        {
            ShowWait();                 
            DataRequest req2 = null;    
            DataResult res2 = null;     

            try
            {

                this.EditMode = EditModeEnum.Modify;           

                req2 = new DataRequest();                     

                object PdirNo = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO");         
                if (PdirNo == null)        
                    return;

                DataTable dtParams = (new DataParam() { { "PDIR_NO", PdirNo } }).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R11");

                dynamic sendValue2 = new ExpandoObject();
                sendValue2.USP_PM150110L10_R10 = dtParams;      
                req2.ProcParam.sendValue = sendValue2;          

                res2 = ServerProcRequest(req2);                 
                if (res2.Data != null && res2.GetData(0) != null && res2.GetData(0).Rows.Count > 0)
                {
                    DataRow dv = res2.GetData(0).Rows[0];               
                    txtDPdirNo.EditValue = dv["PDIR_NO"].ToString();    
                    datDPdirDt.EditValue = dv["PDIR_DT"].ToString();    
                    datDPdirDt1.EditValue = dv["PD_STDT"].ToString();   
                    datDPdirDt2.EditValue = dv["PD_ENDT"].ToString();   

                    gridM11.DataSource = res2.GetData(0);       
                    gridM11.BestFitColumns();                   
                }
            }
            catch (Exception ex)           
            {
                MsgBox.ErrorShow(ex);       
            }
            finally                
            {
                if (req2 != null) { req2.Dispose(); req2 = null; }
                if (res2 != null) { res2.Dispose(); res2 = null; }
                CloseWait();
            }
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)      
        {
            try
            {
                PM150110E10 form = new PM150110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();        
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
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM150110L10_R10 = dtParams;   
                req.ProcParam.sendValue = sendValue;        
                res = ServerProcRequest(req);                

                if (!res.IsError)         
                {
                    gridM10.DataSource = res.GetData(0);       
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM10.BestFitColumns();      
                    gridM11.DataSource = null;     
                    SetRecords(gridM10.TotalRecords, gridM10.CurrentRecords);
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);  
                }

                if (this.mFocusedRow >= 0)
                {
                    gridM10.FocusedRowHandle = this.mFocusedRow;
                    gridM10.MainView.FocusedRowHandle = this.mFocusedRow;
                    gridM10.MainView.ClearSelection();
                    gridM10.MainView.SelectRow(this.mFocusedRow);
                    AsDtldata();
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
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        #region // 발주처리 //
        private void PordButton_ButtonClick(object sender, ButtonPressedEventArgs e)       
        {
            string WorkCls = "";   
            WorkCls = gridM11.MainGrid.GetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "WORK_CLS").GetNullToEmpty();
            if (WorkCls == "10")            
            {
                MsgBox.Show("외주가공일 때 발주처리 가능합니다.");     
                return;
            }

            DataParam data = new DataParam();           
            data.Add("PDIR_NO", gridM11.MainGrid.GetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PDIR_NO"));
            data.Add("PDIR_SQ", gridM11.MainGrid.GetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PDIR_SQ"));
            data.Add("R_CRUD", "R10");
            PM150110E20 PORDform = new PM150110E20();
            PORDform.SetOpenFormSub(this, false, EditModeEnum.New, data);   
            PORDform.Show();                                          

            //else
            //{
            //    DataParam data = new DataParam();
            //    data.Add("PORD_NO", gridM11.MainGrid.GetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PORD_NO"));
            //    data.Add("R_CRUD", "R11");
            //    PM150110E20 PORDform = new PM150110E20();
            //    PORDform.SetOpenFormSub(this, false, EditModeEnum.Modify, data);
            //    PORDform.Show();
            //}

        }
        #endregion

        #region // 인수증출력 //
        private void RecpButton_ButtonClick(object sender, ButtonPressedEventArgs e)           
        {
            string WorkCls = gridM11.MainGrid.GetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "WORK_CLS").GetNullToEmpty();
            string Pdir_no = gridM11.MainGrid.GetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PDIR_NO").GetNullToEmpty();
            int Pdir_sq = gridM11.MainGrid.GetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PDIR_SQ").GetIntNullToZero();

            if (WorkCls == "10")       
            {
                MsgBox.Show("외주가공일 때 출력 가능합니다.");     
                return;
            }
            PM150110T20 Report = new PM150110T20(new DataParam() { { "PDIR_NO", Pdir_no }, { "PDIR_SQ", Pdir_sq } });
        }
        #endregion
    }
}