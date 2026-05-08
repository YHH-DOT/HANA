#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : EM310310E10
// Description  : 한계기준관리 Edit
//
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Dynamic;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.View.Handler;
using GMINMES.Win.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors.Repository;
using System.IO;
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
#endregion

namespace GMINMES.View.EM
{
    public partial class EM310310E10 : BaseForm
    {
        #region Member
        Control[] controls = null;

        #endregion

        #region Constructor
        public EM310310E10()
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
                Cancel = false
            });
        }

        protected override void InitControls()
        {
            lcFieldLmtNm.Tag = true;
            lcFieldLmtUnitCd.Tag = true;
            lcFieldLmtMax.Tag = true;

            //PM2000Mv1
            fteRouteCd.SetInit(CodeHelpTypeEnum.GetPm2000mv1, "ROUTE_CD", "ROUTE_NM", new List<object> { GlobalVar.CorpCd });

            fteRouteCd.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    fteRouteCd.CodeId = param["ROUTE_CD"].ToString();
                    fteRouteCd.CodeName = param["ROUTE_NM"].ToString();
                    txtSeq.EditValue = param["SEQ"].ToString();
                }
            };
            fteRouteCd.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                fteRouteCd.CodeId = "";
                fteRouteCd.CodeName = "";
                txtSeq.EditValue = "";
            };

            //EM1000Mv3
            fteEquiCd.SetInit(CodeHelpTypeEnum.GetEm1000mv4, "EQUI_CD", "EQUI_NM", new List<object> { GlobalVar.CorpCd });

            fteEquiCd.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    fteEquiCd.CodeId = param["EQUI_CD"].ToString();
                    fteEquiCd.CodeName = param["EQUI_NM"].ToString();                    
                }
            };
            fteEquiCd.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                fteEquiCd.CodeId = "";
                fteEquiCd.CodeName = "";
            };

            SetFieldNames();
        }

        protected override void InitGrid()
        {
           
        }

        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            this.EditMode = Enums.EditModeEnum.New;

        }
        #endregion


       

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            DataParam para = new DataParam();
            para.Add("LMT_CD", param);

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
                    .DataTableColumnInputData("R_CRUD", "R20");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM310310L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    DataRow dr = res.GetData(0).Rows[0];

                    dr.lcGroupBind(lc);
                    txtLmtCd.ReadOnly = true;
                    txtLmtCd.Text = dr["LMT_CD"].ToString();
                    txtLmtNm.Text = dr["LMT_NM"].ToString();
                    txtLmtConCd.Text = dr["LMT_CON_CD"].ToString();
                    txtLmtConCol.Text = dr["LMT_CON_COL"].ToString();
                    txtLmtUnitCd.Text = dr["LMT_UNIT_CD"].ToString();
                    txtRemk.Text = dr["REMK"].ToString();
                    txtLmtMin.Text = dr["LMT_MIN"].ToString();
                    txtLmtMax.Text = dr["LMT_MAX"].ToString();
                    fteRouteCd.CodeId = dr["ROUTE_CD"].ToString();
                    fteRouteCd.CodeName = dr["ROUTE_NM"].ToString();
                    fteEquiCd.CodeId = dr["EQUI_CD"].ToString();
                    fteEquiCd.CodeName = dr["EQUI_NM"].ToString();
                    txtSeq.EditValue = dr["SEQ"].ToString();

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

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupNo)
                                    .DataTableColumnInputData("R_CRUD", EditMode == EditModeEnum.Modify ? "U10" : "I10")
                                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                                    .DataTableColumnInputData("R_EMP_NO", GlobalVar.EmpNo);                
              
                dynamic sendValue = new ExpandoObject();

                sendValue.USP_EM310310L10_R10 = dtParams;
                
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.                        
                        callback(arg, res.GetData(0).Rows[0]["LMT_CD"].ToString());
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                        callback(arg, dtParams.Rows[0]["LMT_CD"].ToString());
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
                CloseWait();
            }
        }

        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupNo)
                                    .DataTableColumnInputData("R_CRUD", "D10")
                                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                                    .DataTableColumnInputData("R_EMP_NO", GlobalVar.EmpNo);

                dynamic sendValue = new ExpandoObject();

                sendValue.USP_EM310310L10_R10 = dtParams;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, res.GetReturnValue());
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
            catch(Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                CloseWait();
            }
        }

        #endregion

        #region // 그리드 필수 체크와 중복 체크 //
        private bool DataValidateEditDtlGrid()
        {
            try
            {
                if (txtLmtNm.EditValue == null)
                {
                    ShowMsgBox("한계기준명을 입력해주세요");
                    return false;
                }
                if (txtLmtMax.EditValue == null)
                {
                    ShowMsgBox("범위최고값을 입력해주세요");
                    return false;
                }
                if (txtLmtUnitCd.EditValue == null)
                {
                    ShowMsgBox("한계기준단위를 입력해주세요");
                    return false;
                }
            }
            catch
            {
                return false;
            }

            return true;
        }
        
        #endregion

    }
}