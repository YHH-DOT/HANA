#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PS210510L10
// Description  : 매출마감 현황
// Create By    : 2017-07-25 김영회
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
using GMINMES.View.Controls;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.Handler;
using DevExpress.XtraEditors.Controls;
using GMINMES.View.PD;

namespace GMINMES.View.PS
{
    public partial class PS210510L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PS210510L10()
        {
            InitializeComponent();

           this.Shown += PS210510L10_Shown; //gridM00에 데이터 뿔려줌.

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //좌측 그리드 클릭 이벤트
            gridM00.RowCellClick += gridScloVendNo_RowCellClick;                   
        }        

        private void PS210510L10_Shown(object sender, EventArgs e)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PS210510L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R11")
                                ));
            ReturnData rtn = ProcCallAndBind(gridM00, list);

            //조회시 그리드 클리어 및 과세구분 Default 처리
            //gridM00.Clear();           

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
            //거래처코드
            txtScloVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtScloVendNo.CodeName });

            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                //검색조건 기간을 1달전 ~ 현재
                datScloDt.EditFrValue = DateTime.Now.AddMonths(-1);
                datScloDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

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
            gridM10.Init();
            gridM10.ShowFooter = true;
            
            //좌측 Grid
            gridM00.AddColumn("VEND_NM", "거래처명");
            gridM00.AddColumn("EXCUT_NM", "대표자", HorzAlignment.Center);
            gridM00.MainView.OptionsView.ShowGroupPanel = true;
            gridM00.SetWidth("VEND_NM", 200);
            gridM00.SetWidth("EXCUT_NM", 100);

            //우측 Grid 수불거래처, 수불거래처명은 Hidden 처리
            gridM10.AddColumn("SCLO_NO", "마감번호");
            gridM10.AddColumn("SCLO_SQ", "순번", HorzAlignment.Center);
            gridM10.AddColumn("PROD_CLS_NM", "품목구분", HorzAlignment.Center);
            gridM10.AddColumn("ITEM_CD", "품목코드");
            gridM10.AddColumn("ITEM_NM", "품명");
            gridM10.AddColumn("ITEM_RV", "리비전",false);
            gridM10.AddColumn("ITEM_SIZE", "규격");
            gridM10.AddColumn("SUB_SIZE", "하위규격");
            gridM10.AddColumn("CUPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("CQTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("CAMT", "공급가액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("CVAT", "부가세", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.AddColumn("CTOT", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridM10.EmptyDataTableBinding();
            gridM10.BestFitColumns();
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

        #region DataLoad
        protected override void DataLoad(object param)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PS210510L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R11")                                  
                                ));
            ReturnData rtn = ProcCallAndBind(gridM00, list);

            //조회시 그리드 클리어
            gridM10.Clear();
        }
        #endregion

        #region gridEx_RowCellClick
        void gridScloVendNo_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                if (e.RowHandle < 0)
                    return;
                
                txtScloVendNo.CodeName = gridM00.GetValue(gridM00.FocusedRowHandle, "VEND_NM").GetNullToEmpty();
                txtScloVendNo.CodeId = gridM00.GetValue(gridM00.FocusedRowHandle, "SCLO_VEND_NO").GetNullToEmpty();

                DataParam data = new DataParam();

                //거래처를 선택 후, 바로 미리보기를 할 경우가 있으므로 우측 그리드를 ActiveControl 해줌.
                gridM10.ActiveControl = gridM10.MainGrid;

                //해당 화면의 PrintHeader를 지정
                gridM10.PrintHeader = "매출마감현황";

                //좌측 Row 클릭시 데이터를 파라미터로 넘기기
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("SCLO_VEND_NO", gridM00.GetValue(gridM00.FocusedRowHandle, "SCLO_VEND_NO").GetNullToEmpty());
                data.Add("SCLO_DT_ST", datScloDt.EditFrValue.GetNullToEmpty());
                data.Add("SCLO_DT_ED", datScloDt.EditToValue.GetNullToEmpty());

                //rtn 데이터 가져오기
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_CD1000M0000_R10", new DataTable().RowAdd().DataTableColumnInputData("R_CRUD", "R10")));
                list.Add(new SendDataV2("USP_CD130110L10_R10", new DataTable().RowAdd().DataTableColumnInputData("V_VEND_NO", txtScloVendNo.CodeId.GetNullToEmpty()).DataTableColumnInputData("R_CRUD", "R11")));
                ReturnData rtn = ProcCall(list);

                DataParam reportParam = new DataParam();

                reportParam.SetValue("VEND_NM", txtScloVendNo.CodeName.GetNullToEmpty());
                reportParam.SetValue("VEND_BREG_RSNO", rtn.data.GetData(1).Rows[0]["BREG_RSNO"].GetNullToEmpty());
                reportParam.SetValue("TEL_NO", rtn.data.GetData(1).Rows[0]["TELNO"].GetNullToEmpty());
                reportParam.SetValue("FAX_NO", rtn.data.GetData(1).Rows[0]["FAXNO"].GetNullToEmpty());
                reportParam.SetValue("ADDR_MAIN", rtn.data.GetData(1).Rows[0]["ADDR_MAIN"].GetNullToEmpty());
                reportParam.SetValue("ADDR_GITA", rtn.data.GetData(1).Rows[0]["ADDR_GITA"].GetNullToEmpty());

                reportParam.SetValue("OUR_VEND_NM", rtn.data.GetData(0).Rows[0]["CORP_NM"].GetNullToEmpty());
                reportParam.SetValue("TOTAL_AMT", "금액나오는곳");

                //GridEx.PrintExt.cs 파일에 DataParam을 전역변수로 선언해놓고 대입
                gridM10.ReportParam = reportParam;

                ShowEdit(data);
            }
        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                List<DataParam> listDataParam = data as List<DataParam>;
                list.Add(new SendDataV2("USP_PS210510L10_R10", (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                                      .DataTableColumnInputData("R_CRUD", "R10")
                                    ));

                ReturnData rtn = ProcCallAndBind(gridM10, list);
                if (rtn.success)
                {
                    DataTable dtMst = rtn.data.GetData(0).Copy();

                    dtMst.AcceptChanges();

                    DataSet ds = new DataSet();

                    ds.Tables.Add(dtMst);

                    gridM10.DataSource = ds.Tables[0];
                    gridM10.MainView.ExpandAllRows();
                    gridM10.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion       
    }
}