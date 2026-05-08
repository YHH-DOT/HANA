#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM2105500L10
// Description  : 작업이미지등록
// Create By    : 2018.08.21 안경은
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
using DevExpress.XtraBars;
using System.IO;

namespace GMINMES.View.PM
{
    public partial class PM210550L10 : BaseForm
    {
		private int mFocusedRow = -1;
        byte[] array;
        #region Constructor
        public PM210550L10()
        {
            InitializeComponent();

            //생산지시리스트 그리드 이벤트
            gridM10.SelectionChanged += GridM10_SelectionChanged;
            //이미지리스트 그리드 이벤트
            grid11.MainGrid.SelectionChanged += MainGrid_SelectionChanged;
            //다운로드 이벤트
            btnQdcDown.Click += BtnQdcDown_Click;
        }
        #endregion

        #region // 생산지시리스트 그리드 이벤트 // 
        private void GridM10_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;
            TileGroup g = new TileGroup();
            tcImgDatList.Groups.Clear();

            //TXTBOX에 값 대입
            txtPdirNo.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO");
            txtPdirSq.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ");

            try
            {
                req = new DataRequest();
                //저장된 이미지 리스트 불러오기
                DataTable dtParams = new DataTable().RowAdd().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PDIR_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO"))
                    .DataTableColumnInputData("V_PDIR_SQ", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ"));

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210550L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    //Grid11에 데이터 바인딩
                    grid11.DataSource = res.GetData(1).GetDataTableColumnConvert("WORK_DT", typeof(DateTime));
                    grid11.BestFitColumns();

                    if (res.GetData(1).Rows.Count > 0)
                    {
                        //전역변수에 파일 데이터 할당
                        DataRow dr = res.GetData(1).Rows[0];
                        array = Convert.FromBase64String(dr["IMG_BIN"].GetNullToEmpty());
                    }
                    //이미지 데이터 불러오기
                    DataTable dtImage = res.GetData(1).GetDataTableColumnConvert("WORK_DT", typeof(DateTime));
                    dtImage.Columns.Add("IMG_DAT", typeof(Image));

                    foreach (DataRow row in dtImage.Rows)
                    {
                        row["IMG_DAT"] = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty());
                        TileItem item = new TileItem() { BackgroundImage = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty()), BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                    }
                    grid11.DataSource = dtImage;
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
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion

        #region // 이미지리스트 그리드 이벤트 // 
        private void MainGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //이미 불러와진 데이터를 TileItem Layout에 바인딩
            tcImgDatList.Groups.Clear();
            TileGroup g = new TileGroup();
            Image image = (grid11.MainGrid.GetValue(grid11.MainGrid.FocusedRowHandle, "IMG_DAT") as Image);
            TileItem item = new TileItem() { BackgroundImage = image, BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
            g.Items.Add(item);
            tcImgDatList.Groups.Add(g);
        }
        #endregion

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
                //지시구분
                lupPdirCls.SetDefault();
                lupPdirCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1020", GlobalVar.CorpCd);
                //제품구분
                lupItemmCls.SetDefault();
                lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                //공정코드
                lupProcCd.SetDefault();
                lupProcCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);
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
                chkComYn.EditValue = "";
                datPdirDt.EditFrValue = DateTime.Now.AddDays(-7);
                datPdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                chkComYn.EditValue = "";
                txtPdirNo.SetEnable(false);
                txtPdirSq.SetEnable(false);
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
                gridM10.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("PDIR_CLS_NM", "지시구분명");
                gridM10.AddColumn("PDIR_DT", "지시일자", HorzAlignment.Center);
                gridM10.AddColumn("ITEM_CD", "제품코드");
                gridM10.AddColumn("ITEM_NM", "제품코드명");
                gridM10.AddColumn("ITEM_RV", "제품리비전",false);
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("TEAM_CLS_NM", "관리팀명");
                gridM10.AddColumn("ITEMM_CLS_NM", "제품구분명", HorzAlignment.Center);
                gridM10.AddColumn("PD_STDT", "생산시작일자", HorzAlignment.Center);
                gridM10.AddColumn("PD_ENDT", "생산종료일자", HorzAlignment.Center);
                gridM10.AddColumn("ROUTE_CD", "라우팅코드명", HorzAlignment.Center);
                gridM10.AddColumn("PROC_NM", "지시공정명");
                gridM10.AddColumn("WORK_CLS", "자작구분", false); 
                gridM10.AddColumn("JWRK_QTY", "가용수량", HorzAlignment.Far, FormatType.Numeric, "N0");
                gridM10.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("S_PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("S_GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("S_BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("REMK", "비고");
                gridM10.AddColumn("LPR_NM", "최종공정", HorzAlignment.Center);
                gridM10.AddColumn("COM_NM", "완료", HorzAlignment.Center);
                gridM10.AddColumn("SOUR_CLS_NM", "근거구분");
                gridM10.AddColumn("CPLAN_NO", "출하계획번호", HorzAlignment.Center);
                gridM10.AddColumn("PLAN_NO", "생산계획번호", HorzAlignment.Center);

                gridM10.SetWidth("PDIR_QTY", 80);
                gridM10.SetWidth("S_PRO_QTY", 80);
                gridM10.SetWidth("S_GOD_QTY", 80);
                gridM10.SetWidth("S_BAD_QTY", 80);
                gridM10.SetWidth("REMK", 160);

                gridM10.BestFitColumns();

                gridM10.Columns["PDIR_NO"].Fixed = FixedStyle.Left;
                gridM10.Columns["PDIR_SQ"].Fixed = FixedStyle.Left;

                //이미지등록 리스트 영역
                grid11.MainGrid.AddColumn("PDIR_NO", "지시번호", false);
                grid11.MainGrid.AddColumn("PDIR_SQ", "순번", false);
                grid11.MainGrid.AddColumn("IMAG_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                grid11.MainGrid.AddColumn("WORK_DT", "작업일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                grid11.MainGrid.AddColumn("WORK_EMP_NO", "등록자코드", HorzAlignment.Center);
                grid11.MainGrid.AddColumn("WORK_EMP_NM", "등록자", HorzAlignment.Center);
                grid11.MainGrid.AddColumn("IMG_DAT", "이미지");
                grid11.MainGrid.AddColumn("FILE_NM", "파일명");
                grid11.MainGrid.AddColumn("REMK", "비고");

                grid11.MainGrid.SetWidth("REMK", 150);

                grid11.MainGrid.SetRepositoryItemImage("IMG_DAT");

                //추가버튼 클릭시 이벤트
                grid11.ActAddClicked += (object sender, ItemClickEventArgs e) =>
                {
                    //Validation
                    if (txtPdirNo.EditValue.GetNullToEmpty() == "" && txtPdirSq.EditValue.GetNullToEmpty() == "")
                    {
                        ShowMsgBox("먼저 작업지시를 선택해주세요.");
                        return;
                    }

                    //Data 자동입력을 위해 EditAble
                    grid11.MainGrid.SetEditable(new List<string>
                    {
                        "PDIR_NO", "PDIR_SQ"
                    });
                    grid11.MainGrid.AddNewRowEx();
                    grid11.MainGrid.SetValue(grid11.MainGrid.MainView.FocusedRowHandle, "PDIR_NO", txtPdirNo.EditValue.GetNullToEmpty());
                    grid11.MainGrid.SetValue(grid11.MainGrid.MainView.FocusedRowHandle, "PDIR_SQ", txtPdirSq.EditValue.GetNullToEmpty());
                    grid11.MainGrid.SetValue(grid11.MainGrid.MainView.FocusedRowHandle, "WORK_DT", DateTime.Now.ToString("yyyy-MM-dd"));
                    grid11.MainGrid.SetValue(grid11.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NO", GlobalVar.EmpNo);
                    grid11.MainGrid.SetValue(grid11.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NM", GlobalVar.EmpNm);
                    grid11.MainGrid.BestFitColumns();

                    //자동입력 후 Enable
                    grid11.MainGrid.SetEditable(false, "PDIR_NO");
                    grid11.MainGrid.SetEditable(false, "PDIR_SQ");
                };

                //삭제시 이벤트
                grid11.ActDeleteClicked += (object sender, ItemClickEventArgs e) =>
                {
                    if (grid11.MainGrid.FocusedRowHandle < 0)
                        return;

                    grid11.MainGrid.MainView.DeleteRow(grid11.MainGrid.FocusedRowHandle);
                    tcImgDatList.Groups.Clear();
                    TileGroup g = new TileGroup();
                    Image image = (grid11.MainGrid.GetValue(grid11.MainGrid.FocusedRowHandle, "IMG_DAT") as Image);
                    TileItem item = new TileItem() { BackgroundImage = image, BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                    g.Items.Add(item);
                    tcImgDatList.Groups.Add(g);
                    grid11.MainGrid.PostEditor();
                };

                //Validation Require
                grid11.MainGrid.MainView.Columns["WORK_EMP_NO"].Tag = ValiType.Require;
                grid11.MainGrid.MainView.Columns["IMG_DAT"].Tag = ValiType.Require;

                //이미지파일 첨부버튼 클릭시
                (grid11.MainGrid.MainView.Columns["IMG_DAT"].ColumnEdit as RepositoryItemImageEdit).ButtonClick += (object sender, ButtonPressedEventArgs e) =>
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
                                grid11.MainGrid.SetValue(grid11.MainGrid.FocusedRowHandle, "IMG_DAT", Bitmap.FromFile(ofd.FileName));

                                tcImgDatList.Groups.Clear();
                                TileGroup g = new TileGroup();
                                Image image = (grid11.MainGrid.GetValue(grid11.MainGrid.FocusedRowHandle, "IMG_DAT") as Image);
                                TileItem item = new TileItem() { BackgroundImage = image, BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                                g.Items.Add(item);
                                tcImgDatList.Groups.Add(g);

                                grid11.MainGrid.SetValue(grid11.MainGrid.FocusedRowHandle, "FILE_NM", Path.GetFileName(ofd.FileName));
                                grid11.BestFitColumns();
                            }

                        }
                        catch (Exception ex)
                        {
                            MsgBox.ErrorShow(ex);
                        }
                    }
                };

                grid11.MainGrid.SetEditable(new List<string>
                {
                    "WORK_DT", "WORK_EMP_NO", "IMG_DAT", "REMK"
                });



                //등록자명, 등록자코드
                grid11.MainGrid.SetRepositoryItem("WORK_EMP_NO", new RepositoryItemButtonEdit());
                grid11.MainGrid.Columns["WORK_EMP_NO"].ColumnEdit.KeyDown += gridM11Emp_KeyDown;
                grid11.MainGrid.Columns["WORK_EMP_NO"].ColumnEdit.EditValueChanged += gridM11Emp_EditValueChanged;
                ((RepositoryItemButtonEdit)grid11.MainGrid.Columns["WORK_EMP_NO"].ColumnEdit).ButtonClick += gridM11Emp_ButtonClick;

                grid11.MainGrid.SetRepositoryItemDateEdit("WORK_DT", "d");
                grid11.MainGrid.EmptyDataTableBinding();
                grid11.MainGrid.DataTable.Columns["IMG_DAT"].DataType = typeof(Image);
                grid11.MainGrid.BestFitColumns();

                grid11.SetToolbarVisible(true);
                grid11.ButtonAddVisible = true;
                grid11.ButtonAddEnabled = true;
                grid11.ButtonDeleteVisible = true;
                grid11.ButtonDeleteEnabled = true;
                grid11.ButtonLinkVisible = false;
                grid11.ButtonUnlinkVisible = false;
                grid11.ButtonExportVisible = false;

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
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210550L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM10.DataSource = res.GetData(0);
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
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
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }

        protected override void DataSave(object arg, SaveCallback callback)
        {
            grid11.MainGrid.MainView.PostEditor();
            grid11.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(grid11.MainGrid) == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtEmpMst = grid11.MainGrid.DataTable.GetStateAddToDataTable().GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("WORK_DT", typeof(DateTime)) }).SetParaRename().Copy();

                //Status Validation
                if (dtEmpMst.Rows.Count.GetNullToZero() == 0)
                {
                    ShowMsgBox("변경된 내용이 없습니다.");
                    return;
                }

                //Img데이터를 String으로 변환하기 위한 컬럼 추가
                if (!dtEmpMst.Columns.Contains("V_IMG_STR"))
                {
                    dtEmpMst.Columns.Add("V_IMG_STR");
                }

                //Img데이터 String으로 변환
                foreach (DataRow row in dtEmpMst.Rows)
                {
                    row["V_IMG_STR"] = FuncEx.ImageToString(row["V_IMG_DAT"] as Image);
                }

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210550L10_A20 = dtEmpMst.GetDataTableDateToStringConvert("yyyy-MM-dd");

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

                        //state상태를 초기화함(중복저장 방지)
                        grid11.MainGrid.DataTable.AcceptChanges();
                    }
                    else
                    {
                        ShowErrBox(res.GetErrorMessage());
                    }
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

        }
        #endregion

        #region // 등록자, 등록자코드 //
        void gridM11Emp_EditValueChanged(object sender, EventArgs e)
        {
            grid11.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                grid11.MainGrid.SetValue(grid11.MainGrid.FocusedRowHandle, "WORK_EMP_NO", null);
            }
        }
        void gridM11Emp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridM11EmpNmFind();
            }
        }
        void gridM11Emp_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridM11EmpNmFind();
            }
        }
        void gridM11EmpNmFind()
        {
            try
            {
                grid11.MainGrid.MainView.PostEditor();
                int rowHandle = grid11.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400m, new List<object> { GlobalVar.CorpCd, grid11.MainGrid.GetValue(grid11.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NO") });
                if (data != null)
                {
                    grid11.MainGrid.SetValue(rowHandle, "WORK_EMP_NO", ((DataParam)data).GetValue("ID"));
                    grid11.MainGrid.SetValue(rowHandle, "WORK_EMP_NM", ((DataParam)data).GetValue("NM"));
                    grid11.MainGrid.MainView.UpdateCurrentRow();
                    grid11.MainGrid.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion      

        #region // 이미지 다운로드 //
        private void BtnQdcDown_Click(object sender, EventArgs e)
        {
            string ImgDat = grid11.MainGrid.GetValue(grid11.MainGrid.FocusedRowHandle, "FILE_NM").GetNullToEmpty();
            Image image = (grid11.MainGrid.GetValue(grid11.MainGrid.FocusedRowHandle, "IMG_DAT") as Image);
            if (ImgDat != "" && image != null)
            {
                //Save Dialog
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                //다운로드 Filter
                saveFileDialog1.Filter = "All files (*.*)|*.*";
                saveFileDialog1.FileName = ImgDat;
                //다운로드 위치 복구
                saveFileDialog1.RestoreDirectory = true;

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    using (var ms = new MemoryStream())
                    {
                        image.Save(ms, image.RawFormat);
                        array = ms.ToArray();
                    }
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
        #endregion
    }
}