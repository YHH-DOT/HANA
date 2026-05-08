#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : SM310110E20
// Description  : 수주등록
// Create By    : 2016.11.07 Kang Sang Kyu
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

#endregion

namespace GMINMES.View.SM
{
    public partial class SM310110E20 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region 변수선언
        string[] returnVal = null;
        public object returnValue = new object();
        public string rordVendNo = string.Empty;
        public string rordVendNm = string.Empty;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public SM310110E20()
        {
            InitializeComponent();
            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridEx.RowClick += gridEx_RowClick;

            this.Text = "수주납품장소정보 검색";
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
                Export = false,
                Print = false,
                Preview = false,
                Refresh = true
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
                //txtRordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, rordVendNo });
                //2020.09.24 PMJ 납품장소 찾을 때 선택업체 바인딩, 검색조건 비활성화 (구버전 : 다른 업체의 납품장소까지 검색가능)
                txtRordVendNo.CodeId = rordVendNo;
                txtRordVendNo.CodeName = rordVendNm;
                txtRordVendNo.SetEnable(false);

                this.Text = "수주납품장소정보 검색";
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
            controls.CallMethod("Clear");
            txtRordVendNo.CodeId = "";
            txtRordVendNo.CodeName = "";

        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();

            gridEx.AddColumn("CORP_CD", false);
            gridEx.AddColumn("RORD_VEND_NO", false);
            gridEx.AddColumn("VEND_NM", "업체명");
            gridEx.AddColumn("REQ_POSI", "납품장소");
            gridEx.AddColumn("RCV_REPR", "받는분정보");

            gridEx.SetMerge(new List<string> {"VEND_NM"});

            gridEx.BestFitColumns();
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

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                fnRtnStr(e.RowHandle);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
        #endregion

        #region 그리드 선택값 입력밑 전송
        public string[] ReturnVal { get { return returnVal; } set { returnVal = value; } }

        public void fnRtnStr(int row)
        {
            returnValue = gridEx.MainView.GetRow(row);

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

                //txtRordVendNo.EditValue = param;

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R20")
                    .DataTableColumnInputData("V_RORD_VEND_NO", param.GetNullToEmpty() == "" ? txtRordVendNo.EditValue : param.GetNullToEmpty());

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM310110E10_A10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridEx.DataSource = res.GetData(0);
                    gridEx.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    SetRecords(gridEx.TotalRecords, gridEx.CurrentRecords);
                    gridEx.BestFitColumns();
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
    }
}