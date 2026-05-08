#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QC110110L20
// Description  : 관리문서점검조회 (선택형점검표)
// Create By    : 2020.12.10 PMJ
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using DevExpress.Utils;
using DevExpress.XtraGrid.Columns;

using GMINMES.Models;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Util.Handler;
using GMINMES.Win.Utils;
using System.Data;
using System.Linq;
using DevExpress.XtraEditors.Repository;
using System.Windows.Forms;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors;
using System.Dynamic;
using GMINMES.View.GridControls;
using GMINMES.Win.Reports;
using GMINMES.View.Handler;
using DevExpress.Images;

namespace GMINMES.View.QC
{
    public partial class QC110110L20 : BaseForm
    {
        private int mFocusedRow = -1;

        #region Constructor
        public QC110110L20()
        {
            InitializeComponent();
            gridM10.RowClick += gridM10_RowClick;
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

        protected override void InitCombo()
        {
            try
            {
                //점검분류
                lupChekCls.SetDefault();

                lupChekCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv4, "QC1000", GlobalVar.CorpCd, "2");
                if (lupChekCls.RowCount > 0) lupChekCls.SelectedIndex = 0;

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

                datChekDt.EditFrValue = DateTime.Now.AddDays(-7);
                datChekDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                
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
                // 점검표 마스터 그리드 영역
                gridM10.Init();

                gridM10.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridM10.AddColumn("CHEK_NO", "점검번호", HorzAlignment.Center);
                gridM10.AddColumn("CHEK_DT", "점검일자", HorzAlignment.Center);
                gridM10.AddColumn("CHEK_CLS", "점검구분",false);
                gridM10.AddColumn("CHEK_CLS_NM", "점검구분명");
                gridM10.AddColumn("CHEK_EMP_NO", "점검자",false);
                gridM10.AddColumn("CHEK_EMP_NM", "점검자");
                gridM10.AddColumn("CNF_DT", "승인일자");
                gridM10.AddColumn("CNF_EMP_NO", "승인자",false);
                gridM10.AddColumn("CNF_EMP_NM", "승인자");
                gridM10.AddColumn("ACT_DT", "조치일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                gridM10.AddColumn("ACT_EMP_NO", "조치자",false);
                gridM10.AddColumn("ACT_EMP_NM", "조치자");
                gridM10.AddColumn("APP_YN", "승인여부");
                gridM10.AddColumn("BUTTON", "점검표");


                gridM10.Columns["CHK"].Fixed = FixedStyle.Left;
                gridM10.Columns["CHEK_NO"].Fixed = FixedStyle.Left;
                gridM10.Columns["CHEK_DT"].Fixed = FixedStyle.Left;
                gridM10.Columns["CHEK_CLS_NM"].Fixed = FixedStyle.Left;

                DataParam param1 = new DataParam();
                param1.Add("Y", "승인");
                param1.Add("N", "미승인");

                gridM10.SetEditable(new List<string>
                {
                    "APP_YN","ACT_DT","ACT_EMP_NM","CHK","BUTTON"
                });

                gridM10.SetRepositoryItemRadioGroup("APP_YN", param1);
                gridM10.SetRepositoryItemButtonEdit("BUTTON", true, "점검표 조회", DevExpress.Images.ImageResourceCache.Default.GetImage("images/business%20objects/boreport_16x16.png"));
                gridM10.SetRepositoryItemDateEdit("ACT_DT", "d");
                gridM10.SetRepositoryItemCheckEdit("CHK");

                gridM10.Columns["CHK"].Fixed = FixedStyle.Left;

                //그리드에 계획담당자 버튼 이벤트
                gridM10.SetRepositoryItem("ACT_EMP_NM", new RepositoryItemButtonEdit());
                gridM10.Columns["ACT_EMP_NM"].ColumnEdit.KeyDown += gridExEmpNo_KeyDown;
                gridM10.Columns["ACT_EMP_NM"].ColumnEdit.EditValueChanged += gridExEmpNo_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM10.Columns["ACT_EMP_NM"].ColumnEdit).ButtonClick += gridExEmpNo_ButtonClick;

                //점검표레포트
                ((RepositoryItemButtonEdit)gridM10.Columns["BUTTON"].ColumnEdit).ButtonClick += QC110110L10_ButtonClick;

                chkAppYn.EditValue = "";

                gridM10.EmptyDataTableBinding();
                gridM10.BestFitColumns();


                //점검표 디테일 그리드 영역
                gridM11.Init();
                gridM11.AddColumn("CHEK_NO", "점검번호", HorzAlignment.Center);
                gridM11.AddColumn("CHEK_DT", "점검일자");

                gridM11.AddColumn("MON", "월", false);
                gridM11.AddColumn("WORK_WK", "주차", false);
                gridM11.AddColumn("DAS", "일", false);
                gridM11.AddColumn("WEEK_NM", "요일", false);
                
                gridM11.AddColumn("CHEK_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM11.AddColumn("CHEK_ITEM_NM2", "주기");
                gridM11.AddColumn("CHEK_ITEM_CD", "점검항목코드", false);
                gridM11.AddColumn("CHEK_ITEM_NM", "점검항목코드명");
                gridM11.AddColumn("CHEK_ITEM_NM1", "내용");
                gridM11.AddColumn("CHEK_METH", "점검방법");
                gridM11.AddColumn("CSEE_CLS", "점검구분");
                //gridM11.AddColumn("CSEE_CLS_NM", "점검구분명");
                gridM11.AddColumn("TEMP_DATA", "온도", false);
                gridM11.AddColumn("TIME_DATA", "시간", false);
                gridM11.AddColumn("DEV_DATA", "특이사항");
                gridM11.AddColumn("IMP_DATA", "개선조치사항");
                //gridM11.AddColumn("CSEE_SYM", "체크", HorzAlignment.Center);

                DataParam param2 = new DataParam();
                param2.Add("10", "O");
                param2.Add("20", "X");
                param2.Add("90", "미검사");

                gridM11.SetEditable(new List<string>
                {
                    "DEV_DATA","IMP_DATA" ,"CSEE_CLS","TEMP_DATA","TIME_DATA"
                });

                gridM11.SetMerge(new List<string>
                {
                    "CHEK_DT", "CHEK_NO", "MON", "DAS","WORK_WK","WEEK_NM" , "CHEK_ITEM_NM"
                });

                gridM11.SetRepositoryItemRadioGroup("CSEE_CLS", param2);
                gridM11.SetCellMerge("CHEK_ITEM_NM2", 0);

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
                    var selectedChekNo = gridM10.GetValue(e.RowHandle,"CHEK_NO");

                    List<SendDataV2> list = new List<SendDataV2>();
                    list.Add(new SendDataV2("USP_QC110110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                        .DataTableColumnInputData("R_CRUD", "R20")
                        .DataTableColumnInputData("V_CHEK_NO",selectedChekNo)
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

        #region 조치담당자 이벤트
        private void gridExEmpNo_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExEmpNoFind();
            }
        }

        private void gridExEmpNo_EditValueChanged(object sender, EventArgs e)
        {
            gridM10.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM10.SetValue(gridM10.FocusedRowHandle, "ACT_EMP_NM", null);
                gridM10.SetValue(gridM10.FocusedRowHandle, "ACT_EMP_NO", null);
            }
        }

        private void gridExEmpNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExEmpNoFind();
            }
        }

        private void gridExEmpNoFind()
        {
            try
            {
                gridM10.MainGrid.MainView.PostEditor();
                int rowHandle = gridM10.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridM10.SetValue(rowHandle, "ACT_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    gridM10.SetValue(rowHandle, "ACT_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));

                    gridM10.MainView.UpdateCurrentRow();
                    gridM10.BestFitColumns();
                    gridM10.Focus();
                    gridM10.SetFocus(rowHandle, "ACT_EMP_NM");

                }
            }
            catch (Exception ex)
            {

                ShowErrBox(ex);
            }
        }
        #endregion

        #region 레포트 버튼 클릭 이벤트
        private void QC110110L10_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            var chek_no = gridM10.GetValue(gridM10.FocusedRowHandle, "CHEK_NO").GetNullToEmpty();
            var chek_cls = gridM10.GetValue(gridM10.FocusedRowHandle, "CHEK_CLS").GetNullToEmpty();

            //DataParam param1 = new DataParam();
            //param1.Add("CHEK_NO", chek_no);

            switch (chek_cls)
            {
                //case "10":
                //    new QC110110P10(new DataParam { { "CHEK_NO", chek_no } });
                //    break;
                //case "20":
                //    new QC110110P20(new DataParam { { "CHEK_NO", chek_no } });
                //    break;
                //case "30":
                //    new QC110110P30(new DataParam { { "CHEK_NO", chek_no } });
                //    break;
                case "40":
                    new QC110110P40(new DataParam { { "CHEK_NO", chek_no } });
                    break;
                default:
                    break;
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
               var lupChekCls2 =  lupChekCls.EditValue.GetNullToEmpty();

                if(lupChekCls2 == "20")
                {
                    gridM11.SetVisible(true, "TEMP_DATA");
                    gridM11.SetVisible(true, "TIME_DATA");
                }
                else
                {
                    gridM11.SetVisible(false, "TEMP_DATA");
                    gridM11.SetVisible(false, "TIME_DATA");
                }

                if (lupChekCls2 == "40")
                {
                    gridM11.SetVisible(false, "CHEK_ITEM_NM1");
                    gridM11.SetVisible(false, "CHEK_ITEM_NM1");
                }
                else
                {
                    gridM11.SetVisible(true, "CHEK_ITEM_NM1");
                    gridM11.SetVisible(true, "CHEK_ITEM_NM1");
                }

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_QC110110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_APP_YN", chkAppYn.EditValue.GetNullToEmpty())
                    ));

                ReturnData rtn = ProcCall(list);
                //ReturnData rtn = ProcCallAndBind(gridM10, list);

                if (rtn.success)
                {
                    gridM10.DataSource = rtn.data.GetData(0).GetDataTableColumnConvert("CHEK_DT", typeof(DateTime));
                    gridM10.BestFitColumns();
                    gridM10.DataTable.AcceptChanges();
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

        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            gridM11.MainGrid.MainView.PostEditor();
            gridM11.MainGrid.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            DataTable gridM11Save = gridM11.DataTable.GetStateAddToDataTable().SetParaRename();

            if (gridM11Save.Rows.Count > 0)
            {
                foreach (DataRow row in gridM11Save.Rows)
                {
                    row["R_CRUD"] = "U11";
                }

                try
                {
                    req = new DataRequest();

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_QC110110L10_R10 = gridM11Save;

                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)  // 그룹버튼 저장 이벤트
                    {
                        List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                        if (errorMessages.Count == 0)
                        {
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

            #region 상단 그리드 승인/미승인 처리
            var checkedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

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
                        DataTable gridM10SaveClone = gridM10Save.Clone();
                        gridM10SaveClone.Rows.Add(row.ItemArray);

                        list.Add(new SendDataV2("USP_QC110110L10_R10", gridM10SaveClone.Copy()
                                                                      .GetDataTableColumnConvert("CHEK_DT", typeof(string))
                                                                      .DataTableColumnInputData("R_CRUD", "U10").SetParaRename()
                        ));
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("승인 중 오류 발생",ex);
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
                ShowMsgBox("처리 되었습니다.");
                return;
            }
            #endregion  //하단 데이터 저장 끝
        }
        #endregion      //DATASAVE 메서드 끝
    }
}