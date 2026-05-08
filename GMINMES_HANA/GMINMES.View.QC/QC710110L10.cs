#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QC710110L10
// Description  :  CCP모니터링일지
// Create By    : 2022-12-19 LSD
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
using GMINMES.View.QC;

namespace GMINMES.View.QC
{
    public partial class QC710110L10 : BaseForm
    {
        private int mFocusedRow = -1;

        #region Constructor
        public QC710110L10()
        {
            InitializeComponent();
            //위 그리드에서 클릭하면 아래그리드 상세 표시
            gridM10.RowClick += gridList_RowClick;
            gridM30.RowClick += gridList_RowClick;
            lcTab.Click += QC710110_TabClick;
            //세척기 전체체크
            chkSelect.Click += chkSelect_Click;
            //온도 전체체크
            chkSelect2.Click += chkSelect_Click2;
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
                Save = true,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = true,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = false,
                Preview = true,
                New = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {  // 세척기 작성자, 조직코드
            Write_Emp.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, Write_Emp.CodeName });
            Write_Emp.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    Write_Emp.CodeId = param["EMP_NO"].ToString();
                    Write_Emp.CodeName = param["EMP_NAME"].ToString();
                    //ftxEiobOrgNo.CodeId = param["ORG_NO"].ToString();
                    //ftxEiobOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            Write_Emp.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                Write_Emp.CodeId = "";
                Write_Emp.CodeName = "";
                //ftxEiobOrgNo.CodeId = "";
                //ftxEiobOrgNo.CodeName = "";
            };

            //온도 작성자, 조직코드
            Write_Emp2.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, Write_Emp2.CodeName });
            Write_Emp2.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    Write_Emp2.CodeId = param["EMP_NO"].ToString();
                    Write_Emp2.CodeName = param["EMP_NAME"].ToString();
                    //ftxEiobOrgNo.CodeId = param["ORG_NO"].ToString();
                    //ftxEiobOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            Write_Emp2.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                Write_Emp2.CodeId = "";
                Write_Emp2.CodeName = "";
                //ftxEiobOrgNo.CodeId = "";
                //ftxEiobOrgNo.CodeName = "";
            };
            try
            {
                SetFieldNames();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                //TAB10 : 금속검출기
                gridM10.Init();
                gridM10.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridM10.AddColumn("CORP_CD", "회사코드", false);
                gridM10.AddColumn("DOC_NO", "일지번호");
                gridM10.AddColumn("CHK_DT", "점검날짜");
                gridM10.AddColumn("CHK_EMP_NO", "점검자");
                gridM10.AddColumn("OUT_CONTENT", "이탈내용");
                gridM10.AddColumn("UPG_CONTENT", "개선조치 및 결과");
                gridM10.AddColumn("UPG_EMP_NO", "조치자");
                gridM10.AddColumn("CONFIRM_YN", "승인여부");
                gridM10.AddColumn("CONFIRM_EMP_NO", "승인자");
                gridM10.AddColumn("BUTTON", "모니터링일지");

                //선택
                gridM10.SetRepositoryItemCheckEdit("CHK");
                gridM10.SetEditable("CHK");
                gridM10.Columns["CHK"].Fixed = FixedStyle.Left;

                //승인여부
                DataParam param = new DataParam();
                param.Add("Y", "승인");
                param.Add("N", "미승인");

                gridM10.SetRepositoryItemRadioGroup("CONFIRM_YN", param);

                gridM10.SetEditable(new List<string>
                {
                    "CONFIRM_YN"
                });


                //모니터링일지 버튼
                gridM10.SetRepositoryItemButtonEdit("BUTTON", true, "모니터링일지");
                gridM10.SetEditable("BUTTON");

                dteChkDt10.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
                dteChkDt10.DateToEdit.DateTime = DateTime.Now;


                //레포트
                ((RepositoryItemButtonEdit)gridM10.Columns["BUTTON"].ColumnEdit).ButtonClick += QC710110P10_ButtonClick;

                gridM10.BestFitColumns();

                gridM11.Init();
                //gridM11.AddColumn("CORP_CD", "회사코드", false);
                //gridM11.AddColumn("CHK_MD_NO", "일지번호", false);
                //gridM11.AddColumn("CHK_MD_SQ", "순번", false);
                gridM11.AddColumn("ITEM_NM", "품명", HorzAlignment.Center);
                gridM11.AddColumn("START_TIME", "통과시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridM11.AddColumn("END_TIME", "통과시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridM11.AddColumn("CHK_FE", "Fe만 통과", HorzAlignment.Center);
                gridM11.AddColumn("CHK_SUS", "SUS만 통과", HorzAlignment.Center);
                gridM11.AddColumn("CHK_ITEM", "제품만 통과", HorzAlignment.Center);
                gridM11.AddColumn("CHK_FE2", "Fe+제품 통과", HorzAlignment.Center);
                gridM11.AddColumn("CHK_SUS2", "SUS+제품 통과", HorzAlignment.Center);
                gridM11.AddColumn("CHK_RESULT", "판정", HorzAlignment.Center);

                gridM11.EmptyDataTableBinding(true);
                gridM11.BestFitColumns();

                gridM12.Init();
                gridM12.AddColumn("CORP_CD", "회사코드", false);
                //gridM12.AddColumn("CHK_MD_NO", "일지번호", false);
                //gridM12.AddColumn("CHK_MD_SQ2", "순번", false);
                gridM12.AddColumn("ALARM_TIME", "알람시간", HorzAlignment.Center);
                gridM12.AddColumn("ALARM_DETAIL", "이탈내용", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridM12.AddColumn("ACTION_DETAIL", "개선조치", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridM12.AddColumn("ACTION_EMP", "조치자", HorzAlignment.Center);
                gridM12.AddColumn("CONFIRM_EMP", "승인자", HorzAlignment.Center);

                gridM12.EmptyDataTableBinding(true);
                gridM12.BestFitColumns();

                //TAB20 : 세척기
                gridM20.Init();
                gridM20.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridM20.AddColumn("CORP_CD", "회사코드", false);
                gridM20.AddColumn("GUBUN", "구분코드", false);
                gridM20.AddColumn("EQUI_MD", "설비명");
                gridM20.AddColumn("DOC_NO", "일지번호");
                gridM20.AddColumn("CHK_DT", "점검날짜");
                gridM20.AddColumn("CHK_EMP_NO", "점검자");
                gridM20.AddColumn("OUT_CONTENT", "이탈내용");
                gridM20.AddColumn("UPG_CONTENT", "개선조치 및 결과");
                gridM20.AddColumn("UPG_EMP_NO", "조치자");
                gridM20.AddColumn("WRITE_EMP_NM", "작성자");
                gridM20.AddColumn("WRITE_EMP_NO", "작성자",false);
                gridM20.AddColumn("CONFIRM_YN", "승인여부");
                gridM20.AddColumn("CONFIRM_EMP_NO", "승인자");
                gridM20.AddColumn("BUTTON", "모니터링일지");

                //선택
                gridM20.SetRepositoryItemCheckEdit("CHK");
                gridM20.SetEditable("CHK");
                gridM20.Columns["CHK"].Fixed = FixedStyle.Left;

                //승인여부
                DataParam param2 = new DataParam();
                param2.Add("Y", "승인");
                param2.Add("N", "미승인");

                gridM20.SetRepositoryItemRadioGroup("CONFIRM_YN", param2);

                gridM20.SetEditable(new List<string>
                {
                    "CONFIRM_YN", "WRITE_EMP_NM"
                });


                //모니터링일지 버튼
                gridM20.SetRepositoryItemButtonEdit("BUTTON", true, "모니터링일지");
                gridM20.SetEditable("BUTTON");

                //작성자정보
                gridM20.SetRepositoryItem("WRITE_EMP_NM", new RepositoryItemButtonEdit());
                gridM20.Columns["WRITE_EMP_NM"].ColumnEdit.KeyDown += gridExEmpNo_KeyDown;
                gridM20.Columns["WRITE_EMP_NM"].ColumnEdit.EditValueChanged += gridExEmpNo_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM20.Columns["WRITE_EMP_NM"].ColumnEdit).ButtonClick += gridExEmpNo_ButtonClick;

                dteChkDt20.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
                dteChkDt20.DateToEdit.DateTime = DateTime.Now;


                //레포트 (이벤트 변경해야됨)
                ((RepositoryItemButtonEdit)gridM20.Columns["BUTTON"].ColumnEdit).ButtonClick += QC710110P20_ButtonClick;

                gridM20.BestFitColumns();

                //TAB30  온도
                gridM30.Init();
                gridM30.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridM30.AddColumn("CORP_CD", "회사코드", false);
                gridM30.AddColumn("GUBUN", "구분코드", false);
                gridM30.AddColumn("DOC_NO", "일지번호");
                gridM30.AddColumn("CHK_DT", "점검날짜");
                gridM30.AddColumn("CHK_EMP_NO", "점검자");
                gridM30.AddColumn("OUT_CONTENT", "이탈내용");
                gridM30.AddColumn("UPG_CONTENT", "개선조치 및 결과");
                gridM30.AddColumn("UPG_EMP_NO", "조치자");
                gridM30.AddColumn("WRITE_EMP_NM", "작성자");
                gridM30.AddColumn("WRITE_EMP_NO", "작성자",false);
                gridM30.AddColumn("CONFIRM_YN", "승인여부");
                gridM30.AddColumn("CONFIRM_EMP_NO", "승인자");
                gridM30.AddColumn("BUTTON", "모니터링일지");

                //선택
                gridM30.SetRepositoryItemCheckEdit("CHK");
                gridM30.SetEditable("CHK");
                gridM30.Columns["CHK"].Fixed = FixedStyle.Left;

                //승인여부
                DataParam param3 = new DataParam();
                param3.Add("Y", "승인");
                param3.Add("N", "미승인");

                gridM30.SetRepositoryItemRadioGroup("CONFIRM_YN", param3);

                gridM30.SetEditable(new List<string>
                {
                    "CONFIRM_YN","WRITE_EMP_NM"
                });


                //모니터링일지 버튼
                gridM30.SetRepositoryItemButtonEdit("BUTTON", true, "모니터링일지");
                gridM30.SetEditable("BUTTON");

                //작성자정보
                gridM30.SetRepositoryItem("WRITE_EMP_NM", new RepositoryItemButtonEdit());
                gridM30.Columns["WRITE_EMP_NM"].ColumnEdit.KeyDown += gridExEmpNo_KeyDown2;
                gridM30.Columns["WRITE_EMP_NM"].ColumnEdit.EditValueChanged += gridExEmpNo_EditValueChanged2;
                ((RepositoryItemButtonEdit)gridM30.Columns["WRITE_EMP_NM"].ColumnEdit).ButtonClick += gridExEmpNo_ButtonClick2;

                dteChkDt30.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
                dteChkDt30.DateToEdit.DateTime = DateTime.Now;


                //레포트 (이벤트 변경해야됨)
                ((RepositoryItemButtonEdit)gridM30.Columns["BUTTON"].ColumnEdit).ButtonClick += QC710110P40_ButtonClick;

                gridM30.BestFitColumns();

                gridM31.Init();
                gridM31.AddColumn("CORP_CD", "회사코드", false);
                gridM31.AddColumn("CHK_MD_NO", "일지번호", false);
                gridM31.AddColumn("CHK_MD_SQ", "순번", false);
                gridM31.AddColumn("EQUI_NM", "설비명");
                gridM31.AddColumn("IF_REGDT", "시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridM31.AddColumn("TEMP_CELSIUS", "온도", HorzAlignment.Center);
                gridM31.AddColumn("HUMIDITY", "습도", HorzAlignment.Center);
                gridM31.AddColumn("TEMP_DEFROST", "제상온도", HorzAlignment.Center);
                gridM31.AddColumn("SOLENOID", "전자변", HorzAlignment.Center);
                gridM31.AddColumn("PAN", "팬", HorzAlignment.Center);
                gridM31.AddColumn("ALARM", "알람", HorzAlignment.Center);
                gridM31.AddColumn("OVERCOOL_PREVENT", "과냉방지", HorzAlignment.Center);

                gridM31.EmptyDataTableBinding(true);
                gridM31.BestFitColumns();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        //위 그리드에서 클릭하면 아래그리드 상세 표시
        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (lcTab.SelectedTabPageIndex == 0)
            {
                if (e.RowHandle < 0)
                    return;

                this.mFocusedRow = e.RowHandle;

                DataParam data = new DataParam();
                data.Add("CHK_DT", gridM10.GetValue(e.RowHandle, "CHK_DT"));

                if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
                {
                    ShowEdit(data);   //수정
                }
                else if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
                {
                    DataLoad_Detail(data);    //디테일 조회    
                }
            }
            else if (lcTab.SelectedTabPageIndex == 2)
            {
                if (e.RowHandle < 0)
                    return;

                this.mFocusedRow = e.RowHandle;

                DataParam data = new DataParam();
                data.Add("CHK_DT", gridM30.GetValue(e.RowHandle, "CHK_DT"));

                if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
                {
                    ShowEdit(data);   //수정
                }
                else if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
                {
                    DataLoad_Detail(data);    //디테일 조회    
                }
            }


        }

        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        //마스터 그리드에서 더블클릭후 수정폼
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                if (lcTab.SelectedTabPageIndex == 0)
                {
                    QC710110E10 form = new QC710110E10();
                    form.SetOpenFormSub(this, false, EditModeEnum.Modify, data);
                    form.Show();
                }
                else
                {
                    MsgBox.Show("금속검출기 화면에서만 신규 생성이 가능합니다.");
                }

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region
        private void DataLoad_Detail(object data)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            DataRequest req2 = null;
            DataResult res2 = null;
            if (lcTab.SelectedTabPageIndex == 0)
            {
                try
                {
                    //좌측 디테일 조회
                    DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R11");

                    req = new DataRequest();
                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_QC710110L10_R10 = dtParams;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    //우측 디테일 조회
                    DataTable dtParams2 = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R12");

                    req2 = new DataRequest();
                    dynamic sendValue2 = new ExpandoObject();
                    sendValue2.USP_QC710110L10_R10 = dtParams2;
                    req2.ProcParam.sendValue = sendValue2;
                    res2 = ServerProcRequest(req2);

                    if (!res.IsError)
                    {
                        gridM11.DataTable = res.GetData(0);
                        gridM11.BestFitColumns();
                        gridM11.DataSource = gridM11.DataTable;
                        gridM11.BestFitColumns();
                    }
                    if (!res2.IsError)
                    {
                        gridM12.DataTable = res2.GetData(0);
                        gridM12.BestFitColumns();
                        gridM12.DataSource = gridM12.DataTable;
                        gridM12.BestFitColumns();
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
            else if (lcTab.SelectedTabPageIndex == 2)
            {
                try
                {
                    //좌측 디테일 조회
                    DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R31");

                    req = new DataRequest();
                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_QC710110L10_R10 = dtParams;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        gridM31.DataTable = res.GetData(0);
                        gridM31.BestFitColumns();
                        gridM31.DataSource = gridM31.DataTable;
                        gridM31.BestFitColumns();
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
        // 이미지리스트 그리드 이벤트
        //---------------------------------------------------------------------
        #region 

        #endregion

        #region 전체선택
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect.Text = "전체해제";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridM20.RecordCount; i++)
            {
                gridM20.SetValue(i, "CHK", CHK);
            }

        }
        #endregion
        #region 전체선택
        void chkSelect_Click2(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect2.Text = "전체해제";

            if (chkSelect2.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect2.Text = "전체선택";
            }

            for (int i = 0; i < gridM30.RecordCount; i++)
            {
                gridM30.SetValue(i, "CHK", CHK);
            }

        }
        #endregion
       
        //---------------------------------------------------------------------
        // 데이터 핸들링
        //---------------------------------------------------------------------
        #region DataLoad
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                if (lcTab.SelectedTabPageIndex == 0)
                {
                    DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                           .DataTableColumnInputData("R_CRUD", "R10");

                    req = new DataRequest();
                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_QC710110L10_R10 = dtParams;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        gridM10.DataSource = res.GetData(0);

                        gridM10.MainView.ExpandAllGroups();
                        gridM10.BestFitColumns();

                        gridM11.Clear();
                        gridM12.Clear();

                    }
                    else
                    {
                        ShowErrBox(res.Message, res.ErrorObject);
                    }
                }
                else if (lcTab.SelectedTabPageIndex == 1)
                {
                    DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch1)
                                           .DataTableColumnInputData("R_CRUD", "R20");

                    req = new DataRequest();
                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_QC710110L10_R10 = dtParams;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        gridM20.DataSource = res.GetData(0);

                        gridM20.MainView.ExpandAllGroups();
                        gridM20.BestFitColumns();

                        gridM21.Clear();

                    }
                    else
                    {
                        ShowErrBox(res.Message, res.ErrorObject);
                    }
                }
                else
                {
                    DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch2)
                                           .DataTableColumnInputData("R_CRUD", "R30");

                    req = new DataRequest();
                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_QC710110L10_R10 = dtParams;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        gridM30.DataSource = res.GetData(0);

                        gridM30.MainView.ExpandAllGroups();
                        gridM30.BestFitColumns();

                    }
                    else
                    {
                        ShowErrBox(res.Message, res.ErrorObject);
                    }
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
        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            if (lcTab.SelectedTabPageIndex == 0)
            {
                //Grid Validation 적용을 위한 구문=
                gridM10.MainGrid.MainView.PostEditor();
                gridM10.MainGrid.MainView.UpdateCurrentRow();

                //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
                //CHK == 'Y'인 것 'U10'으로 INSERT
                var checkedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

                ////TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
                //foreach (DataRow row in checkedRows)
                //{
                //    row["R_CRUD"] = "U10";
                //}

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
                            DataTable gridM10SaveClone = gridM10Save.Clone();
                            gridM10SaveClone.Rows.Add(row.ItemArray);

                            list.Add(new SendDataV2("USP_QC710110L10_R10", gridM10SaveClone.Copy()
                                                                          .DataTableColumnInputData("R_CRUD", "U10").SetParaRename()));

                        }
                        catch (Exception)
                        {
                            throw new Exception("승인 중 오류 발생");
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
                    }
                }
                else
                {
                    ShowMsgBox("선택된 항목이 없습니다.");
                }
            }
            else if (lcTab.SelectedTabPageIndex == 1)
            {
                //Grid Validation 적용을 위한 구문=
                gridM20.MainGrid.MainView.PostEditor();
                gridM20.MainGrid.MainView.UpdateCurrentRow();

                //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
                //CHK == 'Y'인 것 'U10'으로 INSERT
                var checkedRows = gridM20.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

                ////TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
                //foreach (DataRow row in checkedRows)
                //{
                //    row["R_CRUD"] = "U10";
                //}

                if (checkedRows.Any())
                {
                    if (DataValidate(lc) == false) return;
                    if (DataValidate(gridM20) == false) return;

                    DataTable gridM20Save = checkedRows.CopyToDataTable();
                    gridM20Save.AcceptChanges();


                    //Master/Detail 그리드에서 Return Key를 받아 저장
                    List<SendDataV2> list = new List<SendDataV2>();

                    foreach (DataRow row in gridM20Save.Rows)
                    {
                        try
                        {
                            DataTable gridM20SaveClone = gridM20Save.Clone();
                            gridM20SaveClone.Rows.Add(row.ItemArray);

                            list.Add(new SendDataV2("USP_QC710110L10_R10", gridM20SaveClone.Copy()
                                                                          .DataTableColumnInputData("R_CRUD", "I30").SetParaRename()));

                        }
                        catch (Exception)
                        {
                            throw new Exception("승인 중 오류 발생");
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
                    }
                }
                else
                {
                    ShowMsgBox("선택된 항목이 없습니다.");
                }
            }
            else
            {
                //Grid Validation 적용을 위한 구문=
                gridM30.MainGrid.MainView.PostEditor();
                gridM30.MainGrid.MainView.UpdateCurrentRow();

                //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
                //CHK == 'Y'인 것 'U10'으로 INSERT
                var checkedRows = gridM30.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

                ////TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
                //foreach (DataRow row in checkedRows)
                //{
                //    row["R_CRUD"] = "U10";
                //}

                if (checkedRows.Any())
                {
                    if (DataValidate(lc) == false) return;
                    if (DataValidate(gridM10) == false) return;

                    DataTable gridM30Save = checkedRows.CopyToDataTable();
                    gridM30Save.AcceptChanges();


                    //Master/Detail 그리드에서 Return Key를 받아 저장
                    List<SendDataV2> list = new List<SendDataV2>();

                    foreach (DataRow row in gridM30Save.Rows)
                    {
                        try
                        {
                            DataTable gridM30SaveClone = gridM30Save.Clone();
                            gridM30SaveClone.Rows.Add(row.ItemArray);

                            list.Add(new SendDataV2("USP_QC710110L10_R10", gridM30SaveClone.Copy()
                                                                          .DataTableColumnInputData("R_CRUD", "I30").SetParaRename()));
                        }
                        catch (Exception)
                        {
                            throw new Exception("승인 중 오류 발생");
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
                    }
                }
                else
                {
                    ShowMsgBox("선택된 항목이 없습니다.");
                }
            }

        }
        #endregion
        #region DataDelete
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            if (gridM10.FocusedRowHandle < 0)
            {
                return;
            }
            if (lcTab.SelectedTabPageIndex != 0)
            {
                MsgBox.Show("금속검출기 화면에서만 삭제가 가능합니다.");
                return;
            }

            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            var checkedRows = gridM10.DataTable.Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            if (checkedRows.Any())
            {

                DataTable gridM10Save = checkedRows.CopyToDataTable();
                gridM10Save.AcceptChanges();

                List<SendDataV2> list = new List<SendDataV2>();

                foreach (DataRow row in gridM10Save.Rows)
                {
                    try
                    {
                        if (row["CONFIRM_YN"].GetNullToEmpty() == "N")        //자재출고 미확정일때만 삭제 가능하도록
                        {
                            list.Add(new SendDataV2("USP_QC710110L10_R10", gridM10Save.Copy().DataTableColumnInputData("R_CRUD", "D10").SetParaRename()));
                        }
                        else
                        {
                            ShowErrBox("승인된 일지는 삭제할 수 없습니다.");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowErrBox(ex);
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
                }
            }
        }
        #endregion
        #region 리포트 조회 이벤트
        private void QC710110P10_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            string ChkDt = gridM10.GetValue(gridM10.FocusedRowHandle, "CHK_DT").GetNullToEmpty();
            //string DocNo = gridM10.GetValue(gridM10.FocusedRowHandle, "DOC_NO").GetNullToEmpty();

            new QC710110P10(new DataParam() { { "CHK_DT", ChkDt } });
        }

        private void QC710110P20_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            string ChkDt = gridM20.GetValue(gridM20.FocusedRowHandle, "CHK_DT").GetNullToEmpty();
            string CkG = gridM20.GetValue(gridM20.FocusedRowHandle, "GUBUN").GetNullToEmpty();
            if (CkG == "30") { new QC710110P20(new DataParam() { { "CHK_DT", ChkDt } }); }
            else { new QC710110P30(new DataParam() { { "CHK_DT", ChkDt } }); }

        }

        private void QC710110P40_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            //string ChkMdNo = gridM30.GetValue(gridM30.FocusedRowHandle, "CHK_MD_NO").GetNullToEmpty();
            string ChkDt = gridM30.GetValue(gridM30.FocusedRowHandle, "CHK_DT").GetNullToEmpty();
            new QC710110P40(new DataParam() { { "CHK_DT", ChkDt } });
        }
        #endregion
        private void QC710110_TabClick(object sender, EventArgs e)
        {
            this.InitButtons();
        }

        #region 온도 작성자 전체입력 이벤트
        private void buttonEx2_Click(object sender, EventArgs e)
        {
            foreach (DataRow row in gridM30.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y"))
            {

                string WRITE_EMP_NM = Write_Emp2.CodeName.GetNullToEmpty();
                string WRITE_EMP_NO = Write_Emp2.CodeId.GetNullToEmpty();

                row["WRITE_EMP_NM"] = WRITE_EMP_NM;
                row["WRITE_EMP_NO"] = WRITE_EMP_NO;

            }
        }
        #endregion

        #region 세척기 작성자 전체입력 이벤트
        private void buttonEx1_Click(object sender, EventArgs e)
        {
            foreach (DataRow row in gridM20.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y"))
            {

                string WRITE_EMP_NM = Write_Emp.CodeName.GetNullToEmpty();
                string WRITE_EMP_NO = Write_Emp.CodeId.GetNullToEmpty();
                row["WRITE_EMP_NM"] = WRITE_EMP_NM;
                row["WRITE_EMP_NO"] = WRITE_EMP_NO;

            }
        }
        #endregion

        #region 세척기 작성자 선택 이벤트
        private void gridExEmpNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExEmpNoFind();
            }
        }

        private void gridExEmpNo_EditValueChanged(object sender, EventArgs e)
        {
            gridM20.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM20.SetValue(gridM20.FocusedRowHandle, "WRITE_EMP_NM", null);
                gridM20.SetValue(gridM20.FocusedRowHandle, "WRITE_EMP_NO", null);
            }
        }

        private void gridExEmpNo_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExEmpNoFind();
            }
        }

        private void gridExEmpNoFind()
        {
            try
            {
                gridM20.MainGrid.MainView.PostEditor();
                int rowHandle = gridM20.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridM20.SetValue(rowHandle, "WRITE_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    gridM20.SetValue(rowHandle, "WRITE_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));

                    gridM20.MainView.UpdateCurrentRow();
                    gridM20.BestFitColumns();
                    gridM20.Focus();
                    gridM20.SetFocus(rowHandle, "WRITE_EMP_NM");

                }
            }
            catch (Exception ex)
            {

                ShowErrBox(ex);
            }
        }

        #endregion

        #region 온도 작성자 선택 이벤트
        private void gridExEmpNo_KeyDown2(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExEmpNoFind2();
            }
        }

        private void gridExEmpNo_EditValueChanged2(object sender, EventArgs e)
        {
            gridM30.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM30.SetValue(gridM30.FocusedRowHandle, "WRITE_EMP_NM", null);
                gridM30.SetValue(gridM30.FocusedRowHandle, "WRITE_EMP_NO", null);
            }
        }

        private void gridExEmpNo_ButtonClick2(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExEmpNoFind2();
            }
        }

        private void gridExEmpNoFind2()
        {
            try
            {
                gridM30.MainGrid.MainView.PostEditor();
                int rowHandle = gridM30.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridM30.SetValue(rowHandle, "WRITE_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    gridM30.SetValue(rowHandle, "WRITE_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));
                    
                    gridM30.MainView.UpdateCurrentRow();
                    gridM30.BestFitColumns();
                    gridM30.Focus();
                    gridM30.SetFocus(rowHandle, "WRITE_EMP_NM");

                }
            }
            catch (Exception ex)
            {

                ShowErrBox(ex);
            }
        }

        #endregion

    }
}