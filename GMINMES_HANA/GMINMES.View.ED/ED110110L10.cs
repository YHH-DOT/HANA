#region Header
//---------------------------------------------------------------------------
//
// Class Name   : ED110110L10
// Description  : 금형리스트
// Create By    : 2016.11.03 김 용 남, 2016.11.18 안경은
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

namespace GMINMES.View.ED
{
    public partial class ED110110L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
		public ED110110L10()
        {
            InitializeComponent();

			gridList.RowClick += gridList_RowClick;
            gridList.PagingChanged += gridList_PagingChanged;
            //복사버튼 이벤트
            btnCopy.Click += BtnCopyMold_Click;
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
		{
			SetToolbarButtons(new Models.ToolbarButtons()
			{
				Save = false,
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
	
		protected override void InitControls()
        {
			try
			{
                SetFieldNames();

                //금형분류
                lupMoldCls.SetDefault();
                lupMoldCls.SetNullText("선택");
                lupMoldCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1010", GlobalVar.CorpCd);
                if (lupMoldCls.RowCount > 0) lupMoldCls.SelectedIndex = 0;

                //설치공장
                lupSetFactCls.SetDefault();
                lupSetFactCls.SetNullText("선택");
                lupSetFactCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1080", GlobalVar.CorpCd);
                if (lupSetFactCls.RowCount > 0) lupSetFactCls.SelectedIndex = 0;

                //설치공정
                lupSetProcCls.SetDefault();
                lupSetProcCls.SetNullText("선택");
                lupSetProcCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1090", GlobalVar.CorpCd);
                if (lupSetProcCls.RowCount > 0) lupSetProcCls.SelectedIndex = 0;

                chkUseYn.EditValue = "Y";

                txtCopyMold.Enabled= false;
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
				gridList.Init();
                gridList.ShowPaging = true;
                gridList.SetPageSize(100);
                gridList.AddColumn("CORP_CD","회사코드", false);
				gridList.AddColumn("MOLD_CD", "금형코드", HorzAlignment.Center);
                gridList.AddColumn("MOLD_UNIQ_NO", "금형고유번호", HorzAlignment.Center);
                gridList.AddColumn("MOLD_ORG_NO", "금형번호", HorzAlignment.Center);
                gridList.AddColumn("MOLD_NO", "호기번호", HorzAlignment.Center);
                gridList.AddColumn("MOLD_NM", "금형명칭");
                gridList.AddColumn("SET_MOLD_CD", "동일금형코드", false);
                gridList.AddColumn("SET_MOLD_NM", "동일금형코드", false);
                gridList.AddColumn("MOLD_CLS_NM", "금형분류", HorzAlignment.Center);
				gridList.AddColumn("MOLD_SIZE", "금형규격");
                gridList.AddColumn("MOLD_SUB_SIZE", "하위규격", false);
                gridList.AddColumn("MOLD_WHT", "실물크기", false);
                gridList.AddColumn("PROC_SEQ", "공정순서");
                gridList.AddColumn("MFT_VEND_NM", "제조사");
                gridList.AddColumn("AS_VEND_NM", "AS업체");
                gridList.AddColumn("MOLD_MD", "모델");
                gridList.AddColumn("PB_QTY", "캐비티", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("STAT_CLS_NM", "금형상태", HorzAlignment.Center);
                
                gridList.AddColumn("CTR_DEPT_NM", "관리부서");
                gridList.AddColumn("CTR_EMP_NM", "관리담당자", HorzAlignment.Center);
                gridList.AddColumn("SET_FACT_CLS_NM", "설치공장");
                gridList.AddColumn("SET_PROC_CLS_NM", "설치공정", false);
                gridList.AddColumn("ACQ_CLS_NM", "취득구분");
                gridList.AddColumn("ACQ_VEND", "취득업체", false);
                gridList.AddColumn("ACQ_DT", "취득일자", HorzAlignment.Center);
                gridList.AddColumn("AMT", "취득금액", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList.AddColumn("DCQ_DT", "폐기일자", HorzAlignment.Center);

                gridList.AddColumn("OWN_CLS_NM", "보유구분", HorzAlignment.Center);
                gridList.AddColumn("RNT_VEND_NM", "대여업체");
                gridList.AddColumn("CON_YY", "내용연수", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("CON_PB_QTY", "보증타발수", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("ACM_PB_QTY", "타발수", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("OLD_MOLD_CD", "기존코드", HorzAlignment.Center);
                //gridList.AddColumn("MTBF", "MTBF", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridList.AddColumn("MTBF", "MTBF", HorzAlignment.Far, FormatType.Numeric, "n0");
                //gridList.AddColumn("MTTF", "MTTF", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("REMK", "비고");

                //그리드 크기 조정(정적)

                //gridList.Columns["MOLD_CD"].MaxWidth = 60;
                //gridList.SetWidth("MOLD_CD", 1);
                //gridList.SetWidth("MOLD_CLS_NM", 60);
                //gridList.SetWidth("SET_MOLD_NM", 130);
                //gridList.SetWidth("MOLD_SIZE", 130);
                //gridList.SetWidth("MOLD_SUB_SIZE", 160);
                //gridList.SetWidth("MOLD_NM", 100);
                //gridList.SetWidth("ACQ_DT", 130);
                //gridList.SetWidth("DCQ_DT", 130);
                //gridList.SetWidth("MOLD_SIZE", 90);

                gridList.Columns["MOLD_CD"].Fixed = FixedStyle.Left;
                gridList.Columns["MOLD_NM"].Fixed = FixedStyle.Left;
                
                gridList.BestFitColumns();

            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        #region // 로우클릭 //
        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                if (e.RowHandle < 0)
                    return;
                txtCopyMold.CodeId = gridList.GetValue(e.RowHandle, "MOLD_CD").ToString();
                txtCopyMold.CodeName = gridList.GetValue(e.RowHandle, "MOLD_NM").ToString();
            }
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (e.RowHandle < 0)
                    return;
                ShowEdit(gridList.GetValue(e.RowHandle, "MOLD_CD"));
            }
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                ED110110E10 form = new ED110110E10();
                if (data == null)
                {
                    form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                }
                else
                {
                    form.SetOpenFormSub(this, false, EditModeEnum.Modify, data);
                }
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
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
                                        .DataTableColumnInputData("V_USE_YN", chkUseYn.EditValue.GetNullToEmpty())
                                        .DataTableColumnInputData("V_PAGE_NO", gridList.PageNo)
                                        .DataTableColumnInputData("V_PAGE_SIZE", gridList.PageSize);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_ED110110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);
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

        #region // 버튼핸들링 //  
        protected override void ActNew()
        {
            ShowEdit(null);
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

        #region 제품복사
        private void BtnCopyMold_Click(object sender, EventArgs e)
        {
            //체크된 데이터 확인
            string Mold_Cd = txtCopyMold.CodeId.GetNullToEmpty();
            if (Mold_Cd != "")
            {
                if (MsgBox.Show("선택한 금형을 복사하시겠습니까?", "Confirm", MessageBoxButtons.OKCancel) != DialogResult.OK)
                {
                    return;
                }
                else
                {
                    //금형코드 보내기
                    List<SendDataV2> list = new List<SendDataV2>();

                    list.Add(new SendDataV2("USP_ED110110L10_R10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "C10")
                        .DataTableColumnInputData("V_MOLD_CD", txtCopyMold.CodeId.GetNullToEmpty())
                    ));
                    ReturnData rtn = ProcCall(list);

                    if (rtn.success)
                    {
                        ShowMsgBox("처리 되었습니다.");
                        txtCopyMold.CodeId = "";
                        txtCopyMold.CodeName = "";
                        DataLoad(null);
                    }
                    else
                    {
                        ShowErrBox(rtn.errorMessage);
                    }
                }
            }
            else
            {
                ShowMsgBox("선택된 금형가 없습니다.");
            }
        }
        #endregion
    }
}