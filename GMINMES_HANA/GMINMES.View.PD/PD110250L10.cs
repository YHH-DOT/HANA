#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD110250L10
// Description  : BOM리스트
// Create By    : 2014.02.11.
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

namespace GMINMES.View.PD
{
    public partial class PD110250L10 : BaseForm
    {
        #region Constructor
        public PD110250L10()
        {
            InitializeComponent();
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            SetFieldNames();

            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = true,
                Preview = true
            });


            //대분류
            lupItem1Cls.SetDefault();
            lupItem1Cls.SetNullText("ALL");
            lupItem1Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1020", GlobalVar.CorpCd);
            if (lupItem1Cls.RowCount > 0) lupItem1Cls.SelectedIndex = 0;

            //중분류
            lupItem2Cls.SetDefault();
            lupItem2Cls.SetNullText("ALL");
            lupItem2Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1030", GlobalVar.CorpCd);
            if (lupItem2Cls.RowCount > 0) lupItem2Cls.SelectedIndex = 0;

            //소분류
            lupItem3Cls.SetDefault();
            lupItem3Cls.SetNullText("ALL");
            lupItem3Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1040", GlobalVar.CorpCd);
            if (lupItem3Cls.RowCount > 0) lupItem3Cls.SelectedIndex = 0;


            txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });

        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.AddColumn("BOM", "BOM", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_NM", "품명");
            gridEx.AddColumn("ITEM_SIZE", "규격");
            gridEx.AddColumn("ITEMM_CLS_NM", "제품구분");
            gridEx.AddColumn("ITEM1_CLS_NM", "대분류");
            gridEx.AddColumn("ITEM2_CLS_NM", "중분류");
            gridEx.AddColumn("ITEM3_CLS_NM", "소분류");
            gridEx.AddColumn("UP_ITEM_CD", "대표제품코드");
            gridEx.AddColumn("UP_ITEM_NM", "대표제품명");
            gridEx.AddColumn("OBT_CUST_NO", "납품업체번호");
            gridEx.AddColumn("MODEL_NM", "모델");
            gridEx.AddColumn("CUST_ITEM_CD", "업체제품코드");
            gridEx.AddColumn("PRIM_ITEM_CD", "고객제품코드");
            gridEx.AddColumn("DUZN_ITEM_CD", "더존제품코드");
            gridEx.AddColumn("ITEM_SIZE", "규격");
            gridEx.AddColumn("ITEM_PRI", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("UNIT_CLS_NM", "단위");
            gridEx.AddColumn("PACK_CLS_NM", "포장단위");
            gridEx.AddColumn("PACK_CNT", "포장갯수", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("SAFE_QTY", "안전재고", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("REGN_CLS_NM", "지역구분", HorzAlignment.Center);
            gridEx.AddColumn("POSI_CLS_NM", "위치구분", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_RV", "리비전");
            gridEx.AddColumn("PARTS_CNT", "부품갯수", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("USE_YN_NM", "사용여부", HorzAlignment.Center);

            gridEx.SetWidth("ITEM_CD", 80);
            gridEx.SetWidth("ITEM_NM", 150);

            gridEx.Columns["BOM"].Fixed = FixedStyle.Left;
            gridEx.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
            gridEx.Columns["ITEM_NM"].Fixed = FixedStyle.Left;

            gridEx.BestFitColumns();

            gridEx.RowCellClick += gridEx_RowCellClick;
        }
        #endregion

        #region gridEx_RowCellClick
        void gridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (e.RowHandle < 0)
                    return;

                string strItem_Cd = gridEx.GetValue(e.RowHandle, "ITEM_CD").ToString();

                //if (gridEx.GetValue(e.RowHandle, "BOM").ToString() == "N")
                //    strItem_Cd = null;

                ShowEdit(strItem_Cd);
            }
        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                PD110250E10 form = new PD110250E10();
                //PD110250E20 form = new PD110250E20();

                if (this.Owner != null)
                {
                    form.SetOpenFormSub(this.Owner, false, EditModeEnum.New, data, this.ReferData);
                }
                else
                {
                    form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                }
                form.Show();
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

        #region DataInit
        protected override void DataInit()
        {
            /*
            lupItemm_Cls.Clear();
            lupItem1_Cls.Clear();
            lupItem2_Cls.Clear();
            lupItem3_Cls.Clear();
            */
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "")
                                        //..DataTableColumnInputData("V_PART_SQ", "1")
                                        .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd);
                                        

                //DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().DataTableColumnInputData("R_CRUD", "R10").SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110250L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridEx.DataSource = res.GetData(0);
                    gridEx.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;                              
                    gridEx.BestFitColumns();
                    SetRecords(gridEx.TotalRecords, gridEx.CurrentRecords);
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
    }
}