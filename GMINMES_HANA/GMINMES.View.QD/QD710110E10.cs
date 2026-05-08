#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : QD710110E10
// Description  : CCP모니터링일지-금속검출기(모돈상사)
// Create By    : 2021-05-10 NDH
//
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////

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
using System.IO;

#endregion

namespace GMINMES.View.QD
{
    public partial class QD710110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        Image imgDat;
        #endregion

        #region Constructor
        public QD710110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridE10.ActAddClicked += gridE10_ActAddClicked;
            gridE10.ActDeleteClicked += gridE10_ActDeleteClicked;

            gridE11.ActAddClicked += gridE11_ActAddClicked;
            gridE11.ActDeleteClicked += gridE11_ActDeleteClicked;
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
            // 필수항목
            lcItemChkDt.Tag = true;
            lcItemChkEmpNo.Tag = true;

            //레이블 명칭 설정
            SetFieldNames();

            txtChkMdNo.SetEnable();

            //점검자
            txtChkEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", "CHK_EMP_NO", "CHK_EMP_NO_NM", new List<object> { GlobalVar.CorpCd, txtChkEmpNo.CodeName });
            txtChkEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtChkEmpNo.CodeId = param["EMP_NO"].ToString();
                    txtChkEmpNo.CodeName = param["EMP_NAME"].ToString();
                }
            };
            txtChkEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtChkEmpNo.CodeId = "";
                txtChkEmpNo.CodeName = "";
            };

            //조치자
            txtUpgEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", "UPG_EMP_NO", "UPG_EMP_NO_NM", new List<object> { GlobalVar.CorpCd, txtUpgEmpNo.CodeName });
            txtUpgEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtUpgEmpNo.CodeId = param["EMP_NO"].ToString();
                    txtUpgEmpNo.CodeName = param["EMP_NAME"].ToString();
                }
            };
            txtUpgEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtUpgEmpNo.CodeId = "";
                txtUpgEmpNo.CodeName = "";
            };


        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                //상단------------------------------------------------------------------
                gridE10.MainGrid.Init();
                gridE10.MainGrid.AddColumn("CHK_MD_NO", "일지번호", false);
                gridE10.MainGrid.AddColumn("CHK_MD_SQ", "순번", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("ITEM_NM", "품명", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("CHK_TT", "통과시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridE10.MainGrid.AddColumn("CHK_FE", "FE만통과", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("CHK_SUS", "SUS만통과", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("CHK_ITEM", "제품만통과", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("CHK_FE2", "FE+제품통과", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("CHK_SUS2", "SUS+제품통과", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("CHK_RESULT", "판정", HorzAlignment.Center);

                gridE10.MainGrid.SetEditable(new List<string>
                {
                    "ITEM_NM", "CHK_TT",  "CHK_FE", "CHK_SUS", "CHK_ITEM", "CHK_FE2", "CHK_SUS2", "CHK_RESULT"
                });

                //품목명, 품목코드
                gridE10.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                gridE10.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExPart_KeyDown;
                gridE10.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExPart_EditValueChanged;
                ((RepositoryItemButtonEdit)gridE10.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExPart_ButtonClick;

                //FE만통과
                DataParam param = new DataParam();
                param.Add("Y", "O");
                param.Add("N", "X");

                gridE10.MainGrid.SetRepositoryItemRadioGroup("CHK_FE", param);

                //SUS만통과
                DataParam param2 = new DataParam();
                param2.Add("Y", "O");
                param2.Add("N", "X");

                gridE10.MainGrid.SetRepositoryItemRadioGroup("CHK_SUS", param2);

                //제품만통과
                DataParam param3 = new DataParam();
                param3.Add("Y", "O");
                param3.Add("N", "X");

                gridE10.MainGrid.SetRepositoryItemRadioGroup("CHK_ITEM", param3);

                //Fe+통과
                DataParam param4 = new DataParam();
                param4.Add("Y", "O");
                param4.Add("N", "X");

                gridE10.MainGrid.SetRepositoryItemRadioGroup("CHK_FE2", param4);

                //SUS+통과
                DataParam param5 = new DataParam();
                param5.Add("Y", "O");
                param5.Add("N", "X");

                gridE10.MainGrid.SetRepositoryItemRadioGroup("CHK_SUS2", param5);

                //판정
                DataParam param6 = new DataParam();
                param6.Add("Y", "검출");
                param6.Add("N", "불검출");

                gridE10.MainGrid.SetRepositoryItemRadioGroup("CHK_RESULT", param6);



                gridE10.MainGrid.EmptyDataTableBinding(true);

                gridE10.MainGrid.SetWidth("CHK_TT", 100);
                gridE10.MainGrid.SetWidth("CHK_RESULT", 150);

                gridE10.SetToolbarVisible(true);
                gridE10.ButtonAddVisible = true;
                gridE10.ButtonAddEnabled = true;
                gridE10.ButtonDeleteVisible = true;
                gridE10.ButtonDeleteEnabled = true;
                gridE10.ButtonLinkVisible = false;
                gridE10.ButtonUnlinkVisible = false;
                gridE10.ButtonExportVisible = false;

                gridE10.MainGrid.SetRepositoryItemDateEdit("CHK_TT", "HH:mm");

                //시간 변경
                gridE10.MainGrid.Columns["CHK_TT"].ColumnEdit.EditValueChanged += gridDate_EditValueChanged;

                gridE10.MainGrid.EmptyDataTableBinding();
                gridE10.MainGrid.BestFitColumns();

                //하단------------------------------------------------------------------
                gridE11.MainGrid.Init();
                gridE11.MainGrid.AddColumn("CHK_MD_NO", "일지번호", false);
                gridE11.MainGrid.AddColumn("CHK_MD_SQ2", "순번", HorzAlignment.Center);
                gridE11.MainGrid.AddColumn("ITEM_NM", "품명", HorzAlignment.Center);
                gridE11.MainGrid.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridE11.MainGrid.AddColumn("CHK_TT_ST", "통과시작시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridE11.MainGrid.AddColumn("CHK_TT_ED", "통과종료시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridE11.MainGrid.AddColumn("CHK_OUT_YN", "이탈유무");
                gridE11.MainGrid.AddColumn("CHK_REMK", "특이사항");

                gridE11.MainGrid.SetEditable(new List<string>
                {
                    "ITEM_NM","CHK_TT_ST",  "CHK_TT_ED", "CHK_OUT_YN", "CHK_REMK"
                });


                //품목명, 품목코드
                gridE11.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                gridE11.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExPart_KeyDown2;
                gridE11.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExPart_EditValueChanged2;
                ((RepositoryItemButtonEdit)gridE11.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExPart_ButtonClick2;

                //이탈유무
                DataParam param7 = new DataParam();
                param7.Add("Y", "O");
                param7.Add("N", "X");

                gridE11.MainGrid.SetRepositoryItemRadioGroup("CHK_OUT_YN", param7);

                gridE11.MainGrid.EmptyDataTableBinding(true);

                gridE11.MainGrid.SetWidth("CHK_TT_ST", 100);
                gridE11.MainGrid.SetWidth("CHK_TT_ED", 100);
                gridE11.MainGrid.SetWidth("CHK_REMK", 250);

                gridE11.SetToolbarVisible(true);
                gridE11.ButtonAddVisible = true;
                gridE11.ButtonAddEnabled = true;
                gridE11.ButtonDeleteVisible = true;
                gridE11.ButtonDeleteEnabled = true;
                gridE11.ButtonLinkVisible = false;
                gridE11.ButtonUnlinkVisible = false;
                gridE11.ButtonExportVisible = false;

                gridE11.MainGrid.SetRepositoryItemDateEdit("CHK_TT_ST", "HH:mm");
                gridE11.MainGrid.SetRepositoryItemDateEdit("CHK_TT_ED", "HH:mm");

                //시간 변경
                gridE11.MainGrid.Columns["CHK_TT_ST"].ColumnEdit.EditValueChanged += gridDate_EditValueChanged2;

                gridE11.MainGrid.EmptyDataTableBinding();
                gridE11.MainGrid.BestFitColumns();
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
            controls.CallMethod("Clear");
            this.EditMode = Enums.EditModeEnum.New;

            dteChkDt.DateTime = DateTime.Now;
            /*
            txtLmtNm.EditValue = "○ 금속이물(Fe 3.5mmØ, SUS 5.0mmØ 이상) 불검출";
            
            memChkCycle.EditValue = "- 금속검출기 정상작동 여부 확인\r\n" +
                "- 작업시작 전, 작업 중 2시간마다, 작업종료 후\r\n" +
                "- 금속검출기에 의한 공정품 확인\r\n" +
                "- 작업 중 상시";
            memChkWay.EditValue = "○ 기기감도\r\n" +
                " 모니터링 담당자는 기기 중간에 Test piece(Fe 3.5. SUS 5.0mm Ø)를 통과시켜 검출여부를 확인하고 CCP-1P 모니터링 일지에 기록한다.\r\n" +
                "○ 제품감도\r\n" +
                " 모니터링 담당자는 제품 중앙 아래에 Test piece(Fe 3.5. STS 5.0mmØ)를 넣고 기기에 통과시켜 검출여부를 확인하고 CCP-1P 모니터링 점검표에 기록한다.\r\n" +
                "○ 통과량 및 검출량\r\n" +
                " 모니터링 담당자는 통과된 양과 검출된 양을 CCP-1P 모니터링 점검표에 기록하고 HACCP팀장에 보고한다.\r\n" +
                "※ 금속검출기는 연1회 이상 정상작동 유무 확인\r\n";
           */
            //김가현 대리 요청에 의해 금석검출기 ccp입력 문구 변경  이재로 부장님 수정(2022.06.20)
            txtLmtNm.EditValue = "○ 깐대파,깐양파 Fe 4.5mmØ SUS 4.5mmØ / 간양파,간대파 Fe 4.0mmØ SUS 4.0mmØ / 절임오이 Fe 5.0mmØ SUS 5.0mmØ";
            memChkCycle.EditValue = "- 금속검출기 정상작동 여부 확인\r\n" +
                                            "- 작업시작 전, 작업 중 2시간마다, 작업종료 후\r\n" +
                                            "- 금속검출기에 의한 공정품 확인\r\n" +
                                            "- 작업 중 상시";
            memChkWay.EditValue = "○ 기기감도\r\n" +
                                            " 모니터링 담당자는 기기 중간에 Test piece( Fe 4.5mmØ SUS 4.5mmØ / Fe 4.0mmØ SUS 4.0mmØ / Fe 5.0mmØ SUS 5.0mm Ø)를 통과시켜 검출여부를 확인하고 CCP-1P 모니터링 일지에 기록한다.\r\n" +
                                            "○ 제품감도\r\n" +
                                            " 모니터링 담당자는 제품 중앙 아래에 Test piece( Fe 4.5mmØ SUS 4.5mmØ / Fe 4.0mmØ SUS 4.0mmØ / Fe 5.0mmØ SUS 5.0mm Ø)를 넣고 기기에 통과시켜 검출여부를 확인하고 CCP-1P 모니터링 점검표에 기록한다.\r\n" +
                                            "○ 통과량 및 검출량\r\n" +
                                            " 모니터링 담당자는 통과된 양과 검출된 양을 CCP-1P 모니터링 점검표에 기록하고 HACCP팀장에 보고한다.\r\n" +
                                            "※ 금속검출기는 연1회 이상 정상작동 유무 확인\r\n";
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
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD710110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];

                        dr.lcGroupBind(lc);

                        if (!string.IsNullOrEmpty(txtChkMdNo.Text))
                        {
                            txtChkMdNo.SetEnable();
                            this.EditMode = EditModeEnum.Modify;
                        }
                        ListView_Load(dtParams.Rows[0]["V_CHK_MD_NO"].GetNullToEmpty());
                    }
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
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
            }
        }
        void ListView_Load(string ChkMdNo)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("CHK_MD_NO", ChkMdNo);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD710110E10_A20 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataTable dt = res.GetData(0);
                    gridE10.DataSource = dt;

                    DataTable dt2 = res.GetData(1);
                    gridE11.DataSource = dt2;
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
                CloseWait();
            }
        }
        #endregion


        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridE10.MainGrid.MainView.PostEditor();
            gridE10.MainGrid.MainView.UpdateCurrentRow();
            gridE11.MainGrid.MainView.PostEditor();
            gridE11.MainGrid.MainView.UpdateCurrentRow();
            if (DataValidate(lc) == false) return;
            if (gridE10tDataValidate() == false) return;
            if (gridE11tDataValidate() == false) return;


            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10");
                DataTable dtDtl = gridE10.MainGrid.DataTable.GetStateAddToDataTable()
                    .GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("CHK_TT", typeof(DateTime)) })
                    .SetParaRename();

                DataTable dtDtl2 = gridE11.MainGrid.DataTable.GetStateAddToDataTable()
                    .GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("CHK_TT_ST", typeof(DateTime)), new KeyValuePair<string, Type>("CHK_TT_ED", typeof(DateTime)) })
                    .SetParaRename();



                sendValue.USP_QD710110E10_A10 = new object[] { dtMst, "V_CHK_MD_NO" };
                sendValue.USP_QD710110E10_A20 = dtDtl.GetDataTableDateToStringConvert("yyyy-MM-dd HH:mm");
                sendValue.USP_QD710110E10_A30 = dtDtl2.GetDataTableDateToStringConvert("yyyy-MM-dd HH:mm");

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataParam data = new DataParam();
                        data.Add("CHK_MD_NO", res.GetData(0).Rows[0]["RTN_KEY"].ToString());

                        this.EditMode = Enums.EditModeEnum.Modify;
                        callback(arg, data);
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
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion

        #region DataDelete
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "D10");

                sendValue.USP_QD710110E10_A10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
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
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion
        //상단그리드
        #region // 그리드 추가, 삭제 //
        void gridE10_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }
        void gridE10_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridE10.MainGrid.FocusedRowHandle < 0)
                return;

            gridE10.MainGrid.MainView.DeleteRow(gridE10.MainGrid.FocusedRowHandle);
        }
        private void AddNewRow()
        {
            gridE10.MainGrid.MainView.PostEditor();
            gridE10.MainGrid.MainView.AddNewRow();
            gridE10.MainGrid.MainView.Focus();
            gridE10.MainGrid.MainView.UpdateCurrentRow();
            gridE10.MainGrid.MainView.FocusedRowHandle = gridE10.MainGrid.MainView.RowCount - 1;
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "CHK_MD_NO", txtChkMdNo.EditValue.GetNullToEmpty());
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "ITEM_CD", "");
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "CHK_TT", DateTime.Now.ToString("HH:mm"));
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "CHK_FE", "");
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "CHK_SUS", "");
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "CHK_ITEM", "");
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "CHK_FE2", "");
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "CHK_SUS2", "");
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "CHK_RESULT", "");

            gridE11.MainGrid.MainView.AddNewRow();
            gridE11.MainGrid.SetValue(gridE11.MainGrid.MainView.FocusedRowHandle, "CHK_TT_ST", DateTime.Now.ToString("HH:mm"));
        }
        #endregion
        //하단그리드
        #region // 그리드 추가, 삭제 //
        void gridE11_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow2();

        }
        void gridE11_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridE11.MainGrid.FocusedRowHandle < 0)
                return;

            gridE11.MainGrid.MainView.DeleteRow(gridE11.MainGrid.FocusedRowHandle);
        }
        private void AddNewRow2()
        {
            gridE11.MainGrid.MainView.PostEditor();
            gridE11.MainGrid.MainView.AddNewRow();
            gridE11.MainGrid.MainView.Focus();
            gridE11.MainGrid.MainView.UpdateCurrentRow();
            gridE11.MainGrid.MainView.FocusedRowHandle = gridE11.MainGrid.MainView.RowCount - 1;
            gridE11.MainGrid.SetValue(gridE11.MainGrid.MainView.FocusedRowHandle, "CHK_MD_NO", txtChkMdNo.EditValue.GetNullToEmpty());
            //gridE11.MainGrid.SetValue(gridE11.MainGrid.MainView.FocusedRowHandle, "CHK_TT_ST", DateTime.Now.ToString("HH:mm"));
            gridE11.MainGrid.SetValue(gridE11.MainGrid.MainView.FocusedRowHandle, "CHK_TT_ED", DateTime.Now.ToString("HH:mm"));
            gridE11.MainGrid.SetValue(gridE11.MainGrid.MainView.FocusedRowHandle, "CHK_OUT_YN", "");
        }

        #region // 필수체크 //

        private bool gridE10tDataValidate()
        {
            if (gridE10.MainGrid.RecordCount > 0)
            {
                for (int i = 0; i < gridE10.MainGrid.MainView.DataRowCount; i++)
                {
                    string ITEM_CD = gridE10.MainGrid.GetValue(i, "ITEM_CD").GetNullToEmpty();
                    string CHK_TT = gridE10.MainGrid.GetValue(i, "CHK_TT").GetNullToEmpty();
                    string CHK_FE = gridE10.MainGrid.GetValue(i, "CHK_FE").GetNullToEmpty();
                    string CHK_SUS = gridE10.MainGrid.GetValue(i, "CHK_SUS").GetNullToEmpty();
                    string CHK_ITEM = gridE10.MainGrid.GetValue(i, "CHK_ITEM").GetNullToEmpty();
                    string CHK_FE2 = gridE10.MainGrid.GetValue(i, "CHK_FE2").GetNullToEmpty();
                    string CHK_SUS2 = gridE10.MainGrid.GetValue(i, "CHK_SUS2").GetNullToEmpty();
                    string CHK_RESULT = gridE10.MainGrid.GetValue(i, "CHK_RESULT").GetNullToEmpty();


                    if (ITEM_CD == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 품목코드를 입력해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_TT == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 통과시간을 입력해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_FE == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_SUS == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_ITEM == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_FE2 == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_SUS2 == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_RESULT == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 판정결과를 선택해주세요.: ", i + 1));
                        return false;
                    }

                }
            }
            return true;

        }

        private bool gridE11tDataValidate()
        {
            if (gridE11.MainGrid.RecordCount > 0)
            {
                for (int i = 0; i < gridE11.MainGrid.MainView.DataRowCount; i++)
                {
                    string ITEM_CD = gridE11.MainGrid.GetValue(i, "ITEM_CD").GetNullToEmpty();
                    string CHK_TT_ST = gridE11.MainGrid.GetValue(i, "CHK_TT_ST").GetNullToEmpty();
                    string CHK_TT_ED = gridE11.MainGrid.GetValue(i, "CHK_TT_ED").GetNullToEmpty();
                    string CHK_OUT_YN = gridE11.MainGrid.GetValue(i, "CHK_OUT_YN").GetNullToEmpty();


                    if (ITEM_CD == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 품목코드을 입력해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_TT_ST == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 통과시작시간을 입력해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_TT_ED == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 통과종료시간를 입력해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHK_OUT_YN == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 이탈유무를 입력해주세요.: ", i + 1));
                        return false;
                    }

                }
            }
            return true;

        }

        //상단그리드

        private void gridExPart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExItemNmFind();
            }
        }

        void gridExPart_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExItemNmFind();
            }
        }

        private void gridExItemNmFind()
        {
            try
            {
                gridE10.MainGrid.MainView.PostEditor();
                int rowHandle = gridE10.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000m_Rm1000m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridE10.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    gridE10.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    gridE10.MainGrid.MainView.UpdateCurrentRow();

                    gridE11.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    gridE11.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    gridE11.MainGrid.MainView.UpdateCurrentRow();

                    gridE10.MainGrid.Focus();
                }
            }

            catch
            {
                //catch
            }
        }

        private void gridExPart_EditValueChanged(object sender, EventArgs e)
        {
            gridE10.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridE10.MainGrid.SetValue(gridE10.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }

        //날짜변경 이벤트
        private void gridDate_EditValueChanged(object sender, EventArgs e)
        {
            gridE10.MainGrid.MainView.PostEditor();
            int rowHandle = gridE10.MainGrid.FocusedRowHandle;
            gridE11.MainGrid.SetValue(rowHandle, "CHK_TT_ST", gridE10.MainGrid.GetValue(rowHandle, "CHK_TT"));
        }

        //하단그리드

        private void gridExPart_KeyDown2(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExItemNmFind2();
            }
        }

        void gridExPart_ButtonClick2(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExItemNmFind2();
            }
        }

        private void gridExItemNmFind2()
        {
            try
            {
                gridE11.MainGrid.MainView.PostEditor();
                int rowHandle = gridE11.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000m_Rm1000m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridE11.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    gridE11.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    gridE11.MainGrid.MainView.UpdateCurrentRow();

                    gridE10.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    gridE10.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    gridE10.MainGrid.MainView.UpdateCurrentRow();

                    gridE11.MainGrid.Focus();
                }
            }

            catch
            {
                //catch
            }
        }

        private void gridExPart_EditValueChanged2(object sender, EventArgs e)
        {
            gridE11.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridE11.MainGrid.SetValue(gridE11.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }

        //날짜변경 이벤트
        private void gridDate_EditValueChanged2(object sender, EventArgs e)
        {
            gridE11.MainGrid.MainView.PostEditor();
            int rowHandle = gridE11.MainGrid.FocusedRowHandle;
            gridE10.MainGrid.SetValue(rowHandle, "CHK_TT", gridE11.MainGrid.GetValue(rowHandle, "CHK_TT_ST"));
        }

        #endregion

        #region Export & Print
        protected override void ActExport()
        {
            lc.ExportToXlsx();
        }
        protected override void ActPreview()
        {
            lc.ShowPrintPreview();
        }
        protected override void ActPrint()
        {
            lc.Print();
        }
        #endregion

    }
}
#endregion