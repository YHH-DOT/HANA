#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM210210E10
// Description  : 문서등록 등록, 수정폼
// Create By    : 2018.08.17 김영회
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
using System.IO;
using GMINMES.Util.Resources;

namespace GMINMES.View.PM
{
    public partial class PM210210E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        public PM210210E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //Type에 따른 Validation 설정
            lupTranCls.EditValueChanged += LupQdcTyp_EditValueChanged;
            //지시번호
            txtSouPdirNo.EditValueChanged += TxtSouPdirNo_EditValueChanged;
            //이동지시번호
            txtTrsPdirNo.EditValueChanged += TxtTrsPdirNo_EditValueChanged;
            //이동전표구분
            lupTranCls.EditValueChanged += LupTranCls_EditValueChanged;

        }

        private void LupTranCls_EditValueChanged(object sender, EventArgs e)
        {
            //TODO : Young WinForm 선택값에 따라 able/Enable 이벤트
            if (!string.IsNullOrEmpty(lupTranCls.EditValue.GetNullToEmpty()))
            {
                //20번이라면 당사라면 Enable
                if (lupTranCls.EditValue.GetNullToEmpty() == "10" )
                {
                    txtTrsPdirNo.SetEnable(true);
                    lcItemTrsPdirNo.Tag = true;
                }
                //아니라면 able 시켜주면서 초기화
                else
                {
                    txtTrsPdirNo.SetEnable(false);
                }
            } else
            {
                txtTrsPdirNo.SetEnable(false);
            }
            //Tag 되기 위해 다시 메서드 호출
            SetFieldNames();
        }

        private void TxtTrsPdirNo_EditValueChanged(object value)
        {
            DataParam dt = value as DataParam;
            if(dt != null)
            {
                txtTrsPdirSq.EditValue = dt["PDIR_SQ"].GetNullToZero();
                lupTrsProcCd.EditValue = dt["PROC_CD"].GetNullToEmpty();
                spnTrsJqty.EditValue = dt["JWRK_QTY"].GetNullToEmpty();
            } else
            {
                txtTrsPdirSq.EditValue = 0;
                lupTrsProcCd.EditValue = "";
                spnTrsJqty.EditValue = 0;
            }
        }

        private void TxtSouPdirNo_EditValueChanged(object value)
        {
            DataParam dt = value as DataParam;
            if(dt != null)
            {
                txtSouPdirSq.EditValue = dt["PDIR_SQ"].GetNullToZero();
                lupSouProcCd.EditValue = dt["PROC_CD"].GetNullToEmpty();
                spnSouJqty.EditValue = dt["JWRK_QTY"].GetNullToEmpty();
            } else
            {
                txtSouPdirSq.EditValue = 0;
                lupSouProcCd.EditValue = "";
                spnSouJqty.EditValue = 0;
            }

        }

        private void LupQdcTyp_EditValueChanged(object sender, EventArgs e)
        {
            if (lupTranCls.EditValue.GetNullToEmpty() == "00")
            {
                //lcItemQdcTyp.Tag = false;
                //lupQdcTyp.EditValue = "";
                //lupQdcTyp.SetEnable(false);

                //lcItemSouProcCd.Tag = false;
                //txtSouProcCd.EditValue = "";
                //txtSouProcCd.SetEnable(false);
                SetFieldNames();
            }
            else
            {
                //lcItemTranCls.Tag = true;
                //lupTranCls.SetEnable(true);
                //txtSouProcCd.SetEnable(true);
            }
        }
        

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = true,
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
        }

        protected override void InitControls()
        {
            //disalbe setting
            //lcItemSouPdirNo.Tag = true;
            //lcItemTranDt.Tag = true;
            //lcItemSouPdirNo.Tag = true;
            //lcItemTranDt.Tag = true;
            //lcItemTrsPdirNo.Tag = true;
            //lcItemTranCls.Tag = true;
            //lcItemTranDt.Tag = true;
            lcItemTranCls.Tag = true;
            lcItemSouPdirNo.Tag = true;
            lcItemTranDt.Tag = true;
            lcItemTranQty.Tag = true;


            txtTranNo.SetEnable(false);

            txtSouPdirSq.SetEnable(false);
            spnSouJqty.SetEnable(false);
            lupSouProcCd.SetEnable(false);
            spnTrsJqty.SetEnable(false);
            txtTrsPdirSq.SetEnable(false);
            lupTrsProcCd.SetEnable(false);

            SetFieldNames();

            //지시문서조회
            txtSouPdirNo.SetInit(CodeHelpTypeEnum.GetPm3020mv2, "PDIR_NO", "PDIR_NO", new List<object> { GlobalVar.CorpCd, txtSouPdirNo.CodeName, txtSouPdirNo.EditValue.GetNullToEmpty() });

            //승인자
            txtTrsPdirNo.SetInit(CodeHelpTypeEnum.GetPm3020mv2, "PDIR_NO", "PDIR_NO", new List<object> { GlobalVar.CorpCd, txtSouPdirNo.CodeName, txtSouPdirNo.EditValue.GetNullToEmpty() });

            spnTranQty.SetFormat("n0");

            ////작성자
            //txtSouPdirNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtSouPdirNo.CodeName });
        }


        protected override void InitCombo()
        {
            //문서종류
            lupTrsProcCd.SetDefault();
            lupTrsProcCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);

            lupSouProcCd.SetDefault();
            lupSouProcCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);

            //이동전표구분
            lupTranCls.SetDefault();
            lupTranCls.SetNullText("선택");
            lupTranCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2080", GlobalVar.CorpCd);
            if (lupTranCls.RowCount > 0) lupTranCls.SelectedIndex = 0;
        }

        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            datTranDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            lupTranCls.SelectedIndex = 1;
            //datCnfDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            //datEffEndt.EditValue = DateTime.Now.ToString("9999-12-31");
            //datEffStdt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

            this.EditMode = Enums.EditModeEnum.New;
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
                data.Add("TRAN_NO", param);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210210E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);

                        //SQL에서 ITEM_NM 가져오기 2018-09-14
                        txtSouPdirNo.CodeName = dr["SOU_PDIR_NO"];
                        txtTrsPdirNo.CodeName = dr["TRS_PDIR_NO"];
                        //가용수량
                        spnSouJqty.EditValue = dr["SPN_SOU_JQTY"];
                        spnTrsJqty.EditValue = dr["SPN_TRS_JQTY"];

                        this.EditMode = Enums.EditModeEnum.Modify;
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

            if (DataValidate(lc) == false) return;

            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PM210210E10_A10",
                                    FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                                                                 //.DataTableColumnInputData("SOU_PROC_CD", 
                                    , "RTN_KEY", "USP_PM210210E10_A10", "V_TRAN_NO"
                                ));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                callback(arg, rtn.data.GetData(0).Rows[0]["RTN_KEY"].ToString());

            }
            else
            {
                ShowErrBox(rtn.errorMessage);
            }

        }
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPS3000M = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD210110L10_A11 = dtPS3000M;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox("삭제되었습니다");
                        callback(arg, null);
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
    }
}