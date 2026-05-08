#region Header
//---------------------------------------------------------------------------
//
// Class Name   : MM250150E10
// Description  : 코드헬프등록
// Created By   : 2017.06.15 유병남
//    
//---------------------------------------------------------------------------
#endregion


using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Dynamic;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.Data;

using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.View.Handler;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;

using GMINMES.Util;
using GMINMES.Util.Resources;
using GMINMES.Win.Utils;

namespace GMINMES.View.MM
{
    public partial class MM250150E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public MM250150E10()
        {
            InitializeComponent();
            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
		{
			SetToolbarButtons(new Models.ToolbarButtons()
			{
				Delete = true,				 
				Refresh = false,
				Next = false,
				Previous = false,
				Download = false,
				Export = false,
				Preview = false,
				Print = false
			});
		}
		#endregion

		#region InitControls
		protected override void InitControls()
        {
			txtCodeHelpNm.Tag = true;

            // 레이블 명칭 설정
			SetFieldNames();

			lcItemIsUseYn.Text = "사용여부포함:";
			lcItemIsTree.Text = "트리여부:";
          
			spnFormWidth.SetFormat("n0");
			spnFormHeight.SetFormat("n0");

			chkIsFindText.EditValue = "N";
			chkIsUseYn.EditValue = "N";
			chkIsPaging.EditValue = "N";
			chkIsTree.EditValue = "N";

			memSqlQuery.SetTabWidth(4);
			memSqlQuery.Properties.Appearance.Font = new Font("Courier New", 9f);
			memSqlQuery.Properties.ScrollBars = ScrollBars.Both;

            // 비활성화
            txtCodeHelpId.Enabled = false;
            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;
        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            // 콘트롤 초기화
            txtCodeHelpId.Clear();
			txtCodeHelpNm.Clear();
            txtSpName.Clear();
			txtSqlId.Clear();
			txtFormTitle.Clear();
			memDispFields.Clear();
			txtKeyField.Clear();
			txtPidField.Clear();
			txtRootValue.Clear();
			memDescription.Clear();
			memSqlQuery.Clear();
			memSqlParams.Clear();

            txtDataRegdt.Clear();
            txtDataRegnt.Clear();

            // 신규모드 설명 및 포커스
            this.EditMode = Enums.EditModeEnum.New;
			txtCodeHelpNm.Focus();
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            // Key값 처리
            DataParam para = new DataParam();
            para.Add("CODE_HELP_ID", param);
            if (param == null)
            {
                DataInit();
                return;
            }

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = (para as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM250150E10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError && res.Data != null)
                {
                    DataRow dr = res.GetData(0).Rows[0];
                    // 조회데이터 콘트롤에 맵핑
                    dr.lcGroupBind(lc);

                    // 콘트롤 비활성화
                    txtCodeHelpId.SetEnable(false);

                    // 수정모드 설정 및 포커스
                    this.EditMode = Enums.EditModeEnum.Modify;
                    txtCodeHelpNm.Focus();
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
        #endregion

        #region DataSave
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            // 정합성 체크
            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("V_SQL_QUERY", memSqlQuery.EditValue)
                    .DataTableColumnInputData("R_CRUD", EditMode == EditModeEnum.Modify ? "U10" : "I10");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM250150E10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);
                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));    // 처리 되었습니다.
                        callback(arg, res.GetReturnValue());                                    // 결과 재조회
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

        #region DataDelete
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            // 정합성 체크
            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                // 파라메터 설정
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");

                // 호출
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM250150E10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);
                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));    // 처리 되었습니다.
                        callback(arg, res.GetReturnValue());                                    // 결과 재조회                           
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