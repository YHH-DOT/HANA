#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QC510110L10
// Description  : 방충망점검표
// Create By    : 2021-01-21 나동희
//
//---------------------------------------------------------------------------
#endregion

using DevExpress.Utils;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraEditors.Repository;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using DevExpress.XtraGrid.Views.BandedGrid;
using System.Linq;
using DevExpress.XtraEditors;
using System.Windows.Forms;

namespace GMINMES.View.QC
{
    public partial class QC510110L10 : BaseForm
    {
        public object returnValue = new object();
        private int mFocusedRow = -1;
      
        #region Constructor
        public QC510110L10()
        {
            InitializeComponent();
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
            //점검기간
            datChekDt.EditFrValue = DateTime.Now.AddDays(-7);
            datChekDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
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
                gridM10.AddColumn("CHEK_DT", "점검일자", HorzAlignment.Center);
                gridM10.AddColumn("CHEK_NO", "점검번호", false);
                gridM10.AddColumn("AS_VEND_NM", "설비구분", false);
                gridM10.AddColumn("PROC_SEQ_NM", "설비위치", HorzAlignment.Center);
                gridM10.AddColumn("EQUI_CD", "설비코드", false);
                gridM10.AddColumn("EQUI_NM", "설비명");
                gridM10.AddColumn("CHEK_EMP_NO", "점검자", false);
                gridM10.AddColumn("CHEK_EMP_NM", "점검자");
                gridM10.AddColumn("BUG_SUM1", "비래해충", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("RANK1", "이탈등급", HorzAlignment.Center);
                gridM10.AddColumn("BUG_SUM2", "보행해충", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("RANK2", "이탈등급", HorzAlignment.Center);
                gridM10.AddColumn("BUG_SUM3", "설치류", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("RANK3", "이탈등급", HorzAlignment.Center);
                gridM10.AddColumn("TRAP1", "바퀴트랩", HorzAlignment.Center);                //, FormatType.Numeric, "n0");              //DATA 타입 NAVARCHAR(0020) 변경   
                gridM10.AddColumn("TRAP2", "포충등 끈끈이", HorzAlignment.Center);         //, FormatType.Numeric, "n0");               //DATA 타입 NAVARCHAR(0020) 변경
                gridM10.AddColumn("TRAP3", "쥐트랩", HorzAlignment.Center);                //, FormatType.Numeric, "n0");              //DATA 타입 NAVARCHAR(0020) 변경   
                gridM10.AddColumn("TRAP4", "설치류현황", HorzAlignment.Center);                //, FormatType.Numeric, "n0");              //DATA 타입 NAVARCHAR(0020) 변경   
                gridM10.AddColumn("LIGHT", "보충등 등 교체", HorzAlignment.Center);        //, FormatType.Numeric, "n0");                //DATA 타입 NAVARCHAR(0020) 변경
                gridM10.AddColumn("DEV_DATA", "기준이탈");
                gridM10.AddColumn("IMP_DATA", "개선조치");
                gridM10.AddColumn("CNF_DT", "승인일자", HorzAlignment.Center/*, FormatType.DateTime,"d"*/);
                gridM10.AddColumn("APP_YN", "승인여부");
                gridM10.AddColumn("CNF_EMP_NO", "승인자", false);
                gridM10.AddColumn("CNF_EMP_NM", "승인자");

                DataParam param = new DataParam();
                param.Add("Y", "승인");
                param.Add("N", "미승인");

                gridM10.SetRepositoryItemRadioGroup("APP_YN", param);

                //gridM10.SetRepositoryItemDateEdit("CNF_DT", "d");

                gridM10.SetEditable(new List<string>
                {
                    "DEV_DATA","IMP_DATA","APP_YN"
                });

                gridM10.SetWidth("CHEK_DT", 100);
                gridM10.SetWidth("DEV_DATA", 300);
                gridM10.SetWidth("IMP_DATA", 300);


                gridM10.Columns["CHEK_DT"].Fixed = FixedStyle.Left;
                gridM10.Columns["CHEK_NO"].Fixed = FixedStyle.Left;
                
                gridM10.SetMerge(new List<string> { "CHEK_DT"});

                //공통코드이요 기준이탈
                //gridM10.SetRepositoryItemLookUpEdit("DEV_DATA", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                //  new List<object> { "qc1300", GlobalVar.CorpCd, gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "DEV_DATA") });

                //공통코드이용 개선조치
                //gridM10.SetRepositoryItemLookUpEdit("IMP_DATA", "NM", "ID", CodeHelpTypeEnum.GetCd4000m,
                //new List<object> { "qc1310", GlobalVar.CorpCd, gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "IMP_DATA") });

                //개선조치 공통코드
                gridM10.SetRepositoryItem("IMP_DATA", new RepositoryItemButtonEdit());
                gridM10.Columns["IMP_DATA"].ColumnEdit.EditValueChanged += gridExItem_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM10.Columns["IMP_DATA"].ColumnEdit).ButtonClick += gridExItem_ButtonClick;

                //gridM10.Columns["DEV_DATA"]

                //gridM10.MainView.Columns["DEV_DATA"].Tag = ValiType.Require;

                //그리드에 계획담당자 버튼 이벤트
                //gridM10.SetRepositoryItem("IMP_DATA", new RepositoryItemButtonEdit());
                //gridM10.Columns["IMP_DATA"].ColumnEdit.KeyDown += gridExEmpNo_KeyDown;
                //gridM10.Columns["IMP_DATA"].ColumnEdit.EditValueChanged += gridExEmpNo_EditValueChanged;
                //((RepositoryItemButtonEdit)gridM10.Columns["IMP_DATA"].ColumnEdit).ButtonClick += gridExEmpNo_ButtonClick;

                //gridM10.ShowFooter = true;
                //gridM10.BestFitColumns();


            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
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
                                        .DataTableColumnInputData("R_CRUD", "R10");


                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QC510110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                

                if (!res.IsError)
                {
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

        protected override void DataSave(object arg, SaveCallback callback)
        {

            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            DataTable gridM10Save = gridM10.DataTable.GetStateAddToDataTable().SetParaRename();

            if (gridM10Save.Rows.Count > 0)
            {
                foreach (DataRow row in gridM10Save.Rows)
                {
                    row["R_CRUD"] = "U10";
                }

                try
                {
                    req = new DataRequest();

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_QC510110L10_R10 = gridM10Save;

                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);
                    
                    if (!res.IsError)  // 그룹버튼 저장 이벤트
                    {
                        List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                        

                        if (errorMessages.Count == 0)
                        {
                            gridM10.MainGrid.MainView.PostEditor();
                            gridM10.MainGrid.MainView.UpdateCurrentRow();

                            ShowMsgBox("처리 되었습니다.");
                            DataLoad(null);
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
        }
        //void gridExEmpNo_EditValueChanged(object sender, EventArgs e)
        //{
        //    gridM10.PostEditor();
        //    object value = ((ButtonEdit)sender).EditValue;
        //    if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
        //    {
        //        gridM10.SetValue(gridM10.FocusedRowHandle, "IMP_DATA", null);
        //        gridM10.SetValue(gridM10.FocusedRowHandle, "IMP_DATA", null);
        //    }
        //}

        //void gridExEmpNo_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        gridExEmpNoFind();
        //    }
        //}

        //void gridExEmpNo_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        //{
        //    if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
        //    {
        //        gridExEmpNoFind();
        //    }
        //}

        //void gridExEmpNoFind()
        //{
        //    try
        //    {
        //        gridM10.MainGrid.MainView.PostEditor();
        //        int rowHandle = gridM10.FocusedRowHandle;

        //        object data = null;

        //        data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400m, new List<object> { GlobalVar.CorpCd });


        //    }
        //    catch (Exception ex)
        //    {

        //        ShowErrBox(ex);
        //    }
        //}


        #region // 개선조치 코드 //
        void gridExItem_EditValueChanged(object sender, EventArgs e)
        {
            gridM10.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM10.SetValue(gridM10.FocusedRowHandle, "IMP_DATA", null);
            }
        }
       
        void gridExItem_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
              
                    gridExItemNmFind();
              
              
            }
        }
        void gridExItemNmFind()
        {
            try
            {
                gridM10.MainView.PostEditor();
                int rowHandle = gridM10.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetCd4000m, new List<object> { "QC1310", GlobalVar.CorpCd });

                if (data != null)
                {

                    if (data.GetType() == typeof(DataParam))
                    {
                        gridM10.SetValue(rowHandle, "IMP_DATA", ((DataParam)data).GetValue("NM"));
               

                        gridM10.MainView.UpdateCurrentRow();

             
                    }
                  
                    
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                string strCHEK_NO = gridM10.GetValue(gridM10.FocusedRowHandle, "CHEK_NO").GetNullToEmpty();
                string strAPP_YN = gridM10.GetValue(gridM10.FocusedRowHandle, "APP_YN").GetNullToEmpty();


                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "D10");
                data.Add("CHEK_NO", strCHEK_NO);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                if(strAPP_YN == "Y")
                {
                    ShowMsgBox("승인된 점검표입니다.");
                    return;
                }

                sendValue.USP_QC510110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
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
    

    #region 점검표 버튼 이벤트
    private void btnInp_Click(object sender, EventArgs e)
        {
            DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                                                .DataTableColumnInputData("R_CRUD", "P10");

            new QC510110P10(new DataParam(), dtParams);
        }
        #endregion
    }

    

}