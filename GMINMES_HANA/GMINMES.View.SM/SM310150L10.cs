#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : SM310150L10
// Description  : 수주현황조회
// Create By    : 2016.11.07 Kang Sang Kyu
// Modify By    : 2016.11.14 정동식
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

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraEditors.Controls;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;
using GMINMES.View.Controls;
using GMINMES.Win.Reports;
using GMINMES.View.Handler;

#endregion

namespace GMINMES.View.SM
{
    public partial class SM310150L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public SM310150L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            // 상세화면등 처리
            gridM10.RowClick += gridEx_RowClick;
            // 페이징
            gridM10.PagingChanged += gridEx_PagingChanged;
            //완료버튼 이벤트
            btnComY.Click += BtnComY_Click;
            //미완료버튼 이벤트
            btnComN.Click += BtnComN_Click;
            //중단버튼 이벤트
            btnComP.Click += BtnComP_Click;
            //BOM소요량조회 이벤트
            //btnMrp.Click += (sender, args) =>
            //{
            //    DataParam param = new DataParam();
            //    param.SetValue("RORD_NOSQ", string.Join(":", gridM10.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").Select(row => row["RORD_NO"].GetNullToEmpty() + "," + row["RORD_SQ"].GetNullToEmpty()).ToArray()));
            //    string RordList = null;
            //    RordList = param.GetValue("RORD_NOSQ").GetNullToEmpty();
            //    if (RordList == "")
            //    {
            //        MsgBox.Show("조회할 수주전표번호를 선택해주세요.");
            //        return;
            //    }
            //    SM310150P10 form = new SM310150P10();
            //    form.SetOpenFormSub(this, false, EditModeEnum.List, param);
            //    form.Show();
            //};

            //전체체크
            chkSelect.Click += chkSelect_Click;
        }
        #endregion

        #region 체크박스 클릭 이벤트

        //전체선택 클릭이벤트
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
            }

            for (int i = 0; i < gridM10.RecordCount; i++)
            {
                gridM10.SetValue(i, "CHK", CHK);
            }

        }

        #endregion

        //---------------------------------------------------------------------
        // 초기화
        //---------------------------------------------------------------------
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
                //거래처 찾기
                txtRordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtRordVendNo.CodeName });
                //부서찾기
                txtRordOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, txtRordOrgNo.CodeName });
                //담당자찾기
                txtRordEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", new List<object> { GlobalVar.CorpCd, txtRordEmpNo.CodeName });
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //수주구분 초기화
                lupRordCls.SetDefault();
                lupRordCls.SetNullText("All");
                lupRordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1010", GlobalVar.CorpCd);

                //지역구분초기화
                lupRegnCls.SetDefault();
                lupRegnCls.SetNullText("All");
                lupRegnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1050", GlobalVar.CorpCd);
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            // 컨트롤 초기화
            controls.CallMethod("Clear");
            // 수주날자 초기화
            dteRordDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
            dteRordDt.DateToEdit.DateTime = DateTime.Now;
            // 납기일자 초기화
            dteReqDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-3);
            dteReqDt.DateToEdit.DateTime = DateTime.Now.AddDays(+3);
            //완료여부 초기화
            chkComYn.EditValue = "";
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridM10.Init();
            gridM10.ShowPaging = true;
            gridM10.SetPageSize(100);

            gridM10.ShowFooter = true;

            gridM10.AddColumn("CHK", "선택");
            gridM10.AddColumn("CORP_CD",false);
            gridM10.AddColumn("RORD_NO","수주번호");
            gridM10.AddColumn("RORD_SQ", HorzAlignment.Center);
            gridM10.AddColumn("ITEM_CD");
            gridM10.AddColumn("ITEM_NM");
            gridM10.AddColumn("ITEM_RV",false);
            gridM10.AddColumn("ITEM_SIZE");
            gridM10.AddColumn("SUB_SIZE");
            gridM10.AddColumn("TEAM_CLS_NM");
            gridM10.AddColumn("RORD_DT", HorzAlignment.Center, FormatType.DateTime, "d");
            gridM10.AddColumn("RORD_CLS");
            gridM10.AddColumn("RORD_CLS_NM", HorzAlignment.Center);
            gridM10.AddColumn("CAU_RORD_NO", "원인수주번호", HorzAlignment.Center);
            gridM10.AddColumn("CAU_RORD_SQ", "순번");
            gridM10.AddColumn("PROV_CLS_NM", "사급구분", HorzAlignment.Center);
            gridM10.AddColumn("RORD_ORG_NO");
            gridM10.AddColumn("RORD_ORG_NM");
            gridM10.AddColumn("RORD_EMP_NO");
            gridM10.AddColumn("RORD_EMP_NM");
            gridM10.AddColumn("RORD_VEND_NO");
            gridM10.AddColumn("RORD_VEND_NM");
            gridM10.AddColumn("VEND_REPR");
            gridM10.AddColumn("RCV_REPR");
            gridM10.AddColumn("QTY", "수주수량", HorzAlignment.Far, FormatType.Numeric, "N2");
            gridM10.AddColumn("OUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "N2");
            gridM10.AddColumn("JQTY", "잔량", HorzAlignment.Far, FormatType.Numeric, "N2");
            gridM10.AddColumn("UPR", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("AMT", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridM10.AddColumn("REQ_DT", "납품요구일자", HorzAlignment.Center, FormatType.DateTime, "d");
            gridM10.AddColumn("REQ_POSI");
            gridM10.AddColumn("REGN_CLS");
            gridM10.AddColumn("REGN_CLS_NM");
            gridM10.AddColumn("COM_NM","완료", HorzAlignment.Center);
            gridM10.AddColumn("EDIR_YN", HorzAlignment.Center);
            gridM10.AddColumn("REMK");
                        
            gridM10.SetRepositoryItemCheckEdit("CHK");
            gridM10.SetEditable("CHK");
            

            // 보임숨김처리
            gridM10.SetVisible(false
                , "CORP_CD"                
                , "RORD_CLS"
                , "RORD_ORG_NO"
                , "RORD_EMP_NO"
                , "RORD_VEND_NO"
                , "REGN_CLS"
                , "RORD_EMP_NM"
                , "DUZN_RORD_NO"
                );
            gridM10.BestFitColumns();

            //컬럼 고정길이 값
            gridM10.SetWidth("QTY", 80);
            gridM10.SetWidth("JQTY", 80);
            gridM10.SetWidth("UPR", 100);
            gridM10.SetWidth("AMT", 100);

            gridM10.EmptyDataTableBinding();
            //gridM10.DataTable.Columns["JQTY"].Expression = "QTY - OUT_QTY";
        }
        #endregion


        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        #region gridEx_RowClick
        void gridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            // 로우 더블클릭시 처리
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                object cd = gridM10.GetValue(e.RowHandle, "RORD_NO");
                if (cd != null)
                {
                    ShowEdit(cd);
                }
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

        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                SM310110E10 form = new SM310110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 툴바버튼 핸들링
        //---------------------------------------------------------------------
        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        //---------------------------------------------------------------------
        // 데이터 핸들링
        //---------------------------------------------------------------------
        #region DataLoad
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PAGE_NO", gridM10.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridM10.PageSize)
                    .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue);


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM310150L10_R10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    //TODO : Young Expression을 Dataload시에 사용하기(데이터테이블을 만든 후, 컬럼 add 하면서 Expression 후 데이터 소스에 적용)
                    DataTable dt = res.GetData(0);
                    dt.Columns.Add("JQTY", typeof(decimal), "QTY - OUT_QTY");
                    gridM10.DataSource = dt;
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM10.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridM10.SetPaging();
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

        #region 완료Update

        private void BtnComN_Click(object sender, EventArgs e)
        {
            ComYNUpdate("N");
        }

        private void BtnComY_Click(object sender, EventArgs e)
        {
            ComYNUpdate("Y");
        }

        private void BtnComP_Click(object sender, EventArgs e)
        {
            ComYNUpdate("P");
        }

        private void ComYNUpdate(string pram)                  //작업 완료나 미완료 버튼을 클릭했을 때 호출되는 메서드이다.
        {
            if (gridM10.FocusedRowHandle < 0)                   //선택된 로우가 0개 미만이라면 return
                return;

            gridM10.MainView.PostEditor();  
            gridM10.MainView.UpdateCurrentRow();    

            var chekedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
            //새로운 데이터테이블을 복사하여 체크가 Y인 로우들을 checkedRows에 담는다

            if(chekedRows.Any())            //만약에 요소가 하나라도 있다면
            {
                DataTable comYnUpdate = chekedRows.CopyToDataTable().SetParaRename()    
                    //체크된로우의 복사된 데이터 테이블의 파라미터 이름을 설정해준다
                                    .DataTableColumnInputData("R_CRUD", "U10")
                                    .DataTableColumnInputData("V_COM_YN", pram);    //완료구분에 pram 데이터 전달

                List<SendDataV2> list = new List<SendDataV2>();     //SendDataV2형식의list의 인스턴스 생성
                list.Add(new SendDataV2("USP_SM310150L10_R10", comYnUpdate));   //리스트에 프로시저와 comYnUpdate DataTable 을 담는다

                ReturnData rtn = ProcCall(list);            //ProCall 메서드를 호출하여 리스트에 맞는 데이터들을 반환받고 그것을 rtn에 담는다

                if (rtn.success)        //데이터를 반환하는데 성공했다면
                {
                    ShowMsgBox("처리 되었습니다.");        //처리되었습니다 라는 메세지를 띄운다
                    DataLoad(null);                        //DataLoad 메서드 호출
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);          
                }
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
        } 
        #endregion
    }
}