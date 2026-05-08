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
    public partial class PD110250L20 : BaseForm
    {
        #region Constructor
        public PD110250L20()
        {
            InitializeComponent();
            gridEx.PagingChanged += gridEx_PagingChanged;

            //BOM 'Y'로 되어있는것은 Check 안되도록 이벤트 설정
            gridEx.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
            {
                string bomYn = gridEx.GetValue(gridEx.MainView.FocusedRowHandle, "BOM").GetNullToEmpty();

                if (bomYn == "Y")
                {
                    e.Cancel = true;
                }
            };

            //복사버튼 이벤트
            btnCopyItem.Click += BtnCopyItem_Click;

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

            //품목분류
            lupItemmCls.SetDefault();
            lupItemmCls.SetNullText("선택");
            lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);

            //대상 BOM
            txtCopyItem.SetInit(CodeHelpTypeEnum.GetPd1100m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtCopyItem.CodeName });

            if (lupItemmCls.RowCount > 0) lupItemmCls.SelectedIndex = 0;

            //BOM 복사 기능 숨김
            lcItemCopyItem.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            layoutControlItem3.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.ShowPaging = true;
            gridEx.SetPageSize(100);
            gridEx.AddColumn("CHK", "체크",false);
            gridEx.AddColumn("BOM", "BOM", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_NM", "품목명");
            gridEx.AddColumn("ITEM_RV", "리비전", false);
            gridEx.AddColumn("ITEM_SIZE", "규격");
            gridEx.AddColumn("SUB_SIZE", "하위규격", false);
            gridEx.AddColumn("ITEMM_CLS_NM", "품목구분");
            gridEx.AddColumn("ITEM1_CLS_NM", "대분류", false);
            gridEx.AddColumn("ITEM2_CLS_NM", "중분류", false);
            gridEx.AddColumn("ITEM3_CLS_NM", "소분류", false);
            gridEx.AddColumn("UP_ITEM_CD", "대표품목코드", false);
            gridEx.AddColumn("UP_ITEM_NM", "대표품목명", false);
            gridEx.AddColumn("OBT_CUST_NO", "납품업체번호", false);
         //   gridEx.AddColumn("MODEL_NM", "모델", false);
            gridEx.AddColumn("CUST_ITEM_CD", "업체품목코드");
            gridEx.AddColumn("PRIM_ITEM_CD", "고객품목코드", false);
         //   gridEx.AddColumn("DUZN_ITEM_CD", "더존품목코드", false);
            gridEx.AddColumn("ITEM_PRI", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("UNIT_CLS_NM", "단위", false);
            gridEx.AddColumn("PACK_CLS_NM", "포장단위", false);
            //gridEx.AddColumn("PACK_CNT", "포장갯수", HorzAlignment.Far, FormatType.Numeric, "n0");
            //gridEx.AddColumn("SAFE_QTY", "안전재고", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("REGN_CLS_NM", "지역구분", false);
            gridEx.AddColumn("POSI_CLS_NM", "위치구분", false);
            //   gridEx.AddColumn("ITEM_RV", "리비전", false);
            //gridEx.AddColumn("PARTS_CNT", "부품갯수", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridEx.AddColumn("INS_YN", "검사여부", HorzAlignment.Center);
            gridEx.AddColumn("STO_MG_YN", "재고관리여부", HorzAlignment.Center);
            gridEx.AddColumn("SET_YN", "HACCP여부", HorzAlignment.Center);
            gridEx.AddColumn("LOT_YN", "LOT여부", HorzAlignment.Center);
            gridEx.AddColumn("USE_YN_NM", "사용여부", HorzAlignment.Center);

            gridEx.SetRepositoryItemCheckEdit("CHK");
            gridEx.SetEditable("CHK");

            gridEx.SetWidth("ITEM_CD", 80);
            gridEx.SetWidth("ITEM_NM", 150);

            gridEx.Columns["CHK"].Fixed = FixedStyle.Left;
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
            if(e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                if (e.RowHandle < 0)
                    return;
                //BOM이 등록이 안되어있다면, 선택 BOM에 값이 안들어가게 Validation
                if(gridEx.GetValue(e.RowHandle, "BOM").ToString() == "Y")
                {
                    txtCopyItem.CodeId = gridEx.GetValue(e.RowHandle, "ITEM_CD").ToString();
                    txtCopyItem.CodeName = gridEx.GetValue(e.RowHandle, "ITEM_NM").ToString();
                } else
                {
                    txtCopyItem.CodeId = "";
                    txtCopyItem.CodeName = "";
                }
            }

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (e.RowHandle < 0)
                    return;

                DataParam data = new DataParam();
                data.Add("ITEM_CD",gridEx.GetValue(e.RowHandle, "ITEM_CD"));
                data.Add("ITEM_RV", gridEx.GetValue(e.RowHandle, "ITEM_RV"));
                data.Add("BOM_RV", gridEx.GetValue(e.RowHandle, "BOM_RV"));

                ShowEdit(data);
            }
        }
        #endregion

        #region gridEx_PagingChanged
        void gridEx_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                PD110250E30 form = new PD110250E30();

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
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_PAGE_NO", gridEx.PageNo)
                                        .DataTableColumnInputData("V_PAGE_SIZE", gridEx.PageSize); 
                                        

                //DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().DataTableColumnInputData("R_CRUD", "R10").SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD110250L20_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridEx.DataSource = res.GetData(0);
                    gridEx.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridEx.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridEx.SetPaging();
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

        #region BOM복사
        private void BtnCopyItem_Click(object sender, EventArgs e)
        {
            //체크된 데이터 확인
            var chekedRows = gridEx.DataTable.Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
            if (chekedRows.Any())
            {
                if (MsgBox.Show("선택된 BOM을 체크된 BOM에 복사하시겠습니까?", "Confirm", MessageBoxButtons.OKCancel) != DialogResult.OK)
                {
                    return;
                }
                else
                {
                    //체크 데이터는 ITEM_CD를, 대상 데이터는 txtCopyItem.codeId를 가져옴.
                    DataTable gridCopyItem = chekedRows.CopyToDataTable().SetParaRename()
                      .DataTableColumnInputData("R_CRUD", "I10")
                      .DataTableColumnInputData("V_ITEM_CD_ORG", txtCopyItem.CodeId.GetNullToEmpty());

                    //그리드값 저장
                    List<SendDataV2> list = new List<SendDataV2>();
                    list.Add(new SendDataV2("USP_PD110250L20_P10", gridCopyItem));

                    ReturnData rtn = ProcCall(list);

                    if (rtn.success)
                    {
                        ShowMsgBox("처리 되었습니다.");
                        //대상 BOM 초기화
                        txtCopyItem.CodeId = "";
                        txtCopyItem.CodeName = "";
                        DataLoad(null);
                    }
                    else
                    {
                        ShowErrBox(rtn.errorMessage);
                    }
                }
            }
            else
            {
                ShowMsgBox("체크된 대상 BOM이 없습니다.");
            }

        }
        #endregion
    }
}