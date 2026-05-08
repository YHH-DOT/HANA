#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : MM210150E10
// Description  : 사용자등록, 수정, 삭제
// Create By    : 2016.12.21  안경은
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
using GMINMES.Util.Encrypts;
using DevExpress.XtraLayout;
#endregion

namespace GMINMES.View.MM
{
    public partial class MM210150E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public MM210150E10()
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
            lcItemViewNm.Tag = true;
            lcItemUseYn.Tag = true;
            lcItemModuleId.Tag = true;
            lcItemPermission.Tag = true;
            lcItemInqYn.Tag = true;
            lcItemEdtYn.Tag = true;
            lcItemDelYn.Tag = true;
            lcItemFixYn.Tag = true;
            lcItemPrtYn.Tag = true;

            //모듈아이디
            txtModuleId.SetInit(CodeHelpTypeEnum.GetMm3000m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtModuleId.CodeName });

            SetFieldNames();

            //기능부여 자동 필드명 해제
            LayoutControlItemAlign(
                lcItemInqYn
                ,lcItemEdtYn
                ,lcItemDelYn
                ,lcItemFixYn
                ,lcItemPrtYn );

            

            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;

        }

        private void LayoutControlItemAlign(params LayoutControlItem[] LayoutControlItems)
        {
            foreach (var item in LayoutControlItems)
            {
                item.Text = item.Text.Replace(":", "");
                item.AppearanceItemCaption.TextOptions.HAlignment = HorzAlignment.Near;
            }
        }

        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            this.EditMode = Enums.EditModeEnum.New;

            spnPermission.EditValue = 0;
            spnPermission.ButtonHide();
            chkUseYn.EditValue = "Y";
            txtViewId.SetEnable(false);
            txtViewNm.Focus();
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {

            DataParam para = new DataParam();
            para.Add("VIEW_ID", param);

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

                DataTable dtParams = (para as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM210150L10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    DataRow dr = res.GetData(0).Rows[0];

                    dr.lcGroupBind(lc);
                    txtModuleId.CodeId = dr["MODULE_ID"];
                    txtModuleId.CodeName = dr["MODULE_NM"];

                    txtViewId.SetEnable(false);
                    spnPermission.ButtonHide();

                    this.EditMode = Enums.EditModeEnum.Modify;
                    txtViewNm.Focus();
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

        protected override void DataSave(object arg, SaveCallback callback)
        {

            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                
                DataTable dtParams = FuncEx.lcGroupToDataTable("V_", lcGroupEdit, lcGroupEdit2)
                    .DataTableColumnInputData("R_CRUD", EditMode == EditModeEnum.Modify ? "U10" : "I10");
                
                sendValue.USP_MM210150E10 = dtParams;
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

                sendValue.USP_MM210150E10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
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
        #endregion
        
    }
}