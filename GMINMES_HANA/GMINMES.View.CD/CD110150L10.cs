#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CD110150L10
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
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.TreeControls;
using GMINMES.View.Enums;

namespace GMINMES.View.CD
{
    public partial class CD110150L10 : BaseForm
    {
        #region Constructor
        public CD110150L10()
        {
            InitializeComponent();
            treeList.MouseDoubleClick += treeEx_MouseDoubleClick;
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
            SetFieldNames();
            rdoDispCond.EditValue = "0";
        }

        protected override void InitGrid()
        {
            treeList.AddColumn("ORG_NO", "조직코드");
            treeList.AddColumn("ORG_NM", "조직명칭");
            treeList.AddColumn("EFF_STDT", "유효시작일", HorzAlignment.Center);
            treeList.AddColumn("EFF_STDT_ORG", "유효시작일", false);
            treeList.AddColumn("EFF_ENDT", "유효종료일", HorzAlignment.Center);
            treeList.AddColumn("EFF_ENDT_ORG", "유효종료일", false);
            treeList.AddColumn("ORG_TYP", "조직형태", false);
            treeList.AddColumn("ORG_TYP_NM", "조직형태명");
            treeList.AddColumn("MSECT_CD", "본부코드", false);
            treeList.AddColumn("MSECT_CD_NM", "본부코드명", false);
            treeList.AddColumn("ROLE_CD", "기본역할", false);
            treeList.AddColumn("UP_ORG_NO", "상위조직코드", false);
            treeList.AddColumn("UP_ORG_NM", "상위조직코드명");
            //treeList.AddColumn("LVL", "레벨", HorzAlignment.Far, FormatType.Numeric, "n0");
            //treeList.AddColumn("DSP_SEQ", "표시순서", HorzAlignment.Far, FormatType.Numeric, "n0");
        }
        #endregion

        #region // 트리로우클릭 //
        void treeEx_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Left && e.Clicks == 2)
                {
                    DataParam data = new DataParam();
                    data.Add("ORG_NO", treeList.FocusedNode.GetValue("ORG_NO"));
                    data.Add("EFF_ENDT_ORG", treeList.FocusedNode.GetValue("EFF_ENDT_ORG"));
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
                CD110150E10 form = new CD110150E10();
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
                treeList.KeyFieldName = "";

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10"); 
                sendValue.USP_CD110150L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {       
                    treeList.DataSource = res.GetData(0);
                    if (rdoDispCond.EditValue.GetNullToEmpty() == "1")
                    {
                        //treeList.KeyFieldName = "ORG_NO, EFF_ENDT";
                        treeList.KeyFieldName = "ORG_NO";
                    }
                    else
                    {
                        treeList.KeyFieldName = "ORG_NO";
                    }

                    treeList.BeginSort();
                    treeList.EndSort();
                    treeList.ExpandAll();
                    treeList.BestFitColumns();
                    SetRecords(treeList.AllNodesCount);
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