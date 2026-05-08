#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : SM210110E10
// Description  : 회사등록 
// Create By    : 2014.02.11. Park Hyun Ju
//
//-----------------------------------------------------------------------------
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
using System.Globalization;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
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
using GMINMES.Util.Resources;
using System.IO;

namespace GMINMES.View.SM
{
    public partial class SM210110E10 : BaseForm
    {

        #region Member
        Control[] controls = null;

        #endregion
        #region Constructor
        public SM210110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            //lupProdCls.EditValueChanged += lupProdCls_EditValueChanged;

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
                Cancel = false
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            lcItemPlanYm.Tag = true;
            lcItemSalemanCls.Tag = true;
            lcItemVendNo.Tag = true;
            lcItemPqty.Tag = true;
            lcItemPamt.Tag = true;
            lcItemPupr.Tag = true;
            //20.09.28 PMJ 제품선택 필수코드 설정
            lcItemItemCd.Tag = true;

            spnPqty.SetFormat("n0");
            spnPupr.SetFormat("n4");
            spnPamt.SetFormat("n4");

            //제품
            txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });
            txtItemCd.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtItemRv.EditValue = param["ITEM_RV"].ToString();
                    spnPupr.EditValue = param["ITEM_PRI"].GetDecimalNullToZero();
                    //20.09.28 PMJ 제품선택 시 품목구분 가져오기
                    txtProdCls.CodeId = param["ITEMM_CLS"].GetNullToEmpty();
                    txtProdCls.CodeName = param["ITEMM_CLS_NM"].GetNullToEmpty();
                }
            };
            txtItemCd.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtItemRv.Clear();
                txtProdCls.Clear();
                spnPqty.EditValue = 0;
                spnPupr.EditValue = 0.0000;
                spnPamt.EditValue = 0.0000;
            };

            DataTable SalemanNo = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m_Cd1130, "CD1130", GlobalVar.CorpCd, GlobalVar.EmpNo);
            string SaleID = null;
            foreach (DataRow cnt in SalemanNo.Rows)
            {
                SaleID = cnt["ID"].GetNullToEmpty();
            }

            //영업담당자
            txtSalemanCls.SetInit(CodeHelpTypeEnum.GetCd4000m_Cd1130, "ID", "NM", new List<object> { "CD1130", GlobalVar.CorpCd, GlobalVar.EmpNo, txtSalemanCls.CodeName });
            //업체코드
            txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv4, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, SaleID, txtVendNo.CodeName });

            foreach (DataRow cnt in SalemanNo.Rows)
            {
                string SaleNo = cnt["CD_V1"].GetNullToEmpty();

                if (GlobalVar.EmpNo == SaleNo)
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

            spnPqty.EditValueChanged += spnPqty_EditValueChanged;
            spnPupr.EditValueChanged += spnPupr_EditValueChanged;

            SetFieldNames();

            spnPamt.SetEnable(false);
            txtItemRv.SetEnable(false);
            txtProdCls.SetEnable(false);
            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;

        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //제품자재구분
                //lupProdCls.SetDefault();
                //lupProdCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1110", GlobalVar.CorpCd);

                //영업계획구분
                lupSplnCls.SetDefault();
                lupSplnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1070", GlobalVar.CorpCd);

                //계획년월
                for (int i = 2015; i < 2041; i++)
                {
                    cboPlanYm.Properties.Items.Add(i);
                }

                for (int i = 1; i < 13; i++)
                {
                    cboPlanMm.Properties.Items.Add(i);
                }

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            txtItemRv.Clear();
            txtItemCd.CodeId = null;
            txtItemCd.CodeName = null;
            txtProdCls.CodeId = null;
            txtProdCls.CodeName = null;
            txtVendNo.CodeId = null;
            txtVendNo.CodeName = null;
            lupSplnCls.EditValue = "10";
            //lupProdCls.EditValue = "10";
            spnPqty.EditValue = 0;
            spnPupr.EditValue = 0.0000;
            spnPamt.EditValue = 0.0000;
            txtYy.EditValue = null;
            cboPlanYm.EditValue = System.DateTime.Today.Year;
            cboPlanMm.EditValue = System.DateTime.Today.Month;


            DataTable SalemanNo = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m_Cd1130, "CD1130", GlobalVar.CorpCd, GlobalVar.EmpNo);
            string SaleID = null;
            foreach (DataRow cnt in SalemanNo.Rows)
            {
                SaleID = cnt["ID"].GetNullToEmpty();
            }

            //영업담당자
            txtSalemanCls.SetInit(CodeHelpTypeEnum.GetCd4000m_Cd1130, "ID", "NM", new List<object> { "CD1130", GlobalVar.CorpCd, GlobalVar.EmpNo, txtSalemanCls.CodeName });
            //업체코드
            txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv4, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, SaleID, txtVendNo.CodeName });

            foreach (DataRow cnt in SalemanNo.Rows)
            {
                string SaleNo = cnt["CD_V1"].GetNullToEmpty();

                if (GlobalVar.EmpNo == SaleNo)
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

            this.EditMode = Enums.EditModeEnum.New;
            txtVendNo.Focus();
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

            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                this.EditMode = EditModeEnum.Modify;
                req = new DataRequest();

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM210110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;


                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataRow dr = res.GetData(0).Rows[0];
                    string PlanYM = null;
                    PlanYM = dr["PLAN_YM"].ToString();

                    txtYy.EditValue = dr["YY"];
                    spnSq.EditValue = dr["SQ"];
                    cboPlanYm.EditValue = PlanYM.Substring(0, 4);
                    cboPlanMm.EditValue = PlanYM.Substring(5, 2);
                    txtItemRv.EditValue = dr["ITEM_RV"];
                    lupSplnCls.EditValue = dr["SPLN_CLS"];
                    //lupProdCls.EditValue = dr["PROD_CLS"];
                    txtProdCls.CodeId = dr["PROD_CLS"];
                    txtProdCls.CodeName = dr["PROD_CLS_NM"];
                    txtSalemanCls.CodeId = dr["SALEMAN_CLS"];
                    txtSalemanCls.CodeName = dr["SALEMAN_CLS_NM"];
                    txtVendNo.CodeId = dr["VEND_NO"];
                    txtVendNo.CodeName = dr["VEND_NO_NM"];
                    txtItemCd.CodeId = dr["ITEM_CD"];
                    txtItemCd.CodeName = dr["ITEM_CD_NM"];
                    //txtPartCd.CodeId = dr["PART_CD"];
                    //txtPartCd.CodeName = dr["PART_CD_NM"];
                    spnPqty.EditValue = dr["PQTY"];
                    spnPupr.EditValue = dr["PUPR"];
                    spnPamt.EditValue = dr["PAMT"];

                    txtDataRegdt.EditValue = dr["DATA_REGDT"].ToString();
                    txtDataRegnt.EditValue = dr["DATA_REGNT"].ToString();

                    this.EditMode = Enums.EditModeEnum.Modify;

                    lupSplnCls.Focus();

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
        protected override void DataSave(object arg, SaveCallback callback)
        {
            if (DataValidate(lc) == false) return;

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                string PlanYm = null;
                PlanYm = cboPlanYm.EditValue.ToString() + "-" + cboPlanMm.EditValue.ToString().PadLeft(2, '0');

                req = new DataRequest();

                DataTable dtPD1000M = FuncEx.lcGroupToDataTable(layoutControlGroup2)
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_DEL_YN", "N")
                    .DataTableColumnInputData("V_YY", cboPlanYm.EditValue)
                    .DataTableColumnInputData("V_SQ", spnSq.EditValue)
                    .DataTableColumnInputData("V_PLAN_YM", PlanYm);


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM210110E10_A10 = dtPD1000M;


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataParam para = new DataParam();
                        if (res.GetData(0).Rows.Count > 0)
                        {
                            para.Add("YY", res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                            para.Add("SQ", res.GetData(0).Rows[0]["RTN_SQ"].ToString());
                        }

                        callback(arg, para);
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
                CloseWait();
            }
        }
        #endregion

        #region DataDelete
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            ShowWait();

            try
            {
                req = new DataRequest();

                string PlanYm = null;
                PlanYm = cboPlanYm.EditValue.ToString() + "-" + cboPlanMm.EditValue.ToString().PadLeft(2, '0');

                DataTable dtPD1000M = FuncEx.lcGroupToDataTable(lcGroupBase)
                    .DataTableColumnInputData("R_CRUD", "D10")
                    .DataTableColumnInputData("V_YY", cboPlanYm.EditValue)
                    .DataTableColumnInputData("V_SQ", spnSq.EditValue)
                    .DataTableColumnInputData("V_PLAN_YM", PlanYm);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM210110E10_A10 = dtPD1000M;


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, res.GetReturnValue());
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
                CloseWait();
            }
        }
        #endregion

        #region // 합계, 부가세 자동계산 //
        void spnPqty_EditValueChanged(object sender, EventArgs e)
        {
            UprSum();
        }
        void spnPupr_EditValueChanged(object sender, EventArgs e)
        {
            UprSum();
        }

        void UprSum()
        {
            try
            {
                int Pqty = Convert.ToInt32(spnPqty.EditValue);
                int Pupr = Convert.ToInt32(spnPupr.EditValue);

                spnPamt.EditValue = Pqty * Pupr;

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }

        }
        #endregion

        #region // 품목구분 //
        //void lupProdCls_EditValueChanged(object sender, EventArgs e)
        //{
        //    if (lupProdCls.EditValue.GetNullToEmpty() != String.Empty)
        //    {
        //        if (lupProdCls.EditValue.GetNullToEmpty() == "10")
        //        {
        //            txtItemCd.SetEnable(true);
        //            lcItemItemCd.Tag = true;
        //            txtItemCd.Focus();
        //        }
        //        else
        //        {
        //            txtItemCd.CodeId = null;
        //            txtItemCd.CodeName = null;
        //            lcItemItemCd.Tag = false;
        //            txtItemCd.SetEnable(false);
        //        }
        //    }

        //}
        #endregion
    }
}