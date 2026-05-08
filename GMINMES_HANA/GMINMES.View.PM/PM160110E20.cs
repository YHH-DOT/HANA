#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM160110E20
// Description  : 추가자재요청
// Create By    : 
// Modified By  : 
//
//---------------------------------------------------------------------------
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
using System.Text.RegularExpressions;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.Util.Handler;
using GMINMES.View;
using GMINMES.View.Handler;
using GMINMES.View.PD;
using GMINMES.CL;
using DevExpress.XtraBars;

namespace GMINMES.View.PM
{
    public partial class PM160110E20 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        public PM160110E20()
        {
            InitializeComponent();

            //작업지시서 가져오는 버튼 클릭 이벤트
            btnGetPlan.Click += BtnGetPlan_Click;
            
            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            
        }

        #region // 발주처리 //
        //private void MaterialRequestControl_ButtonClick(object sender, ButtonPressedEventArgs e)
        //{
        //    bool isLot;
        //    isLot = ReqControl.isLot();
        //    if (isLot == false)
        //    {
        //        MsgBox.Show("Lot사용 불가항목입니다.");
        //        return;
        //    }

        //    DataParam data = new DataParam();
        //    data.Add("PART_CD", ReqControl.gridLink.GetValue(ReqControl.gridLink.MainView.FocusedRowHandle, "PART_CD"));
        //    data.Add("PART_RV", ReqControl.gridLink.GetValue(ReqControl.gridLink.MainView.FocusedRowHandle, "PART_RV"));
        //    data.Add("TREQ_QTY", ReqControl.gridLink.GetValue(ReqControl.gridLink.MainView.FocusedRowHandle, "TREQ_QTY"));
        //    data.Add("R_CRUD", "R10");
        //    PD110150L10 Lotform = new PD110150L10();
        //    Lotform.SetOpenFormSub(this, false, EditModeEnum.New, data);
        //    Lotform.Show();

        //    //else
        //    //{
        //    //    DataParam data = new DataParam();
        //    //    data.Add("PORD_NO", gridM11.MainGrid.GetValue(gridM11.MainGrid.MainView.FocusedRowHandle, "PORD_NO"));
        //    //    data.Add("R_CRUD", "R11");
        //    //    PM150110E20 PORDform = new PM150110E20();
        //    //    PORDform.SetOpenFormSub(this, false, EditModeEnum.Modify, data);
        //    //    PORDform.Show();
        //    //}

        //}
        private void MaterialRequestControl_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            bool isLot;

            isLot = ReqControl.isLot();
            if (isLot == false)
            {
                MsgBox.Show("Lot사용 불가항목입니다.");
                return;
            }

            DataParam data = new DataParam();

            data.Add("MTRQ_NO", ReqControl.gridLink.GetValue(ReqControl.gridLink.MainView.FocusedRowHandle, "MTRQ_NO"));
            data.Add("MTRQ_SQ", ReqControl.gridLink.GetValue(ReqControl.gridLink.MainView.FocusedRowHandle, "MTRQ_SQ"));
            data.Add("PART_CD", ReqControl.gridLink.GetValue(ReqControl.gridLink.MainView.FocusedRowHandle, "PART_CD"));
            data.Add("PART_RV", ReqControl.gridLink.GetValue(ReqControl.gridLink.MainView.FocusedRowHandle, "PART_RV"));
            data.Add("TREQ_QTY", ReqControl.gridLink.GetValue(ReqControl.gridLink.MainView.FocusedRowHandle, "TREQ_QTY"));
            data.Add("R_CRUD", "R10");
            PD110150L10 Lotform = new PD110150L10();
            Lotform.SetOpenFormSub(this, false, EditModeEnum.New, data);
            Lotform.ShowDialog();

            if (Lotform.lotinfo != 0)
            {
                ReqControl.gridLink.SetValue(ReqControl.gridLink.MainView.FocusedRowHandle, "LOT_INFO", Lotform.lotinfo);
            }
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = true,
                SaveAndClose = true,
                SaveAndNew = true,
                Delete = true,
                Confirm = false,
                Cancel = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Copy = false,
                Print = false,
                Refresh = false,
                Preview = false
            });

            if (this.MainParent.Contains("PM150150L10"))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Confirm = false,
                    Cancel = false,
                    Refresh = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    Export = false,
                    Preview = false,
                    Print = false,
                    New = false,
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Delete = false
                });
            }
        }

        protected override void InitControls()
        {
            lcItemPdirEmpNo.Tag = true;
            lcItemPdirDt.Tag = true;
            lcItemPdirCls.Tag = true;
            lcItemPdirOrgNo.Tag = true;
            lcItemPdirQty.Tag = true;
            lcItemPdStdt.Tag = true;
            lcItemPdEndt.Tag = true;
            lcItemItemPart.Tag = true;
            SetFieldNames();

            txtItemCd.SetEnable(false);
            lupSourCls.SetEnable(false);
            txtPdirNo.SetEnable(false);
            txtRouteCd.SetEnable(false);
            txtCplanNo.SetEnable(false);
            txtPlanNo.SetEnable(false);
            //txtTeamClsNm.SetEnable(false);
            txtItemRv.SetEnable(false);
            spnPdirQty.SetEnable(false);

            //제품
            txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000mv3, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd , txtItemCd.CodeName});
            txtItemCd.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    //txtTeamClsNm.EditValue = param["TEAM_CLS_NM"].GetNullToEmpty();
                    txtRouteCd.CodeId = param["ROUTE_CD"].GetNullToEmpty();
                    txtRouteCd.CodeName = param["ROUTE_NM"].GetNullToEmpty();
                    txtItemRv.EditValue = param["ITEM_RV"].GetNullToEmpty();

                    lupBomRv.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetSm3500_BOMRV, GlobalVar.CorpCd, param["ITEM_CD"].GetNullToEmpty(), param["ITEM_RV"].GetNullToEmpty());
                    lupBomRv.SetEnable(true);

                    ReqControl.DataLoad(txtPdirNo.EditValue.GetNullToEmpty(), param["ITEM_CD"].GetNullToEmpty(), param["ITEM_RV"].GetNullToEmpty(), spnPdirQty.Value.GetDecimalNullToZero());
                    
                }
            };
            txtItemCd.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtItemCd.CodeId = "";
                txtItemCd.CodeName = "";
                //txtTeamClsNm.EditValue = "";
                txtRouteCd.CodeId = "";
                txtRouteCd.CodeName = "";
                txtItemRv.EditValue = "";

                lupBomRv.Clear();
                lupBomRv.SetEnable(false);

                ReqControl.Clear();
            };

            txtPdirEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, txtPdirEmpNo.CodeName });

            txtPdirEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtPdirEmpNo.CodeId = param["EMP_NO"].ToString();
                    txtPdirEmpNo.CodeName = param["EMP_NAME"].ToString();
                    txtPdirOrgNo.CodeId = param["ORG_NO"].ToString();
                    txtPdirOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            txtPdirEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtPdirEmpNo.CodeId = "";
                txtPdirEmpNo.CodeName = "";
                txtPdirOrgNo.CodeId = "";
                txtPdirOrgNo.CodeName = "";
            };
            txtPdirOrgNo.txtCodeNm.Properties.Buttons.Clear();
            txtPdirOrgNo.txtCodeNm.SetEnable(false);

            //설비라인
            txtEquiCd.SetInit(CodeHelpTypeEnum.GetEm1000m, "EQUI_CD", "EQUI_NM", new List<object> { GlobalVar.CorpCd, txtEquiCd.CodeName });

            //금형코드
            txtMoldCd.SetInit(CodeHelpTypeEnum.GetEd1000m, "MOLD_CD", "MOLD_NM", new List<object> { GlobalVar.CorpCd, txtMoldCd.CodeName });

            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;

            lupBomRv.EditValueChanged += LupBomRv_EditValueChanged;

            spnPdirQty.ValueChanged += SpnPdirQty_ValueChanged;
            ReqControl.Init();
            //((RepositoryItemButtonEdit)ReqControl.gridLink.Columns["LOT_INFO"].ColumnEdit).ButtonClick -= MaterialRequestControl_ButtonClick;
            //((RepositoryItemButtonEdit)ReqControl.gridLink.Columns["LOT_INFO"].ColumnEdit).ButtonClick += MaterialRequestControl_ButtonClick;

            if (this.MainParent.Contains("PM150150L10"))
            {
                controls.CallMethod("SetEnable");
            }
        }
   
        protected override void InitCombo()
        {
            //지시구분
            lupPdirCls.SetDefault();
            lupPdirCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1020", GlobalVar.CorpCd);

            //지시라인
            lupLineCls.SetDefault();
            lupLineCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2040", GlobalVar.CorpCd);

            //근거구분
            lupSourCls.SetDefault();
            lupSourCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2050", GlobalVar.CorpCd);

            //BOM리비전
            lupBomRv.SetValueAndDisplayMember("BOM_RV","BOM_RV");
            lupBomRv.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetSm3500_BOMRV, GlobalVar.CorpCd, txtItemCd.EditValue.GetNullToEmpty(), txtItemRv.EditValue.GetNullToEmpty());
            lupBomRv.AddColumn("BOM_RV");
        }

        protected override void DataInit()
        {
            this.EditMode = Enums.EditModeEnum.New;
            ReqControl.ControlEnable(UserControls.Editmode.Lock);

            txtPdirNo.Clear();
            txtCplanNo.Clear();
            txtPlanNo.Clear();
            txtRemk.Clear();
            txtRouteCd.Clear();
            txtItemRv.Clear();

            txtItemCd.CodeId = null;
            txtItemCd.CodeName = null;
            txtEquiCd.CodeId = null;
            txtEquiCd.CodeName = null;
            txtMoldCd.CodeId = null;
            txtMoldCd.CodeName = null;
            lupSourCls.EditValue = "10";
            lupPdirCls.EditValue = "10";
            datPdirDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            datPdStdt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            datPdEndt.EditValue = "9999-12-31";
            txtPdirEmpNo.CodeId = GlobalVar.EmpNo;
            txtPdirEmpNo.CodeName = GlobalVar.EmpNm;
            txtPdirOrgNo.CodeId = GlobalVar.OrgNo;
            txtPdirOrgNo.CodeName = GlobalVar.OrgNm;
            spnPdirQty.EditValue = 0;
            rdoPdirTmCls.EditValue = "10";
            rdoComYn.EditValue = "N";
            //lupLineCls.EditValue = CL_PM160110E20.SetDefaultLine(GlobalVar.CorpCd);
            lupLineCls.EditValue = "00";

            btnGetPlan.Enabled = true;
            txtItemCd.SetEnable(false);
            txtItemRv.SetEnable(true);
            lupPdirCls.SetEnable(true);
            lupBomRv.SetEnable(false);

            datPdirDt.Focus();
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
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("PDIR_NO", param);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM150110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);

                        //지시시간
                        if (dr["PDIR_TM_CLS"].GetNullToEmpty() == "10")
                        {
                            rdoPdirTmCls.EditValue = "10";
                        }
                        else if (dr["PDIR_TM_CLS"].GetNullToEmpty() == "50")
                        {
                            rdoPdirTmCls.EditValue = "50";
                        }
                        else
                        {
                            rdoPdirTmCls.EditValue = "";
                        }
                        //완료여부
                        if (dr["COM_YN"].ToString() == "Y")
                        {
                            rdoComYn.EditValue = "Y";
                            controls.CallMethod("SetEnable");
                            // 라인지시만 등록 가능하게
                            lupLineCls.SetEnable(true);
                        }
                        else if (dr["COM_YN"].ToString() == "N")
                        {
                            rdoComYn.EditValue = "N";
                        }
                        else if (dr["COM_YN"].ToString() == "P")
                        {
                            rdoComYn.EditValue = "P";
                        }

                        this.EditMode = Enums.EditModeEnum.Modify;

                        datPdirDt.SetEnable(false);
                        btnGetPlan.Enabled = false;
                        txtItemCd.SetEnable(false);
                        lupPdirCls.Focus();
                        lupPdirCls.SetEnable(false);

                        lupBomRv.DataSource = res.GetData(0);
                        lupBomRv.SetEnable(false);

                        //하단 그리드 자재정보 데이터 로드
                        ReqControl.DataLoad(txtPdirNo.Text, txtItemCd.EditValue.GetNullToEmpty(), txtItemRv.EditValue.GetNullToEmpty(), spnPdirQty.EditValue.GetDecimalNullToZero());
                        //((RepositoryItemButtonEdit)ReqControl.gridLink.Columns["LOT_INFO"].ColumnEdit).ButtonClick -= MaterialRequestControl_ButtonClick;
                        //((RepositoryItemButtonEdit)ReqControl.gridLink.Columns["LOT_INFO"].ColumnEdit).ButtonClick += MaterialRequestControl_ButtonClick;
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
                CloseWait();
            }
        }
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (RouteCdValidate() == false) return;
            if (ReqControl.ValidateData() != string.Empty)
            {
                MessageBox.Show(ReqControl.ValidateData());
                return;
            }

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();                

                DataTable dtSave = new DataTable();
                dtSave = FuncEx.lcGroupToDataTable(lcGroupEdit);
                string pdir_no = dtSave.Rows[0]["V_PDIR_NO"].ToString(); 
                
                ReqControl.DataSave(pdir_no);

                ApplyYnUpdate("Y");

                callback(arg, pdir_no);

                ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.              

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

        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPM3000M = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM160110E20_A10 = dtPM3000M;


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        MessageBox.Show("삭제되었습니다");

                        //삭제는 DB에서 처리하기로
                        //ApplyYnUpdate("N");

                        DataLoad(null);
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
            }
        }

        #endregion

        #region // RouteCdValidate //
        private bool RouteCdValidate()
        {
            try
            {
                string ITEM_CD = txtItemCd.EditValue.GetNullToEmpty();
                string ROUTE_CD = txtRouteCd.EditValue.GetNullToEmpty();
                string sPdirNo = txtPdirNo.EditValue.GetNullToEmpty();
                if (ITEM_CD != "")
                {
                    if (ROUTE_CD == "")
                    {
                        MsgBox.Show("품목의 라우팅정보가 없습니다.");
                        return false;
                    }
                }
                if (sPdirNo == "")
                {
                    MsgBox.Show("작업지시를 선택해주세요");
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region 기존 작업지시서 가져오는 이벤트
        private void BtnGetPlan_Click(object sender, EventArgs e)
        {
            try
            {   
                object data = null;
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPM3000mv1, new List<object> { GlobalVar.CorpCd });

                string bomCd = string.Empty;
                string bomRv = string.Empty;

                if (data != null)
                {
                    bomCd = ((DataParam)data).GetValue("BOM_CD").GetNullToEmpty();
                    bomRv = ((DataParam)data).GetValue("BOM_RV").GetNullToEmpty();

                    txtPdirNo.Text = ((DataParam)data).GetValue("PDIR_NO").GetNullToEmpty();
                    txtItemCd.CodeId = ((DataParam)data).GetValue("ITEM_CD");
                    txtItemCd.CodeName = ((DataParam)data).GetValue("ITEM_NM");
                    txtItemRv.EditValue = ((DataParam)data).GetValue("ITEM_RV");
                    txtRouteCd.CodeId = ((DataParam)data).GetValue("ROUTE_CD");
                    txtRouteCd.CodeName = ((DataParam)data).GetValue("ROUTE_NM");
                    txtPlanNo.EditValue = ((DataParam)data).GetValue("PLAN_NO");
                    txtEquiCd.CodeId = ((DataParam)data).GetValue("EQUI_CD");
                    txtEquiCd.CodeName = ((DataParam)data).GetValue("EQUI_NM");
                    txtMoldCd.CodeId = ((DataParam)data).GetValue("MOLD_CD");
                    txtMoldCd.CodeName = ((DataParam)data).GetValue("MOLD_NM");

                    DataTable dt = new DataTable();
                    dt.Columns.Add("BOM_CD");
                    dt.Columns.Add("BOM_RV");

                    DataRow row = dt.NewRow();
                    row["BOM_CD"] = bomCd;
                    row["BOM_RV"] = bomRv;

                    dt.Rows.Add(row);

                    lupBomRv.DataSource = dt;
                    ReqControl.DataLoad_Add(txtPdirNo.EditValue.GetNullToEmpty(), txtItemCd.CodeId.GetNullToEmpty(), txtItemRv.EditValue.GetNullToEmpty(), spnPdirQty.EditValue.GetDecimalNullToZero(), bomRv);
                    ReqControl.EditInit();

                    lupLineCls.EditValue = ((DataParam)data).GetValue("LINE_CLS");
                    spnPdirQty.EditValue = ((DataParam)data).GetValue("QTY");
                    txtPdirNo.EditValue = ((DataParam)data).GetValue("PDIR_NO");
                    //근거구분 계획
                    lupSourCls.EditValue = "30";

                    //ReqControl.DataLoad(txtPdirNo.EditValue.GetNullToEmpty(), txtItemCd.CodeId.GetNullToEmpty(), txtItemRv.EditValue.GetNullToEmpty(), spnPdirQty.EditValue.GetIntNullToZero(),bomRv);
                }
            }
            catch (Exception ex)
            {

                ShowErrBox(ex);
            }
        }
        #endregion

        #region 지시여부 업데이트
        public void ApplyYnUpdate(string param)
        {
            DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                                .DataTableColumnInputData("R_CRUD", "U11")
                                .DataTableColumnInputData("V_APPLY_YN", param);

            List<SendDataV2> list = new List<SendDataV2>();
            list.Add(new SendDataV2("USP_SM350110L10_A10", dtParams));

            ReturnData rtn = ProcCall(list);

            if (!rtn.success)
            {
                ShowErrBox(rtn.errorMessage);
            }
        }
        #endregion

        #region 이벤트 처리
        private void LupBomRv_EditValueChanged(object sender, EventArgs e)
        {
            //ReqControl.DataLoad(txtPdirNo.EditValue.GetNullToEmpty(), txtItemCd.CodeId.GetNullToEmpty(), txtItemRv.EditValue.GetNullToEmpty(), spnPdirQty.EditValue.GetIntNullToZero(),((LookUpEditEx)sender).Text);
        }

        private void SpnPdirQty_ValueChanged(object sender, EventArgs e)
        {
            decimal PdirQty = ((SpinEditEx)sender).EditValue.GetDecimalNullToZero();

            ReqControl.setQty(PdirQty);
        }

        #endregion
    }
}