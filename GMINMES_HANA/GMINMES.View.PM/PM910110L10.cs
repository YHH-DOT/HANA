#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM910110L10
// Description  : 생산집계표
// Create By    : 2017-11-27 김영회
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

using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;
using DevExpress.XtraGrid.Columns;
using GMINMES.View.Controls;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.Handler;
using GMINMES.View;
using GMINMES.View.UserControls;  
using DevExpress.XtraEditors.Controls;


namespace GMINMES.View.PM
{
    public partial class PM910110L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        #endregion

        #region Constructor
        public PM910110L10()
        {
            InitializeComponent();

            //화면 열릴 때 조회 이벤트
            this.Shown += PM910110L10_Shown;

            //리포트
            //btnReport.Click += BtnReport_Click;
        }
                
        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            //가용버튼 설정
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
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                //생산량집계표 시작일자, 종료일자
                datQryDt10.EditFrValue = DateTime.Now.AddDays(-7);
                datQryDt10.EditToValue = DateTime.Now;

                //사원별불량집계표 시작일자, 종료일자
                datQryDt20.EditFrValue = DateTime.Now.AddDays(-7);
                datQryDt20.EditToValue = DateTime.Now;

                layoutControlItem4.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            //생산량집계표 Grid
            gridM10.Init();
            gridM10.ShowFooter = true;

            gridM10.AddColumn("WORK_DT"  , "작업일자");
            gridM10.AddColumn("TEAM_CLS"   , false);
            gridM10.AddColumn("TEAM_CLS_NM", "사업부명");
            gridM10.AddColumn("ITEMM_CLS", "품목분류",false);
            gridM10.AddColumn("ITEMM_CLS_NM", "품목분류명");
            gridM10.AddColumn("ITEM_CD", "품목코드");
            gridM10.AddColumn("ITEM_NM", "품목명");
            gridM10.AddColumn("ITEM_RV", "품목리비전",false);
            gridM10.AddColumn("ITEM_SIZE", "규격");
            gridM10.AddColumn("SUB_SIZE", "하위규격");
            gridM10.AddColumn("PROC_NM", "공정명");
            gridM10.AddColumn("PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("LOSS_QTY", "LOSS수량", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM10.MainView.OptionsFind.AllowFindPanel = true;
            gridM10.MainView.OptionsFind.AlwaysVisible = true;

            gridM10.BestFitColumns();
            
            //setMerge는 협의 후 결정
            gridM10.SetMerge(new List<string> { "WORK_DT","TEAM_CLS","ITEMM_CLS","ITEM_CD","ITEM_RV" });

            //사원별불량집계표 Grid
            gridM20.Init();
            gridM20.ShowFooter = true;

            gridM20.AddColumn("WORK_DT", "작업일자");
            gridM20.AddColumn("EMP_NO", false);
            gridM20.AddColumn("EMP_NM", "작업자명", HorzAlignment.Center);
            gridM20.AddColumn("ITEM_CD", "품목코드");
            gridM20.AddColumn("ITEM_NM", "품목명");
            gridM20.AddColumn("ITEM_RV", "품목리비전",false);
            gridM20.AddColumn("ITEM_SIZE", "규격");
            gridM20.AddColumn("SUB_SIZE", "하위규격");
            gridM20.AddColumn("PROC_CD", "공정코드",false);
            gridM20.AddColumn("PROC_NM", "공정명");
            gridM20.AddColumn("PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.AddColumn("LOSS_QTY", "LOSS수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM20.MainView.OptionsFind.AllowFindPanel = true;
            gridM20.MainView.OptionsFind.AlwaysVisible = true;

            gridM10.SetMerge(new List<string> { "WORK_DT", "WORK_EMP_NO", "ITEM_CD", "ITEM_RV", "PROC_CD" });

            gridM20.BestFitColumns();
        }

        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PM910110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                ));
                ReturnData rtn = ProcCallAndBind(gridM10, list);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        private void PM910110L10_Shown(object sender, EventArgs e)
        {
            ShowEdit(null);
        }

        #region DataLoad
        protected override void DataLoad(object param)
        {
            try
            {
                //생산량집계표 호출
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PM910110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                ));
                ReturnData rtn = ProcCallAndBind(gridM10, list);

                //사원별불량집계표 호출
                List<SendDataV2> list2 = new List<SendDataV2>();
                list2.Add(new SendDataV2("USP_PM910110L10_R20", FuncEx.lcGroupToDataTable(lcGroupSearch1)
                                      .DataTableColumnInputData("R_CRUD", "R10")
                                    ));
                ReturnData rtn2 = ProcCallAndBind(gridM20, list2);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region 버튼 이벤트
        //private void BtnReport_Click(object sender, EventArgs e)
        //{
        //    PM150112T10 report = new PM150112T10(new DataParam() {
        //         {"QRY_DT10_ST", datQryDt10.EditFrValue.ToString()}
        //        ,{"QRY_DT10_ED", datQryDt10.EditToValue.ToString()}
        //        ,{"ORG_Name", GlobalVar.OrgNm }
        //        ,{"USER_Name",GlobalVar.UserName } });
        //}
        #endregion

        private void btnReport_Click_1(object sender, EventArgs e)
        {

        }
    }
}