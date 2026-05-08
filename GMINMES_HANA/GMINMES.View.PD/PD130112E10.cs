#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD130112E10
// Description  : 도면대장테스트
// Create By    : 2019.07.08 김범식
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
using System.Reflection;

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

#endregion

namespace GMINMES.View.PD
{
    public partial class PD130112E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PD130112E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            editListView.ActAddClicked += editListView_ActAddClicked;
            editListView.ActDeleteClicked += editListView_ActDeleteClicked;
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
            lcItemDrwNo.Tag = true;
            lcItemDrwNm.Tag = true;
            lcItemWgtCls.Tag = true;
            lcItemAplModel.Tag = true;

            //레이블 명칭 설정
            SetFieldNames();

            txtDataRegnt.SetEnable();
            txtDataRegdt.SetEnable();
            spnWgt.SetFormat("n4");
            spnWgt.Properties.Buttons.Clear();

            txtDrwNo.Focus();

            //사업부 
            lupAplModel.SetDefault();
            lupAplModel.SetNullText("선택");
            lupAplModel.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
            if (lupAplModel.RowCount > 0) lupAplModel.SelectedIndex = 0;

        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                editListView.MainGrid.Init();
                editListView.MainGrid.AddColumn("DRW_NO", "도면번호", false);
                editListView.MainGrid.AddColumn("DRW_SQ", "도번순번", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("ASS_CLS", "등록구분", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("DRAW_EMP", "제도자", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("DESN_EMP", "설계자", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("CHEK_EMP", "검도자", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("ASSI_EMP", "승인자", HorzAlignment.Center);
                editListView.MainGrid.AddColumn("ASSI_DT", "승인일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                editListView.MainGrid.AddColumn("CHNG_CONT", "변경내용");
                editListView.MainGrid.AddColumn("REMK", "비고");
                editListView.MainGrid.AddColumn("BTNGU", "버튼구분", false);

                //변동코드
                editListView.MainGrid.SetRepositoryItemLookUpEdit("ASS_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD1430", GlobalVar.CorpCd, editListView.MainGrid.GetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ASS_CLS") });

                editListView.MainGrid.Editable = true;
                editListView.ButtonLinkVisible = false;
                editListView.ButtonDeleteVisible = true;
                editListView.ButtonAddVisible = true;
                editListView.ButtonUnlinkVisible = false;
                editListView.ButtonExportVisible = false;

                editListView.MainGrid.SetEditable(new List<string>
                {
                     "ASS_CLS",  "ASSI_DT", "DRAW_EMP", "DESN_EMP", "CHEK_EMP", "ASSI_EMP"
                    , "REMK", "ASSI_DT", "CHNG_CONT"
                });

                editListView.MainGrid.SetWidth("ASSI_DT", 120);
                editListView.MainGrid.SetWidth("CHNG_CONT", 130);
                editListView.MainGrid.SetWidth("REMK", 130);
                editListView.MainGrid.EmptyDataTableBinding(true);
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
                //지역구분
                lupWgtCls.SetDefault();
                lupWgtCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CJ1230", GlobalVar.CorpCd);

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
            txtDrwNo.Focus();
            this.EditMode = Enums.EditModeEnum.New;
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
            ReturnData rtn = null;

            try
            {
                req = new DataRequest();

                List<SendDataV2> list = new List<SendDataV2>();

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename();

                list.Add(new SendDataV2("USP_PD130112E10_A10", dtParams.DataTableColumnInputData("R_CRUD", "R10")));

                rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataSet ds = new DataSet();
                    for (var i = 0; i < rtn.data.Count(); i++)
                    {
                        ds.Tables.Add(rtn.data.GetData(i));
                    }

                    if (rtn.data.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = rtn.data.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);
                        if (!string.IsNullOrEmpty(txtDrwNo.Text))
                        {
                            txtDrwNo.SetEnable();
                            txtDrwNm.Focus();
                            this.EditMode = EditModeEnum.Modify;
                        }
                        ListView_Load(dtParams.Rows[0]["V_DRW_NO"].GetNullToEmpty());
                    }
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
                if (req != null) { req.Dispose(); req = null; }
                if (rtn != null) { rtn.Dispose(); rtn = null; }
            }
        }
        void ListView_Load(string DrwNo)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("DRW_NO", DrwNo);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD130110E10_A11 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    editListView.DataSource = res.GetData(0).GetDataTableColumnConvert("ASSI_DT", typeof(DateTime));
                    editListView.BestFitColumns();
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
            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.UpdateCurrentRow();
            if (DataValidate(lc) == false) return;
            if (editListViewtDataValidate() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_DEL_YN", "N");
                DataTable dtDtl = editListView.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();

                sendValue.USP_PD130110E10_A10 = new object[] { dtMst, "V_DRW_NO" };
                sendValue.USP_PD130110E10_A11 = dtDtl;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataParam data = new DataParam();
                        data.Add("DRW_NO", res.GetData(0).Rows[0]["RTN_KEY"].ToString());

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

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "D10")
                    .DataTableColumnInputData("V_DEL_YN", "Y");

                sendValue.USP_PD130110E10_A10 = dtMst;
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

        #region // 그리드 추가, 삭제 //
        void editListView_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }
        void editListView_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editListView.MainGrid.FocusedRowHandle < 0)
                return;

            editListView.MainGrid.MainView.DeleteRow(editListView.MainGrid.FocusedRowHandle);

        }
        private void AddNewRow()
        {
            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.AddNewRow();
            editListView.MainGrid.MainView.Focus();
            editListView.MainGrid.MainView.UpdateCurrentRow();
            editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "BTNGU", "N");
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "DRW_NO", txtDrwNo.EditValue.GetNullToEmpty());
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ASSI_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "ASS_CLS", "10");


        }
        #endregion

        #region // 필수체크 //

        private bool editListViewtDataValidate()
        {
            if (editListView.MainGrid.RecordCount > 0)
            {
                for (int i = 0; i < editListView.MainGrid.MainView.DataRowCount; i++)
                {
                    string ASS_CLS = editListView.MainGrid.GetValue(i, "ASS_CLS").GetNullToEmpty();
                    string DRAW_EMP = editListView.MainGrid.GetValue(i, "DRAW_EMP").GetNullToEmpty();
                    string DESN_EMP = editListView.MainGrid.GetValue(i, "DESN_EMP").GetNullToEmpty();
                    string CHEK_EMP = editListView.MainGrid.GetValue(i, "CHEK_EMP").GetNullToEmpty();
                    string ASSI_EMP = editListView.MainGrid.GetValue(i, "ASSI_EMP").GetNullToEmpty();
                    string ASSI_DT = editListView.MainGrid.GetValue(i, "ASSI_DT").GetNullToEmpty();


                    if (ASS_CLS == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 등록구분을 선택해주세요.: ", i + 1));
                        return false;
                    }
                    if (DRAW_EMP == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 제도자를 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHEK_EMP == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 설계자를 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHEK_EMP == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 검도자를 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (ASSI_EMP == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 승인자를 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (ASSI_DT == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 승인일자를 기입해주세요.: ", i + 1));
                        return false;
                    }


                }
            }
            return true;

        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                PD130112E10 form = new PD130112E10();
                form.SetOpenFormSub(this, false, EditModeEnum.Modify, data);
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region ActNew
        protected override void ActNew()
        {
            this.EditMode = EditModeEnum.New;
            DataInit();
            txtDrwNo.Focus();
            txtDrwNo.ReadOnly = false;
        }
        #endregion

        protected override void ActSaveAndNew()
        {
            DataSave(MethodBase.GetCurrentMethod().Name, DataCallback);
            this.EditMode = EditModeEnum.New;
            DataInit();
            txtDrwNo.Focus();
            txtDrwNo.ReadOnly = false;
        }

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