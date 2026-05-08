#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310170L10
// Description  : 수불전표조회
// Create By    : 2017.11.08 안 경 은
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

using DevExpress.XtraBars;
using System.IO;


namespace GMINMES.View.PD
{
    public partial class PD310170L10 : BaseForm
    {
		private int mFocusedRow = -1;
        private byte[] array;

        #region Constructor
        public PD310170L10()
        {
            InitializeComponent();


            // 상세그리드 추가
            gridE11.ActAddClicked += gridE11_ActAddClicked;
            // 상세그리드 삭제
            gridE11.ActDeleteClicked += gridE11_ActDeleteClicked;

            //그리드 이벤트
            gridM10.RowClick += gridM10_RowClick;

            //이미지리스트 그리드 이벤트
            gridE11.MainGrid.SelectionChanged += GridE11_SelectionChanged;

            //다운로드 이벤트
            btnImgDown.Click += BtnImgDown_Click;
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

		#region InitControls
		protected override void InitControls()
        {
			try
			{
                SetFieldNames();
                //전표종류
                lueEiobTyp.SetDefault();
                lueEiobTyp.SetNullText("ALL");
                lueEiobTyp.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1120", GlobalVar.CorpCd);
                if (lueEiobTyp.RowCount > 0) lueEiobTyp.SelectedIndex = 0;

                //수불구분
                lueEiobCls.SetDefault();
                lueEiobCls.SetNullText("ALL");
                lueEiobCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1300", GlobalVar.CorpCd);
                if (lueEiobCls.RowCount > 0) lueEiobCls.SelectedIndex = 0;

                //품목구분
                lupItemmCls.SetDefault();
                lupItemmCls.SetNullText("ALL");
                lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                if (lupItemmCls.RowCount > 0) lupItemmCls.SelectedIndex = 0;

                //수불업체
                txtEiobVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, new List<object> { GlobalVar.CorpCd, txtEiobVendNo.CodeName });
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
            try
            {
                dteEiobDt.EditFrValue = DateTime.Now.AddDays(-7);
                dteEiobDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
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
                gridM10.Init();
                gridM10.AddColumn("CORP_CD", "회사코드", false);
                gridM10.AddColumn("EIOB_NO", "전표번호", HorzAlignment.Center);
                gridM10.AddColumn("EIOB_SQ", "순번", HorzAlignment.Center);
                gridM10.AddColumn("EIOB_DT", "수불일자", HorzAlignment.Center);
                gridM10.AddColumn("EIOB_CLS", "수불구분", false);
                gridM10.AddColumn("EIOB_CLS_NM", "수불구분", HorzAlignment.Center);
                gridM10.AddColumn("EIOB_TYP", "전표종류", false);
                gridM10.AddColumn("EIOB_TYP_NM", "전표명", HorzAlignment.Center);
                gridM10.AddColumn("EIOB_NM", "수불명칭");
                gridM10.AddColumn("ITEMM_CLS_NM", "품목구분");
                gridM10.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridM10.AddColumn("ITEM_NM", "품목명");
                gridM10.AddColumn("ITEM_RV", "품목리비전",false);
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("EIOB_VEND_NO", "수불업체코드", false);
                gridM10.AddColumn("EIOB_VEND_NM", "수불업체명");
                gridM10.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridM10.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridM10.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                gridM10.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("PDIR_NO", "생산지시번호", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("PSQ", "항번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("PORD_NO", "발주전표번호", HorzAlignment.Center);
                gridM10.AddColumn("PORD_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("CEIOB_NO", "원인전표번호", HorzAlignment.Center);
                gridM10.AddColumn("CEIOB_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("REMK", "비고");

                gridM10.SetWidth("EIOB_DT", 100);
                gridM10.SetWidth("EIOB_NM", 130);
                gridM10.SetWidth("QTY", 80);
                gridM10.SetWidth("UPR", 80);
                gridM10.SetWidth("AMT", 120);

                gridM10.Columns["EIOB_NO"].Fixed = FixedStyle.Left;
                gridM10.Columns["EIOB_SQ"].Fixed = FixedStyle.Left;
                gridM10.Columns["EIOB_DT"].Fixed = FixedStyle.Left;

                gridM10.ShowFooter = false;
                gridM10.EmptyDataTableBinding(true);
                gridM10.BestFitColumns();

                //이미지등록 리스트 영역
                gridE11.MainGrid.AddColumn("EPHO_NO", "사진번호", HorzAlignment.Center);
                gridE11.MainGrid.AddColumn("EPHO_CLS", "사진구분", false);
                gridE11.MainGrid.AddColumn("EPHO_CLS_NM", "사진구분명", false);
                gridE11.MainGrid.AddColumn("WORK_DT", "작업일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                gridE11.MainGrid.AddColumn("IMG_DAT", "이미지");
                gridE11.MainGrid.AddColumn("FILE_NM", "파일명");
                gridE11.MainGrid.AddColumn("PORD_NO", "발주번호", false);
                gridE11.MainGrid.AddColumn("PORD_SQ", "순번", false);
                gridE11.MainGrid.AddColumn("EDIR_NO", "출고지시번호", false);
                gridE11.MainGrid.AddColumn("EDIR_SQ", "순번", false);
                gridE11.MainGrid.AddColumn("EIOB_NO", "수불전표번호", false);
                gridE11.MainGrid.AddColumn("EIOB_SQ", "순번", false);
                gridE11.MainGrid.AddColumn("REMK", "비고");

                gridE11.MainGrid.SetWidth("IMG_DAT", 100);
                gridE11.MainGrid.SetWidth("REMK", 150);

                gridE11.MainGrid.SetRepositoryItemImage("IMG_DAT");
                //Validation Require
                gridE11.MainGrid.MainView.Columns["IMG_DAT"].Tag = ValiType.Require;

                //이미지파일 첨부버튼 클릭시
                (gridE11.MainGrid.MainView.Columns["IMG_DAT"].ColumnEdit as RepositoryItemImageEdit).ButtonClick += (object sender, ButtonPressedEventArgs e) =>
                {
                    if (e.Button.Index == 1)
                    {
                        try
                        {
                            string filter = "Image files (*.jpg, *.jpeg, *.jpe, *.jfif, *.png) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png";
                            OpenFileDialog ofd = new OpenFileDialog();
                            ofd.Filter = filter;
                            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                            {
                                gridE11.MainGrid.SetValue(gridE11.MainGrid.FocusedRowHandle, "IMG_DAT", Bitmap.FromFile(ofd.FileName));

                                tcImgDatList.Groups.Clear();
                                TileGroup g = new TileGroup();
                                Image image = (gridE11.MainGrid.GetValue(gridE11.MainGrid.FocusedRowHandle, "IMG_DAT") as Image);
                                TileItem item = new TileItem() { BackgroundImage = image, BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                                g.Items.Add(item);
                                tcImgDatList.Groups.Add(g);

                                gridE11.MainGrid.SetValue(gridE11.MainGrid.FocusedRowHandle, "FILE_NM", Path.GetFileName(ofd.FileName));
                                gridE11.BestFitColumns();
                            }
                        }
                        catch (Exception ex)
                        {
                            MsgBox.ErrorShow(ex);
                        }
                    }
                };

                gridE11.MainGrid.SetEditable(new List<string>
                {
                    "WORK_DT", "IMG_DAT", "REMK"
                });

                gridE11.MainGrid.SetRepositoryItemDateEdit("WORK_DT", "d");
                gridE11.MainGrid.EmptyDataTableBinding(true);
                gridE11.MainGrid.DataTable.Columns["IMG_DAT"].DataType = typeof(Image);
                gridE11.MainGrid.BestFitColumns();

                gridE11.SetToolbarVisible(true);
                gridE11.ButtonAddVisible = true;
                gridE11.ButtonAddEnabled = true;
                gridE11.ButtonDeleteVisible = true;
                gridE11.ButtonDeleteEnabled = true;
                gridE11.ButtonLinkVisible = false;
                gridE11.ButtonUnlinkVisible = false;
                gridE11.ButtonExportVisible = false;
            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        //---------------------------------------------------------------------
        // 로우 추가 삭제
        //---------------------------------------------------------------------

        #region // 로우 추가, 삭제  // 
        void gridE11_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (txtEiobNo.EditValue.GetNullToEmpty() == "" && txtEiobSq.EditValue.GetNullToEmpty() == "")
                {
                    ShowMsgBox("먼저 수불전표를 선택해주세요.");
                    return;
                }

                AddNewRow();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        void gridE11_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridE11.MainGrid.FocusedRowHandle < 0)
                return;
            try
            {
                gridE11.MainGrid.MainView.DeleteRow(gridE11.MainGrid.FocusedRowHandle);

                tcImgDatList.Groups.Clear();
                TileGroup g = new TileGroup();
                Image image = (gridE11.MainGrid.GetValue(gridE11.MainGrid.FocusedRowHandle, "IMG_DAT") as Image);
                TileItem item = new TileItem() { BackgroundImage = image, BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                g.Items.Add(item);
                tcImgDatList.Groups.Add(g);
                gridE11.MainGrid.PostEditor();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }

        }

        private void AddNewRow()
        {
            try
            {
                //gridE11.MainGrid.AddNewRow();
                gridE11.MainGrid.AddNewRowEx();
                gridE11.MainGrid.MainView.FocusedRowHandle = gridE11.MainGrid.MainView.RowCount - 1;
                gridE11.MainGrid.MainView.PostEditor();
                gridE11.MainGrid.MainView.UpdateCurrentRow();
                gridE11.MainGrid.SetValue(gridE11.MainGrid.MainView.FocusedRowHandle, "EPHO_CLS", "90");
                gridE11.MainGrid.SetValue(gridE11.MainGrid.MainView.FocusedRowHandle, "WORK_DT", DateTime.Now.ToString("yyyy-MM-dd"));
                gridE11.MainGrid.SetValue(gridE11.MainGrid.MainView.FocusedRowHandle, "EIOB_NO", txtEiobNo.EditValue.GetNullToEmpty());
                gridE11.MainGrid.SetValue(gridE11.MainGrid.MainView.FocusedRowHandle, "EIOB_SQ", txtEiobSq.EditValue.GetNullToEmpty());
                gridE11.MainGrid.MainView.Focus();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        #region ShowEdit
        protected override void ShowEdit(object data)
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

        //---------------------------------------------------------------------
        // 툴바버튼 핸들링
        //---------------------------------------------------------------------
        #region ActNew
        protected override void ActNew()
        {
            try
            {
                ShowEdit(null);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 영역
        //---------------------------------------------------------------------

        #region // 로우클릭 //
        void gridM10_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                DataLoadSub(e.RowHandle);
                /*
                ShowWait();
                TileGroup g = new TileGroup();
                tcImgDatList.Groups.Clear();
                txtEiobNo.EditValue = "";
                txtEiobSq.EditValue = "";

                try
                {
                    //TXTBOX에 값 대입
                    txtEiobNo.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "EIOB_NO");
                    txtEiobSq.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "EIOB_SQ");

                    List<SendDataV2> list = new List<SendDataV2>();
                    list.Add(new SendDataV2("USP_PD310170L10_A10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                        .DataTableColumnInputData("R_CRUD", "R10")
                        .DataTableColumnInputData("V_EIOB_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "EIOB_NO"))
                        .DataTableColumnInputData("V_EIOB_SQ", gridM10.GetValue(gridM10.FocusedRowHandle, "EIOB_SQ"))
                        ));
                    ReturnData rtn = ProcCallAndBind(gridE11.MainGrid, list);

                    if (rtn.success)
                    {
                        gridE11.BestFitColumns();

                        if (rtn.data.GetData(0).Rows.Count > 0)
                        {
                            //전역변수에 파일 데이터 할당
                            DataRow dr = rtn.data.GetData(0).Rows[0];
                            array = Convert.FromBase64String(dr["IMG_BIN"].GetNullToEmpty());
                        }
                        //이미지 데이터 불러오기
                        DataTable dtImage = rtn.data.GetData(0).GetDataTableColumnConvert("WORK_DT", typeof(DateTime));
                        dtImage.Columns.Add("IMG_DAT", typeof(Image));

                        foreach (DataRow row in dtImage.Rows)
                        {
                            row["IMG_DAT"] = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty());
                            TileItem item = new TileItem() { BackgroundImage = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty()), BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                        }
                        gridE11.DataSource = dtImage;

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
                */
            }
        }
        #endregion

        #region // 이미지리스트 그리드 이벤트 // 
        private void GridE11_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                //이미 불러와진 데이터를 TileItem Layout에 바인딩
                tcImgDatList.Groups.Clear();
                TileGroup g = new TileGroup();
                Image image = (gridE11.MainGrid.GetValue(gridE11.MainGrid.FocusedRowHandle, "IMG_DAT") as Image);
                TileItem item = new TileItem() { BackgroundImage = image, BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                g.Items.Add(item);
                tcImgDatList.Groups.Add(g);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 이미지 다운로드 //
        private void BtnImgDown_Click(object sender, EventArgs e)
        {
            try
            {
                string ImgDat = gridE11.MainGrid.GetValue(gridE11.MainGrid.FocusedRowHandle, "IMG_DAT").GetNullToEmpty();
                string FileNm = gridE11.MainGrid.GetValue(gridE11.MainGrid.FocusedRowHandle, "FILE_NM").GetNullToEmpty();
                if (ImgDat != "")
                {
                    //Save Dialog
                    SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                    //다운로드 Filter
                    saveFileDialog1.Filter = "All files (*.*)|*.*";
                    saveFileDialog1.FileName = FileNm;
                    //다운로드 위치 복구
                    saveFileDialog1.RestoreDirectory = true;

                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        //DataLoad시 전역변수에 저장되있는 Array가져오기
                        var pdfBinaryBuffer = array;
                        //File Data로 만듬
                        var file = File.Create(saveFileDialog1.FileName.ToString(), pdfBinaryBuffer.Length);
                        file.Write(pdfBinaryBuffer, 0, pdfBinaryBuffer.Length);
                        file.Close();
                    }
                }
                else
                {
                    ShowMsgBox("등록된 파일이 없습니다.");
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 데이터 읽기
        //---------------------------------------------------------------------
        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (DataValidate(lc) == false) return;
            ShowWait();
            try
            {
                // 초기화
                gridM10.Clear();
                gridE11.MainGrid.Clear();
                tcImgDatList.Groups.Clear();
                txtEiobNo.EditValue = "";
                txtEiobSq.EditValue = "";

                // 조회
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PD310170L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    ));
                ReturnData rtn = ProcCallAndBind(gridM10, list);
                if (rtn.success)
                {
                    gridM10.BestFitColumns();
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


        #region // 로우클릭 //
        private void DataLoadSub(int rowHandle)
        {
            ShowWait();
            TileGroup g = new TileGroup();
            tcImgDatList.Groups.Clear();
            txtEiobNo.EditValue = "";
            txtEiobSq.EditValue = "";

            try
            {
                //TXTBOX에 값 대입
                txtEiobNo.EditValue = gridM10.GetValue(rowHandle, "EIOB_NO");
                txtEiobSq.EditValue = gridM10.GetValue(rowHandle, "EIOB_SQ");

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PD310170L10_A10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_EIOB_NO", gridM10.GetValue(rowHandle, "EIOB_NO"))
                    .DataTableColumnInputData("V_EIOB_SQ", gridM10.GetValue(rowHandle, "EIOB_SQ"))
                    ));
                ReturnData rtn = ProcCallAndBind(gridE11.MainGrid, list);

                if (rtn.success)
                {
                    gridE11.BestFitColumns();

                    if (rtn.data.GetData(0).Rows.Count > 0)
                    {
                        //전역변수에 파일 데이터 할당
                        DataRow dr = rtn.data.GetData(0).Rows[0];
                        array = Convert.FromBase64String(dr["IMG_BIN"].GetNullToEmpty());
                    }
                    //이미지 데이터 불러오기
                    DataTable dtImage = rtn.data.GetData(0).GetDataTableColumnConvert("WORK_DT", typeof(DateTime));
                    dtImage.Columns.Add("IMG_DAT", typeof(Image));

                    foreach (DataRow row in dtImage.Rows)
                    {
                        row["IMG_DAT"] = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty());
                        TileItem item = new TileItem() { BackgroundImage = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty()), BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                    }
                    gridE11.DataSource = dtImage;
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

        //---------------------------------------------------------------------
        // 자료 저장
        //---------------------------------------------------------------------
        #region // 자료 저장
        protected override void DataSave(object arg, SaveCallback callback)
        {
            if (DataValidate(gridE11.MainGrid) == false) return;
            try
            {
                // 업데이트 반영
                gridE11.MainGrid.MainView.PostEditor();
                gridE11.MainGrid.MainView.UpdateCurrentRow();

                // 저장
                DataTable dtMst = gridE11.MainGrid.DataTable.GetStateAddToDataTable()
                    .GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("WORK_DT", typeof(DateTime)) }).SetParaRename().Copy()
                    .GetDataTableDateToStringConvert("yyyy-MM-dd");

                //Status Validation
                if (dtMst.Rows.Count.GetNullToZero() == 0)
                {
                    ShowMsgBox("변경된 내용이 없습니다.");
                    return;
                }

                //Img데이터를 String으로 변환하기 위한 컬럼 추가
                if (!dtMst.Columns.Contains("V_IMG_STR"))
                {
                    dtMst.Columns.Add("V_IMG_STR");
                }
                //Img데이터 String으로 변환
                foreach (DataRow row in dtMst.Rows)
                {
                    row["V_IMG_STR"] = FuncEx.ImageToString(row["V_IMG_DAT"] as Image);
                }

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PD310170L10_A10", dtMst));
                ReturnData rtn = ProcCall(list);
                if (rtn.success)
                {
                    DataLoadSub(0);
                    ShowMsgBox("저장했습니다.");
                    //state상태를 초기화함(중복저장 방지)
                    //gridE11.MainGrid.DataTable.AcceptChanges();
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion


    }
}