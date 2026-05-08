#region Header
//---------------------------------------------------------------------------
//
// Class Name   : SM110110L10
// Description  : 조직리스트
// Create By    : 2016.10.27  안경은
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

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.TreeControls;
using GMINMES.View.Enums;

namespace GMINMES.View.SM
{
    public partial class SM110110L10 : BaseForm
    {
        #region Constructor
        public SM110110L10()
        {
            InitializeComponent();
            gridEx.RowCellClick += gridEx_RowCellClick;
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

        protected override void InitControls()
        {
            txtSalemanCls.SetInit(CodeHelpTypeEnum.GetCd4000m, "ID", "NM", new List<object> { "CD1130", GlobalVar.CorpCd, txtSalemanCls.CodeName });

            txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtVendNo.CodeName });

            SetFieldNames();

        }

        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.AddColumn("SALEMAN_CLS_NM", "업체담당자", HorzAlignment.Center);
            gridEx.AddColumn("VEND_NM", "업체명");
            gridEx.AddColumn("EFF_STDT", "시작일자", HorzAlignment.Center);
            gridEx.AddColumn("EFF_ENDT", "종료일자", HorzAlignment.Center);
            gridEx.AddColumn("EFF_ENDT_ORG", "종료일자(원본)",false);

            gridEx.BestFitColumns();

            gridEx.SetWidth("SALEMAN_CLS_NM", 60);
            gridEx.SetWidth("VEND_NM", 100);
        }
  
        protected override void DataInit()
        {
            //조회조건 현재로 설정
            rdoEffCls.EditValue = "1";
        }
        #endregion

        #region // 트리로우클릭 //
        void gridEx_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Left && e.Clicks == 2)
                {
                    DataParam data = new DataParam();
                    data.Add("SALEMAN_CLS", gridEx.GetValue(e.RowHandle, "SALEMAN_CLS"));
                    data.Add("VEND_NO", gridEx.GetValue(e.RowHandle, "VEND_NO"));
                    data.Add("EFF_ENDT", gridEx.GetValue(e.RowHandle, "EFF_ENDT"));
                    data.Add("EFF_ENDT_ORG", gridEx.GetValue(e.RowHandle, "EFF_ENDT_ORG"));
                    ShowEdit(data);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                SM110110E10 form = new SM110110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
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
                                        .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM110110E10_A10 = dtParams;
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

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion
    }
}