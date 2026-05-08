#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD110110E10
// Description  : 품목등록 
// Create By    : 2014.02.11. Park Hyun Ju
//
//-----------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;
using System.Globalization;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid;
using DevExpress.XtraBars;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.View.Controls;
using GMINMES.View.ZipCode;
using GMINMES.View.Handler;
using GMINMES.View.GridControls;
using GMINMES.Util;
using GMINMES.Util.Resources;
using GMINMES.CL;
using System.IO;

namespace GMINMES.View.PD
{
    public partial class PD110110E10 : BaseForm
    {

        #region Member
        Control[] controls = null;
        Dictionary<string, byte[]> dicFileInfo = new Dictionary<string, byte[]>();
        #endregion
        #region Constructor
        public PD110110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //품목구분 이벤트
            lupItemmCls.EditValueChanged += LupItemmCls_EditValueChanged;
            //품목코드 자동생성 이벤트
            chkAutoGen.CheckedChanged += ChkAutoYn_CheckedChanged;
            chkInsYn.CheckedChanged += ChkInsYn_CheckedChanged;
            //하단 제품정보 파일 업로드 버튼 이벤트
            fileListView.ActAddClicked += FileListView_ActAddClicked;
            fileListView.ActDeleteClicked += FileListView_ActDeleteClicked;

            this.Shown += (sender, args) =>
            {
                SetFieldNames();
            };


            lupItem1Cls.EditValueChanged += (object sender, EventArgs e) =>
            {
                if (lupItem1Cls.Focused == true)
                {
                    lupItem2Cls.DataSource = null;

                    if (lupItem1Cls.EditValue.GetNullToEmpty() == "")
                    {
                        lupItem2Cls.DataSource = null;
                    }
                    else
                    {
                        DataTable dt = lupItem2Cls.Tag as DataTable;
                        if (dt != null)
                        {
                            var rowFilter = dt.AsEnumerable()
                                .Where(row => row["CD_V1"].GetNullToEmpty() == lupItem1Cls.EditValue.GetNullToEmpty());
                            if (rowFilter.Any())
                            {
                                lupItem2Cls.DataSource = rowFilter.CopyToDataTable();
                            }
                        }
                    }
                    lupItem2Cls.EditValue = "";
                }

                else return;
            };

        }

        private void LupItem1Cls_EditValueChanged(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            lupItem2Cls.DataSource = null;
            
            if (lupItem1Cls.EditValue.GetNullToEmpty() == "")
            {
                lupItem2Cls.DataSource = null;
            }
            else
            {
                DataTable dt = lupItem2Cls.Tag as DataTable;
                if (dt != null)
                {
                    var rowFilter = dt.AsEnumerable()
                        .Where(row => row["CD_V1"].GetNullToEmpty() == lupItem1Cls.EditValue.GetNullToEmpty());
                    if (rowFilter.Any())
                    {
                        lupItem2Cls.DataSource = rowFilter.CopyToDataTable();
                    }
                }
            }
            lupItem2Cls.EditValue = "";
        }

        #region 이벤트
        private void FileListView_ActDeleteClicked(object sender, ItemClickEventArgs e)
        {
            if (fileListView.MainGrid.FocusedRowHandle < 0)
                return;

            fileListView.MainGrid.MainView.DeleteRow(fileListView.MainGrid.FocusedRowHandle);
            fileListView.MainGrid.PostEditor();
        }

        private void FileListView_ActAddClicked(object sender, ItemClickEventArgs e)
        {
            if (this.EditMode == EditModeEnum.New)
            {
                ShowMsgBox("제품 정보 저장 후 파일을 등록할 수 있습니다.");
                return;
            }

            AddNewRow();
            fileListView.MainGrid.BestFitColumns();
        }

        private void AddNewRow()
        {
            fileListView.MainGrid.DataTable.Columns["FILE_DAT"].DataType = typeof(string);

            fileListView.MainGrid.MainView.PostEditor();
            fileListView.MainGrid.MainView.AddNewRow();
            fileListView.MainGrid.MainView.Focus();
            fileListView.MainGrid.MainView.UpdateCurrentRow();
            fileListView.MainGrid.MainView.FocusedRowHandle = fileListView.MainGrid.MainView.RowCount - 1;

            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "FILE_CLS", "50");
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "WRT_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NO", GlobalVar.EmpNo);
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NM", GlobalVar.EmpNm);
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "EFF_STDT", DateTime.Now.ToString("yyyy-MM-dd"));
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT", "9999-12-31");
        }

        private void ChkInsYn_CheckedChanged(object sender, EventArgs e)
        {
            lupInsCd.Enabled = ((CheckEditEx)sender).Checked;
        }

        private void ChkAutoYn_CheckedChanged(object sender, EventArgs e)
        {
            if (this.EditMode != EditModeEnum.New)
                return;

            lcItemItemCd.Enabled = !chkAutoGen.Checked;

            if (chkAutoGen.Checked)
            {
                txtItemCd.Text = string.Empty;
                lcItemItemCd.Tag = false;
            }
            else
            {
                lcItemItemCd.Tag = true;
            }

            SetFieldNames();
        }
        #endregion

        void txtPstlCd_ZipCodeChanged(object obj)
        {
            if (obj != null)
            {
                //txtAddr.EditValue = ((DataParam)obj).GetValue("ADDR1");
                //txtAddrDtl.EditValue = ((DataParam)obj).GetValue("ADDR2");
            }
        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Confirm = false,
                Refresh = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Preview = false,
                Print = false,
                Cancel = false,
                Delete = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            lcItemItemCd.Tag = true;
            lcItemItemNm.Tag = true;
            lcItemItemmCls.Tag = true;
            lcItemItem1Cls.Tag = true;
            lcItemItem2Cls.Tag = true;
            lcItemItem3Cls.Tag = true;
            lcItemUnitCls.Tag = true;
            lcItemUseYn.Tag = true;
            lcItemTeamCls.Tag = true;
            lcItemRouteCd.Tag = true;
            lcItemItemSize.Tag = true;
            lcItemPackCls.Tag = true;
            lcItemItemRv.Tag = true;

            txtDataRegnt.SetEnable();
            txtDataRegdt.SetEnable();

            //유효기간 숫자3자리까지
            txtProjNo.SetFormat2("###");

            spnItemPri.SetFormat("n2");
            spnItemPri.ButtonHide();

            //spnPackCnt.SetFormat("n0");
            //spnPackCnt.ButtonHide();

            spnSafeQty.SetFormat("n0");
            spnSafeQty.ButtonHide();

            spnPartsCnt.SetFormat("n0");
            spnPartsCnt.ButtonHide();

            spnBoxpCnt.SetFormat("n0");
            spnBoxpCnt.ButtonHide();

            spnSetSec.SetFormat("n0");
            spnSetSec.ButtonHide();

            spnStdSec.SetFormat("n0");
            spnStdSec.ButtonHide();

            spnStdRate.SetFormat("n2");
            spnStdRate.ButtonHide();

            spnMoqOrdQty.SetFormat("n0");
            spnMoqOrdQty.ButtonHide();

            spnMinOrdQty.SetFormat("n0");
            spnMinOrdQty.ButtonHide();

            spnWgt.SetFormat("n4");
            spnDim.SetFormat("n4");
            spnLth.SetFormat("n4");
            spnThi.SetFormat("n4");
            spnCbmH.SetFormat("n4");
            spnCbmV.SetFormat("n4");
            spnCbmT.SetFormat("n4");
            spnCbm.SetFormat("n4");

            //대표제품코드
            txtUpItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtUpItemCd.CodeName });
            txtUpItemCd.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {

                    lupTeamCls.EditValue = param["TEAM_CLS"].GetNullToEmpty();
                    txtItemNm.EditValue = param["ITEM_NM"].GetNullToEmpty();
                    txtItemSize.EditValue = param["ITEM_SIZE"].GetNullToEmpty();
                    txtSubSize.EditValue = param["SUB_SIZE"].GetNullToEmpty();
                    lupWacd.EditValue = param["WACD"].GetNullToEmpty();
                    lupUnitCls.EditValue = param["UNIT_CLS"].GetNullToEmpty();
                    lupBoxNo.EditValue = param["BOX_NO"].GetNullToEmpty();
                    spnBoxpCnt.EditValue = param["BOXP_CNT"].GetIntNullToZero();
                    txtDrwNo.EditValue = param["DRW_NO"].GetNullToEmpty();
                    txtLocaNo.EditValue = param["LOCA_NO"].GetNullToEmpty();
                    lupItemmCls.EditValue = param["ITEMM_CLS"].GetNullToEmpty();
                }
            };
            //레시피번호(기존 도면번호)
            txtDrwNo.SetInit(CodeHelpTypeEnum.GetPd1300m, "DRW_NO", "DRW_NM", new List<object> { GlobalVar.CorpCd, txtUpItemCd.CodeName });

            ////납품업체명
            //txtObtCustNo.SetInit(CodeHelpTypeEnum.GetCd1600m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtObtCustNo.CodeName });
            //라우팅코드
            txtRouteCd.SetInit(CodeHelpTypeEnum.GetCd4000mProcCd, "ID", "NM", new List<object> { "PM2010", GlobalVar.CorpCd, txtRouteCd.CodeName });
            //모델코드
            //txtModelCd.SetInit(CodeHelpTypeEnum.GetCd4000m, "ID", "NM", new List<object> { "PD1140", GlobalVar.CorpCd, txtModelCd.CodeName });


            //회사별 컨트롤 커스터마이징
            txtProjNo.Visible = CL_PD110110E10.SetControlVisible(GlobalVar.CorpCd);
            txtRemk.Visible = CL_PD110110E10.SetControlVisible(GlobalVar.CorpCd);
            chkAutoGen.Checked = CL_PD110110E10.SetDefaultChkAuto(GlobalVar.CorpCd);

            chkInsYn.Checked = false;
            chkLotYn.Checked = true;
            chkStoMgYn.Checked = true;
            chkSetYn.Checked = false;
            lupInsCd.Enabled = false;
        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //제품구분
                lupItemmCls.SetDefault();
                lupItemmCls.SetNullText("선택");
                lupItemmCls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                lupItemmCls.DataSource = (lupItemmCls.Tag as DataTable).Copy();
                if (lupItemmCls.RowCount > 0) lupItemmCls.SelectedIndex = 1;


                //대분류
                lupItem1Cls.SetDefault();
                lupItem1Cls.SetNullText("선택");
                lupItem1Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1020", GlobalVar.CorpCd);
                lupItem1Cls.DataSource = (lupItem1Cls.Tag as DataTable).Copy();
                if (lupItem1Cls.RowCount > 0) lupItem1Cls.SelectedIndex = 1;

                //중분류
                lupItem2Cls.SetDefault();
                lupItem2Cls.SetNullText("선택");
                lupItem2Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1030", GlobalVar.CorpCd);
                lupItem2Cls.DataSource = (lupItem2Cls.Tag as DataTable).Copy();
                if (lupItem2Cls.RowCount > 0) lupItem2Cls.SelectedIndex = 1;

                //소분류
                lupItem3Cls.SetDefault();
                lupItem3Cls.SetNullText("선택");
                lupItem3Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1040", GlobalVar.CorpCd);
                lupItem3Cls.DataSource = (lupItem3Cls.Tag as DataTable).Copy();
                if (lupItem3Cls.RowCount > 0) lupItem3Cls.SelectedIndex = 1;

                //단위
                lupUnitCls.SetDefault();
                lupUnitCls.SetNullText("선택");
                lupUnitCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CJ1210", GlobalVar.CorpCd);
                if (lupUnitCls.RowCount > 0) lupUnitCls.SelectedIndex = 1;

                //포장단위
                lupPackCls.SetDefault();
                lupPackCls.SetNullText("선택");
                lupPackCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CJ1220", GlobalVar.CorpCd);
                if (lupPackCls.RowCount > 0) lupPackCls.SelectedIndex = 1;

                //지역구분
                lupRegnCls.SetDefault();
                lupRegnCls.SetNullText("선택");
                lupRegnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1060", GlobalVar.CorpCd);
                if (lupRegnCls.RowCount > 0) lupRegnCls.SelectedIndex = 1;

                //고객바코드확인
                lupPosiCls.SetDefault();
                lupPosiCls.SetNullText("선택");
                lupPosiCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1070", GlobalVar.CorpCd);
                if (lupPosiCls.RowCount > 0) lupPosiCls.SelectedIndex = 1;

                //창고
                lupWacd.SetDefault();
                lupWacd.SetNullText("선택");
                lupWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
                if (lupWacd.RowCount > 0) lupWacd.SelectedIndex = 1;

                //제품등록 확장_단가계산방식(2017-08-09)
                lupUprCls.SetDefault();
                lupUprCls.SetNullText("선택");
                lupUprCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1310", GlobalVar.CorpCd);
                if (lupUprCls.RowCount > 0) lupUprCls.SelectedIndex = 1;

                //생산과 
                lupTeamCls.SetDefault();
                lupTeamCls.SetNullText("선택");
                lupTeamCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
                if (lupTeamCls.RowCount > 0) lupTeamCls.SelectedIndex = 1;

                //전용박스코드
                lupBoxNo.SetDefault();
                lupBoxNo.SetNullText("선택");
                lupBoxNo.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1420", GlobalVar.CorpCd);
                lupBoxNo.DataSource = (lupBoxNo.Tag as DataTable).Copy();
                if (lupBoxNo.RowCount > 0) lupBoxNo.SelectedIndex = 1;

                //도장코드
                lupColorCd.SetDefault();
                lupColorCd.SetNullText("선택");
                lupColorCd.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1410", GlobalVar.CorpCd);
                lupColorCd.DataSource = (lupColorCd.Tag as DataTable).Copy();
                if (lupColorCd.RowCount > 0) lupColorCd.SelectedIndex = 1;

                //입고검사코드
                lupInsCd.SetDefault();
                lupInsCd.SetNullText("선택");
                lupInsCd.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1050", GlobalVar.CorpCd);
                lupInsCd.DataSource = (lupInsCd.Tag as DataTable).Copy();
                if (lupInsCd.RowCount > 0) lupInsCd.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        protected override void InitGrid()
        {
            try
            {
                gridUnit.Init();
                gridUnit.AddColumn("CD_NM", "단위종류");
                gridUnit.AddColumn("UNIT_CD", "단위코드", false);
                gridUnit.AddColumn("UNIT_NM_CD", "단위명코드", false);
                gridUnit.AddColumn("UNIT_NM", "단위명");
                gridUnit.AddColumn("UNIT_QTY", "단위수량");
                gridUnit.AddColumn("UNIT_CLS", "단위구분", false);
                gridUnit.AddColumn("ITEM_CD", "품목코드", false);
                gridUnit.AddColumn("ITEM_RV", "품목리비전", false);
                this.gridUnit.SetEditable(new List<string>
                {
                   "UNIT_NM","UNIT_QTY"
                });

                //단위명 버튼
                gridUnit.SetRepositoryItem("UNIT_NM", new RepositoryItemButtonEdit());
                //gridUnit.Columns["UNIT_NM"].ColumnEdit.KeyDown += gridExUnitNm_KeyDown;
                gridUnit.Columns["UNIT_NM"].ColumnEdit.EditValueChanged += gridExUnitNm_EditValueChanged;
                ((RepositoryItemButtonEdit)gridUnit.Columns["UNIT_NM"].ColumnEdit).ButtonClick += gridExUnitNm_ButtonClick;


                gridUnit.BestFitColumns();

                editPrdtGrid.MainGrid.Init();
                editPrdtGrid.ButtonLinkVisible = false;
                editPrdtGrid.ButtonUnlinkVisible = false;
                editPrdtGrid.ButtonExportVisible = false;
                editPrdtGrid.MainGrid.AddColumn("ITEM_CD");
                editPrdtGrid.MainGrid.AddColumn("ITEM_RV");
                editPrdtGrid.MainGrid.AddColumn("SQ");
                editPrdtGrid.MainGrid.AddColumn("IMG_CLS");
                editPrdtGrid.MainGrid.AddColumn("IMG_DAT");
                editPrdtGrid.MainGrid.AddColumn("FILE_NM");


                editPrdtGrid.MainGrid.SetRepositoryItemLookUpEdit("IMG_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD1350", GlobalVar.CorpCd, editPrdtGrid.MainGrid.GetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "IMG_CLS") });
                editPrdtGrid.MainGrid.SetRepositoryItemImage("IMG_DAT");

                editPrdtGrid.ActAddClicked += (object sender, ItemClickEventArgs e) =>
                {
                    if (this.EditMode == EditModeEnum.New)
                    {
                        ShowMsgBox("저장 후 이미지를 등록할 수 있습니다.");

                        return;
                    }

                    else
                    {
                        editPrdtGrid.MainGrid.AddNewRowEx();
                        editPrdtGrid.MainGrid.BestFitColumns();
                    }
                };

                editPrdtGrid.ActDeleteClicked += (object sender, ItemClickEventArgs e) =>
                {
                    if (editPrdtGrid.MainGrid.FocusedRowHandle < 0)
                        return;

                    editPrdtGrid.MainGrid.MainView.DeleteRow(editPrdtGrid.MainGrid.FocusedRowHandle);
                    editPrdtGrid.MainGrid.PostEditor();
                };

                editPrdtGrid.MainGrid.SetVisible(false, "ITEM_CD", "SQ", "ITEM_RV");

                editPrdtGrid.MainGrid.SetEditable(true, "IMG_CLS", "IMG_DAT");

                editPrdtGrid.MainGrid.SetWidth("IMG_CLS", 100);

                editPrdtGrid.MainGrid.MainView.Columns["IMG_CLS"].Tag = ValiType.Require;
                editPrdtGrid.MainGrid.MainView.Columns["IMG_DAT"].Tag = ValiType.Require;

                (editPrdtGrid.MainGrid.MainView.Columns["IMG_DAT"].ColumnEdit as RepositoryItemImageEdit).ButtonClick += (object sender, ButtonPressedEventArgs e) =>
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
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.FocusedRowHandle, "IMG_DAT", Bitmap.FromFile(ofd.FileName));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.FocusedRowHandle, "FILE_NM", Path.GetFileName(ofd.FileName));
                                editPrdtGrid.BestFitColumns();
                            }

                        }
                        catch (Exception ex)
                        {
                            MsgBox.ErrorShow(ex);
                        }
                    }
                };


                editPrdtGrid.MainGrid.EmptyDataTableBinding();
                editPrdtGrid.MainGrid.DataTable.Columns["IMG_DAT"].DataType = typeof(Image);
                editPrdtGrid.MainGrid.BestFitColumns();

                fileListView.MainGrid.Init();
                fileListView.ButtonLinkVisible = false;
                fileListView.ButtonUnlinkVisible = false;
                fileListView.ButtonExportVisible = false;

                fileListView.MainGrid.AddColumn("CORP_CD", "회사코드", false);
                fileListView.MainGrid.AddColumn("FILE_NO", "파일번호");
                fileListView.MainGrid.AddColumn("FILE_CLS", "파일구분", false);
                fileListView.MainGrid.AddColumn("DTL_CLS", "파일구분");
                fileListView.MainGrid.AddColumn("FILE_NM", "파일명");
                fileListView.MainGrid.AddColumn("FILE_DAT", "파일데이터",false);
                fileListView.MainGrid.AddColumn("FILE_BTN", "파일선택");
                fileListView.MainGrid.AddColumn("APP_YN", "승인여부", false);
                fileListView.MainGrid.AddColumn("REMK", "비고");
                fileListView.MainGrid.AddColumn("WRT_DT", "작성일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                fileListView.MainGrid.AddColumn("WRT_EMP_NO", "작성자", false);
                fileListView.MainGrid.AddColumn("WRT_EMP_NM", "작성자명");
                fileListView.MainGrid.AddColumn("EFF_STDT", "유효시작일", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                fileListView.MainGrid.AddColumn("EFF_ENDT", "유효종료일", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                fileListView.MainGrid.AddColumn("BUTTON_DOWNLOAD", "다운로드", HorzAlignment.Center);

                fileListView.MainGrid.SetRepositoryItemButtonEdit("FILE_BTN", true, "파일선택", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/open_16x16.png"));
                fileListView.MainGrid.SetEditable("FILE_BTN");

                fileListView.MainGrid.SetRepositoryItemDateEdit("EFF_STDT", "d");
                fileListView.MainGrid.SetRepositoryItemDateEdit("EFF_ENDT", "d");

                fileListView.MainGrid.SetRepositoryItemButtonEdit("BUTTON_DOWNLOAD", true, "파일 다운로드", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/download_16x16.png"));
                fileListView.MainGrid.SetEditable("BUTTON_DOWNLOAD");

                fileListView.MainGrid.SetRepositoryItemLookUpEdit("DTL_CLS", "CD", "CD_NM", CodeHelpTypeEnum.GetCd4000m_Qd1000,
                                        new List<object> { GlobalVar.CorpCd, "50" });

                fileListView.MainGrid.SetEditable(true, "FILE_BTN", "REMK", "EFF_STDT", "EFF_ENDT", "DTL_CLS");

                #region 파일 업로드 버튼 클릭 이벤트
                ((RepositoryItemButtonEdit)fileListView.MainGrid.MainView.Columns["FILE_BTN"].ColumnEdit).ButtonClick += (sender, e) =>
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

                            fileListView.MainGrid.SetValue(fileListView.MainGrid.FocusedRowHandle, "FILE_NM", Path.GetFileName(ofd.FileName));
                            fileListView.MainGrid.SetValue(fileListView.MainGrid.FocusedRowHandle, "FILE_DAT", Convert.ToBase64String(file_dat));
                            fileListView.BestFitColumns();
                        }

                    }
                    catch (Exception ex)
                    {
                        MsgBox.ErrorShow("파일 업로드 중 오류발생", ex);
                    }
                };
                #endregion

                #region 파일 다운로드 버튼 클릭 이벤트
                ((RepositoryItemButtonEdit)fileListView.MainGrid.MainView.Columns["BUTTON_DOWNLOAD"].ColumnEdit).ButtonClick += (sender, args) =>
                {
                    var file_no = fileListView.MainGrid.GetValue(fileListView.MainGrid.FocusedRowHandle, "FILE_NO").GetNullToEmpty();
                    if (file_no != string.Empty)
                    {
                        SaveFileDialog saveFileDialog1 = new SaveFileDialog();

                        saveFileDialog1.Filter = "All files (*.*)|*.*";
                        saveFileDialog1.FilterIndex = 2;
                        saveFileDialog1.FileName = fileListView.MainGrid.GetValue(fileListView.MainGrid.FocusedRowHandle, "FILE_NM").GetNullToEmpty();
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
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

            fileListView.MainGrid.EmptyDataTableBinding(true);
            fileListView.MainGrid.BestFitColumns();
        }


        #region DataInit
        protected override void DataInit()
        {

            editPrdtGrid.Clear();

            txtItemCd.Clear();
            txtItemNm.Clear();
            txtItemRv.Clear();
            txtUpItemCd.Clear();
            txtObtCustNo.Clear();
            txtCustItemCd.Clear();
            txtModelCd.Clear();
            txtDuznItemCd.Clear();
            txtSubSize.Clear();
            txtDrwNo.Clear();
            spnBoxpCnt.EditValue = 0;
            txtLocaNo.Clear();
            txtProjNo.Clear();
            txtRemk.Properties.MaxLength = 100;
            if(lupItemmCls.EditValue.GetNullToEmpty() != "30")
            {
                txtRouteCd.SetDefaultInit(CodeHelpTypeEnum.GetCd4000mProcCd, "ID", "NM", new List<object> { "PM2010", GlobalVar.CorpCd, txtRouteCd.CodeName });
            }
            lupBoxNo.EditValue = "0000";
            lupItem1Cls.SelectedIndex = 1;
            lupItem2Cls.SelectedIndex = 1;
            lupItem3Cls.SelectedIndex = 1;
            //콤보박스 초기세팅은 InitCombo()에서 처리.
            //비즈니스 로직때만 적용하여 사용할 것.
            //lupPackCls.EditValue = "90";
            //lupRegnCls.EditValue = "10";
            //lupPosiCls.EditValue = "90";
            //lupWacd.EditValue = "10";
            //lupTeamCls.EditValue = "00";
            //lupUprCls.EditValue = "90";
            //lupUnitCls.EditValue = "30";

            lupColorCd.EditValue = "0000";
            txtItemSize.Clear();
            spnItemPri.EditValue = 1;
            //spnPackCnt.EditValue = 1;
            spnSafeQty.EditValue = 0;
            spnPartsCnt.EditValue = 0;

            chkUseYn.Checked = true;
            chkColorYn.Checked = false;
            chkInsYn.Checked = false;
            chkStoMgYn.Checked = true;
            chkSetYn.Checked = false;
            chkLotYn.Checked = true;

            chkUseYn.EditValue = "Y";
            chkColorYn.EditValue = "N";
            chkInsYn.EditValue = "N";
            chkStoMgYn.EditValue = "Y";
            chkSetYn.EditValue = "N";
            chkLotYn.EditValue = "Y";

            //TODO : 자동채번 회사별로 디폴트값 다르게 CL lib
            DataRequest req = new DataRequest(); ;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("CORP_CD", GlobalVar.CorpCd);
            data.Add("R_CRUD", "R10");

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            dynamic sendValue = new ExpandoObject();
            sendValue.USP_PD110110E10_A30 = dtParams;
            req.ProcParam.sendValue = sendValue;

            res = ServerProcRequest(req);

            DataTable dtUnit = res.GetData(0);

            gridUnit.DataSource = dtUnit;
            gridUnit.BestFitColumns();

            this.EditMode = Enums.EditModeEnum.New;

            chkAutoGen.Enabled = true;
            lupItemmCls.SetEnable(true);
            txtItemRv.SetEnable(true);
            txtItemCd.SetEnable(true);
            txtItemCd.Focus();
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                DataInit();
                return;
            }

            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                this.EditMode = EditModeEnum.Modify;
                req = new DataRequest();

                //Edit모드로 들어오면 제품코드/제품구분/리비전은 Disable
                txtItemCd.SetEnable(false);
                txtItemRv.SetEnable(false);


                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("R_CRUD", "R10");
                data.Add("ITEM_CD", (param as DataParam)["ITEM_CD"]);
                data.Add("ITEM_RV", (param as DataParam)["ITEM_RV"]);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();

                sendValue.USP_PD110110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataRow dr = res.GetData(0).Rows[0];
                    dr.lcGroupBind(lc);
                    txtUpItemCd.CodeId = dr["UP_ITEM_CD"];
                    txtUpItemCd.CodeName = dr["UP_ITEM_NM"];
                    txtRouteCd.CodeId = dr["ROUTE_CD"];
                    txtRouteCd.CodeName = dr["ROUTE_NM"];
                    txtDrwNo.CodeId = dr["DRW_NO"];
                    txtDrwNo.CodeName = dr["DRW_NM"];
                    spnStdRate.EditValue = dr["STD_RATE"].GetDecimalNullToZero() * 100; //표시는 % 저장은 실제값이라 * 100


                    DataTable dtImage = res.GetData(1);
                    dtImage.Columns.Add("IMG_DAT", typeof(Image));

                    foreach (DataRow row in dtImage.Rows)
                    {
                        row["IMG_DAT"] = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty());
                    }

                    editPrdtGrid.DataSource = dtImage;
                    editPrdtGrid.BestFitColumns();

                    DataTable dtUnit = res.GetData(2);

                    gridUnit.DataSource = dtUnit;
                    gridUnit.BestFitColumns();

                    if (!string.IsNullOrEmpty(txtItemCd.Text))
                    {
                        this.EditMode = EditModeEnum.Modify;
                        chkAutoGen.Enabled = false;
                        lupTeamCls.Focus();
                    }
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }


                DataRequest req2 = new DataRequest();

                DataTable dtItemFile = (data as DataParam).GetDictionaryToDataTable()
                                        .DataTableColumnInputData("FILE_CLS", "50").SetParaRename();

                dynamic sendValue2 = new ExpandoObject();
                sendValue2.USP_QD310110L10_A10 = dtItemFile;

                req2.ProcParam.sendValue = sendValue2;
                DataResult res2 = ServerProcRequest(req2);
                if (!res2.IsError)
                {
                    DataTable dtFile = res2.GetData(0).GetDataTableColumnConvert("EFF_STDT", typeof(DateTime))
                                                      .GetDataTableColumnConvert("EFF_ENDT", typeof(DateTime));

                    fileListView.DataSource = dtFile;
                    fileListView.BestFitColumns();

                    if (dtFile.Rows.Count > 0)
                    {
                        this.dicFileInfo.Clear();

                        foreach (DataRow row in dtFile.Rows)
                        {
                            this.dicFileInfo.Add(row["FILE_NO"].GetNullToEmpty(), Convert.FromBase64String(row["FILE_DAT"].GetNullToEmpty()));
                        }
                    }
                }
                tabbedControlGroup1.SelectedTabPageIndex = 0;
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

        #region DataSave
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            editPrdtGrid.MainGrid.MainView.PostEditor();
            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();
            gridUnit.MainGrid.MainView.PostEditor();
            gridUnit.MainGrid.MainView.UpdateCurrentRow();
            fileListView.MainGrid.MainView.PostEditor();
            fileListView.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DataValidate(editPrdtGrid.MainGrid) == false) return;

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            ReturnData rtn;
            try
            {
                string strR_CRUD = "I10";

                req = new DataRequest();

                if (this.EditMode == EditModeEnum.Modify)
                {
                    strR_CRUD = "U10";
                }

                DataTable dtPD1000M = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", strR_CRUD)
                                        .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                                        .DataTableColumnInputData("V_STD_RATE", spnStdRate.EditValue.GetDecimalNullToZero() / 100); // 표시는 %, 저장은 실제값이므로 /100
                DataTable dtSub = editPrdtGrid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename().Copy();
                DataTable dtFile = fileListView.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                                        .DataTableColumnInputData("V_ITEM_CD", txtItemCd.EditValue)
                                        .DataTableColumnInputData("V_ITEM_RV", txtItemRv.EditValue)
                                        .DataTableColumnInputData("V_APP_YN", "N");

                if (!dtSub.Columns.Contains("V_IMG_STR"))
                {
                    dtSub.Columns.Add("V_IMG_STR");
                }

                foreach (DataRow row in dtSub.Rows)
                {
                    row["V_ITEM_CD"] = dtPD1000M.Rows[0]["V_ITEM_CD"].GetNullToEmpty();
                    row["V_ITEM_RV"] = dtPD1000M.Rows[0]["V_ITEM_RV"].GetNullToEmpty();
                    row["V_IMG_STR"] = FuncEx.ImageToString(row["V_IMG_DAT"] as Image);
                }

                dtFile.Columns.Add("V_FILE_STR");

                foreach (DataRow row in dtFile.Rows)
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
                sendValue.USP_PD110110E10_A10 = dtPD1000M;
                sendValue.USP_PD110110E10_A20 = dtSub;
                sendValue.USP_QD310110L10_A10 = dtFile;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        DataParam param = new DataParam();
                        if (res.GetData(0).Rows.Count > 0)
                        {
                            param.Add("ITEM_CD", res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                            param.Add("ITEM_RV", res.GetData(0).Rows[0]["RTN_OTHERS"].ToString());
                        }

                        txtItemCd.EditValue = param["ITEM_CD"].ToString();
                        txtItemRv.EditValue = param["ITEM_RV"].ToString();

                        //단위저장 20.07.22 GHR 추가                        
                        //그리드값 저장
                        List<SendDataV2> dlist = new List<SendDataV2>();
                        //dlist.Add(new SendDataV2("USP_PD110110E10_A30", dtParams));
                        DataTable gridUnitSave1 = (DataTable)gridUnit.DataTable;
                        DataTable gridUnitSave2 = (DataTable)gridUnit.DataTable.GetStateAddToDataTable();
                        DataTable gridLinkClone = new DataTable();
                        if (gridUnitSave2.Rows.Count != 0)
                        {
                            gridLinkClone = gridUnitSave2.Clone();
                            if (this.EditMode == EditModeEnum.New)
                            {
                                gridLinkClone.DataTableColumnInputData("R_CRUD", "I10");
                            }
                            else
                            {
                                gridLinkClone.DataTableColumnInputData("R_CRUD", "U10");
                            }
                            foreach (DataRow row in gridUnitSave2.Rows)
                            {
                                gridLinkClone.Rows.Add(row.ItemArray);
                                dlist.Add(new SendDataV2("USP_PD110110E10_A30", gridLinkClone.DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                                                                              .DataTableColumnInputData("ITEM_CD", param["ITEM_CD"].ToString())
                                                                              .DataTableColumnInputData("ITEM_RV", param["ITEM_RV"].ToString())
                                                                              //.DataTableColumnInputData("UNIT_CD", param["UNIT_CD"].ToString())
                                                                              .SetParaRename()
                                                                                              ));
                            }
                        }
                        else
                        {
                            gridLinkClone = null;
                            foreach (DataRow row in gridUnitSave1.Rows)
                            {
                                if (row["UNIT_CD"].ToString() == "" || row["UNIT_CD"].ToString() == "0")
                                {
                                    gridLinkClone = gridUnitSave1.Clone();
                                    gridLinkClone.Rows.Add(row.ItemArray);
                                    dlist.Add(new SendDataV2("USP_PD110110E10_A30", gridLinkClone.DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                                                                                  .DataTableColumnInputData("ITEM_CD", param["ITEM_CD"].ToString())
                                                                                  .DataTableColumnInputData("ITEM_RV", param["ITEM_RV"].ToString())
                                                                                  .DataTableColumnInputData("R_CRUD", "I10")
                                                                                  .SetParaRename()
                                                                                                  ));
                                }
                            }
                        }
                        if (dlist.Count != 0)
                        {
                            rtn = ProcCall(dlist);

                            if (!rtn.success)
                            {
                                throw new Exception("단위저장실패");
                            }
                        }
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, param);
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

        #region DataDelete
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            DataRequest reqFile = null;
            DataResult resFile = null;

            ShowWait();

            try
            {
                req = new DataRequest();

                DataTable dtPD1000M = FuncEx.lcGroupToDataTable(lcGroupBase).DataTableColumnInputData("R_CRUD", "D10")
                                      .DataTableColumnInputData("ITEM_CD", txtItemCd.Text.GetNullToEmpty())
                                      .DataTableColumnInputData("ITEM_RV", txtItemRv.Text.GetNullToEmpty()).SetParaRename();
                DataTable dtFile = fileListView.MainGrid.DataTable.SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110110E10_A10 = dtPD1000M;
                //sendValue.USP_QD310110L10_A10 = dtFile;  //로직 분리 상위 에러 없을시 하위 처리


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);    

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        if (dtFile.Rows.Count == 0)
                        {
                            ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

                            DataInit();
                        }
                        else
                        {

                            reqFile = new DataRequest();
                            dynamic sendValueFile = new ExpandoObject();
                            sendValueFile.USP_QD310110L10_A10 = dtFile;
                            reqFile.ProcParam.sendValue = sendValueFile;

                            resFile = ServerProcRequest(reqFile);    //로직 분리 상위 에러 없을시 하위 처리

                            if (!resFile.IsError)
                            {
                                if (resFile.GetErrorNumber() == 0)
                                {
                                    ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

                                    DataInit();
                                }
                                else
                                {
                                    ShowErrBox(resFile.GetErrorMessage());
                                }
                            }
                            else
                            {
                                ShowErrBox(resFile.Message, resFile.ErrorObject);
                            }
                        }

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
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                if (reqFile != null) { reqFile.Dispose(); reqFile = null; }
                if (resFile != null) { resFile.Dispose(); resFile = null; }
                CloseWait();
            }
        }
        #endregion

        //도장사용 시 도장코드 able 및 상위제품코드 필수 지정
        //private void lupItemmCls_EditValueChanged(object sender, EventArgs e)
        //{
        //    if (lupItemmCls.EditValue.GetNullToEmpty() == "10")
        //    {

        //    }
        //    else
        //    {

        //    }
        //    SetFieldNames();
        //}

        private void LupItemmCls_EditValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lupItemmCls.EditValue.GetNullToEmpty()))
            {
                if (lupItemmCls.EditValue.GetNullToEmpty() == "30")     //원자재
                {
                    txtRouteCd.SetEnable(false);
                    txtRouteCd.CodeId = "";
                    txtRouteCd.CodeName = "";
                    txtRouteCd.EditValue = "";

                    lcItemRouteCd.Tag = false;
                }

                else
                {
                    txtRouteCd.SetEnable(true);
                    txtRouteCd.SetDefaultInit(CodeHelpTypeEnum.GetCd4000mProcCd, "ID", "NM", new List<object> { "PM2010", GlobalVar.CorpCd, txtRouteCd.CodeName });
                    lcItemRouteCd.Tag = true;
                }
            }

            SetFieldNames();
        }

        #region 단위명 버튼 이벤트
        private void gridExUnitNm_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExUnitNmFind();
            }
        }
        private void gridExUnitNm_EditValueChanged(object sender, EventArgs e)
        {
            gridUnit.PostEditor();
        }

        //private void gridExUnitNm_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        gridExUnitNmFind();
        //    }
        //}

        private void gridExUnitNmFind()
        {
            try
            {
                gridUnit.PostEditor();
                int rowHandle = gridUnit.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCJ1210_UNITNM,
                       new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridUnit.SetValue(rowHandle, "UNIT_NM_CD", ((DataParam)data).GetValue("UNIT_NM_CD").GetNullToEmpty());
                    gridUnit.SetValue(rowHandle, "UNIT_NM", ((DataParam)data).GetValue("UNIT_NM").GetNullToEmpty());

                    gridUnit.MainView.UpdateCurrentRow();
                    gridUnit.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region 로트 관리 여부 확인
        //private bool CheckLotYN()
        //{
        //    if (chkLotYn.Checked == true && spnPackCnt.EditValue.GetIntNullToZero() <= 0)
        //    {
        //        ShowErrBox("로트 사이즈는 0 이상이여야 합니다.");
        //        return false;
        //    }

        //    else return true;
        //}
        #endregion
    }
}