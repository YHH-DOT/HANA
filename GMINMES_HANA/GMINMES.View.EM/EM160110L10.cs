#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : EM160110L10
// Description  : 알람목록
// Create By    : 2022.12.22 Yang hee Heon
// Modify By    : 
// 
//-----------------------------------------------------------------------------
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
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;
using GMINMES.View.Controls;
using GMINMES.Win.Reports;
using GMINMES.View.Handler;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.EM;
using GMINMES.View.Interfaces;

#endregion

namespace GMINMES.View.EM
{
    public partial class EM160110L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public EM160110L10()
        {
            InitializeComponent();

            buttonEx1.Click += buttonEx1_CLICK;

            buttonEx2.Click += buttonEx2_CLICK;

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
         
            // 페이징
            gridM10.PagingChanged += gridEx_PagingChanged;
            //전체체크
            chkSelect.Click += chkSelect_Click;

            btnCom_Y.Click += btnComY_Click;
            btnCom_N.Click += btnComN_Click;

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
                Print = false,
                Preview = false
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            try
            {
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
                //기존창고
                lupFromWacd.SetDefault();
                lupFromWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1190", GlobalVar.CorpCd);


                //투입창고
                //lupToWacd.SetDefault();
                //lupToWacd.SetNullText("All");
                //lupToWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QC1000", GlobalVar.CorpCd);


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
            // 컨트롤 초기화
            controls.CallMethod("Clear");
            // 요청일 초기화
            dteMtrqDt.EditFrValue = DateTime.Now;
            dteMtrqDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridM10.Init();
            gridM10.ShowPaging = true;
            gridM10.SetPageSize(100);

            //gridM10.ShowFooter = true;

            gridM10.AddColumn("CHK", "선택", HorzAlignment.Center);
            gridM10.AddColumn("CORP_CD", "회사코드",false);
            //gridM10.AddColumn("MTRQ_DT", "발생일", HorzAlignment.Center, FormatType.DateTime, "d");
            gridM10.AddColumn("ALARM_ID", "알람코드");
            gridM10.AddColumn("ALARM_GUBUN", "알람구분");
            gridM10.AddColumn("EQUI_NM", "설비코드");
            gridM10.AddColumn("LMT_CD", "한계기준코드", HorzAlignment.Center);
            gridM10.AddColumn("ALARM_DETAIL", "알람내용");
            gridM10.AddColumn("METAL_QTY", "금속검출량");
            gridM10.AddColumn("ACTION_DETAIL", "조치내역");      
            gridM10.AddColumn("ACTION_DT", "조치일시");
            gridM10.AddColumn("ACTION_REGNT", "조치자",false);
            gridM10.AddColumn("ACTION_REGNT_NM", "조치자");
            gridM10.AddColumn("APPROVAL_YN", "승인여부");
            gridM10.AddColumn("APPROVER", "승인자");
            gridM10.AddColumn("APPROVAL_DT", "승인일자");
            gridM10.AddColumn("ALARM_CLOSE", "알람해제여부");
            gridM10.AddColumn("ALARM_CLOSE_DT", "알람해제일시", HorzAlignment.Center, FormatType.DateTime, "d");
            gridM10.AddColumn("ALARM_CLOSE_REGNT", "알람해제자",false);
            gridM10.AddColumn("ALARM_CLOSE_REGNT_NM", "알람해제자");
            gridM10.AddColumn("DATA_REGDT", "등록수정일시", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
            gridM10.AddColumn("DATA_REGNT", "등록수정자",false);
            gridM10.AddColumn("DATA_REGNT_NM", "등록수정자",false);

            // 숨김처리
            gridM10.SetVisible(false
                , "CORP_CD"
                , "ACTION_REGNT"
                , "ALARM_CLOSE_REGNT"
                , "DATA_REGNT"
                );

            //승인여부
            //DataParam param = new DataParam();
            //param.Add("Y", "승인");
            //param.Add("N", "미승인");

            //gridM10.SetRepositoryItemRadioGroup("APPROVAL_YN", param);

            //gridM10.SetRepositoryIt ("APPROVAL_YN", param);

            gridM10.SetEditable(new List<string>
                {
                    "ACTION_DETAIL","METAL_QTY"
                });

            //알람구분
            gridM10.SetRepositoryItemLookUpEdit("ALARM_GUBUN", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "EM1190", GlobalVar.CorpCd });


            gridM10.SetRepositoryItemCheckEdit("CHK");
            gridM10.SetEditable("CHK");

            //fixed
            gridM10.Columns["CHK"].Fixed = FixedStyle.Left;

   
            gridM10.SetWidth("CHK", 20);

      
            //gridM10.BestFitColumns();


        }
        #endregion


        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
   
        
        #region gridEx_PagingChanged
        void gridEx_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                chkSelect.Clear();
                DataLoad(null);
            }
        }
        #endregion

        #region // 알람삭제 //
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
          
            textEditEx1.Clear();
            //Grid Validation 적용을 위한 구문=
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
            var checkedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");


            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
            foreach (DataRow row in checkedRows)
            {
                row["R_CRUD"] = "U13";

            }

            if (checkedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridM10) == false) return;

                DataTable gridM10Save = checkedRows.CopyToDataTable();
                gridM10Save.AcceptChanges();

                //Master/Detail 그리드에서 Return Key를 받아 저장
                List<SendDataV2> list = new List<SendDataV2>();

                foreach (DataRow row in gridM10Save.Rows)
                {
                    try
                    {
                        DataTable dtData = gridM10Save.Clone().SetParaRename();
                        dtData.Rows.Add(row.ItemArray);

                        list.Add(new SendDataV2("USP_EM160110L10_R10", dtData.Copy()));


                    }
                    catch (Exception)
                    {
                        throw new Exception("작업 시작 여부 확인 중 오류 발생");
                    }
                }

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox("처리 되었습니다.");
                    DataLoad(null);
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                    DataLoad(null);
                }
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
        }
        #endregion



        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            //if (gridM10.FocusedRowHandle < 0)                   //선택된 로우가 0개 미만이라면 return
            //    return;
            textEditEx1.Clear();
            //Grid Validation 적용을 위한 구문=
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
            var checkedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
            var checkedRows2 = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["APPROVAL_YN"].GetNullToEmpty() == "Y");
         

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
            foreach (DataRow row in checkedRows)
            {                
                    row["R_CRUD"] = "U10";

                //if (row["APPROVAL_YN"] == "Y")
                //{
                //    row["R_CRUD"] = "U12";
                //}


            }
         
            if (checkedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridM10) == false) return;

                DataTable gridM10Save = checkedRows.CopyToDataTable();
                gridM10Save.AcceptChanges();               

                //Master/Detail 그리드에서 Return Key를 받아 저장
                List<SendDataV2> list = new List<SendDataV2>();

                foreach (DataRow row in gridM10Save.Rows)
                {
                    try
                    {
                        DataTable dtData = gridM10Save.Clone().SetParaRename();
                        dtData.Rows.Add(row.ItemArray);

                        list.Add(new SendDataV2("USP_EM160110L10_R10", dtData.Copy()));


                    }
                    catch (Exception)
                    {
                        throw new Exception("작업 시작 여부 확인 중 오류 발생");
                    }
                }

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox("처리 되었습니다.");
                    DataLoad(null);
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                    DataLoad(null);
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
            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PAGE_NO", gridM10.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridM10.PageSize);
                // .DataTableColumnInputData("V_MCONF_YN", gridM10.mconf_yn);


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM160110L10_R10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM10.DataSource = res.GetData(0);
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM10.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridM10.SetPaging();
                    gridM10.BestFitColumns();
                    SetRecords(gridM10.TotalRecords, gridM10.CurrentRecords);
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

        #region 일괄입력 클릭 이벤트
        private void buttonEx1_CLICK(object sender, EventArgs e)
        {

            foreach (DataRow row in gridM10.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y"))
            {

                string ACTION_DETAIL = textEditEx1.EditValue.GetNullToEmpty();
                row["ACTION_DETAIL"] = ACTION_DETAIL;
              
            }
        }
        #endregion

        #region 알람해제 클릭 이벤트
        private void buttonEx2_CLICK(object sender, EventArgs e)
        {
            //if (gridM10.FocusedRowHandle < 0)                   //선택된 로우가 0개 미만이라면 return
            //    return;

            //Grid Validation 적용을 위한 구문=
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
            var checkedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
            foreach (DataRow row in checkedRows)
            {
                row["R_CRUD"] = "U10";
            }

            if (checkedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridM10) == false) return;

                DataTable gridM10Save = checkedRows.CopyToDataTable();
                gridM10Save.AcceptChanges();

                //Master/Detail 그리드에서 Return Key를 받아 저장
                List<SendDataV2> list = new List<SendDataV2>();

                foreach (DataRow row in gridM10Save.Rows)
                {
                    try
                    {
                        DataTable dtData = gridM10Save.Clone().SetParaRename();
                        dtData.Rows.Add(row.ItemArray);

                        list.Add(new SendDataV2("USP_EM160110L10_R10", dtData.Copy().DataTableColumnInputData("R_CRUD", "U11")));


                    }
                    catch (Exception)
                    {
                        throw new Exception("작업 시작 여부 확인 중 오류 발생");
                    }
                }

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox("처리 되었습니다.");
                    DataLoad(null);

                    if (Application.OpenForms["MainForm"] != null)
                    {
                        ((IMainForm)Application.OpenForms["MainForm"]).ClearAlarmList();
                    }
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                    DataLoad(null);
                }
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }

        }
        #endregion

        #region 개선조치 승인 클릭 이벤트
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
            //if (gridM10.FocusedRowHandle < 0)                   //선택된 로우가 0개 미만이라면 return
            //    return;
            textEditEx1.Clear();
            //Grid Validation 적용을 위한 구문=
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
            var checkedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
            var checkedRows2 = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["APPROVAL_YN"].GetNullToEmpty() == "Y");


            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
            foreach (DataRow row in checkedRows)
            {
                row["R_CRUD"] = "U10";
                row["APPROVAL_YN"] = pram;

                //if (row["APPROVAL_YN"] == "Y")
                //{
                //    row["R_CRUD"] = "U12";
                //}


            }

            if (checkedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridM10) == false) return;

                DataTable gridM10Save = checkedRows.CopyToDataTable();
                gridM10Save.AcceptChanges();

                //Master/Detail 그리드에서 Return Key를 받아 저장
                List<SendDataV2> list = new List<SendDataV2>();

                foreach (DataRow row in gridM10Save.Rows)
                {
                    try
                    {
                        DataTable dtData = gridM10Save.Clone().SetParaRename();
                        dtData.Rows.Add(row.ItemArray);

                        list.Add(new SendDataV2("USP_EM160110L10_U10", dtData.Copy()));


                    }
                    catch (Exception)
                    {
                        throw new Exception("작업 시작 여부 확인 중 오류 발생");
                    }
                }

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox("처리 되었습니다.");
                    DataLoad(null);
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                    DataLoad(null);
                }
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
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

        #region 금속검출량 입력
        private void buttonEx3_Click(object sender, EventArgs e)
        {
            //if (gridM10.FocusedRowHandle < 0)                   //선택된 로우가 0개 미만이라면 return
            //    return;

            //Grid Validation 적용을 위한 구문=
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
            var checkedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
            foreach (DataRow row in checkedRows)
            {
                row["R_CRUD"] = "U10";
            }

            if (checkedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridM10) == false) return;

                DataTable gridM10Save = checkedRows.CopyToDataTable();
                gridM10Save.AcceptChanges();

                //Master/Detail 그리드에서 Return Key를 받아 저장
                List<SendDataV2> list = new List<SendDataV2>();

                foreach (DataRow row in gridM10Save.Rows)
                {
                    try
                    {
                        DataTable dtData = gridM10Save.Clone().SetParaRename();
                        dtData.Rows.Add(row.ItemArray);

                        list.Add(new SendDataV2("USP_EM160110L10_R10", dtData.Copy().DataTableColumnInputData("R_CRUD", "U14")));


                    }
                    catch (Exception)
                    {
                        throw new Exception("작업 시작 여부 확인 중 오류 발생");
                    }
                }

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox("처리 되었습니다.");
                    DataLoad(null);
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                    DataLoad(null);
                }
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
        }
        #endregion

    }
}