#region Header
//---------------------------------------------------------------------------
//
// Class Name   : SM350120L10
// Description  : 생산계획대비실적
// Create By    : 2017.08.16 김영회
// Modify By    : 2020.05.14 박민지
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Enums;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using DevExpress.XtraEditors.Controls;
using DevExpress.Data;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;

namespace GMINMES.View.SM
{
    public partial class SM350120L10 : BaseForm
    {

        #region Constructor
        public SM350120L10()
        {
            InitializeComponent();


            //대분류 동적콤보
            lupItem1Cls.EditValueChanged += (object sender, EventArgs e) =>
            {
                lupItem2Cls.DataSource = null;

                if (lupItem1Cls.EditValue.GetNullToEmpty() == "")
                {
                    if (lupItem2Cls.Tag != null)
                    {
                        lupItem2Cls.DataSource = lupItem2Cls.Tag;
                    }
                }
                else
                {
                    DataTable dt = lupItem2Cls.Tag as DataTable;
                    if (dt != null)
                    {
                        var rowFilter = dt.AsEnumerable()
                            .Where(row => row["CD_V1"].GetNullToEmpty() == lupItem1Cls.EditValue.GetNullToEmpty());
                        if (rowFilter.Any())
                        {
                            lupItem2Cls.DataSource = rowFilter.CopyToDataTable();
                        }
                    }
                }
                lupItem2Cls.EditValue = "";
            };

        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            if (this.MainParent != null && (this.MainParent.Contains("SM350120L10") || this.MainParent.Contains("SM350120L10")))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Cancel = false,
                    Delete = false,
                    Confirm = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    New = false,
                    Export = true,
                    Print = true,
                    Preview = true
                });
            }
            else
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Save = false,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Cancel = false,
                    Delete = false,
                    Confirm = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    New = false,
                    Export = true,
                    Print = true,
                    Preview = true
                });
            }

        }

        protected override void InitControls()
        {
            //계획담당자
            txtPlanEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtPlanEmpNo.CodeName });

            //계획부서코드
            txtPlanOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv3, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtPlanOrgNo.CodeName });

            //대분류
            lupItem1Cls.SetDefault();
            lupItem1Cls.SetNullText("선택");
            lupItem1Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1020", GlobalVar.CorpCd);
            lupItem1Cls.DataSource = (lupItem1Cls.Tag as DataTable).Copy();
            if (lupItem1Cls.RowCount > 0) lupItem1Cls.SelectedIndex = 0;

            //중분류
            lupItem2Cls.SetDefault();
            lupItem2Cls.SetNullText("선택");
            lupItem2Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1030", GlobalVar.CorpCd);
            lupItem2Cls.DataSource = (lupItem2Cls.Tag as DataTable).Copy();
            if (lupItem2Cls.RowCount > 0) lupItem2Cls.SelectedIndex = 0;

            try
            {
                SetFieldNames();

                //TODO : Young 검색조건에 공통코드 Default 하기
                txtPlanOrgNo.CodeId = GlobalVar.OrgNo;
                txtPlanOrgNo.CodeName = GlobalVar.OrgNm;
                datPlanDt.EditFrValue = DateTime.Now.AddDays(0);
                datPlanDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
                datPlanDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        //protected override void DataInit()
        //{
        //    //승인여부 초기화
        //    chkAppYn.EditValue = "";
        //}

        protected override void InitGrid()
        {
            try
            {
                gridM10.Init();
                gridM10.AddColumn("PLAN_NO", "계획번호", HorzAlignment.Center);
                gridM10.AddColumn("PLAN_ORG_NO", "계획부서코드", false);
                gridM10.AddColumn("PLAN_ORG_NM", "계획부서명");
                gridM10.AddColumn("PLAN_EMP_NO", "계획담당코드", false);
                gridM10.AddColumn("PLAN_EMP_NM", "계획담당", HorzAlignment.Center);
                gridM10.AddColumn("ITEM_CD", "제품코드");
                gridM10.AddColumn("ITEM_NM", "제품명");
                gridM10.AddColumn("ITEM_RV", "제품리비전");
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("PLAN_DT", "계획생산일자", HorzAlignment.Center, FormatType.DateTime, "d");
                gridM10.AddColumn("ITEM1_CLS", "대분류코드", false);
                gridM10.AddColumn("ITEM1_CLS_NM", "대분류");
                gridM10.AddColumn("ITEM2_CLS", "중분류코드", false);
                gridM10.AddColumn("ITEM2_CLS_NM", "중분류");
                gridM10.AddColumn("QTY", "계획수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("REMK", "비고");

                //TODO : Young Grid Validation을 Init에서 Tag 함, if (DataValidate(gridM10) == false) return; 을 쓰기 위해 NotZero, Required가 필요함
                //gridM10.SetRepositoryItemSpinEdit("QTY", "n0", null, false, true);
                //gridM10.MainView.Columns["QTY"].Tag = ValiType.NotZero;
                //gridM10.MainView.Columns["PLAN_EMP_NM"].Tag = ValiType.Require;
                //gridM10.MainView.Columns["ITEM_NM"].Tag = ValiType.Require;
                //gridM10.SetRepositoryItemDateEdit("PLAN_DT", "d");

                //TODO : Young Grid Edit 활성화 한번에 주기
                //gridM10.Editable = true;
                //gridM10.SetEditable(new List<string>
                //{
                //    "PLAN_EMP_NM", "ITEM_NM", "QTY", "PLAN_DT", "EQUI_NM", "LINE_CLS_NM", "MOLD_NM", "REMK"
                //});

                //TODO : Young Grid MinWidth 값 주기
                gridM10.Columns["QTY"].MinWidth = 80;
                gridM10.Columns["REMK"].MinWidth = 80;

                //TODO : Young Empty그리드 일 때, 데이터가 들어갈 수 있게 Binding
                gridM10.EmptyDataTableBinding(true);
                
                gridM10.SetEnable(true);

                gridM10.BestFitColumns();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                                                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM350120L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM10.DataSource = res.GetData(0);
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM10.BestFitColumns();
                    SetRecords(gridM10.TotalRecords, gridM10.CurrentRecords);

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


        #region 계획담당 이벤트
        //void gridExEmpNo_EditValueChanged(object sender, EventArgs e)
        //{
        //    gridM10.PostEditor();
        //    object value = ((ButtonEdit)sender).EditValue;
        //    if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
        //    {
        //        gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "PLAN_EMP_NM", null);
        //        gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "PLAN_EMP_NO", null);
        //    }
        //}

        #endregion
    }
}