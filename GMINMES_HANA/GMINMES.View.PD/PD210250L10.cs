#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD210250L10
// Description  : 발주서조회
// Create By    : 2017.02.28 강상규
// Modified By    : 2017.08.28 김영회 (직납추가)
// Modified2 By   : 2017.11.06 김영회 (사급구분,사급창고, 입고수량, 잔량 추가)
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

namespace GMINMES.View.PD
{
    public partial class PD210250L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Constructor
        public PD210250L10()
        {
            InitializeComponent();

            gridList.RowClick += gridList_RowClick;

            gridList.MainGrid.ViewRegistered += (object sender, DevExpress.XtraGrid.ViewOperationEventArgs e) =>
            {
                GridView view = e.View as GridView;

                foreach (GridColumn item in view.Columns)
                {
                    if (item.ColumnType == typeof(Decimal))
                    {
                        item.SetFormat(HorzAlignment.Far, FormatType.Numeric, "n2");
                    }
                    if (mDomainDetail.ContainsKey(item.FieldName))
                    {
                        item.Caption = DomainResourceHandler.GetFieldName(mDomainDetail[item.FieldName]);
                    }
                    else
                    {
                       item.Caption = DomainResourceHandler.GetFieldName(item.FieldName.ToUpper()).Trim().Replace(" ", "");   
                    }
                    
                }

                gridList.SetVisible(view, false,
                             "CORP_CD"
                           , "PORD_NO"
                           , "PORD_SQ"
                           , "DEL_YN"
                           , "DATA_REGDT"
                           , "DATA_REGNT"
                           , "UPR"
                           , "AMT"
                           , "UNIT_CLS"
                           );
                view.BestFitColumns();
            };
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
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
                Export = true,
                Print = true,
                Preview = true
            });
        }

        protected override void InitCombo()
        {
            try
            {
                lupPordCls.SetDefault();
                lupPordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1180", GlobalVar.CorpCd);

                //직납구분
                lupDireCls.SetDefault();
                lupDireCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1390", GlobalVar.CorpCd);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {
            try
            {
                txtPordEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, txtPordEmpNo.CodeName });
                txtPordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, new List<object> { GlobalVar.CorpCd, txtPordEmpNo.CodeName });
                txtPordEmpNo.EditValueChanged += (object value) =>
                {
                    DataParam param = value as DataParam;
                    if (param != null)
                    {
                        txtPordEmpNo.CodeId = param["EMP_NO"].ToString();
                        txtPordEmpNo.CodeName = param["EMP_NAME"].ToString();
                        txtPordOrgNo.CodeId = param["ORG_NO"].ToString();
                        txtPordOrgNo.CodeName = param["ORG_NM"].ToString();
                    }
                };
                txtPordEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
                {
                    txtPordEmpNo.CodeId = "";
                    txtPordEmpNo.CodeName = "";
                    txtPordOrgNo.CodeId = "";
                    txtPordOrgNo.CodeName = "";
                };
                txtPordOrgNo.txtCodeNm.Properties.Buttons.Clear();
                txtPordOrgNo.txtCodeNm.SetEnable(false);

                SetFieldNames();

                rdoCls.Click += rdoGubun_Click;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        protected override void DataInit()
        {
            datPordDt.EditFrValue = DateTime.Now.AddDays(-7);
            datPordDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
            rdoCls.EditValue = "1";
        }
        protected override void InitGrid()
        {
            try
            {
                gridList.Init();
                gridList.SetPageSize(100000);

                gridList.AddColumn("CORP_NO", "회사코드", false);
                gridList.AddColumn("PORD_DT", "발주일자", HorzAlignment.Center);
                gridList.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridList.AddColumn("PORD_NM", "발주명칭");
                gridList.AddColumn("PORD_CLS_NM", "발주구분", HorzAlignment.Center);
                gridList.AddColumn("PORD_ORG_NM", "발주부서");
                gridList.AddColumn("PORD_EMP_NM", "발주담당자", HorzAlignment.Center);
                gridList.AddColumn("PORD_VEND_NM", "발주업체");
                gridList.AddColumn("VEND_REPR", "업체담당자", HorzAlignment.Center);
                gridList.AddColumn("AMT", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("VAT", "부가세", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("REMK", "비고", HorzAlignment.Center);

                gridList.SetVisible(false, "VAT", "AMT");
                gridList.BestFitColumns();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 로우클릭 //
        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (gridList.MainView.GetDetailView(e.RowHandle, 0) == null)
                {
                    gridList.MainView.SetMasterRowExpanded(e.RowHandle, true);
                }
                else
                {
                    gridList.MainView.SetMasterRowExpanded(e.RowHandle, false);
                }
            }
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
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
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_DIRE_CLS", "10"); //직납을 사용하지 않아 당사로 디폴트

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210250L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataTable dtMst = res.GetData(0).Copy();
                    DataTable dtSub = res.GetData(1).Copy();

                    //TODO : Young 릴레이션 구조에서 디테일 컬럼에 Expression 적용
                    dtSub.Columns.Add("J_QTY", typeof(decimal), "PORD_QTY -IQTY");
                    //릴레이션 구조에서 컬럼 위치를 조정하기 위해, SetOrdinal 사용
                    dtSub.Columns["J_QTY"].SetOrdinal(dtSub.Columns.IndexOf("IQTY") + 1);

                    DataSet ds = new DataSet();

                    ds.Tables.Add(dtMst);
                    ds.Tables.Add(dtSub);

                    ds.Relations.Add(new DataRelation("상세조회"
                        , new DataColumn[] { ds.Tables[0].Columns["CORP_CD"], ds.Tables[0].Columns["PORD_NO"]}
                        , new DataColumn[] { ds.Tables[1].Columns["CORP_CD"], ds.Tables[1].Columns["PORD_NO"]}
                    ));

                    gridList.DataSource = ds.Tables[0];
                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridList.BestFitColumns();
                    SetRecords(gridList.TotalRecords, gridList.CurrentRecords);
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

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        void rdoGubun_Click(object sender, EventArgs e)
        {
            gridList.Columns.Clear();
            gridList.Init();
            gridList.SetPageSize(100000);

            if (rdoCls.EditValue.ToString() == "1")
            {
                gridList.AddColumn("PORD_DT", "발주일자", HorzAlignment.Center);
                gridList.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridList.AddColumn("PORD_CLS_NM", "발주구분", HorzAlignment.Center);
                gridList.AddColumn("PORD_NM", "발주명칭", false);
                gridList.AddColumn("PORD_ORG_NM", "발주부서");
                gridList.AddColumn("PORD_EMP_NM", "발주담당자", HorzAlignment.Center);
                gridList.AddColumn("PORD_VEND_NM", "발주업체");

                //gridList.AddColumn("DIRE_CLS_NM", "직납구분", HorzAlignment.Center);
                //gridList.AddColumn("DIRE_VEND_NO", "직납업체코드");
                //gridList.AddColumn("DIRE_VEND_NM", "직납업체명");
                //gridList.AddColumn("DIRE_ADDR", "직납업체주소");
                //gridList.AddColumn("DIRE_REPR", "직납업체담당자", HorzAlignment.Center);

                gridList.Columns["PORD_DT"].Fixed = FixedStyle.Left;
                gridList.Columns["PORD_NO"].Fixed = FixedStyle.Left;
            }
            else if (rdoCls.EditValue.ToString() == "2")
            {
                gridList.AddColumn("PORD_VEND_NM", "발주업체");
                gridList.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridList.AddColumn("PORD_DT", "발주일자", HorzAlignment.Center);
                gridList.AddColumn("PORD_CLS_NM", "발주구분", HorzAlignment.Center);
                gridList.AddColumn("PORD_NM", "발주명칭");
                gridList.AddColumn("PORD_ORG_NM", "발주부서");
                gridList.AddColumn("PORD_EMP_NM", "발주담당자", HorzAlignment.Center);

                //gridList.AddColumn("DIRE_CLS_NM", "직납구분", HorzAlignment.Center);
                //gridList.AddColumn("DIRE_VEND_NO", "직납업체코드");
                //gridList.AddColumn("DIRE_VEND_NO_NM", "직납업체명");
                //gridList.AddColumn("DIRE_ADDR", "직납업체주소");
                //gridList.AddColumn("DIRE_REPR", "직납업체담당자", HorzAlignment.Center);

                gridList.Columns["PORD_VEND_NM"].Fixed = FixedStyle.Left;
                gridList.Columns["PORD_NO"].Fixed = FixedStyle.Left;
            }

            gridList.AddColumn("VEND_REPR", "업체담당자", HorzAlignment.Center);
            gridList.AddColumn("AMT", "공급가", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridList.AddColumn("VAT", "부가세", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridList.AddColumn("REMK", "비고", HorzAlignment.Center);

            gridList.SetVisible(false, "VAT", "AMT");

            gridList.ShowFooter = true;
            gridList.BestFitColumns();
        }
        #endregion
    }
}