#region Header
//---------------------------------------------------------------------------
//
// Class Name   : EM210150L10
// Description  : 순회검사확인
// Create By    : 2018.07.12 안경은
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
using GMINMES.View.GridControls;
using System.IO;
using DevExpress.XtraBars;

namespace GMINMES.View.EM
{
    public partial class EM210150L10 : BaseForm
    {
        private int mFocusedRow = -1;

        #region Constructor
        public EM210150L10()
        {
            InitializeComponent();
            gridM10.RowClick += gridM10_RowClick;
            rdoQryCls.SelectedIndexChanged += rdoQryCls_SelectedIndexChanged;
        }
        #endregion

        //---------------------------------------------------------------------
        // 초기 설정 영역
        //---------------------------------------------------------------------
        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = true,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = true,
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
                //설비분류
                lupEquiCls.SetDefault();
                lupEquiCls.SetNullText("선택");
                lupEquiCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1010", GlobalVar.CorpCd);
                if (lupEquiCls.RowCount > 0) lupEquiCls.SelectedIndex = 0;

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
                datChekDt.SetMonthCalendar();
                datChekDt.EditFrValue = DateTime.Now.ToString("yyyy-MM-dd");
                datChekDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                rdoQryCls.EditValue = "10";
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
                // 작업지시 그리드 영역
                gridM10.Init();

                gridM10.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
                gridM10.AddColumn("EQUI_NM", "설비명칭");
                gridM10.AddColumn("SET_EQUI_CD", "동일설비코드", false);
                gridM10.AddColumn("SET_EQUI_NM", "동일설비코드");
                gridM10.AddColumn("EQUI_CLS_NM", "설비분류", HorzAlignment.Center);
                gridM10.AddColumn("EQUI_SIZE", "설비규격");
                gridM10.AddColumn("EQUI_SUB_SIZE", "하위규격");
                gridM10.AddColumn("EQUI_WHT", "실물크기");
                gridM10.AddColumn("PROC_SEQ", "공정순서");
                gridM10.AddColumn("EQUI_MD", "모델");
                gridM10.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("STAT_CLS_NM", "설비상태", HorzAlignment.Center);

                gridM10.AddColumn("CTR_DEPT_NM", "관리부서");
                gridM10.AddColumn("CTR_EMP_NM", "관리담당자", HorzAlignment.Center);
                gridM10.AddColumn("SET_FACT_CLS_NM", "설치공장");
                gridM10.AddColumn("SET_PROC_CLS_NM", "설치공정");
                gridM10.AddColumn("ACQ_CLS_NM", "취득구분");
                gridM10.AddColumn("ACQ_VEND", "취득업체");
                gridM10.AddColumn("ACQ_DT", "취득일자", HorzAlignment.Center);
                gridM10.AddColumn("AMT", "취득금액", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("DCQ_DT", "폐기일자", HorzAlignment.Center);

                gridM10.AddColumn("OWN_CLS_NM", "보유구분", HorzAlignment.Center);
                gridM10.AddColumn("RNT_VEND_NM", "대여업체");
                gridM10.AddColumn("CON_YY", "내용연수", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("CON_QTY", "내용생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("ACM_QTY", "누적생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("OLD_EQUI_CD", "기존코드", HorzAlignment.Center);
                gridM10.AddColumn("REMK", "비고");

                gridM10.SetWidth("EQUI_CD", 150);
                gridM10.SetWidth("EQUI_CLS_NM", 60);
                gridM10.SetWidth("SET_EQUI_NM", 130);
                gridM10.SetWidth("EQUI_SIZE", 130);
                gridM10.SetWidth("EQUI_SUB_SIZE", 160);
                gridM10.SetWidth("EQUI_NM", 100);
                gridM10.SetWidth("ACQ_DT", 130);
                gridM10.SetWidth("DCQ_DT", 130);
                gridM10.SetWidth("EQUI_SIZE", 90);

                gridM10.Columns["EQUI_CD"].Fixed = FixedStyle.Left;
                gridM10.Columns["EQUI_NM"].Fixed = FixedStyle.Left;

                gridM10.EmptyDataTableBinding();
                gridM10.BestFitColumns();


                //순회검사확인사항 그리드 영역
                gridM11.Init();
                //gridM11.AddColumn("EQUI_CD", "점검설비", false);
                //gridM11.AddColumn("EQUI_NM", "점검설비명", false);
                gridM11.AddColumn("CSEE_DT", "점검일시", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd HH:mm");
                gridM11.AddColumn("CHEK_NO", "점검번호", HorzAlignment.Center);
                gridM11.AddColumn("CHEK_EMP_NO", "점검자", false);
                gridM11.AddColumn("CHEK_EMP_NM", "점검자명");
                gridM11.AddColumn("REMK", "비고", false);

                gridM11.AddColumn("MON", "월", HorzAlignment.Center);
                gridM11.AddColumn("WORK_WJ", "년차", HorzAlignment.Center);
                gridM11.AddColumn("WORK_WK", "주차", HorzAlignment.Center);
                gridM11.AddColumn("DAS", "일", HorzAlignment.Center);
                gridM11.AddColumn("WEEK_NM", "요일", HorzAlignment.Center);

                gridM11.AddColumn("CHEK_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM11.AddColumn("CHEK_ITEM_CD", "확인항목코드", false);
                gridM11.AddColumn("CHEK_ITEM_NM", "확인항목코드명");
                gridM11.AddColumn("CHEK_CY", "주기", HorzAlignment.Center);
                gridM11.AddColumn("CHEK_RUN", "운", HorzAlignment.Center);
                gridM11.AddColumn("CHEK_STOP", "휴", HorzAlignment.Center);
                gridM11.AddColumn("CHEK_METH", "점검방법");
                gridM11.AddColumn("CHEK_BASI", "점검기준");
                gridM11.AddColumn("CHEK_ACTI", "이상시조치", HorzAlignment.Center);

                gridM11.AddColumn("CSEE_CLS", "체크");
                gridM11.AddColumn("CSEE_CLS_NM", "확인구분명", false);
                gridM11.AddColumn("CSEE_SYM", "체크", false);
                gridM11.AddColumn("REMK_SUB", "비고");

                gridM11.SetWidth("CSEE_DT", 120);
                gridM11.SetWidth("REMK_SUB", 500);
                gridM11.SetWidth("CSEE_CLS", 200);


                DataParam param = new DataParam();
                param.Add("10", "양호");
                param.Add("20", "청소");
                param.Add("30","이상");
                param.Add("90", "제외");

                gridM11.SetRepositoryItemRadioGroup("CSEE_CLS", param);

                gridM11.SetRepositoryItemDateEdit("CSEE_DT", "yyyy-MM-dd HH:mm");

                gridM11.SetMerge(new List<string>
                {
                   "CSEE_DT", "CHEK_NO", "CHEK_EMP_NM", "MON", "WORK_WJ", "WORK_WK", "DAS", "WEEK_NM"
                });

                gridM11.SetEditable(new List<string>
                {
                    "REMK_SUB", "CSEE_CLS"
                });

                gridM11.EmptyDataTableBinding();
                gridM11.BestFitColumns();

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 영역
        //---------------------------------------------------------------------

        #region // 조회조건 이벤트 //
        private void rdoQryCls_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rdoQryCls.EditValue.GetNullToEmpty() == "20")
                {
                    gridM11.Clear();
                    ShowWait();
                    try
                    {
                        string strEQUI_CD;
                        if (gridM10.FocusedRowHandle < 0)
                            strEQUI_CD = "";
                        else
                            strEQUI_CD = gridM10.GetValue(gridM10.FocusedRowHandle, "EQUI_CD").GetNullToEmpty();

                        List<SendDataV2> list = new List<SendDataV2>();
                        list.Add(new SendDataV2("USP_EM210130L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                            .DataTableColumnInputData("R_CRUD", "R20")
                            .DataTableColumnInputData("V_EQUI_CD", strEQUI_CD)
                            ));

                        ReturnData rtn = ProcCallAndBind(gridM11, list);
                        if (rtn.success)
                        {
                            //MsgBox.Show(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                        }
                        else
                        {
                            MsgBox.ErrorShow(rtn.errorMessage);
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowErrBox(ex);
                    }
                    finally
                    {
                        CloseWait();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 그리드 이벤트 //
        void gridM10_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                gridM11.Clear();

                ShowWait();
                try
                {
                    string strEQUI_CD = gridM10.GetValue(gridM10.FocusedRowHandle, "EQUI_CD").GetNullToEmpty();

                    List<SendDataV2> list = new List<SendDataV2>();
                    list.Add(new SendDataV2("USP_EM210130L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                        .DataTableColumnInputData("R_CRUD", "R20")
                        .DataTableColumnInputData("V_EQUI_CD", strEQUI_CD)
                        ));

                    ReturnData rtn = ProcCallAndBind(gridM11, list);
                    if (rtn.success)
                    {
                        //MsgBox.Show(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                    }
                    else
                    {
                        MsgBox.ErrorShow(rtn.errorMessage);
                    }
                }
                catch (Exception ex)
                {
                    ShowErrBox(ex);
                }
                finally
                {
                    CloseWait();
                }

            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 데이터 읽기
        //---------------------------------------------------------------------
        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            gridM11.Clear();
            if (DataValidate(lc) == false) return;
            ShowWait();
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_EM210130L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    ));
                ReturnData rtn = ProcCallAndBind(gridM10, list);
                if (rtn.success)
                {
                    //MsgBox.Show(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                }
                else
                {
                    MsgBox.ErrorShow(rtn.errorMessage);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                CloseWait();
            }
        }
        #endregion


        protected override void DataSave(object arg, SaveCallback callback)
        {

            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            gridM11.MainGrid.MainView.PostEditor();
            gridM11.MainGrid.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            DataTable gridM11Save = gridM11.DataTable.GetStateAddToDataTable().SetParaRename().
            DataTableColumnInputData("R_CRUD", "U10");

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM210150L10_R10 = gridM11Save;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)  // 그룹버튼 저장 이벤트
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        gridM11.MainGrid.MainView.PostEditor();
                        gridM11.MainGrid.MainView.UpdateCurrentRow();
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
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
        }
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
             DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                string strEQUI_CD = gridM11.GetValue(gridM11.FocusedRowHandle, "EQUI_CD").GetNullToEmpty();

                string strCHEK_NO = gridM11.GetValue(gridM11.FocusedRowHandle, "CHEK_NO").GetNullToEmpty();
                
                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "D10");
                data.Add("CHEK_NO", strCHEK_NO);
                data.Add("DATA_REGNT", GlobalVar.EmpNo);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                sendValue.USP_EM210150L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox("삭제되었습니다.");
                        DataLoad(null);
                        callback(arg, res.GetReturnValue());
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
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
            }
        }
    }


}
