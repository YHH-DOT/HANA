#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QD710110L10
// Description  :  CCP모니터링일지(모돈상사) - 금속검출기
// Create By    : 2021-05-10 NDH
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

namespace GMINMES.View.QD
{
    public partial class QD710110L10 : BaseForm
    {
        private int mFocusedRow = -1;
        private byte[] array;

        #region Constructor
        public QD710110L10()
        {
            InitializeComponent();
            //위 그리드에서 클릭하면 아래그리드 상세 표시
            gridM10.RowClick += gridList_RowClick;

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
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = false,
                Preview = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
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
                gridM10.Init();
                gridM10.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridM10.AddColumn("CORP_CD", "회사코드", false);
                gridM10.AddColumn("CHK_MD_NO", "일지번호");
                gridM10.AddColumn("CHK_DT", "점검날짜");
                gridM10.AddColumn("CHK_EMP_NO", "점검자");
                gridM10.AddColumn("OUT_CONTENT", "이탈내용");
                gridM10.AddColumn("UPG_CONTENT", "개선조치 및 결과");
                gridM10.AddColumn("UPG_EMP_NO", "조치자");
                gridM10.AddColumn("APP_YN", "승인여부");
                gridM10.AddColumn("APP_EMP_NO", "승인자");
                gridM10.AddColumn("BUTTON", "모니터링일지");

                //선택
                gridM10.SetRepositoryItemCheckEdit("CHK");
                gridM10.SetEditable("CHK");
                gridM10.Columns["CHK"].Fixed = FixedStyle.Left;

                //승인여부
                DataParam param = new DataParam();
                param.Add("Y", "승인");
                param.Add("N", "미승인");

                gridM10.SetRepositoryItemRadioGroup("APP_YN", param);

                gridM10.SetEditable(new List<string>
                {
                    "APP_YN"
                });


                //모니터링일지 버튼
                gridM10.SetRepositoryItemButtonEdit("BUTTON", true, "모니터링일지");
                gridM10.SetEditable("BUTTON");

                dteChkDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
                dteChkDt.DateToEdit.DateTime = DateTime.Now;


                //레포트
                ((RepositoryItemButtonEdit)gridM10.Columns["BUTTON"].ColumnEdit).ButtonClick += QD710110L10_ButtonClick;

                gridM10.BestFitColumns();

                gridM11.Init();
                gridM11.AddColumn("CORP_CD", "회사코드", false);
                gridM11.AddColumn("CHK_MD_NO", "일지번호", false);
                gridM11.AddColumn("CHK_MD_SQ", "순번", false);
                gridM11.AddColumn("ITEM_NM", "품명", HorzAlignment.Center);
                gridM11.AddColumn("CHK_TT", "통과시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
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
                gridM12.AddColumn("CHK_MD_NO", "일지번호", false);
                gridM12.AddColumn("CHK_MD_SQ2", "순번", false);
                gridM12.AddColumn("ITEM_NM", "품명", HorzAlignment.Center);
                gridM12.AddColumn("CHK_TT_ST", "통과시작시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridM12.AddColumn("CHK_TT_ED", "통과종료시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridM12.AddColumn("CHK_OUT_YN", "이탈유무", HorzAlignment.Center);
                gridM12.AddColumn("CHK_REMK", "특이사항", HorzAlignment.Center);


                gridM12.EmptyDataTableBinding(true);
                gridM12.BestFitColumns();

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
            if (e.RowHandle < 0)
                return;

            this.mFocusedRow = e.RowHandle;

            DataParam data = new DataParam();
            data.Add("CHK_MD_NO", gridM10.GetValue(e.RowHandle, "CHK_MD_NO"));


            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                ShowEdit(data);   //수정
            }
            else if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                DataLoad_Detail(data);    //디테일 조회    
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
                QD710110E10 form = new QD710110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.Modify, data);
                form.Show();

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



            try
            {
                //좌측 디테일 조회
                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R11");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD710110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                //우측 디테일 조회
                DataTable dtParams2 = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R12");

                req2 = new DataRequest();
                dynamic sendValue2 = new ExpandoObject();
                sendValue2.USP_QD710110L10_R10 = dtParams2;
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
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                           .DataTableColumnInputData("R_CRUD", "R10");


                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD710110L10_R10 = dtParams;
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

        protected override void DataSave(object arg, SaveCallback callback)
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

                        list.Add(new SendDataV2("USP_QD710110L10_R10", gridM10SaveClone.Copy()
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

        private void QD710110L10_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            string ChkMdNo = gridM10.GetValue(gridM10.FocusedRowHandle, "CHK_MD_NO").GetNullToEmpty();

            new QD710110P10(new DataParam() { { "CHK_MD_NO", ChkMdNo } });
        }

    }
}