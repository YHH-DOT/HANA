using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Dynamic;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.Controls;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.View.Handler;
using GMINMES.Win.Reports;
using DevExpress.XtraBars;
using System.IO;

namespace GMINMES.View.EM
{
    public partial class EM110110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        Dictionary<string, byte[]> dicFileInfo = new Dictionary<string, byte[]>();
        #endregion

        public EM110110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            editEmdtlGrid.ActAddClicked += editEmdtlGrid_ActAddClicked;
            editEmdtlGrid.ActDeleteClicked += editEmdtlGrid_ActDeleteClicked;
            editMEmdtlGrid.ActAddClicked += editMEmdtlGrid_ActAddClicked;
            editMEmdtlGrid.ActDeleteClicked += editMEmdtlGrid_ActDeleteClicked;
            editEqui21Grid.ActAddClicked += editEqui21Grid_ActAddClicked;
            editEqui21Grid.ActDeleteClicked += editEqui21Grid_ActDeleteClicked;
            editFileList.ActAddClicked += EditFileList_ActAddClicked;
            editFileList.ActDeleteClicked += EditFileList_ActDeleteClicked;

            editMEmdtlGrid.MainGrid.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
            {
                string org = (editMEmdtlGrid.MainGrid.MainView.DataSource as DataView).Table.Rows[editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle]["BTNGU"].GetNullToEmpty();

                if (org == "Y" && (
                    editMEmdtlGrid.MainGrid.MainView.FocusedColumn.FieldName == "ITEM_NM"
                    ))
                {
                    e.Cancel = true;
                }

            };
            tabbedControlGroup1.TabPages[1].Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        }

        #region // 컨트롤셋팅 // 
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = true,
                Save = true,
                SaveAndClose = true,
                SaveAndNew = true,
                Cancel = false,
                Delete = true,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Copy = false,
                Refresh = false,
                Export = true,
                Print = true,
                Preview = true
            });

            if (this.MainParent.Contains("EM110210L10"))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Confirm = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    New = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Delete = false,
                    Cancel = false,
                    Export = true,
                    Print = true,
                    Preview = true

                });
            }
        }
        protected override void InitControls()
        {

            //txtRntVendNo.Tag = true;
            //lcItemProcSeq.Tag = true;
            lcItemEquiCls.Tag = true;
            lcItemEquiNm.Tag = true;
            lcItemCtrDeptNo.Tag = true;
            lcItemCtrEmpNo.Tag = true;
            lcItemSetFactCls.Tag = true;
            lcItemAcqCls.Tag = true;
            lcItemAcqDt.Tag = true;
            lcItemDcqDt.Tag = true;
            lcItemUseYn.Tag = true;
            lcItemStatCls.Tag = true;
            lcItemSetProcCls.Tag = true;
            ;

            //txtRntVendNo.txtCodeNm.SetEnable(false);
            txtEquiCd.SetEnable(false);


            // 관리담당자, 관리부서
            txtCtrEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, txtCtrEmpNo.CodeName });
            txtCtrEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtCtrEmpNo.CodeId = param["EMP_NO"].ToString();
                    txtCtrEmpNo.CodeName = param["EMP_NAME"].ToString();
                    txtCtrDeptNo.CodeId = param["ORG_NO"].ToString();
                    txtCtrDeptNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            txtCtrEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtCtrEmpNo.CodeId = "";
                txtCtrEmpNo.CodeName = "";
                txtCtrDeptNo.CodeId = "";
                txtCtrDeptNo.CodeName = "";
            };
            txtCtrDeptNo.txtCodeNm.Properties.Buttons.Clear();
            txtCtrDeptNo.txtCodeNm.SetEnable(false);

            //대여업체
            //txtRntVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtRntVendNo.CodeName });

            //동일설비코드
            //txtSetEquiCd.SetInit(CodeHelpTypeEnum.GetEm1000mv1, "EQUI_CD", "EQUI_NM", new List<object> { GlobalVar.CorpCd, txtSetEquiCd.CodeName });

            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;

            if (this.MainParent.Contains("EM110210L10"))
            {
                controls.CallMethod("SetEnable");
            }
           
            tabbedControlGroup1.SelectedTabPageIndex = 0;
            tabbedControlGroup1.TabPages[1].Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        }

        protected override void InitCombo()
        {

            //설비분류
            lupEquiCls.SetDefault();
            lupEquiCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1010", GlobalVar.CorpCd);
            lupEquiCls.EditValueChanged += (object sender, EventArgs e) =>
            {
                editEmdtlGrid.MainGrid.Clear();
            };

            //설치공장 
            lupSetFactCls.SetDefault();
            lupSetFactCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1080", GlobalVar.CorpCd);

            //설치공정
            lupSetProcCls.SetDefault();
            lupSetProcCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1090", GlobalVar.CorpCd);

            //취득구분
            lupAcqCls.SetDefault();
            lupAcqCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1020", GlobalVar.CorpCd);

            //보유구분
            lupOwnCls.SetDefault();
            lupOwnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1030", GlobalVar.CorpCd);

            //설비상태
            lupStatCls.SetDefault();
            lupStatCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1060", GlobalVar.CorpCd);

            //설치위치
            lupProcSeq.SetDefault();
            lupProcSeq.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1070", GlobalVar.CorpCd);

            //설비구분(구 AS업체)
            lupAsVendNm.SetDefault();
            lupAsVendNm.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1160", GlobalVar.CorpCd); //청결, 일반
        }

        protected override void InitGrid()
        {
            try
            {
                #region 설비 이력
                editEmdtlGrid.MainGrid.Init();
                editEmdtlGrid.MainGrid.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("EHST_NO", "이력전표번호", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("EHST_DT", "이력일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editEmdtlGrid.MainGrid.AddColumn("HST_CLS", "변동코드", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("HST_CONT", "변동항목");
                editEmdtlGrid.MainGrid.AddColumn("ISP_DT", "검사일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editEmdtlGrid.MainGrid.AddColumn("END_DT", "만료일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editEmdtlGrid.MainGrid.AddColumn("REP_TM", "소요시간", HorzAlignment.Far, FormatType.Numeric, "n0");
                editEmdtlGrid.MainGrid.AddColumn("HST_EMP_NO", "처리담당자", false);
                editEmdtlGrid.MainGrid.AddColumn("HST_ORG_NO", "처리부서코드", false);
                editEmdtlGrid.MainGrid.AddColumn("HST_EMP_NM", "처리담당자", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("HST_ORG_NM", "처리부서");
                editEmdtlGrid.MainGrid.AddColumn("CTR_EMP_NO", "담당자", false);
                editEmdtlGrid.MainGrid.AddColumn("CTR_ORG_NO", "부서코드", false);
                editEmdtlGrid.MainGrid.AddColumn("CTR_EMP_NM", "담당자");
                editEmdtlGrid.MainGrid.AddColumn("CTR_ORG_NM", "부서코드", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("CTR_VEND_NM", "거래처명");
                editEmdtlGrid.MainGrid.AddColumn("CTR_VEND", "거래처코드", HorzAlignment.Center);
                editEmdtlGrid.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2");
                editEmdtlGrid.MainGrid.AddColumn("REMK", "비고");

                editEmdtlGrid.MainGrid.SetRepositoryItemSpinEdit("AMT", "n2", null, true);
                editEmdtlGrid.MainGrid.SetRepositoryItemSpinEdit("REP_TM", "n0", null, true);

                editEmdtlGrid.MainGrid.SetRepositoryItemDateEdit("ISP_DT", "d");
                editEmdtlGrid.MainGrid.SetRepositoryItemDateEdit("END_DT", "d");

                //처리담당자, 처리부서코드
                editEmdtlGrid.MainGrid.SetRepositoryItem("HST_EMP_NM", new RepositoryItemButtonEdit());
                editEmdtlGrid.MainGrid.Columns["HST_EMP_NM"].ColumnEdit.KeyDown += gridExHst_KeyDown;
                editEmdtlGrid.MainGrid.Columns["HST_EMP_NM"].ColumnEdit.EditValueChanged += gridExHst_EditValueChanged;
                ((RepositoryItemButtonEdit)editEmdtlGrid.MainGrid.Columns["HST_EMP_NM"].ColumnEdit).ButtonClick += gridExHst_ButtonClick;

                //담당자, 부서코드
                editEmdtlGrid.MainGrid.SetRepositoryItem("CTR_EMP_NM", new RepositoryItemButtonEdit());
                editEmdtlGrid.MainGrid.Columns["CTR_EMP_NM"].ColumnEdit.KeyDown += gridExCtr_KeyDown;
                editEmdtlGrid.MainGrid.Columns["CTR_EMP_NM"].ColumnEdit.EditValueChanged += gridExCtr_EditValueChanged;
                ((RepositoryItemButtonEdit)editEmdtlGrid.MainGrid.Columns["CTR_EMP_NM"].ColumnEdit).ButtonClick += gridExCtr_ButtonClick;

                //변동코드
                editEmdtlGrid.MainGrid.SetRepositoryItemLookUpEdit("HST_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "EM1050", GlobalVar.CorpCd, editEmdtlGrid.MainGrid.GetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_CLS") });

                //거래처코드
                editEmdtlGrid.MainGrid.SetRepositoryItem("CTR_VEND_NM", new RepositoryItemButtonEdit());
                editEmdtlGrid.MainGrid.Columns["CTR_VEND_NM"].ColumnEdit.KeyDown += gridExVendNo_KeyDown;
                editEmdtlGrid.MainGrid.Columns["CTR_VEND_NM"].ColumnEdit.EditValueChanged += gridExVendNo_EditValueChanged;
                ((RepositoryItemButtonEdit)editEmdtlGrid.MainGrid.Columns["CTR_VEND_NM"].ColumnEdit).ButtonClick += gridExVendNo_ButtonClick;

                editEmdtlGrid.MainGrid.Editable = true;
                editEmdtlGrid.ButtonLinkVisible = false;
                editEmdtlGrid.ButtonUnlinkVisible = false;
                editEmdtlGrid.ButtonExportVisible = false;

                if (this.MainParent.Contains("EM110110L10"))
                {
                    editEmdtlGrid.MainGrid.SetEditable(new List<string>
                        {
                            "EHST_DT", "HST_EMP_NM", "HST_CLS", "HST_CONT","ISP_DT", "END_DT",
                            "CTR_EMP_NM", "CTR_VEND_NM", "AMT", "REMK", "REP_TM"
                        });
                }

                editEmdtlGrid.MainGrid.SetWidth("HST_CONT", 100);
                editEmdtlGrid.MainGrid.SetWidth("EHST_DT", 100);
                editEmdtlGrid.MainGrid.SetWidth("ISP_DT", 100);
                editEmdtlGrid.MainGrid.SetWidth("END_DT", 100);
                editEmdtlGrid.MainGrid.SetWidth("CTR_VEND_NM", 120);
                editEmdtlGrid.MainGrid.SetWidth("REMK", 200);

                editEmdtlGrid.MainGrid.EmptyDataTableBinding(true);
                #endregion

                #region 설비타수이력
                //설비타수이력
                editEqui21Grid.MainGrid.Init();
                editEqui21Grid.MainGrid.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
                editEqui21Grid.MainGrid.AddColumn("SHOT_NO", "타수전표번호", HorzAlignment.Center);
                editEqui21Grid.MainGrid.AddColumn("SHOT_DT", "타수일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editEqui21Grid.MainGrid.AddColumn("SHOT_EMP_NO", "담당자코드", false);
                editEqui21Grid.MainGrid.AddColumn("SHOT_EMP_NM", "담당자");
                editEqui21Grid.MainGrid.AddColumn("SHOT_ORG_NO", "부서코드", false);
                editEqui21Grid.MainGrid.AddColumn("SHOT_ORG_NM", "부서코드", HorzAlignment.Center);
                editEqui21Grid.MainGrid.AddColumn("SHOT_CLS", "타수구분");
                editEqui21Grid.MainGrid.AddColumn("SHOT_CNT", "타수", HorzAlignment.Far, FormatType.Numeric, "n0");
                editEqui21Grid.MainGrid.AddColumn("PDIR_NO", "작업지시번호", HorzAlignment.Center);
                editEqui21Grid.MainGrid.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center);
                editEqui21Grid.MainGrid.AddColumn("PSQ", "실적번호", false);
                editEqui21Grid.MainGrid.AddColumn("REMK", "비고");

                //담당자, 부서코드
                editEqui21Grid.MainGrid.SetRepositoryItem("SHOT_EMP_NM", new RepositoryItemButtonEdit());
                editEqui21Grid.MainGrid.Columns["SHOT_EMP_NM"].ColumnEdit.KeyDown += gridEqui21Emp_KeyDown;
                editEqui21Grid.MainGrid.Columns["SHOT_EMP_NM"].ColumnEdit.EditValueChanged += gridEqui21Emp_EditValueChanged;
                ((RepositoryItemButtonEdit)editEqui21Grid.MainGrid.Columns["SHOT_EMP_NM"].ColumnEdit).ButtonClick += gridEqui21Emp_ButtonClick;

                //타수구분
                editEqui21Grid.MainGrid.SetRepositoryItemLookUpEdit("SHOT_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "EM1120", GlobalVar.CorpCd, editEqui21Grid.MainGrid.GetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CLS") });

                editEqui21Grid.MainGrid.Columns["SHOT_CLS"].ColumnEdit.EditValueChanged += (sender, args) =>
                {
                    string ShotCls = "";
                    ShotCls = editEqui21Grid.MainGrid.GetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CLS").GetNullToEmpty();
                    if (ShotCls == "10")   //10:초기화 경우 타수:0 으로 변경
                    {
                        editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CNT", 0);
                    }
                };

                //작업지시번호
                editEqui21Grid.MainGrid.SetRepositoryItem("PDIR_NO", new RepositoryItemButtonEdit());
                editEqui21Grid.MainGrid.Columns["PDIR_NO"].ColumnEdit.KeyDown += gridEqui21Pdir_KeyDown;
                editEqui21Grid.MainGrid.Columns["PDIR_NO"].ColumnEdit.EditValueChanged += gridEqui21Pdir_EditValueChanged;
                ((RepositoryItemButtonEdit)editEqui21Grid.MainGrid.Columns["PDIR_NO"].ColumnEdit).ButtonClick += gridEqui21Pdir_ButtonClick;
                editEqui21Grid.MainGrid.SetRepositoryItemDateEdit("SHOT_DT", "d");

                editEqui21Grid.MainGrid.Editable = true;
                editEqui21Grid.ButtonLinkVisible = false;
                editEqui21Grid.ButtonUnlinkVisible = false;
                editEqui21Grid.ButtonExportVisible = false;
                if (this.MainParent.Contains("EM110110L10"))
                {
                    editEqui21Grid.MainGrid.SetEditable(new List<string>
                    {
                        "SHOT_DT", "SHOT_EMP_NM", "SHOT_CLS", "SHOT_CNT", "PDIR_NO", "REMK"
                    });
                }
                editEqui21Grid.MainGrid.SetWidth("SHOT_CLS", 100);
                editEqui21Grid.MainGrid.SetWidth("SHOT_NO", 120);
                editEqui21Grid.MainGrid.SetWidth("SHOT_DT", 100);
                editEqui21Grid.MainGrid.SetWidth("SHOT_CNT", 100);
                editEqui21Grid.MainGrid.SetWidth("PDIR_NO", 120);
                editEqui21Grid.MainGrid.SetWidth("PDIR_SQ", 50);
                editEqui21Grid.MainGrid.SetWidth("SHOT_EMP_NM", 80);
                editEqui21Grid.MainGrid.SetWidth("SHOT_ORG_NM", 100);
                editEqui21Grid.MainGrid.SetWidth("REMK", 200);

                editEqui21Grid.MainGrid.EmptyDataTableBinding(true);
                #endregion

                #region 설비 생산 제품 목록
                //설비생산제품목록
                editMEmdtlGrid.MainGrid.Init();
                editMEmdtlGrid.MainGrid.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
                editMEmdtlGrid.MainGrid.AddColumn("ITEM_NM", "품목명");
                editMEmdtlGrid.MainGrid.AddColumn("ITEM_CD", "품목명코드", HorzAlignment.Center);
                editMEmdtlGrid.MainGrid.AddColumn("ITEM_RV", "리비전",false);
                editMEmdtlGrid.MainGrid.AddColumn("ITEM_SIZE", "규격");
                editMEmdtlGrid.MainGrid.AddColumn("SUB_SIZE", "하위규격");
                editMEmdtlGrid.MainGrid.AddColumn("REMK", "비고");
                editMEmdtlGrid.MainGrid.AddColumn("BTNGU", "버튼구분", false);

                //제품코드
                editMEmdtlGrid.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                editMEmdtlGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExItem_KeyDown;
                editMEmdtlGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExItem_EditValueChanged;
                ((RepositoryItemButtonEdit)editMEmdtlGrid.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExItem_ButtonClick;

                //editMEmdtlGrid.MainGrid.CellValueChanged += gridExMEquieCd_EditValueChanged;

                editMEmdtlGrid.MainGrid.Editable = true;
                editMEmdtlGrid.ButtonLinkVisible = false;
                editMEmdtlGrid.ButtonUnlinkVisible = false;
                editMEmdtlGrid.ButtonExportVisible = false;
                if (this.MainParent.Contains("EM110110L10"))
                {
                    editMEmdtlGrid.MainGrid.SetEditable(new List<string>
                    {
                        "ITEM_NM", "REMK",
                    });
                }
                editMEmdtlGrid.MainGrid.SetWidth("ITEM_CD", 100);
                editMEmdtlGrid.MainGrid.SetWidth("ITEM_NM", 170);
                editMEmdtlGrid.MainGrid.SetWidth("ITEM_SIZE", 170);
                editMEmdtlGrid.MainGrid.SetWidth("EQUI_CD", 100);
                editMEmdtlGrid.MainGrid.SetWidth("REMK", 400);

                editMEmdtlGrid.MainGrid.EmptyDataTableBinding(true);
                #endregion

                #region 설비정보문서
                //설비정보문서 
                editFileList.MainGrid.Init();
                editFileList.ButtonLinkVisible = false;
                editFileList.ButtonUnlinkVisible = false;
                editFileList.ButtonExportVisible = false;

                editFileList.MainGrid.AddColumn("CORP_CD", "회사코드", false);
                editFileList.MainGrid.AddColumn("FILE_NO", "파일번호");
                editFileList.MainGrid.AddColumn("FILE_CLS", "파일구분", false);
                editFileList.MainGrid.AddColumn("DTL_CLS", "파일구분");
                editFileList.MainGrid.AddColumn("FILE_NM", "파일명");
                editFileList.MainGrid.AddColumn("FILE_DAT", "파일데이터",false);
                editFileList.MainGrid.AddColumn("FILE_BTN", "파일선택");
                editFileList.MainGrid.AddColumn("APP_YN", "승인여부", false);
                editFileList.MainGrid.AddColumn("REMK", "비고");
                editFileList.MainGrid.AddColumn("WRT_DT", "작성일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editFileList.MainGrid.AddColumn("WRT_EMP_NO", "작성자", false);
                editFileList.MainGrid.AddColumn("WRT_EMP_NM", "작성자명");
                editFileList.MainGrid.AddColumn("OFF_CHK_DT", "공인기관검교정일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editFileList.MainGrid.AddColumn("SELF_CHK_DT", "자체검교정일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editFileList.MainGrid.AddColumn("NEXT_CHK_DT", "차기검교정일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editFileList.MainGrid.AddColumn("EFF_STDT", "유효시작일", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editFileList.MainGrid.AddColumn("EFF_ENDT", "유효종료일", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editFileList.MainGrid.AddColumn("BUTTON_DOWNLOAD", "다운로드", HorzAlignment.Center);

                editFileList.MainGrid.SetRepositoryItemButtonEdit("FILE_BTN",true,"파일선택", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/open_16x16.png"));
                editFileList.MainGrid.SetEditable("FILE_BTN");
                

                editFileList.MainGrid.SetRepositoryItemDateEdit("OFF_CHK_DT", "d");
                editFileList.MainGrid.SetRepositoryItemDateEdit("SELF_CHK_DT", "d");
                editFileList.MainGrid.SetRepositoryItemDateEdit("NEXT_CHK_DT", "d");
                editFileList.MainGrid.SetRepositoryItemDateEdit("EFF_STDT", "d");
                editFileList.MainGrid.SetRepositoryItemDateEdit("EFF_ENDT", "d");

                editFileList.MainGrid.SetRepositoryItemButtonEdit("BUTTON_DOWNLOAD", true, "파일 다운로드", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/download_16x16.png"));
                editFileList.MainGrid.SetEditable("BUTTON_DOWNLOAD");

                editFileList.MainGrid.SetRepositoryItemLookUpEdit("DTL_CLS", "CD", "CD_NM", CodeHelpTypeEnum.GetCd4000m_Qd1000,
                                        new List<object> { GlobalVar.CorpCd, "20" });

                editFileList.MainGrid.SetEditable(true, "FILE_DAT", "REMK", "EFF_STDT", "EFF_ENDT", "DTL_CLS", "OFF_CHK_DT", "SELF_CHK_DT", "NEXT_CHK_DT");

                ((RepositoryItemButtonEdit)editFileList.MainGrid.MainView.Columns["FILE_BTN"].ColumnEdit).ButtonClick += (sender, e) =>
                {

                        try
                        {
                            string filter = "All files (*.*)|*.*";
                            OpenFileDialog ofd = new OpenFileDialog();
                            ofd.Multiselect = false;
                            ofd.Filter = filter;
                            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                            {
                                var file_dat = File.ReadAllBytes(ofd.FileName);

                                editFileList.MainGrid.SetValue(editFileList.MainGrid.FocusedRowHandle, "FILE_NM", Path.GetFileName(ofd.FileName));
                                editFileList.MainGrid.SetValue(editFileList.MainGrid.FocusedRowHandle, "FILE_DAT", Convert.ToBase64String(file_dat));
                                editFileList.BestFitColumns();
                            }

                        }
                        catch (Exception ex)
                        {
                            MsgBox.ErrorShow("파일 업로드 중 오류발생", ex);
                        }
                };


                //#region 파일 업로드 버튼 클릭 이벤트
                //((RepositoryItemButtonEdit)editFileList.MainGrid.MainView.Columns["FILE_DAT"].ColumnEdit).ButtonClick += (sender, e) =>
                //{
                //    if (e.Button.Index == 1)
                //    {
                //        try
                //        {
                //            string filter = "All files (*.*)|*.*";
                //            OpenFileDialog ofd = new OpenFileDialog();
                //            ofd.Multiselect = false;
                //            ofd.Filter = filter;
                //            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                //            {
                //                var file_dat = File.ReadAllBytes(ofd.FileName);

                //                editFileList.MainGrid.SetValue(editFileList.MainGrid.FocusedRowHandle, "FILE_NM", Path.GetFileName(ofd.FileName));
                //                editFileList.MainGrid.SetValue(editFileList.MainGrid.FocusedRowHandle, "FILE_DAT", Convert.ToBase64String(file_dat));
                //                editFileList.BestFitColumns();
                //            }

                //        }
                //        catch (Exception ex)
                //        {
                //            MsgBox.ErrorShow("파일 업로드 중 오류발생", ex);
                //        }
                //    }
                //};
                //#endregion

                #region 파일 다운로드 버튼 클릭 이벤트
                ((RepositoryItemButtonEdit)editFileList.MainGrid.MainView.Columns["BUTTON_DOWNLOAD"].ColumnEdit).ButtonClick += (sender, args) =>
                {
                    var file_no = editFileList.MainGrid.GetValue(editFileList.MainGrid.FocusedRowHandle, "FILE_NO").GetNullToEmpty();
                    if (file_no != string.Empty)
                    {
                        SaveFileDialog saveFileDialog1 = new SaveFileDialog();

                        saveFileDialog1.Filter = "All files (*.*)|*.*";
                        saveFileDialog1.FilterIndex = 2;
                        saveFileDialog1.FileName = editFileList.MainGrid.GetValue(editFileList.MainGrid.FocusedRowHandle, "FILE_NM").GetNullToEmpty();
                        saveFileDialog1.RestoreDirectory = true;

                        if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                        {
                            var binaryBuffer = dicFileInfo[file_no];
                            var file = File.Create(saveFileDialog1.FileName.ToString(), binaryBuffer.Length);
                            file.Write(binaryBuffer, 0, binaryBuffer.Length);
                            file.Close();

                            ShowMsgBox("다운로드가 완료되었습니다.");
                        }

                    }
                    else
                    {
                        ShowErrBox("저장 후 다운로드 받으실 수 있습니다.");
                    }
                };
                #endregion

                editFileList.MainGrid.EmptyDataTableBinding(true);
                editFileList.MainGrid.BestFitColumns();
                #endregion

                SetFieldNames();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        protected override void DataInit()
        {
            txtEquiCd.EditValue = null;
            txtEquiUniqNo.Clear();
            txtEquiNm.EditValue = null;
            lupEquiCls.EditValue = null;
            txtRemk.EditValue = null;
            spnQty.EditValue = 0;
            spnAmt.EditValue = 0;
            spnConQty.EditValue = 0;
            spnAcmQty.EditValue = 0;
            spnConYy.EditValue = 0;
            spnConYy.EditValue = 0;
            spnMtbf.EditValue = 0;
            spnMttr.EditValue = 0;
            spnMttf.EditValue = 0;
            txtEquiSize.Clear();
            txtEquiNm.Clear();
            txtCtrEmpNo.CodeId = GlobalVar.EmpNo;
            txtCtrEmpNo.CodeName = GlobalVar.EmpNm;
            txtCtrDeptNo.CodeId = GlobalVar.OrgNo;
            txtCtrDeptNo.CodeName = GlobalVar.OrgNm;
            txtEquiMd.Clear();
            lupSetFactCls.Clear();
            lupSetProcCls.EditValue = "9000";
            lupProcSeq.EditValue = "10";
            lupAcqCls.Clear();
            txtMftVendNm.Clear();
            lupAsVendNm.Clear();
            dtpAcqDt.Clear();
            dtpDcqDt.EditValue = "9999-12-31";
            lupOwnCls.EditValue = "10";
            //txtRntVendNo.CodeId = null;
            //txtRntVendNo.CodeName = null;
            chkUseYn.EditValue = "Y";
            lupStatCls.EditValue = "10";
            txtEquiNo.Clear();
            txtEquiOrgNo.Clear();
            lupSetProcCls.EditValue = "0000";
            lupEquiCls.SetEnable(true);

            editEmdtlGrid.MainGrid.DataSource = null;
            editEmdtlGrid.MainGrid.EmptyDataTableBinding();

            editEmdtlGrid.SetToolbarVisible(true);
            editEmdtlGrid.ButtonAddVisible = true;
            editEmdtlGrid.ButtonAddEnabled = true;
            editEmdtlGrid.ButtonDeleteVisible = true;
            editEmdtlGrid.ButtonDeleteEnabled = true;
            editEmdtlGrid.SetEnable(true);

            editEqui21Grid.MainGrid.DataSource = null;
            editEqui21Grid.MainGrid.EmptyDataTableBinding();

            editEqui21Grid.SetToolbarVisible(true);
            editEqui21Grid.ButtonAddVisible = true;
            editEqui21Grid.ButtonAddEnabled = true;
            editEqui21Grid.ButtonDeleteVisible = true;
            editEqui21Grid.ButtonDeleteEnabled = true;
            editEqui21Grid.SetEnable(true);

            editMEmdtlGrid.MainGrid.DataSource = null;
            editMEmdtlGrid.MainGrid.EmptyDataTableBinding();

            editMEmdtlGrid.SetToolbarVisible(true);
            editMEmdtlGrid.ButtonAddVisible = true;
            editMEmdtlGrid.ButtonAddEnabled = true;
            editMEmdtlGrid.ButtonDeleteVisible = true;
            editMEmdtlGrid.ButtonDeleteEnabled = true;
            editMEmdtlGrid.SetEnable(true);

            editFileList.MainGrid.DataSource = null;
            editFileList.MainGrid.EmptyDataTableBinding();

            editFileList.SetToolbarVisible(true);
            editFileList.ButtonAddVisible = true;
            editFileList.ButtonAddEnabled = true;
            editFileList.ButtonDeleteVisible = true;
            editFileList.ButtonDeleteEnabled = true;
            editFileList.SetEnable(true);

            tabbedControlGroup1.SelectedTabPageIndex = 0;

            this.EditMode = Enums.EditModeEnum.New;
            lupEquiCls.Focus();

            SetFieldNames();
        }
        #endregion

        #region // 데이터핸들링 // 
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                DataInit();
                return;
            }

            DataRequest req = null;
            DataResult res = null;

            try
            {

                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("EQUI_CD", param);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();// ddsdfsd lk fnbsdzlivdnsapikgbns;ig

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM110110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);

                        this.EditMode = Enums.EditModeEnum.Modify;

                        lupEquiCls.SetEnable(false);
                        txtEquiSize.Focus();

                        //설비이력
                        DataRequest req2 = new DataRequest();
                        DataTable dtParams2 = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                        dynamic sendValue2 = new ExpandoObject();
                        sendValue2.USP_EM110110E10_A20 = dtParams2;
                        req2.ProcParam.sendValue = sendValue2;

                        DataResult res2 = ServerProcRequest(req2);
                        if (!res2.IsError)
                        {
                            //DB를 갔다오면 String 형식으로 받아오기 때문에, DateTime으로 Convert
                            editEmdtlGrid.DataSource = res2.GetData(0).GetDataTableColumnConvert("EHST_DT", typeof(DateTime)).GetDataTableColumnConvert("ISP_DT", typeof(DateTime)).GetDataTableColumnConvert("END_DT", typeof(DateTime));
                            editEmdtlGrid.BestFitColumns();
                        }
                        else
                        {
                            ShowErrBox(res2.Message, res2.ErrorObject);
                        }

                        //설비생산제품
                        DataRequest req3 = new DataRequest();
                        DataTable dtParams3 = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                        dynamic sendValue3 = new ExpandoObject();
                        sendValue3.USP_EM110110E10_A30 = dtParams3;
                        req3.ProcParam.sendValue = sendValue3;

                        DataResult res3 = ServerProcRequest(req3);
                        if (!res3.IsError)
                        {
                            editMEmdtlGrid.DataSource = res3.GetData(0);
                            editMEmdtlGrid.BestFitColumns();
                        }

                        //설비타수이력
                        DataRequest req4 = new DataRequest();
                        DataTable dtParams4 = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                        dynamic sendValue4 = new ExpandoObject();
                        sendValue4.USP_EM110110E10_A40 = dtParams4;
                        req4.ProcParam.sendValue = sendValue4;

                        DataResult res4 = ServerProcRequest(req4);
                        if (!res4.IsError)
                        {
                            //DB를 갔다오면 String 형식으로 받아오기 때문에, DateTime으로 Convert
                            editEqui21Grid.DataSource = res4.GetData(0).GetDataTableColumnConvert("SHOT_DT", typeof(DateTime));
                            editEqui21Grid.BestFitColumns();
                        }
                        else
                        {
                            ShowErrBox(res4.Message, res4.ErrorObject);
                        }

                        DataRequest req5 = new DataRequest();

                        DataParam datas = new DataParam();
                        datas.Add("EQUI_CD", txtEquiCd.Text.GetNullToEmpty());
                        datas.Add("FILE_CLS", "20");

                        DataTable dtParams5 = (datas as DataParam).GetDictionaryToDataTable().SetParaRename()
                                            .DataTableColumnInputData("R_CRUD", "R11");

                        dynamic sendValue5 = new ExpandoObject();
                        sendValue5.USP_QD310110L10_A10 = dtParams5;
                        req5.ProcParam.sendValue = sendValue5;

                        DataResult res5 = ServerProcRequest(req5);
                        if (!res5.IsError)
                        {
                            DataTable dtFile = res5.GetData(0).GetDataTableColumnConvert("OFF_CHK_DT", typeof(DateTime))
                                                              .GetDataTableColumnConvert("SELF_CHK_DT", typeof(DateTime))
                                                              .GetDataTableColumnConvert("NEXT_CHK_DT", typeof(DateTime))
                                                              .GetDataTableColumnConvert("EFF_STDT", typeof(DateTime))
                                                              .GetDataTableColumnConvert("EFF_ENDT", typeof(DateTime));

                            editFileList.DataSource = dtFile;
                            editFileList.BestFitColumns();

                            if (dtFile.Rows.Count > 0)
                            {
                                this.dicFileInfo.Clear();

                                foreach (DataRow row in dtFile.Rows)
                                {
                                    this.dicFileInfo.Add(row["FILE_NO"].GetNullToEmpty(), Convert.FromBase64String(row["FILE_DAT"].GetNullToEmpty()));
                                }
                            }
                        }
                        else
                        {
                            ShowErrBox(res4.Message, res4.ErrorObject);
                        }
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }

                tabbedControlGroup1.SelectedTabPageIndex = 0;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            //그리드 상태 업데이트
            editEmdtlGrid.MainGrid.MainView.PostEditor();
            editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();
            editMEmdtlGrid.MainGrid.MainView.PostEditor();
            editMEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();
            editEqui21Grid.MainGrid.MainView.PostEditor();
            editEqui21Grid.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidateeditEmdtlGrid() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtEquiMst = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10");
                DataTable dtEhstDtl = editEmdtlGrid.MainGrid.DataTable.GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("ISP_DT", typeof(DateTime)), new KeyValuePair<string, Type>("END_DT", typeof(DateTime)) }).GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("V_EQUI_CD", txtEquiCd.EditValue);
                DataTable dtMEquiMst = editMEmdtlGrid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();
                DataTable dtEqui21Dtl = editEqui21Grid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();
                DataTable dtEquiFile = editFileList.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                                        .DataTableColumnInputData("V_EQUI_CD", txtEquiCd.EditValue)
                                        .DataTableColumnInputData("V_APP_YN", "N");

                dtEquiFile.Columns.Add("V_FILE_STR");

                foreach (DataRow row in dtEquiFile.Rows)
                {
                    if (row["R_CRUD"].GetNullToEmpty() == "I10" || row["R_CRUD"].GetNullToEmpty() == "U10")
                    {
                        if (row["V_FILE_DAT"] != null)
                        {
                            row["V_FILE_STR"] = row["V_FILE_DAT"];
                        }
                    }
                }

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM110110E10_A10 = new object[] { dtEquiMst, "V_EQUI_CD" };
                sendValue.USP_EM110110E10_A20 = dtEhstDtl;
                sendValue.USP_EM110110E10_A30 = dtMEquiMst;
                sendValue.USP_EM110110E10_A40 = dtEqui21Dtl;
                sendValue.USP_QD310110L10_A10 = dtEquiFile;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)  // 그룹버튼 저장 이벤트
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        if (dtEquiFile.Rows.Count > 0 && dtEquiFile.AsEnumerable().Where(row => row["V_DTL_CLS"].GetNullToEmpty() == "21").Any())
                        {
                            for (int i = 0; i < dtEquiFile.Rows.Count; i++)
                            {
                                dtEquiFile.Rows[i]["V_FILE_NO"] = res.GetData(res.Data.Count - 1).Rows[i]["RTN_KEY"].GetNullToEmpty();
                            }

                            if (PlanDataSave(dtEquiFile) == true && NoticeDataSave(dtEquiFile) == true)
                            {
                                ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                                callback(arg, res.GetData(0).Rows[0]["RTN_KEY"]);
                            }
                            else
                            {
                                ShowMsgBox(res.GetErrorMessage());
                                callback(arg, res.GetData(0).Rows[0]["RTN_KEY"]);
                            }
                        }
                        else
                        {
                            ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                            callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                        }
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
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
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
            }
        }

        private bool NoticeDataSave(DataTable dtEquiFile)
        {
            try
            {
                DataTable dtParam = new DataTable();

                dtParam.Columns.Add("R_CRUD");
                dtParam.Columns.Add("NOTI_TITLE");
                dtParam.Columns.Add("NOTI_CONTS");
                dtParam.Columns.Add("NOTI_DT_ST");
                dtParam.Columns.Add("NOTI_DT_ED");
                dtParam.Columns.Add("FILE_NO");

                int i = 0;
                foreach (DataRow row in dtEquiFile.Rows)
                {
                    if (row["V_DTL_CLS"].GetNullToEmpty() == "21")
                    {
                        dtParam.RowAdd();
                        dtParam.Rows[i]["R_CRUD"] = row["R_CRUD"].GetNullToEmpty();
                        dtParam.Rows[i]["NOTI_TITLE"] = string.Format("검교정 성적서 갱신기간 - {0}", txtEquiNm.Text);
                        dtParam.Rows[i]["NOTI_CONTS"] = string.Format("파일번호:{0}", row["V_FILE_NO"].GetNullToEmpty());
                        dtParam.Rows[i]["NOTI_DT_ST"] = (Convert.ToDateTime(row["V_NEXT_CHK_DT"]).AddMonths(-1)).GetDateTimeConvert("yyyy-MM-dd");
                        dtParam.Rows[i]["NOTI_DT_ED"] = row["V_NEXT_CHK_DT"].GetDateTimeConvert("yyyy-MM-dd");
                        dtParam.Rows[i]["FILE_NO"] = string.Format("파일번호:{0}", row["V_FILE_NO"].GetNullToEmpty());

                        i++;
                    }
                }

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_CD310210E10_A20", dtParam.SetParaRename()));

                ReturnData rtn = ProcCall(list);

                if (rtn.success) return true;
                else return false;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }

        private bool PlanDataSave(DataTable dtEquiFile)
        {
            try
            {
                DataTable dtParams = new DataTable();
                dtParams.Columns.Add("R_CRUD");
                dtParams.Columns.Add("PLAN_ST_DT", typeof(DateTime));
                dtParams.Columns.Add("PLAN_ED_DT", typeof(DateTime));
                dtParams.Columns.Add("TITLE");
                dtParams.Columns.Add("REMK");
                dtParams.Columns.Add("LABEL");
                dtParams.Columns.Add("ALL_DAY_YN");
                dtParams.Columns.Add("ReminderInfo");
                dtParams.Columns.Add("FILE_NO");

                int i = 0;
                foreach (DataRow row in dtEquiFile.Rows)
                {
                    if (row["V_DTL_CLS"].GetNullToEmpty() == "21")
                    {
                        if (row["V_NEXT_CHK_DT"].GetNullToEmpty() == string.Empty && row["R_CRUD"].GetNullToEmpty() != "D10")
                        {
                            ShowErrBox("차기 검교정일자를 입력해주세요.");
                            return false;
                        }
                        else
                        {
                            dtParams.RowAdd();
                            dtParams.Rows[i]["R_CRUD"] = row["R_CRUD"].GetNullToEmpty();
                            dtParams.Rows[i]["PLAN_ST_DT"] = Convert.ToDateTime(row["V_NEXT_CHK_DT"]).AddMonths(-1);
                            dtParams.Rows[i]["PLAN_ED_DT"] = Convert.ToDateTime(row["V_NEXT_CHK_DT"]);
                            dtParams.Rows[i]["TITLE"] = string.Format("검교정 성적표 - {0}", txtEquiNm.Text);
                            dtParams.Rows[i]["REMK"] = row["V_FILE_NO"].GetNullToEmpty();
                            dtParams.Rows[i]["LABEL"] = 6;
                            dtParams.Rows[i]["ALL_DAY_YN"] = true;
                            dtParams.Rows[i]["ReminderInfo"] = "1.00:00:00";
                            dtParams.Rows[i]["FILE_NO"] = row["V_FILE_NO"].GetNullToEmpty();

                            i++;
                        }
                    }
                }

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_CD310410L10_A20", dtParams.SetParaRename()));

                ReturnData rtn = ProcCall(list);

                if (rtn.success) return true;
                else return false;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }

        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback) // 그룹 버튼 삭제 이벤트
        {
            if (txtEquiCd.EditValue == null)
                return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                //설비에 등록된 문서 중 승인된 문서가 있는지 먼저 확인
                DataTable dtEquiFile = editFileList.MainGrid.DataTable.SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD310110L10_A10 = dtEquiFile;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                //승인된 문서가 없을 경우에만 설비 삭제 진행
                if (errorMessages.Count == 0)
                {
                    DataTable dtPordMst = FuncEx.lcGroupToDataTable(lcGroupEdit)
                        .DataTableColumnInputData("R_CRUD", "D10");
                    DataTable dtPordDtl = editEmdtlGrid.MainGrid.DataTable.SetParaRename()
                        .DataTableColumnInputData("R_CRUD", "D10")
                        .DataTableColumnInputData("V_EQUI_CD", txtEquiCd.EditValue);
                    DataTable dtPordMDtl = editMEmdtlGrid.MainGrid.DataTable.SetParaRename()
                        .DataTableColumnInputData("R_CRUD", "D10");
                    DataTable dtPord21Dtl = editEqui21Grid.MainGrid.DataTable.SetParaRename()
                        .DataTableColumnInputData("R_CRUD", "D10");

                    dynamic sendValue2 = new ExpandoObject();

                    sendValue2.USP_EM110110E10_A10 = new object[] { dtPordMst, "V_EQUI_CD" };
                    sendValue2.USP_EM110110E10_A20 = dtPordDtl;
                    sendValue2.USP_EM110110E10_A30 = dtPordMDtl;
                    sendValue2.USP_EM110110E10_A40 = dtPord21Dtl;

                    req = new DataRequest();
                    res = new DataResult();

                    req.ProcParam.sendValue = sendValue2;
                    res = ServerProcRequest(req);

                    List<string> errorMessages2 = res.Data.GetDataErrorMessage(null, true);

                    if(errorMessages2.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, null);
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                        callback(arg, null);
                    }
                }
                else
                {
                    ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                    DataLoad(res.GetData(0).Rows[0]["RTN_KEY"].ToString());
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
        #endregion

        #region // 설비이력 HST_EMP_NM 처리구성원, HST_ORG_NM 처리조직 // 
        void gridExHst_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExHstNmFind();
            }
        }


        void gridExHst_EditValueChanged(object sender, EventArgs e)
        {
            editEmdtlGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.FocusedRowHandle, "HST_ORG_NM", null);
            }
        }

        void gridExHst_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExHstNmFind();
            }
        }

        void gridExHstNmFind()
        {
            try
            {
                editEmdtlGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editEmdtlGrid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mcd1200m, new List<object> { GlobalVar.CorpCd, editEmdtlGrid.MainGrid.GetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_EMP_NM") });

                if (data != null)
                {
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "HST_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "HST_ORG_NM", ((DataParam)data).GetValue("ORG_NM"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "HST_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "HST_ORG_NO", ((DataParam)data).GetValue("ORG_NO"));

                    editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                    editEmdtlGrid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 설비이력 CTR_EMP_NM 구성원, CTR_ORG_NM 조직 // 
        void gridExCtr_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExCtrNmFind();
            }
        }


        void gridExCtr_EditValueChanged(object sender, EventArgs e)
        {
            editEmdtlGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.FocusedRowHandle, "CTR_ORG_NM", null);
            }
        }

        void gridExCtr_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExCtrNmFind();
            }
        }

        void gridExCtrNmFind()
        {
            try
            {
                editEmdtlGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editEmdtlGrid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mcd1200m, new List<object> { GlobalVar.CorpCd, editEmdtlGrid.MainGrid.GetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "CTR_EMP_NM") });

                if (data != null)
                {
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_ORG_NM", ((DataParam)data).GetValue("ORG_NM"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_ORG_NO", ((DataParam)data).GetValue("ORG_NO"));

                    editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                    editEmdtlGrid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 설비이력 거래처코드 CTR_VEND_NO  //
        // 거래처코드 가져오기
        void gridExVendNo_EditValueChanged(object sender, EventArgs e)
        {
            editEmdtlGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.FocusedRowHandle, "CTR_VEND", null);
            }
        }

        void gridExVendNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExVendNmFind();
            }
        }

        void gridExVendNo_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExVendNmFind();
            }
        }

        void gridExVendNmFind()
        {
            try
            {
                editEmdtlGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editEmdtlGrid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1600mv2, new List<object> { GlobalVar.CorpCd, editEmdtlGrid.MainGrid.GetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "CTR_VEND_NM") });

                if (data != null)
                {
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_VEND", ((DataParam)data).GetValue("VEND_NO"));
                    editEmdtlGrid.MainGrid.SetValue(rowHandle, "CTR_VEND_NM", ((DataParam)data).GetValue("VEND_NM"));

                    editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                    editEmdtlGrid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 생산제품목록 제품명, 제품코드 //
        void gridExItem_EditValueChanged(object sender, EventArgs e)
        {
            editMEmdtlGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editMEmdtlGrid.MainGrid.SetValue(editMEmdtlGrid.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }
        void gridExItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExItemNmFind();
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
                editMEmdtlGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editMEmdtlGrid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000m, new List<object> { GlobalVar.CorpCd, editMEmdtlGrid.MainGrid.GetValue(editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "ITEM_NM") });

                if (data != null)
                {
                    editMEmdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    editMEmdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    editMEmdtlGrid.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                    editMEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();

                    editMEmdtlGrid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 설비타수이력 SHOT_EMP_NM 구성원, SHOT_ORG_NM 조직 // 
        void gridEqui21Emp_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridEqui21EmpNmFind();
            }
        }


        void gridEqui21Emp_EditValueChanged(object sender, EventArgs e)
        {
            editEqui21Grid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.FocusedRowHandle, "SHOT_ORG_NM", null);
            }
        }

        void gridEqui21Emp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridEqui21EmpNmFind();
            }
        }

        void gridEqui21EmpNmFind()
        {
            try
            {
                editEqui21Grid.MainGrid.MainView.PostEditor();
                int rowHandle = editEqui21Grid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mcd1200m, new List<object> { GlobalVar.CorpCd, editEqui21Grid.MainGrid.GetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_EMP_NM") });

                if (data != null)
                {
                    editEqui21Grid.MainGrid.SetValue(rowHandle, "SHOT_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    editEqui21Grid.MainGrid.SetValue(rowHandle, "SHOT_ORG_NM", ((DataParam)data).GetValue("ORG_NM"));
                    editEqui21Grid.MainGrid.SetValue(rowHandle, "SHOT_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));
                    editEqui21Grid.MainGrid.SetValue(rowHandle, "SHOT_ORG_NO", ((DataParam)data).GetValue("ORG_NO"));

                    editEqui21Grid.MainGrid.MainView.UpdateCurrentRow();

                    editEqui21Grid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 설비타수이력 PDIR_NO 작업지시번호 // 
        void gridEqui21Pdir_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridEqui21PdirNoFind();
            }
        }


        void gridEqui21Pdir_EditValueChanged(object sender, EventArgs e)
        {
            editEqui21Grid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.FocusedRowHandle, "PDIR_SQ", null);
                editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.FocusedRowHandle, "PSQ", null);
            }
        }

        void gridEqui21Pdir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridEqui21PdirNoFind();
            }
        }

        void gridEqui21PdirNoFind()
        {
            try
            {
                editEqui21Grid.MainGrid.MainView.PostEditor();
                int rowHandle = editEqui21Grid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetPm4000m, new List<object> { GlobalVar.CorpCd, editEqui21Grid.MainGrid.GetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "PDIR_NO").GetNullToEmpty(), editEqui21Grid.MainGrid.GetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "PDIR_SQ").GetNullToEmpty(), editEqui21Grid.MainGrid.GetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "PSQ").GetNullToEmpty() });

                if (data != null)
                {
                    string ShotCls = "";
                    ShotCls = editEqui21Grid.MainGrid.GetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CLS").GetNullToEmpty();
                    if (ShotCls != "10")
                    {
                        editEqui21Grid.MainGrid.SetValue(rowHandle, "SHOT_CNT", ((DataParam)data).GetValue("PRO_QTY").GetNullToZero());
                    }
                    editEqui21Grid.MainGrid.SetValue(rowHandle, "PDIR_NO", ((DataParam)data).GetValue("PDIR_NO").GetNullToEmpty());
                    editEqui21Grid.MainGrid.SetValue(rowHandle, "PDIR_SQ", ((DataParam)data).GetValue("PDIR_SQ").GetNullToEmpty());
                    editEqui21Grid.MainGrid.SetValue(rowHandle, "PSQ", ((DataParam)data).GetValue("PSQ").GetNullToZero());

                    editEqui21Grid.MainGrid.MainView.UpdateCurrentRow();

                    editEqui21Grid.MainGrid.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 그리드 추가, 삭제 //
        //설비이력
        void editEmdtlGrid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (lupEquiCls.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("설비분류를 먼저 선택하세요.");
                lupEquiCls.Focus();
                return;
            }
            AddNewRow();

        }
        void editEmdtlGrid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editEmdtlGrid.MainGrid.FocusedRowHandle < 0)
                return;

            editEmdtlGrid.MainGrid.MainView.DeleteRow(editEmdtlGrid.MainGrid.FocusedRowHandle);
        }
        private void AddNewRow()
        {
            editEmdtlGrid.MainGrid.MainView.PostEditor();
            editEmdtlGrid.MainGrid.MainView.AddNewRow();
            editEmdtlGrid.MainGrid.MainView.Focus();
            editEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();
            editEmdtlGrid.MainGrid.MainView.FocusedRowHandle = editEmdtlGrid.MainGrid.MainView.RowCount - 1;
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_EMP_NM", GlobalVar.EmpNm);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_EMP_NO", GlobalVar.EmpNo);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_ORG_NM", GlobalVar.OrgNm);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "HST_ORG_NO", GlobalVar.OrgNo);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "REP_TM", 0);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "EQUI_CD", txtEquiCd.EditValue);
            editEmdtlGrid.MainGrid.SetValue(editEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "EHST_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            //설비구분이 계측기 일 때만, SetEditable 부여
            if (lupEquiCls.EditValue.GetNullToEmpty() == "30")
            {
                editEmdtlGrid.MainGrid.SetEditable("ISP_DT");
                editEmdtlGrid.MainGrid.SetEditable("END_DT");
            }
            else
            {
                editEmdtlGrid.MainGrid.SetEditable(false, "ISP_DT");
                editEmdtlGrid.MainGrid.SetEditable(false, "END_DT");
            }

        }

        //설비생산제품그리드
        void editMEmdtlGrid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow2();

        }
        void editMEmdtlGrid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editMEmdtlGrid.MainGrid.FocusedRowHandle < 0)
                return;

            editMEmdtlGrid.MainGrid.MainView.DeleteRow(editMEmdtlGrid.MainGrid.FocusedRowHandle);

        }
        private void AddNewRow2()
        {
            editMEmdtlGrid.MainGrid.MainView.PostEditor();
            editMEmdtlGrid.MainGrid.MainView.AddNewRow();
            editMEmdtlGrid.MainGrid.MainView.Focus();
            editMEmdtlGrid.MainGrid.MainView.UpdateCurrentRow();
            editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle = editMEmdtlGrid.MainGrid.MainView.RowCount - 1;
            editMEmdtlGrid.MainGrid.SetValue(editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "BTNGU", "N");
            editMEmdtlGrid.MainGrid.SetValue(editMEmdtlGrid.MainGrid.MainView.FocusedRowHandle, "EQUI_CD", txtEquiCd.EditValue);
        }
        //설비타수이력
        void editEqui21Grid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (txtEquiCd.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("설비정보를 먼저 저장하세요.");
                txtEquiCd.Focus();
                return;
            }
            AddNewRow3();
        }
        void editEqui21Grid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editEqui21Grid.MainGrid.FocusedRowHandle < 0)
                return;

            editEqui21Grid.MainGrid.MainView.DeleteRow(editEqui21Grid.MainGrid.FocusedRowHandle);
        }
        private void AddNewRow3()
        {
            editEqui21Grid.MainGrid.MainView.PostEditor();
            editEqui21Grid.MainGrid.MainView.AddNewRow();
            editEqui21Grid.MainGrid.MainView.Focus();
            editEqui21Grid.MainGrid.MainView.UpdateCurrentRow();
            editEqui21Grid.MainGrid.MainView.FocusedRowHandle = editEqui21Grid.MainGrid.MainView.RowCount - 1;
            editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_EMP_NM", GlobalVar.EmpNm);
            editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_EMP_NO", GlobalVar.EmpNo);
            editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_ORG_NM", GlobalVar.OrgNm);
            editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_ORG_NO", GlobalVar.OrgNo);
            editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "EQUI_CD", txtEquiCd.EditValue);
            editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editEqui21Grid.MainGrid.SetValue(editEqui21Grid.MainGrid.MainView.FocusedRowHandle, "SHOT_CNT", 0);
        }

        //설비정보 문서 업로드
        private void EditFileList_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (this.EditMode == EditModeEnum.New)
            {
                ShowMsgBox("설비 정보 저장 후 파일을 등록할 수 있습니다.");
                return;
            }

            AddNewRow4();
            editFileList.MainGrid.BestFitColumns();
        }

        private void EditFileList_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editFileList.MainGrid.FocusedRowHandle < 0)
                return;

            editFileList.MainGrid.MainView.DeleteRow(editFileList.MainGrid.FocusedRowHandle);
            editFileList.MainGrid.PostEditor();
        }

        private void AddNewRow4()
        {
            editFileList.MainGrid.DataTable.Columns["FILE_DAT"].DataType = typeof(string);

            editFileList.MainGrid.MainView.PostEditor();
            editFileList.MainGrid.MainView.AddNewRow();
            editFileList.MainGrid.MainView.Focus();
            editFileList.MainGrid.MainView.UpdateCurrentRow();
            editFileList.MainGrid.MainView.FocusedRowHandle = editFileList.MainGrid.MainView.RowCount - 1;

            editFileList.MainGrid.SetValue(editFileList.MainGrid.MainView.FocusedRowHandle, "FILE_CLS", "20");
            editFileList.MainGrid.SetValue(editFileList.MainGrid.MainView.FocusedRowHandle, "WRT_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editFileList.MainGrid.SetValue(editFileList.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NO", GlobalVar.EmpNo);
            editFileList.MainGrid.SetValue(editFileList.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NM", GlobalVar.EmpNm);
            editFileList.MainGrid.SetValue(editFileList.MainGrid.MainView.FocusedRowHandle, "OFF_CHK_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editFileList.MainGrid.SetValue(editFileList.MainGrid.MainView.FocusedRowHandle, "SELF_CHK_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editFileList.MainGrid.SetValue(editFileList.MainGrid.MainView.FocusedRowHandle, "NEXT_CHK_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editFileList.MainGrid.SetValue(editFileList.MainGrid.MainView.FocusedRowHandle, "EFF_STDT", DateTime.Now.ToString("yyyy-MM-dd"));
            editFileList.MainGrid.SetValue(editFileList.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT", "9999-12-31");
        }
        #endregion

        #region // 그리드필수 체크 //
        private bool DataValidateeditEmdtlGrid()
        {
            try
            {
                if (editEmdtlGrid.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < editEmdtlGrid.MainGrid.MainView.DataRowCount; i++)
                    {
                        string EHST_DT = editEmdtlGrid.MainGrid.GetValue(i, "EHST_DT").ToString();
                        string HST_ORG_NO = editEmdtlGrid.MainGrid.GetValue(i, "HST_ORG_NM").ToString();
                        string HST_EMP_NO = editEmdtlGrid.MainGrid.GetValue(i, "HST_EMP_NM").ToString();
                        string HST_CLS = editEmdtlGrid.MainGrid.GetValue(i, "HST_CLS").ToString();
                        string AMT = editEmdtlGrid.MainGrid.GetValue(i, "AMT").ToString();

                        if (EHST_DT == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 이력일자를 입력하세요: ", i + 1));
                            return false;
                        }

                        if (HST_ORG_NO == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 처리조직코드명을 입력하세요.: ", i + 1));
                            return false;
                        }

                        if (HST_EMP_NO == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 처리담당자를 입력하세요.: ", i + 1));
                            return false;
                        }

                        if (HST_CLS == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 변동코드를 입력하세요.: ", i + 1));
                            return false;
                        }

                        if (AMT == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 금액을 입력하세요.: ", i + 1));
                            return false;
                        }
                    }
                }

                if (editMEmdtlGrid.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < editMEmdtlGrid.MainGrid.MainView.DataRowCount; i++)
                    {
                        string ITEM_CD = editMEmdtlGrid.MainGrid.GetValue(i, "ITEM_CD").ToString();
                        if (ITEM_CD == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 제품코드를 선택하세요: ", i + 1));
                            return false;
                        }
                    }
                }

                if (editEqui21Grid.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < editEqui21Grid.MainGrid.MainView.DataRowCount; i++)
                    {
                        string SHOT_CLS = editEqui21Grid.MainGrid.GetValue(i, "SHOT_CLS").ToString();
                        if (SHOT_CLS == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 타수구분을 선택하세요:", i + 1));
                            return false;
                        }
                    }
                }

                if(editFileList.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < editFileList.MainGrid.MainView.DataRowCount; i++)
                    {
                        var NEXT_CHK_DT = editFileList.MainGrid.GetValue(i, "NEXT_CHK_DT").GetNullToEmpty();
                        var DTL_CLS = editFileList.MainGrid.GetValue(i, "DTL_CLS").GetNullToEmpty();
                        if (NEXT_CHK_DT == "" && DTL_CLS == "21")
                        {
                            MsgBox.Show(string.Format("{0}행의 차기검교정일자를 입력해주세요", i + 1));
                            return false;
                        }
                    }
                }

                return true;
            }
            catch
            {

                return false;
            }
        }

        #endregion

        #region // 외주일때 대여업체 필수 // 

        private void lupOwnClsEditValueChanged(object sender, EventArgs e)
        {
            //if (lupOwnCls.EditValue == null)
            //{
            //    txtRntVendNo.Clear();
            //    txtRntVendNo.txtCodeNm.SetEnable(false);

            //}
            //else if (lupOwnCls.EditValue.ToString() == "20")
            //{
            //    txtRntVendNo.txtCodeNm.SetEnable(true);
            //}
            //else
            //{
            //    txtRntVendNo.Clear();
            //    txtRntVendNo.txtCodeNm.SetEnable(false);
            //}
        }
        #endregion

        private void Reportfrbtn_Click(object sender, EventArgs e)
        {
            string Equi_cd = editEmdtlGrid.MainGrid.GetValue(editEmdtlGrid.MainGrid.FocusedRowHandle, "EQUI_CD").GetNullToEmpty();
            new EM110110P10(new DataParam { { "R_CRUD", "R10" }, { "V_EQUI_CD", Equi_cd } });
        }

        private void spnQty_EditValueChanged(object sender, EventArgs e)
        {
            Decimal dQty = spnQty.EditValue.GetDecimalNullToZero();

            //음수 입력 시 0으로 초기화
            if (dQty < 0)
                spnQty.EditValue = 0;

        }
    }
}