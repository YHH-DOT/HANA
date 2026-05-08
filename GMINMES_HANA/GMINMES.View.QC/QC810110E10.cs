#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : SM310110L10
// Description  : 수주등록
// Create By    : 2016.11.07 Kang Sang Kyu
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

#endregion

namespace GMINMES.View.QC
{
    public partial class QC810110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public QC810110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += delegate (object sender, EventArgs e)
            {
                lupJurCls.Focus();
            };
            //btn_PosiSearch.Click += btn_PosiSearch_Click;
            //lupRordCls.EditValueChanged += lupRordCls_EditValueChanged;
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
                Delete = false
            });
            //if (this.MainParent.Contains("QC810110L10"))
            //{
            //    SetToolbarButtons(new Models.ToolbarButtons()
            //    {
            //        Confirm = false,
            //        Refresh = false,
            //        Next = false,
            //        Previous = false,
            //        Download = false,
            //        Export = false,
            //        Preview = false,
            //        Print = false,
            //        Cancel = true,
            //        Save = true,
            //        SaveAndClose = false,
            //        SaveAndNew = false,
            //        Delete = false,
            //        New = false

            //    });
            //}
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            // 필수항목

            //lcItemReturnDt.Tag = true;
            lcItemReturnDt.Tag = true;
            lcItemReturnQty.Tag = true;
            lcItemLotNo.Tag = true;
            lcItemDiscardQty.Tag = true;
            lcItemDiscardDt.Tag = true;
            lcItemJurCls.Tag = true;
            lcItemVendNo.Tag = true;


            //레이블 명칭 설정
            SetFieldNames();

            txtDocNo.SetEnable();


            txtInsEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", "RORD_EMP_NO", "RORD_EMP_NO_NM", new List<object> { GlobalVar.CorpCd, txtInsEmpNo.CodeName });
            txtInsEmpNo.EditValueChanged += (object value) =>
             {
                 DataParam param = value as DataParam;
                 if (param != null)
                 {
                     txtInsEmpNo.CodeId = param["EMP_NO"].ToString();
                     txtInsEmpNo.CodeName = param["EMP_NAME"].ToString();
                     //txtItemCd.CodeId = param["ORG_NO"].ToString();
                     //txtItemCd.CodeName = param["ORG_NM"].ToString();
                 }
             };
            txtInsEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
             {
                 txtInsEmpNo.CodeId = "";
                 txtInsEmpNo.CodeName = "";
                 txtItemCd.CodeId = "";
                 txtItemCd.CodeName = "";
             };
            //txtItemCd.txtCodeNm.Properties.Buttons.Clear();
            txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });

            txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtVendNo.CodeName });
            //txtVendNo.EditValueChanged += (object value) =>
            //{
            //    DataParam param = value as DataParam;
            //    if (param != null)
            //    {
            //        txtVendRepr.EditValue = param["DSALE_CLS_NM"].GetNullToEmpty();
            //    }
            //};
        }
        
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //폐기구분
                lupJurCls.SetDefault();
                lupJurCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QC1500", GlobalVar.CorpCd);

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
            lupJurCls.EditValue = "10";     //기본값 : 폐기
            dteReturnDt.DateTime = DateTime.Now;

            txtInsEmpNo.CodeId = GlobalVar.EmpNo;
            txtInsEmpNo.CodeName = GlobalVar.EmpNm;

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
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_DOC_NO", param.ToString());

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QC810110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];

                        dr.lcGroupBind(lc);

                        if (!string.IsNullOrEmpty(txtDocNo.Text))
                        {
                            this.EditMode = EditModeEnum.Modify;

                            txtDocNo.ReadOnly = true;
                            dteReturnDt.ReadOnly = true;
                            lupJurCls.ReadOnly = true;
                            txtVendNo.SetEnable(false);
                            txtLotNo.ReadOnly = true;
                            txtInsEmpNo.SetEnable(false);
                            txtItemCd.SetEnable(false);
                            memRemk.SetEnable(false);
                        }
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
        #endregion

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_DEL_YN", "N");

                sendValue.USP_QC810110E10_A10 = new object[] { dtMst, "V_DOC_NO" };

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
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