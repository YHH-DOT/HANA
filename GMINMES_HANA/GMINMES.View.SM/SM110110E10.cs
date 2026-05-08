#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : SM110110E10
// Description  : 조직등록
// Create By    : 2016.10.27  안경은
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

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.View.Handler;
#endregion

namespace GMINMES.View.SM
{
    public partial class SM110110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public SM110110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

        }

         #endregion

        #region // 컨트롤셋팅 //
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
                Print = false
            });
        }

        protected override void InitControls()
        {
            lcItemSalemanCls.Tag = true;
            lcItemVendNo.Tag = true;
            lcItemEffStdt.Tag = true;
            lcItemEffEndt.Tag = true;

            SetFieldNames();

            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;

        }

        protected override void InitCombo()
        {
            try
            {
                txtSalemanCls.SetInit(CodeHelpTypeEnum.GetCd4000m, "ID", "NM", new List<object> { "CD1130", GlobalVar.CorpCd, txtSalemanCls.CodeName });

                txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv3, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtVendNo.CodeName });

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            this.EditMode = Enums.EditModeEnum.New;

            DataTable SalemanNo = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m_Cd1130, "CD1130", GlobalVar.CorpCd, GlobalVar.EmpNo);
            foreach (DataRow cnt in SalemanNo.Rows)
            {
                string SaleNo = cnt["CD_V1"].GetNullToEmpty();

                if(GlobalVar.EmpNo == SaleNo)
                {
                    txtSalemanCls.CodeId = cnt["ID"];
                    txtSalemanCls.CodeName = cnt["NM"];
                }
                else
                {
                    txtSalemanCls.CodeId = GlobalVar.EmpNo;
                    txtSalemanCls.CodeName = GlobalVar.EmpNm;
                }
            }

            dteEffEndt.EditValue = "9999-12-31";
            dteEffStdt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

            txtSalemanCls.Focus();
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                DataParam refData = new DataParam();
                SM110110E10 form = new SM110110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data, refData);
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
                    .DataTableColumnInputData("R_CRUD", "R11");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM110110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    DataRow dr = res.GetData(0).Rows[0];

                    dr.lcGroupBind(lc);
                    txtSalemanCls.CodeId = dr["SALEMAN_CLS"];
                    txtSalemanCls.CodeName = dr["SALEMAN_CLS_NM"];
                    txtVendNo.CodeId = dr["VEND_NO"];
                    txtVendNo.CodeName = dr["VEND_NM"];

                    txtSalemanCls.SetEnable(false);
                    txtVendNo.SetEnable(false);


                    this.EditMode = Enums.EditModeEnum.Modify;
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
            }
   
        }

        protected override void DataSave(object arg, SaveCallback callback)
        {

            if (DataValidate(lc) == false) return;
            if (DataValidateEditDtlGrid() == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", EditMode == EditModeEnum.Modify ? "U10" : "I10");
                
                sendValue.USP_SM110110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataParam para = new DataParam();
                        if (res.GetData(0).Rows.Count > 0)
                        {
                            para.Add("SALEMAN_CLS", res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                            para.Add("VEND_NO", res.GetData(0).Rows[0]["RTN_OTHERS1"].ToString());
                            para.Add("EFF_ENDT", res.GetData(0).Rows[0]["RTN_OTHERS2"].ToString());
                        }

                        callback(arg, para);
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
            }
        }
        
        protected override void DataDelete(object arg, DeleteCallback callback)
        {

            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");

                sendValue.USP_SM110110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox("삭제되었습니다.");
                        callback(arg, res.GetReturnValue());
                    }
                    else
                    {
                        ShowMsgBox(res.GetErrorMessage());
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
        #endregion

        #region // 그리드 필수 체크 //
        private bool DataValidateEditDtlGrid()
        {
            try
            {
                if (txtVendNo.EditValue == null)
                {
                    ShowMsgBox("상위조직 항목을 선택해주세요.");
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
    }
}