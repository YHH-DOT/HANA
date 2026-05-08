#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : CD310210E10
// Description  : 공지사항 등록폼
// Create By    : 2016.11.24  안경은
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

namespace GMINMES.View.CD
{
    public partial class CD310210E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public CD310210E10()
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
                Print = false,
                Cancel = false,
                New    = false,
                SaveAndNew = false
            });
        }
        protected override void InitControls()
        {
            lcFieldNotiTitle.Tag = true;
            lcItemNotiStdt.Tag = true;
            lcItemNotiEndt.Tag = true;

            SetFieldNames();

            txtNotiSq.SetEnable(false);
        }

        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            this.EditMode = Enums.EditModeEnum.New;
            dteNotiEndt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            dteNotiStdt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

            txtNotiTitle.Focus();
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
                data.Add("NOTI_SQ", param);

                DataTable dtNotiMst = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD310210E10_A10 = dtNotiMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    DataRow dr = res.GetData(0).Rows[0];

                    dr.lcGroupBind(lc);
                    richEditControl.Text = dr["NOTI_CONTS"].GetNullToEmpty();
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

        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {

            if (DataValidate(lcGroup) == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtNotiMst = FuncEx.lcGroupToDataTable(lcGroup)
                    .DataTableColumnInputData("R_CRUD", (this.EditMode == Enums.EditModeEnum.New) ? "I10" : "U10")
                    .DataTableColumnInputData("V_NOTI_CONTS", richEditControl.Text);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD310210E10_A10 = dtNotiMst;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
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

        protected override void DataDelete(object arg, DeleteCallback callback)
        {

            if (DataValidate(lcGroup) == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                DataTable dtNotiMst = FuncEx.lcGroupToDataTable(lcGroup)
                    .DataTableColumnInputData("V_NOTI_CONTS", richEditControl.RtfText)
                    .DataTableColumnInputData("R_CRUD", "D10");

                sendValue.USP_CD310210E10_A10 = dtNotiMst;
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

    }
}