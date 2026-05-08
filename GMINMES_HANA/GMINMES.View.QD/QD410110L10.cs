#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QD410110L10
// Description  : 클레임관리
// Create By    : 2020-12 나동희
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
//
using System.IO;

using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.Spreadsheet;
using DevExpress.Spreadsheet.Export;


using GMINMES.CL;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.View.Controls;
using GMINMES.View.GridControls;


namespace GMINMES.View.QD
{
    public partial class QD410110L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
		public QD410110L10()
        {
            InitializeComponent();

			gridList.RowClick += gridList_RowClick;
            gridList.PagingChanged += gridList_PagingChanged;           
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
                Print = true,
                Preview = true
            });
		}
        #endregion

        #region gridEx_PagingChanged
        void gridList_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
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

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //확장 거래처구분
                lupClaCls.SetDefault();
                lupClaCls.SetNullText("All");
                lupClaCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QD2000", GlobalVar.CorpCd);

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                gridList.Init();
                gridList.ShowPaging = true;
                gridList.SetPageSize(100);
                gridList.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridList.AddColumn("CORP_CD", "회사코드", false);
                gridList.AddColumn("CLA_NO", "클레임번호", HorzAlignment.Center);
                gridList.AddColumn("CLA_CLS", "클레임구분");
                gridList.AddColumn("CLA_CLS_NM", "클레임구분", HorzAlignment.Center);
                gridList.AddColumn("CLA_NM", "클레임이름");
                gridList.AddColumn("CLA_EMP_NO", "작성자");
                gridList.AddColumn("CLA_EMP_NM", "작성자명", HorzAlignment.Center);
                gridList.AddColumn("CLA_ORG_NO", "작성부서");
                gridList.AddColumn("CLA_VEND_NM", "클레임거래처");
                gridList.AddColumn("CLA_LOCATION", "발생장소");
                gridList.AddColumn("CLA_DT", "발생날짜");
                gridList.AddColumn("CLA_IMG_NM", "발생사진명");
                gridList.AddColumn("CLA_VEND_REPR", "신고자");
                gridList.AddColumn("ITEM_CD", "품목코드");
                gridList.AddColumn("ITEM_RV", "리비전");
                gridList.AddColumn("ITEM_NM", "품목명");
                gridList.AddColumn("CLA_INFO1", "클레임요청내용");
                gridList.AddColumn("CLA_INFO2", "클레임역학조사내용");
                gridList.AddColumn("CLA_IMG", "발생사진");
                gridList.AddColumn("CLA_UPG_DT", "개선날짜");
                gridList.AddColumn("RE_PLAN_QTY", "회수계획량");
                gridList.AddColumn("RE_QTY", "회수량");
                gridList.AddColumn("CLA_UPG_IMG", "개선사진");
                gridList.AddColumn("CLA_UPG_IMG_NM", "개선사진명");
                gridList.AddColumn("CLA_UPG_INFO", "개선조치");
                gridList.AddColumn("APP_DT", "승인날짜");
                gridList.AddColumn("APP_EMP_NM", "승인자");
                gridList.AddColumn("APP_YN", "승인여부");
                gridList.AddColumn("APP_YN_NM", "승인여부");
                gridList.AddColumn("REMK", "기타사항");
                gridList.AddColumn("DATA_REGDT", "등록수정일");
                gridList.AddColumn("DATA_REGNT", "등록수정자");
                gridList.AddColumn("BUTTON", "클레임일지", HorzAlignment.Center);

                //숨김처리
                gridList.SetVisible(false
                , "CORP_CD", "CLA_EMP_NO", "CLA_ORG_NO", "CLA_VEND_REPR", "ITEM_RV", "CLA_INFO2",  "CLA_CLS", "ITEM_CD", "ITEM_NM", "CLA_UPG_INFO"
                , "CLA_IMG", "RE_PLAN_QTY", "RE_QTY", "CLA_UPG_IMG", "DATA_REGDT", "DATA_REGNT", "CLA_INFO1", "REMK", "APP_YN_NM", "CLA_VEND_NM", "CLA_LOCATION"
                );

                //승인여부
                DataParam param = new DataParam();
                param.Add("Y", "승인");
                param.Add("N", "미승인");

                gridList.SetRepositoryItemRadioGroup("APP_YN", param);

                gridList.SetEditable(new List<string>
                {
                    "APP_YN"
                });

                chkAppYn.EditValue = "";


                //선택
                gridList.SetRepositoryItemCheckEdit("CHK");
                gridList.SetEditable("CHK");
                gridList.Columns["CHK"].Fixed = FixedStyle.Left;
                
                //클레임일지 BUTTON
                gridList.SetRepositoryItemButtonEdit("BUTTON", true, "클레임일지");
                gridList.SetEditable("BUTTON");

                //클레임레포트
                ((RepositoryItemButtonEdit)gridList.Columns["BUTTON"].ColumnEdit).ButtonClick += QD410110L10_ButtonClick;


                gridList.SetWidth("CLA_NO", 100);
                gridList.SetWidth("CLA_UPG_INFO", 400);
                gridList.Columns["CLA_NO"].Fixed = FixedStyle.Left;

                dteClaDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
                dteClaDt.DateToEdit.DateTime = DateTime.Now;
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

		void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
            return;

            this.mFocusedRow = e.RowHandle;
			if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
			{
                ShowEdit( gridList.GetValue(e.RowHandle, "CLA_NO"));
            }
        }
        


        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                QD410110E10 form = new QD410110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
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
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_APP_YN", chkAppYn.EditValue.GetNullToEmpty());
                
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD410110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);
                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridList.BestFitColumns();
                    SetRecords(gridList.TotalRecords, gridList.CurrentRecords);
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
            gridList.MainGrid.MainView.PostEditor();
            gridList.MainGrid.MainView.UpdateCurrentRow();

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
            //CHK == 'Y'인 것 'U10'으로 INSERT
            var checkedRows = gridList.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
            foreach (DataRow row in checkedRows)
            {
                row["R_CRUD"] = "U10";
            }

            if (checkedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridList) == false) return;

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

                        list.Add(new SendDataV2("USP_QD410110L10_R10", gridM10SaveClone.Copy()
                                                                      .DataTableColumnInputData("R_CRUD", "U10").SetParaRename() //SP로 전송 시 형식에 맞추어 파라미터명 변경 함수
                        ));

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

        //클레임레포트 불러오기
        private void QD410110L10_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            string Cla_no = gridList.GetValue(gridList.FocusedRowHandle, "CLA_NO").GetNullToEmpty();

            new QD410110P10(new DataParam() { { "CLA_NO", Cla_no } });
        }

    }
}