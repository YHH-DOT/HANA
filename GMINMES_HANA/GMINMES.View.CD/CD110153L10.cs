#region Header
//---------------------------------------------------------------------------
//
// Class Name   : EM210130L10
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
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraPrinting;
using System.Diagnostics;

namespace GMINMES.View.CD
{
    public partial class CD110153L10 : BaseForm
    {
		private int mFocusedRow = -1;
        DataTable dtData = new DataTable();

        #region Constructor
        public CD110153L10()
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
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = true,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                New = true,
                Export = true,
                Print = true,
                Preview = true
            });
        }

        protected override void InitCombo()
        {
            try
            {
                //조직형태
                lupOrgTyp.SetDefault();
                lupOrgTyp.SetNullText("선택");
                lupOrgTyp.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1040", GlobalVar.CorpCd);
                lupOrgTyp.DataSource = (lupOrgTyp.Tag as DataTable).Copy();
                if (lupOrgTyp.RowCount > 0) lupOrgTyp.SelectedIndex = 0;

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
                //datChekDt.SetMonthCalendar();
                //datChekDt.EditFrValue = DateTime.Now.ToString("yyyy-MM-dd");
                //datChekDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                //rdoQryCls.EditValue = "10";
                //조직형태
                lupOrgTyp.SetDefault();
                lupOrgTyp.SetNullText("선택");
                lupOrgTyp.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1040", GlobalVar.CorpCd);
                lupOrgTyp.DataSource = (lupOrgTyp.Tag as DataTable).Copy();
                if (lupOrgTyp.RowCount > 0) lupOrgTyp.SelectedIndex = 0;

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

                gridM10.AddColumn("ORG_NO", "조직코드", HorzAlignment.Center);
                gridM10.AddColumn("EFF_ENDT", "유효종료일", HorzAlignment.Center);
                gridM10.AddColumn("EFF_STDT", "유효시작일", HorzAlignment.Center);
                gridM10.AddColumn("ORG_NM", "조직명칭");
                gridM10.AddColumn("ORG_TYP", "조직형태", HorzAlignment.Center);
                gridM10.AddColumn("ORG_TYP_NM", "조직형태명");
                gridM10.AddColumn("MSECT_CD", "본부코드", HorzAlignment.Center);
                gridM10.AddColumn("MSECT_NM", "본부코드명");
                gridM10.AddColumn("ROLE_CD", "기본역할 (사용금지) ", HorzAlignment.Center);
                gridM10.AddColumn("UP_ORG_NO", "상위조직코드", HorzAlignment.Center);
                gridM10.AddColumn("LVL", "레벨", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("DSP_SEQ", "표시순서", HorzAlignment.Far, FormatType.Numeric, "n0");

                //gridM10.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
                //gridM10.AddColumn("EQUI_NM", "설비명칭");
                //gridM10.AddColumn("SET_EQUI_CD", "동일설비코드", false);
                //gridM10.AddColumn("SET_EQUI_NM", "동일설비코드");
                //gridM10.AddColumn("EQUI_CLS_NM", "설비분류", HorzAlignment.Center);
                //gridM10.AddColumn("EQUI_SIZE", "설비규격");
                //gridM10.AddColumn("EQUI_SUB_SIZE", "하위규격");
                //gridM10.AddColumn("EQUI_WHT", "실물크기");
                //gridM10.AddColumn("PROC_SEQ", "공정순서");
                //gridM10.AddColumn("EQUI_MD", "모델");
                //gridM10.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridM10.AddColumn("STAT_CLS_NM", "설비상태", HorzAlignment.Center);

                //gridM10.AddColumn("CTR_DEPT_NM", "관리부서");
                //gridM10.AddColumn("CTR_EMP_NM", "관리담당자", HorzAlignment.Center);
                //gridM10.AddColumn("SET_FACT_CLS_NM", "설치공장");
                //gridM10.AddColumn("SET_PROC_CLS_NM", "설치공정");
                //gridM10.AddColumn("ACQ_CLS_NM", "취득구분");
                //gridM10.AddColumn("ACQ_VEND", "취득업체");
                //gridM10.AddColumn("ACQ_DT", "취득일자", HorzAlignment.Center);
                //gridM10.AddColumn("AMT", "취득금액", HorzAlignment.Far, FormatType.Numeric, "n2");
                //gridM10.AddColumn("DCQ_DT", "폐기일자", HorzAlignment.Center);

                //gridM10.AddColumn("OWN_CLS_NM", "보유구분", HorzAlignment.Center);
                //gridM10.AddColumn("RNT_VEND_NM", "대여업체");
                //gridM10.AddColumn("CON_YY", "내용연수", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridM10.AddColumn("CON_QTY", "내용생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridM10.AddColumn("ACM_QTY", "누적생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridM10.AddColumn("OLD_EQUI_CD", "기존코드", HorzAlignment.Center);
                //gridM10.AddColumn("REMK", "비고");

                //gridM10.SetWidth("EQUI_CD", 150);
                //gridM10.SetWidth("EQUI_CLS_NM", 60);
                //gridM10.SetWidth("SET_EQUI_NM", 130);
                //gridM10.SetWidth("EQUI_SIZE", 130);
                //gridM10.SetWidth("EQUI_SUB_SIZE", 160);
                //gridM10.SetWidth("EQUI_NM", 100);
                //gridM10.SetWidth("ACQ_DT", 130);
                //gridM10.SetWidth("DCQ_DT", 130);
                //gridM10.SetWidth("EQUI_SIZE", 90);

                //gridM10.Columns["EQUI_CD"].Fixed = FixedStyle.Left;
                //gridM10.Columns["EQUI_NM"].Fixed = FixedStyle.Left;


                gridM10.Columns["ORG_NO"].Fixed = FixedStyle.Left;
                gridM10.Columns["ORG_NM"].Fixed = FixedStyle.Left;

                gridM10.EmptyDataTableBinding();
                gridM10.BestFitColumns();


                //순회검사확인사항 그리드 영역
                //gridM11.Init();
                //gridM11.AddColumn("EQUI_CD", "점검설비", HorzAlignment.Center);
                //gridM11.AddColumn("EQUI_NM", "점검설비명");
                //gridM11.AddColumn("CSEE_DT", "점검일시", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd HH:mm");
                //gridM11.AddColumn("CHEK_NO", "점검번호", HorzAlignment.Center);
                //gridM11.AddColumn("CHEK_EMP_NO", "점검자", false);
                //gridM11.AddColumn("CHEK_EMP_NM", "점검자명");
                //gridM11.AddColumn("REMK", "비고", false);

                //gridM11.AddColumn("MON", "월", HorzAlignment.Center);
                //gridM11.AddColumn("WORK_WJ", "년차", HorzAlignment.Center);
                //gridM11.AddColumn("WORK_WK", "주차", HorzAlignment.Center);
                //gridM11.AddColumn("DAS", "일", HorzAlignment.Center);
                //gridM11.AddColumn("WEEK_NM", "요일", HorzAlignment.Center);

                //gridM11.AddColumn("CHEK_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                //gridM11.AddColumn("CHEK_ITEM_CD", "확인항목코드", false);
                //gridM11.AddColumn("CHEK_ITEM_NM", "확인항목코드명");
                //gridM11.AddColumn("CHEK_CY", "주기", HorzAlignment.Center);
                //gridM11.AddColumn("CHEK_RUN", "운", HorzAlignment.Center);
                //gridM11.AddColumn("CHEK_STOP", "휴", HorzAlignment.Center);
                //gridM11.AddColumn("CHEK_METH", "점검방법");
                //gridM11.AddColumn("CHEK_BASI", "점검기준");
                //gridM11.AddColumn("CHEK_ACTI", "이상시조치", HorzAlignment.Center);

                //gridM11.AddColumn("CSEE_CLS", "확인구분", false);
                //gridM11.AddColumn("CSEE_CLS_NM", "확인구분명");
                //gridM11.AddColumn("CSEE_SYM", "체크", HorzAlignment.Center);
                //gridM11.AddColumn("REMK_SUB", "비고");

                //gridM11.SetWidth("CSEE_DT", 120);
                //gridM11.SetRepositoryItemDateEdit("CSEE_DT", "yyyy-MM-dd HH:mm");

                //gridM11.SetMerge(new List<string>
                //{
                //    "EQUI_CD", "EQUI_NM", "CSEE_DT", "CHEK_NO", "CHEK_EMP_NM", "MON", "WORK_WJ", "WORK_WK", "DAS", "WEEK_NM"
                //});

                //gridM11.EmptyDataTableBinding();
                //gridM11.BestFitColumns();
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
                ShowWait();
                try
                {
                    string strEQUI_CD = gridM10.GetValue(gridM10.FocusedRowHandle, "ORG_NO").GetNullToEmpty();
                    List<SendDataV2> list = new List<SendDataV2>();
                    list.Add(new SendDataV2("USP_CD110153L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                        .DataTableColumnInputData("R_CRUD", "R10")
                        .DataTableColumnInputData("ORG_NO", strEQUI_CD)
                        ));


                    ReturnData rtn = ProcCall(list);
                    if (rtn.success)
                    {
                        dtData = rtn.data.GetData(0);
                        SetData();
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
           // flwList.Controls.Clear();
            if (DataValidate(lc) == false) return;
            ShowWait();
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_CD110153L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    ));
                ReturnData rtn = ProcCallAndBind(gridM10, list);
                if (rtn.success)
                {
                    //if (lupOrgTyp.EditValue.GetNullToEmpty() == "20")
                    //{
                    //    List<SendDataV2> listsub = new List<SendDataV2>();
                    //    listsub.Add(new SendDataV2("USP_EM210130L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                    //        .DataTableColumnInputData("R_CRUD", "R20")
                    //        ));
                    //    //rtn = ProcCallAndBind(gridM11, listsub);
                    //    if (rtn.success)
                    //    {
                    //    }
                    //    else
                    //    {
                    //        MsgBox.ErrorShow(rtn.errorMessage);
                    //    }
                   // }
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

        #region // 데이터삭제 //
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            ShowWait();
            try
            {
                //string strCHEK_NO = gridM11.GetValue(gridM11.FocusedRowHandle, "CHEK_NO").GetNullToEmpty();
                //if (gridM11.FocusedRowHandle < 0  || strCHEK_NO == "")
                //{
                //    MsgBox.Show("설비점검 목록에서 선택하세요", "에러");
                //    return;
                //}

                //List<SendDataV2> list = new List<SendDataV2>();
                //list.Add(new SendDataV2("USP_EM210130L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch).Copy()
                //    .DataTableColumnInputData("R_CRUD", "D10")
                //    .DataTableColumnInputData("V_CHEK_NO", strCHEK_NO)
                //    ));
                //ReturnData rtn = ProcCall(list);
                //if (rtn.success)
                //{
                //    MsgBox.Show(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                //}
                //else
                //{
                //    MsgBox.ErrorShow(rtn.errorMessage);
                //}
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

        private void SetData()
        {
            ShowWait();
           // flwList.Controls.Clear();
            //MONTYPE1dATA();

            if (dtData.Rows.Count == 0)
            {
                MsgBox.Show("데이터가 존재하지 않습니다.");
                return;
            }
            DataTable dtItem = dtData.DefaultView.ToTable(true, "ORG_NO").AsEnumerable().Where(row => row["ORG_NO"].ToString() != "").CopyToDataTable();

            if (dtItem.Rows.Count != 0)
            {

                DataParam data = new DataParam();
                data.Add("ORG_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "ORG_NO"));
                data.Add("EFF_ENDT_ORG", gridM10.GetValue(gridM10.FocusedRowHandle, "EFF_ENDT_ORG"));
                ShowEdit(data);

                // UcDDPivotGrid chart = new UcDDPivotGrid();

                // DataTable dt = dtData.DefaultView.ToTable(true, "ORG_NO").AsEnumerable().Where(row => row["ORG_NO"].ToString() != "").CopyToDataTable();
                //chart.Grid00.DataSource = dtData.AsEnumerable().CopyToDataTable();

                //chart.Width = flwList.ClientSize.Width;
                //chart.Height = flwList.ClientSize.Height - 100;
                //flwList.Controls.Add(chart);
            }
            else
            {
             //   flwList.Controls.Clear();
                MsgBox.Show("데이터가 존재하지 않습니다.");
            }
            CloseWait();
        }

        protected override void ActExport()
        {
            using (SaveFileDialog savefile = new SaveFileDialog())
            {
                savefile.FileName = this.Text + "_" + DateTime.Now.ToString("yyyyMMdd");

                savefile.InitialDirectory = @"C:\";
                savefile.Title = "Save Grid Excel File";
                savefile.DefaultExt = "xlsx";
                savefile.Filter = "xlsx files (*.xlsx)|*.xlsx";
                if (savefile.ShowDialog() != DialogResult.OK)
                    return;
                string fileName = savefile.FileName;

                DevExpress.XtraPrintingLinks.CompositeLink compositeLink = PrintLink(true);
                XlsxExportOptions opt = new XlsxExportOptions(TextExportMode.Value);
                opt.ExportMode = XlsxExportMode.SingleFilePageByPage;
                compositeLink.ExportToXlsx(fileName, opt);

                Process process = new Process();
                try
                {
                    process.StartInfo.FileName = fileName;
                    process.Start();
                    process.WaitForInputIdle();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
                savefile.Dispose();
            }
        }
        List<string> sheetName = new List<string>();
        private DevExpress.XtraPrintingLinks.CompositeLink PrintLink(bool isExcel)
        {
            sheetName.Clear();
          //  UcDDPivotGrid[] controls = flwList.Controls.OfType<UcDDPivotGrid>().ToArray();
            PrintingSystem ps = new PrintingSystem();

            DevExpress.XtraPrintingLinks.CompositeLink compositeLink = new DevExpress.XtraPrintingLinks.CompositeLink();
            compositeLink.PaperKind = System.Drawing.Printing.PaperKind.Custom;
            if (isExcel)
            {
                compositeLink.CustomPaperSize = new Size(20000, 6000);
            }
            compositeLink.Landscape = true;
            compositeLink.Margins.Bottom = 6;
            compositeLink.Margins.Top = 6;
            compositeLink.Margins.Left = 6;
            compositeLink.Margins.Right = 6;

            compositeLink.PrintingSystem = ps;

            int i = 0;
            //foreach (UcDDPivotGrid con in controls)
            //{
            //    PrintableComponentLink link1 = new PrintableComponentLink();
            //    link1.Component = con.Grid00;
            //    compositeLink.Links.Add(link1);
            //}

            compositeLink.CreateDocument();
            return compositeLink;
        }
        protected override void ActPreview()
        {
            DevExpress.XtraPrintingLinks.CompositeLink compositeLink = PrintLink(false);
            compositeLink.ShowPreview();
        }
        protected override void ShowEdit(object data)
        {
            try
            {
                CD110150E10 form = new CD110150E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion
    }
}