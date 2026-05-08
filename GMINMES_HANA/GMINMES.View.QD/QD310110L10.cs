#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QD310110L10
// Description  : 문서등록 파일관리
// Create By    : 2020.11.25 PMJ
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using System.Data;
using DevExpress.XtraGrid.Columns;
using GMINMES.Models;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using DevExpress.XtraEditors.Repository;
using System.Windows.Forms;
using System.IO;

namespace GMINMES.View.QD
{
    public partial class QD310110L10 : BaseForm
    {
		private int mFocusedRow = -1;
        //private Dictionary<string, byte[]> dicFileData = new Dictionary<string, byte[]>();

        #region Constructor
        public QD310110L10()
        {
            InitializeComponent();

            // 페이징
            gridList.PagingChanged += GridList_PagingChanged;


            //제품분류 동적콤보
            lupFileCls.EditValueChanged += (object sender, EventArgs e) =>
            {
                lupDtlCls.DataSource = null;

                if (lupFileCls.EditValue.GetNullToEmpty() == "")
                {
                    //if (lupDtlCls.Tag != null)
                    //{
                    //    lupDtlCls.DataSource = lupDtlCls.Tag;
                    //}
                }
                else
                {
                    //DataTable dt = lupFileCls.Tag as DataTable;

                    //if (dt != null)
                    //{
                    //    var rowFilter = dt.AsEnumerable()
                    //        .Where(row => row["CD_V1"].GetNullToEmpty() == lupFileCls.EditValue.GetNullToEmpty());
                    //    if (rowFilter.Any())
                    //    {
                    //        lupDtlCls.DataSource = rowFilter.CopyToDataTable();

                    lupDtlCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, lupFileCls.EditValue.ToString(), GlobalVar.CorpCd);

                    //lupDtlCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QD1020", GlobalVar.CorpCd);
                    //}
                    //}

                }
                lupDtlCls.EditValue = "";
            };
        }

        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
		{
            if (this.MainParent != null && (this.MainParent.Contains("QD310110L10") || this.MainParent.Contains("QD310110L10")))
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
            else
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Save = true,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Cancel = false,
                    Delete = false,
                    Confirm = false,
                    New = false,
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
                //문서종류
                lupFileCls.SetDefault();
                lupFileCls.SetNullText("All");
                lupFileCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv5, "QD1000", GlobalVar.CorpCd);
                /*
                //문서형식
                lupQdcTyp.SetDefault();
                lupQdcTyp.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QD1010", GlobalVar.CorpCd);
                */

                lupDtlCls.SetDefault();
                lupDtlCls.SetNullText("All");
                //lupDtlCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QD1010", GlobalVar.CorpCd);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {
            SetFieldNames();

            datWrtDt.EditFrValue = DateTime.Now.AddMonths(-1);
            datWrtDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
        }
		
		protected override void InitGrid()
        {
			try
			{
				gridList.Init();
                gridList.ShowPaging = true;
                gridList.SetPageSize(10);

                gridList.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridList.AddColumn("CORP_CD", "회사코드", HorzAlignment.Center);
                gridList.AddColumn("FILE_NO", "파일번호", HorzAlignment.Center);
                gridList.AddColumn("FILE_CLS", "파일구분", HorzAlignment.Center);
                gridList.AddColumn("FILE_CLS_NM", "파일구분", HorzAlignment.Center);
                gridList.AddColumn("DTL_CLS", "상세구분", false);
                gridList.AddColumn("DTL_CLS_NM", "상세구분", HorzAlignment.Center);
                gridList.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
                gridList.AddColumn("VEND_NO", "거래처코드", HorzAlignment.Center);
                gridList.AddColumn("EMP_NO", "사원코드", HorzAlignment.Center);
                gridList.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                gridList.AddColumn("ITEM_RV", "제품리비전", HorzAlignment.Center);
                gridList.AddColumn("FILE_NM", "파일명");
				gridList.AddColumn("FILE_DAT", "파일데이터", false);
                gridList.AddColumn("WRT_DT", "작성일자",HorzAlignment.Far);
                gridList.AddColumn("WRT_EMP_NO", "작성자", HorzAlignment.Center);
                gridList.AddColumn("WRT_ENP_NM", "작성자", HorzAlignment.Center);
                gridList.AddColumn("CNF_DT", "승인일자", HorzAlignment.Center);
                gridList.AddColumn("CNF_EMP_NO", "승인자", HorzAlignment.Center);
                gridList.AddColumn("CNF_EMP_NM", "승인자", HorzAlignment.Center);
                gridList.AddColumn("APP_YN", "승인처리");
                gridList.AddColumn("APP_YN_NM", "승인여부");
                gridList.AddColumn("EFF_STDT", "유효시작일", HorzAlignment.Center);
                gridList.AddColumn("EFF_ENDT", "유효종료일", HorzAlignment.Center);
                gridList.AddColumn("REMK", "비고");
                gridList.AddColumn("BUTTON_DOWNLOAD", "다운로드", HorzAlignment.Center);

                gridList.SetVisible(false
               , "CORP_CD", "FILE_CLS", "EQUI_CD", "VEND_NO", "EMP_NO", "ITEM_CD", "ITEM_RV", "WRT_EMP_NO", "CNF_EMP_NO", "APP_YN_NM");

                gridList.SetEditable(new List<string>
                {
                    "APP_YN","BUTTON_DOWNLOAD"
                });

                DataParam param = new DataParam();
                param.Add("Y", "승인");
                param.Add("N", "미승인");

                gridList.SetRepositoryItemRadioGroup("APP_YN", param);

                gridList.SetRepositoryItemButtonEdit("BUTTON_DOWNLOAD", true, "파일 다운로드");
                ((RepositoryItemButtonEdit)gridList.Columns["BUTTON_DOWNLOAD"].ColumnEdit).ButtonClick += (sender, args) =>
                {
                    SaveFileDialog saveFileDialog1 = new SaveFileDialog();

                    //필터는 전체
                    saveFileDialog1.Filter = "All files (*.*)|*.*";
                    saveFileDialog1.FilterIndex = 2;
                    //파일할당
                    saveFileDialog1.FileName = gridList.GetValue(gridList.FocusedRowHandle, "FILE_NM").GetNullToEmpty();
                    //위치복구
                    saveFileDialog1.RestoreDirectory = true;

                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        //var pdfBinaryBuffer = dicFileData[gridList.GetValue(gridList.FocusedRowHandle, "FILE_NO").GetNullToEmpty()];
                        var pdfBinaryBuffer = Convert.FromBase64String(gridList.GetValue(gridList.FocusedRowHandle, "FILE_DAT").GetNullToEmpty());

                        //파일로 만들기
                        var file = File.Create(saveFileDialog1.FileName.ToString(), pdfBinaryBuffer.Length);
                        file.Write(pdfBinaryBuffer, 0, pdfBinaryBuffer.Length);
                        file.Close();

                        ShowMsgBox("다운로드가 완료되었습니다.");
                    }
                };

                gridList.SetRepositoryItemCheckEdit("CHK");
                gridList.SetEditable("CHK");

                gridList.Columns["CHK"].Fixed = FixedStyle.Left;

                chkAppYn.EditValue = "";

                gridList.BestFitColumns();
                gridList.EmptyDataTableBinding();
            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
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
                                        //.DataTableColumnInputData("R_CRUD", "R20")
                                        .DataTableColumnInputData("V_APP_YN", chkAppYn.EditValue.GetNullToEmpty())
                                        .DataTableColumnInputData("V_PAGE_NO", gridList.PageNo)
                                        .DataTableColumnInputData("V_PAGE_SIZE", gridList.PageSize);


                if (lupFileCls.EditValue == null)
                {
                    dtParams.DataTableColumnInputData("R_CRUD", "R20");
                }
                else
                {
                    dtParams.DataTableColumnInputData("R_CRUD", "R10");
                }


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD310110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);

                    //this.dicFileData.Clear();

                    //if (gridList.DataTable.Rows.Count > 0)
                    //{
                    //    foreach (DataRow row in gridList.DataTable.Rows)
                    //    {
                    //        this.dicFileData.Add(row["FILE_NO"].GetNullToEmpty(), Convert.FromBase64String(row["FILE_DAT"].GetNullToEmpty()));
                    //    }
                    //}

                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridList.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridList.SetPaging();
                    gridList.BestFitColumns();
                    SetRecords(gridList.TotalRecords, gridList.CurrentRecords);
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


        protected override void DataSave(object arg, SaveCallback callback)
        {
            //Grid Validation 적용을 위한 구문=
            gridList.MainGrid.MainView.PostEditor();
            gridList.MainGrid.MainView.UpdateCurrentRow();

            try
            {
                //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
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
                        DataTable gridM10SaveClone = gridM10Save.Clone();
                        gridM10SaveClone.Rows.Add(row.ItemArray);

                        list.Add(new SendDataV2("USP_QD310110L10_R10", gridM10SaveClone.Copy()
                                                                      .DataTableColumnInputData("R_CRUD", "U10").SetParaRename() //SP로 전송 시 형식에 맞추어 파라미터명 변경 함수
                        ));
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
            catch (Exception ex)
            {

                ShowErrBox(ex.ToString());
            }

           
        }

        #region 이벤트 처리
        private void GridList_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion
    }
}