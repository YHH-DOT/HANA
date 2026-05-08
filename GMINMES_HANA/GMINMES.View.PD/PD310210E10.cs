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
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors.Controls;

namespace GMINMES.View.PD
{
    public partial class PD310210E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        string strLchk = "1";
        #endregion

        public PD310210E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            editPrdtGrid.ActAddClicked += editPrdtGrid_ActAddClicked;
            editPrdtGrid.ActDeleteClicked += editPrdtGrid_ActDeleteClicked;

            editPrdtGrid.MainGrid.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
            {
                string org = (editPrdtGrid.MainGrid.MainView.DataSource as DataView).Table.Rows[editPrdtGrid.MainGrid.MainView.FocusedRowHandle]["ISEDIT"].GetNullToEmpty();

                if (org == "N" && (
                    editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "QTY"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "UPR"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "AMT"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "PORD_NO"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "PART_CD_NM"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "BTY"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "INS_DT"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "INS_EMP_NO"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "INS_DECI_CLS"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "RET_CLS"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "RET_DT"
                    || editPrdtGrid.MainGrid.MainView.FocusedColumn.FieldName == "RET_EMP_NO"
                    ))
                {
                    e.Cancel = true;
                }

            };

            lueEiobCls.EditValueChanged += (object sender, EventArgs e) =>
            {
                lueEiobCls.SetEnable(false);
            };

        }
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = true,
                SaveAndClose = true,
                SaveAndNew = false,
                Cancel = false,
                Delete = true,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Copy = false,
                Print = false,
                Refresh = false,
                Preview = false
            });

            if (this.MainParent.Contains("PD310150L10"))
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
            //lcItemVendCd.Tag = true;
            lcItemEiobDt.Tag = true;
            lcItemWacd.Tag = true;
            lcItemEiobTyp.Tag = true;
            lcItemEiobCls.Tag = true;
            //lcItemEiobNm.Tag = true;
            lcItemEiobOrgNo.Tag = true;
            lcItemEiobEmpNo.Tag = true;

            SetFieldNames();

            txtEiobNo.SetEnable(false);

            //사원,부서 선택
            fteEiobEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, fteEiobEmpNo.CodeName });
            fteEiobEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    fteEiobEmpNo.CodeId = param["EMP_NO"].ToString();
                    fteEiobEmpNo.CodeName = param["EMP_NAME"].ToString();
                    ftxEiobOrgNo.CodeId = param["ORG_NO"].ToString();
                    ftxEiobOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            fteEiobEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                fteEiobEmpNo.CodeId = "";
                fteEiobEmpNo.CodeName = "";
                ftxEiobOrgNo.CodeId = "";
                ftxEiobOrgNo.CodeName = "";
            };
            ftxEiobOrgNo.txtCodeNm.Properties.Buttons.Clear();
            ftxEiobOrgNo.txtCodeNm.SetEnable(false);

            /*
            RepositoryItemSpinEdit editor = new RepositoryItemSpinEdit();
            editor.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            editor.Mask.EditMask = "###-###";
            editor.Mask.UseMaskAsDisplayFormat = true;
            */

            //lueEiobCls.EditValueChanged += lueMiobCls_EditValueChanged;


            dteEiobDt.EditValue = System.DateTime.Now.ToShortDateString();
            this.EditMode = Enums.EditModeEnum.Modify;

            controls.CallMethod("SetEnable");
        }

        protected override void InitCombo()
        {

            //전표종류
            lueEiobTyp.SetDefault();
            lueEiobTyp.SetNullText("선택");
            lueEiobTyp.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1120", GlobalVar.CorpCd);
            if (lueEiobTyp.RowCount > 0) lueEiobTyp.SelectedIndex = 0;
            lueEiobTyp.SetEnable();

            //수불구분
            lueEiobCls.SetDefault();
            lueEiobCls.SetNullText("선택");
            lueEiobCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1300", GlobalVar.CorpCd);
            if (lueEiobCls.RowCount > 0) lueEiobCls.SelectedIndex = 0;

            //창고
            lupWacd.SetDefault();
            lupWacd.SetNullText("선택");
            lupWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
            if (lupWacd.RowCount > 0) lupWacd.SelectedIndex = 0;

        }
        protected override void InitGrid()
        {
            try
            {
                editPrdtGrid.MainGrid.Init();
                editPrdtGrid.MainGrid.AddColumn("CORP_CD", "회사코드", false);
                editPrdtGrid.MainGrid.AddColumn("EIOB_NO", "수불번호", false);
                editPrdtGrid.MainGrid.AddColumn("EIOB_SQ", "수불순번", false);
                editPrdtGrid.MainGrid.AddColumn("EIOB_DT", "수불일자", false);

                editPrdtGrid.MainGrid.AddColumn("EDIR_NO", "발주전표번호", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("EDIR_SQ", "발주전표순번", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("ITEM_NM", "제품명");
                editPrdtGrid.MainGrid.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("RQTY", "발주수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                editPrdtGrid.MainGrid.AddColumn("OQTY", "기입고수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                editPrdtGrid.MainGrid.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                editPrdtGrid.MainGrid.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
                editPrdtGrid.MainGrid.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                editPrdtGrid.MainGrid.AddColumn("BTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                editPrdtGrid.MainGrid.AddColumn("REMK", "비고");
                editPrdtGrid.MainGrid.AddColumn("ISEDIT", "ISEDIT", false);

                //editPrdtGrid.MainGrid.AddColumn("INS_DT", "검사일자", HorzAlignment.Center);
                editPrdtGrid.MainGrid.MainView.AddColumn("INS_DT", "검사일자", HorzAlignment.Center, FormatType.DateTime, "d");
                editPrdtGrid.MainGrid.AddColumn("INS_EMP_NO", "검사자", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("INS_DECI_CLS", "최종판정", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("RET_CLS", "반출구분", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("RET_DT", "반출일자", HorzAlignment.Center);
                editPrdtGrid.MainGrid.AddColumn("RET_EMP_NO", "반출자", HorzAlignment.Center);

                editPrdtGrid.MainGrid.SetRepositoryItemSpinEdit("QTY", "n0", null, true);
                editPrdtGrid.MainGrid.SetRepositoryItemSpinEdit("UPR", "n2", null, true);
                editPrdtGrid.MainGrid.SetRepositoryItemSpinEdit("AMT", "n2", null, true);
                editPrdtGrid.MainGrid.SetRepositoryItemSpinEdit("BTY", "n0", null, true);


                //자재수불상세등록
                //editPrdtGrid.MainGrid.SetRepositoryItem("SN", new RepositoryItemButtonEdit());
                //((RepositoryItemButtonEdit)editPrdtGrid.MainGrid.Columns["SN"].ColumnEdit).TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
                //((RepositoryItemButtonEdit)editPrdtGrid.MainGrid.Columns["SN"].ColumnEdit).ButtonClick += gridExSn_ButtonClick;

                editPrdtGrid.MainGrid.CellValueChanged += editPrdtGrid_CellValueChanged;

                //editPrdtGrid.MainGrid.AddColumn("SN", "S/N등록");

                #region RepositoryItemLookUpEdit
                //검사자
                DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1400m, GlobalVar.CorpCd);
                RepositoryItemLookUpEdit crdtLvlTp = new RepositoryItemLookUpEdit() { DataSource = dt, DisplayMember = "NM", ValueMember = "ID" };
                crdtLvlTp.Columns.AddRange(new LookUpColumnInfo[]
                    {
                    new LookUpColumnInfo("ID"),
                    new LookUpColumnInfo("NM", DomainResourceHandler.GetFieldName("검사자"))
                    });
                crdtLvlTp.Columns["ID"].Visible = false;
                crdtLvlTp.NullText = "선택";
                editPrdtGrid.MainGrid.Columns["INS_EMP_NO"].ColumnEdit = crdtLvlTp;
                #endregion

                #region RepositoryItemLookUpEdit
                //반출자
                //DataTable dt2 = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1400m, GlobalVar.CorpCd);
                RepositoryItemLookUpEdit crdtLvlTp2 = new RepositoryItemLookUpEdit() { DataSource = dt, DisplayMember = "NM", ValueMember = "ID" };
                crdtLvlTp2.Columns.AddRange(new LookUpColumnInfo[]
                    {
                    new LookUpColumnInfo("ID"),
                    new LookUpColumnInfo("NM", DomainResourceHandler.GetFieldName("반출자"))
                    });
                crdtLvlTp2.Columns["ID"].Visible = false;
                crdtLvlTp2.NullText = "선택";
                editPrdtGrid.MainGrid.Columns["RET_EMP_NO"].ColumnEdit = crdtLvlTp2;

                #endregion

                #region RepositoryItemLookUpEdit
                //최종판정
                dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1130", GlobalVar.CorpCd);
                RepositoryItemLookUpEdit crdtLvlTp3 = new RepositoryItemLookUpEdit() { DataSource = dt, DisplayMember = "NM", ValueMember = "ID" };
                crdtLvlTp3.Columns.AddRange(new LookUpColumnInfo[]
                    {
                    new LookUpColumnInfo("ID"),
                    new LookUpColumnInfo("NM", DomainResourceHandler.GetFieldName("최종판정"))
                    });
                crdtLvlTp3.Columns["ID"].Visible = false;
                crdtLvlTp3.NullText = "선택";
                editPrdtGrid.MainGrid.Columns["INS_DECI_CLS"].ColumnEdit = crdtLvlTp3;


                #endregion

                #region RepositoryItemLookUpEdit
                //반출구분
                dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1140", GlobalVar.CorpCd);
                RepositoryItemLookUpEdit crdtLvlTp4 = new RepositoryItemLookUpEdit() { DataSource = dt, DisplayMember = "NM", ValueMember = "ID" };
                crdtLvlTp4.Columns.AddRange(new LookUpColumnInfo[]
                    {
                    new LookUpColumnInfo("ID"),
                    new LookUpColumnInfo("NM", DomainResourceHandler.GetFieldName("반출구분"))
                    });
                crdtLvlTp4.Columns["ID"].Visible = false;
                crdtLvlTp4.NullText = "선택";
                editPrdtGrid.MainGrid.Columns["RET_CLS"].ColumnEdit = crdtLvlTp4;
                #endregion

                //editPrdtGrid.MainGrid.ShowFooter = true;
                editPrdtGrid.MainGrid.SetRepositoryItemDateEdit("INS_DT", "d");
                editPrdtGrid.MainGrid.SetRepositoryItemDateEdit("RET_DT", "d");

                editPrdtGrid.MainGrid.EmptyDataTableBinding(true);
                editPrdtGrid.MainGrid.BestFitColumns();

                

                editPrdtGrid.MainGrid.Editable = true;
                editPrdtGrid.ButtonLinkVisible = false;
                editPrdtGrid.ButtonUnlinkVisible = false;
                editPrdtGrid.ButtonExportVisible = false;

                editPrdtGrid.MainGrid.SetEditable(new List<string>
                {
                    "BTY", "INS_DT", "INS_EMP_NO", "INS_DECI_CLS", "RET_CLS", "RET_DT", "RET_EMP_NO"
                });


                editPrdtGrid.MainGrid.SetWidth("ITEM_NM", 150);
                editPrdtGrid.MainGrid.SetWidth("ITEM_CD", 80);
                editPrdtGrid.MainGrid.SetWidth("QTY", 80);
                editPrdtGrid.MainGrid.SetWidth("UPR", 90);
                editPrdtGrid.MainGrid.SetWidth("AMT", 100);
                editPrdtGrid.MainGrid.SetWidth("BTY", 80);
                editPrdtGrid.MainGrid.SetWidth("REMK", 150);
                editPrdtGrid.MainGrid.SetWidth("EDIR_NO", 120);
                editPrdtGrid.MainGrid.SetWidth("INS_EMP_NO", 100);
                editPrdtGrid.MainGrid.SetWidth("RET_EMP_NO", 100);
                //editPrdtGrid.MainGrid.SetWidth("SN", 50);

                editPrdtGrid.MainGrid.MainView.Columns["QTY"].Tag = true;
                editPrdtGrid.MainGrid.MainView.Columns["UPR"].Tag = true;
                editPrdtGrid.MainGrid.MainView.Columns["AMT"].Tag = true;

                editPrdtGrid.MainGrid.MainView.Columns["INS_DECI_CLS"].Tag = true;
                editPrdtGrid.MainGrid.MainView.Columns["RET_CLS"].Tag = true;

                editPrdtGrid.MainGrid.Columns["CORP_CD"].Fixed = FixedStyle.Left;
                editPrdtGrid.MainGrid.Columns["EIOB_NO"].Fixed = FixedStyle.Left;
                editPrdtGrid.MainGrid.Columns["EIOB_SQ"].Fixed = FixedStyle.Left;
                editPrdtGrid.MainGrid.Columns["EIOB_DT"].Fixed = FixedStyle.Left;
                editPrdtGrid.MainGrid.Columns["EDIR_NO"].Fixed = FixedStyle.Left;
                editPrdtGrid.MainGrid.Columns["EDIR_SQ"].Fixed = FixedStyle.Left;
                editPrdtGrid.MainGrid.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
                editPrdtGrid.MainGrid.Columns["ITEM_CD"].Fixed = FixedStyle.Left;

                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        protected override void DataInit()
        {
            txtEiobNo.EditValue = null;
            dteEiobDt.EditValue = null;
            lueEiobTyp.EditValue = "10";
            lupWacd.EditValue = "10";
            lueEiobCls.EditValue = null;
            txtEiobNm.EditValue = null;
            fteEiobEmpNo.EditValue = null;
            ftxEiobOrgNo.EditValue = null;
            txtRemk.EditValue = null;

            editPrdtGrid.MainGrid.DataSource = null;
            editPrdtGrid.MainGrid.EmptyDataTableBinding();

            editPrdtGrid.SetToolbarVisible(true);
            editPrdtGrid.ButtonAddVisible = true;
            editPrdtGrid.ButtonAddEnabled = true;
            editPrdtGrid.ButtonDeleteVisible = true;
            editPrdtGrid.ButtonDeleteEnabled = true;
            editPrdtGrid.SetEnable(true);

            this.EditMode = Enums.EditModeEnum.Modify;

            dteEiobDt.EditValue = System.DateTime.Now.ToShortDateString();
            fteEiobEmpNo.CodeId = GlobalVar.EmpNo;
            fteEiobEmpNo.CodeName = GlobalVar.EmpNm;
            ftxEiobOrgNo.CodeName = GlobalVar.OrgNm;
            ftxEiobOrgNo.CodeId = GlobalVar.OrgNo;
            dteEiobDt.Focus();
            lueEiobCls.SetEnable(true);
            this.EditMode = Enums.EditModeEnum.Modify;
        }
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

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];

                        txtEiobNo.EditValue = dr["Eiob_No"];
                        dteEiobDt.EditValue = dr["Eiob_Dt"];
                        lupWacd.EditValue = dr["Wacd"];
                        lueEiobTyp.EditValue = dr["Eiob_Typ"];
                        lueEiobCls.EditValue = dr["Eiob_Cls"];
                        txtEiobNm.EditValue = dr["Eiob_Nm"];
                        fteEiobEmpNo.CodeName = dr["Eiob_Emp_No_NM"];
                        fteEiobEmpNo.CodeId = dr["Eiob_Emp_No"];
                        txtEiobVendNo.CodeName = dr["EIOB_VEND_NO_NM"];
                        txtEiobVendNo.CodeId = dr["EIOB_VEND_NO"];

                        ftxEiobOrgNo.CodeName = dr["Eiob_Org_No_NM"];
                        ftxEiobOrgNo.CodeId = dr["Eiob_Org_No"];

                        txtRemk.EditValue = dr["Remk"];


                        this.EditMode = Enums.EditModeEnum.Modify;
                        dteEiobDt.Focus();

                        DataRequest req2 = new DataRequest();

                        dynamic sendValue2 = new ExpandoObject();
                        sendValue2.USP_PD310110E10_A40 = dtParams;
                        req2.ProcParam.sendValue = sendValue2;

                        DataResult res2 = ServerProcRequest(req2);
                        if (!res2.IsError)
                        {
                            DataTable DT = res2.GetData(0);
                            DT.Columns.Add("ISEDIT");

                            foreach (DataRow row in DT.Rows)
                            {
                                if(row["INS_DT"].ToString() != "")
                                {
                                    row["ISEDIT"] = "N";
                                }else
                                {
                                    row["ISEDIT"] = "Y";
                                }
                            }
                            editPrdtGrid.MainGrid.DataSource = res2.GetData(0)
                                .GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() {
                                    new KeyValuePair<string, Type>("INS_DT", typeof(DateTime))
                                    , new KeyValuePair<string, Type>("RET_DT", typeof(DateTime)) });
                            
                            lueEiobCls.SetEnable(false);
                            editPrdtGrid.BestFitColumns();
                            editPrdtGrid.MainGrid.DataTable.AcceptChanges();
                        }
                        else
                        {
                            ShowErrBox(res2.Message, res2.ErrorObject);
                        }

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
            //그리드 상태 업데이트
            editPrdtGrid.MainGrid.MainView.PostEditor();
            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            //if (DataValidateEditPrdtGrid() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtDet = editPrdtGrid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_EIOB_NO", txtEiobNo.EditValue)
                    .DataTableColumnInputData("V_EIOB_CLS", lueEiobCls.EditValue.ToString());

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310110E10_A20 = dtDet;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        txtEiobNo.EditValue = res.GetReturnValue();

                        DataParam data = new DataParam();
                        data.Add("CORP_CD", GlobalVar.CorpCd);
                        data.Add("EIOB_NO", res.GetData(0).Rows[0]["RTN_KEY"].ToString());

                        this.EditMode = Enums.EditModeEnum.Modify;
                        callback(arg, data);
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
            }
        }
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            if (txtEiobNo.EditValue == null)
                return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lcGroupEdit).DataTableColumnInputData("R_CRUD", "D10");
                DataTable dtDet = editPrdtGrid.MainGrid.DataTable;

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310210E10_A10 = new object[] { dtMst, "MIOB_NO" };
                sendValue.USP_PD310210E10_A20 = dtDet;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    callback(arg, null);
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

        void editPrdtGrid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }
        void editPrdtGrid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editPrdtGrid.MainGrid.FocusedRowHandle < 0)
                return;

            editPrdtGrid.MainGrid.MainView.DeleteRow(editPrdtGrid.MainGrid.FocusedRowHandle);

        }

        private void AddNewRow()
        {
            if (lueEiobCls.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("수불구분을 먼저 선택하여 주십시오.");
                return;
            }
            editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.FocusedRowHandle, "ISEDIT", "Y");
            editPrdtGrid.MainGrid.MainView.PostEditor();
            editPrdtGrid.MainGrid.MainView.AddNewRow();
            editPrdtGrid.MainGrid.MainView.Focus();
            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();
            editPrdtGrid.MainGrid.MainView.FocusedRowHandle = editPrdtGrid.MainGrid.MainView.RowCount - 1;

        }

        #region // DataValidate ///////////////////////////////////////////////
        private bool DataValidateEditPrdtGrid()
        {
            try
            {
                if (editPrdtGrid.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < editPrdtGrid.MainGrid.MainView.DataRowCount; i++)
                    {

                        string PART_CD_NM = editPrdtGrid.MainGrid.GetValue(i, "PART_CD_NM").ToString();
                        string QTY = editPrdtGrid.MainGrid.GetValue(i, "QTY").ToString();
                        string UPR = editPrdtGrid.MainGrid.GetValue(i, "UPR").ToString();
                        string AMT = editPrdtGrid.MainGrid.GetValue(i, "AMT").ToString();

                        string PORD_NO = editPrdtGrid.MainGrid.GetValue(i, "PORD_NO").ToString();
                        string INS_DECI_CLS = editPrdtGrid.MainGrid.GetValue(i, "INS_DECI_CLS").ToString();
                        string RET_CLS = editPrdtGrid.MainGrid.GetValue(i, "RET_CLS").ToString();
                        
                        if (PART_CD_NM == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 자재코드를 입력하세요: ", i + 1));
                            return false;
                        }

                        if (QTY == "" || QTY == "0")
                        {
                            MsgBox.Show(string.Format("{0}행의 수량을 입력하세요.: ", i + 1));
                            return false;
                        }

                        if (UPR == "" || UPR == "0")
                        {
                            MsgBox.Show(string.Format("{0}행의 단가를 입력하세요.: ", i + 1));
                            return false;
                        }

                        if (AMT == "" || AMT == "0")
                        {
                            MsgBox.Show(string.Format("{0}행의 금액을 입력하세요.: ", i + 1));
                            return false;
                        }

                        if (strLchk == "10")
                        {
                            var data = editPrdtGrid.MainGrid.DataTable.AsEnumerable()
                                .Where(row => row.RowState == DataRowState.Added)
                                .GroupBy(row => new { PORD_NO = row["PORD_NO"].ToString(), PORD_SQ = row["PORD_SQ"].ToString() })
                                .Select(item => new
                                {
                                    PORD_NO = item.Key.PORD_NO
                                    ,
                                    PORD_SQ = item.Key.PORD_SQ
                                    ,
                                    VQty = (item.Max(sum => sum["RQTY"].GetIntNullToZero()) - item.Max(sum => sum["OQTY"].GetIntNullToZero()) - item.Sum(sum => sum["QTY"].GetIntNullToZero())) < 0
                                    ,
                                    OverQty = (item.Max(sum => sum["RQTY"].GetIntNullToZero()) - item.Max(sum => sum["OQTY"].GetIntNullToZero()) - item.Sum(sum => sum["QTY"].GetIntNullToZero()))

                                }).Where(item => item.VQty);

                            if (data.Any())
                            {
                                List<string> message = new List<string>();
                                foreach (var item in data)
                                {
                                    message.Add($"발주번호 {item.PORD_NO}, 발주순번 {item.PORD_SQ}의 수량이 발주가능수량을 {(item.OverQty * -1).ToString("n0")}개 초과 하였습니다.");
                                }
                                ShowMsgBox(string.Join(Environment.NewLine, message.Distinct().ToArray()));
                                return false;
                            }
                           
                            if (PORD_NO == "")
                            {
                                MsgBox.Show(string.Format("{0}행의 발주전표번호를 입력하세요.: ", i + 1));
                                return false;
                            }
                            /*
                            if (INS_DECI_CLS == "")
                            {
                                MsgBox.Show(string.Format("{0}행의 최종판정을 입력하세요.: ", i + 1));
                                return false;
                            }

                            if (RET_CLS == "")
                            {
                                MsgBox.Show(string.Format("{0}행의 반출구분을 입력하세요.: ", i + 1));
                                return false;
                            }
                            */
                        }
                        else
                        {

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

        private void spnIntRate_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void lupOwn_Cls_EditValueChanged(object sender, EventArgs e)
        {
        }

        void gridExPart_EditValueChanged(object sender, EventArgs e)
        {
            editPrdtGrid.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.FocusedRowHandle, "PART_CD", null);
            }
        }

        void gridExPart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExPartNmFind();
            }
        }

        void gridExPart_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExPartNmFind();
            }
        }

        void gridExPartNmFind()
        {
            try
            {
                editPrdtGrid.MainGrid.MainView.PostEditor();
                int rowHandle = editPrdtGrid.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetRm1000mv2, new List<object> { GlobalVar.CorpCd, editPrdtGrid.MainGrid.GetValue(editPrdtGrid.MainGrid.MainView.FocusedRowHandle, "PART_CD_NM") });

                //if (data != null)
                //{
                //    editPrdtGrid.MainGrid.SetValue(rowHandle, "PART_CD", ((DataParam)data).GetValue("PART_CD"));
                //    editPrdtGrid.MainGrid.SetValue(rowHandle, "PART_CD_NM", ((DataParam)data).GetValue("PART_NM"));
                //    editPrdtGrid.MainGrid.SetValue(rowHandle, "UPR", ((DataParam)data).GetValue("PART_PRI"));

                //    editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                //    editPrdtGrid.MainGrid.Focus();
                //    editPrdtGrid.MainGrid.SetFocus(rowHandle, "QTY");
                //}


                if (data != null)
                {
                    if (data.GetType() == typeof(DataParam))
                    {
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "PART_CD", ((DataParam)data).GetValue("PART_CD"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "PART_CD_NM", ((DataParam)data).GetValue("PART_NM"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "UPR", ((DataParam)data).GetValue("PART_PRI"));

                        editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                        editPrdtGrid.MainGrid.Focus();
                        editPrdtGrid.MainGrid.SetFocus(rowHandle, "QTY");
                    }
                    else if (data.GetType() == typeof(List<DataParam>))
                    {
                        List<DataParam> listDataParam = data as List<DataParam>;
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "PART_CD", listDataParam.First().GetValue("PART_CD"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "PART_CD_NM", listDataParam.First().GetValue("PART_NM"));
                        editPrdtGrid.MainGrid.SetValue(rowHandle, "UPR", listDataParam.First().GetValue("PART_PRI"));

                        editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                        editPrdtGrid.MainGrid.Focus();
                        editPrdtGrid.MainGrid.SetFocus(rowHandle, "QTY");

                        if (listDataParam.Count > 1)
                        {
                            foreach (var item in listDataParam.Skip(1))
                            {
                                AddNewRow();

                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.RowCount - 1, "PART_CD", item.GetValue("PART_CD"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.RowCount - 1, "PART_CD_NM", item.GetValue("PART_NM"));
                                editPrdtGrid.MainGrid.SetValue(editPrdtGrid.MainGrid.MainView.RowCount - 1, "UPR", item.GetValue("PART_PRI"));

                                editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();

                                editPrdtGrid.MainGrid.Focus();
                                editPrdtGrid.MainGrid.SetFocus(editPrdtGrid.MainGrid.MainView.RowCount - 1, "QTY");
                            }
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        void gridExQty_EditValueChanged(object sender, EventArgs e)
        {
            editPrdtGrid.MainGrid.MainView.PostEditor();
            gridExCompute();
        }

        void gridExUpr_EditValueChanged(object sender, EventArgs e)
        {
            editPrdtGrid.MainGrid.MainView.PostEditor();
            gridExCompute();
        }

        void editPrdtGrid_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            GridView view = (GridView)sender;
            int rowHandle = editPrdtGrid.MainGrid.FocusedRowHandle;

            if (e.Column.FieldName == "QTY" || e.Column.FieldName == "UPR")
            {

                editPrdtGrid.MainGrid.MainView.PostEditor();
                gridExCompute();
            }
        }

        void gridExCompute()
        {
            try
            {

                int rowHandle = editPrdtGrid.MainGrid.FocusedRowHandle;
                decimal decQty = editPrdtGrid.MainGrid.GetValue(rowHandle, "QTY").GetDecimalNullToZero();
                decimal decUpr = editPrdtGrid.MainGrid.GetValue(rowHandle, "UPR").GetDecimalNullToZero();

                editPrdtGrid.MainGrid.SetValue(rowHandle, "AMT", decQty * decUpr);

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }
        /*
        void lueMiobCls_EditValueChanged(object sender, EventArgs e)
        {

            string strEiobCls = lueEiobCls.EditValue.GetNullToEmpty();
            string strChk = "1";      //기본으로 입고

            if (strEiobCls == "") return;

            DataRequest req = null;
            DataResult res = null;

            DataTable dtParams = FuncEx.lcGroupToDataTable()
                                       .DataTableColumnInputData("V_CD_CLS", "RM1300")
                                       .DataTableColumnInputData("V_CODE", strEiobCls)
                                       .DataTableColumnInputData("R_CRUD", "");

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_CD210110L10_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;

            res = ServerProcRequest(req);
            if (!res.IsError)
            {
                if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                {
                    DataRow dr = res.GetData(0).Rows[0];

                    strChk = dr["CD"].ToString();
                }
            }

            strLchk = strChk;

            if (strChk == "10") //입고
            {
                editPrdtGrid.MainGrid.SetVisible(true, "OQTY");

                editPrdtGrid.MainGrid.SetEditable(true, "PORD_NO");

                editPrdtGrid.MainGrid.SetEditable(true, "INS_DT");
                editPrdtGrid.MainGrid.SetEditable(true, "INS_EMP_NO");
                editPrdtGrid.MainGrid.SetEditable(true, "INS_DECI_CLS");
                editPrdtGrid.MainGrid.SetEditable(false, "PART_CD_NM");

                editPrdtGrid.MainGrid.SetEditable(true, "RET_CLS");
                editPrdtGrid.MainGrid.SetEditable(true, "RET_DT");
                editPrdtGrid.MainGrid.SetEditable(true, "RET_EMP_NO");

            }
            else
            {
                editPrdtGrid.MainGrid.SetVisible(false, "OQTY");

                editPrdtGrid.MainGrid.SetEditable(false, "PORD_NO");

                editPrdtGrid.MainGrid.SetEditable(true, "PART_CD_NM");

                editPrdtGrid.MainGrid.SetEditable(false, "INS_DT");
                editPrdtGrid.MainGrid.SetEditable(false, "INS_EMP_NO");
                editPrdtGrid.MainGrid.SetEditable(false, "INS_DECI_CLS");

                editPrdtGrid.MainGrid.SetEditable(false, "RET_CLS");
                editPrdtGrid.MainGrid.SetEditable(false, "RET_DT");
                editPrdtGrid.MainGrid.SetEditable(false, "RET_EMP_NO");


                editPrdtGrid.MainGrid.SetRepositoryItem("PART_CD_NM", new RepositoryItemButtonEdit());
                editPrdtGrid.MainGrid.Columns["PART_CD_NM"].ColumnEdit.KeyDown += gridExPart_KeyDown;
                editPrdtGrid.MainGrid.Columns["PART_CD_NM"].ColumnEdit.EditValueChanged += gridExPart_EditValueChanged;
                ((RepositoryItemButtonEdit)editPrdtGrid.MainGrid.Columns["PART_CD_NM"].ColumnEdit).ButtonClick += gridExPart_ButtonClick;

            }


        }
        */


    }
}