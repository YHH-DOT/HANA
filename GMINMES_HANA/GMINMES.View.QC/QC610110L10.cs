#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : QC610110L10
// Description  : LOSS 관리
// Create By    : 2022-11-16 이성덕
//
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////

using System;
using System.IO;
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
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.View.Controls;
using GMINMES.Win.Reports;
using GMINMES.View.GridControls;
using GMINMES.View.Handler;

#endregion

namespace GMINMES.View.QC
{
    public partial class QC610110L10 : BaseForm
    {
        #region Member

        Control[] controls = null;
        DataTable ds;

        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public QC610110L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

        }



        #endregion

        //---------------------------------------------------------------------
        // 초기화
        //---------------------------------------------------------------------
        #region InitButtons
        protected override void InitButtons()
        {

            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = true,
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
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            try
            {
                //레이블 명칭 설정
                SetFieldNames();
                //txtRordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtRordVendNo.CodeName });
                //txtRordOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, txtRordOrgNo.CodeName });
                //txtRordEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", new List<object> { GlobalVar.CorpCd, txtRordEmpNo.CodeName });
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
                //불량코드
                lupPbadCls.SetDefault();
                lupPbadCls.SetNullText("All");
                lupPbadCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1080", GlobalVar.CorpCd);

                //최종판정(조치사항) 코드
                lupJurCls.SetDefault();
                lupJurCls.SetNullText("All");
                lupJurCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "RM1130", GlobalVar.CorpCd);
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
            dteInsDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
            dteInsDt.DateToEdit.DateTime = DateTime.Now;
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {

            DataParam param = new DataParam();
            param.Add("10", "재작업");
            param.Add("20", "반품");
            param.Add("30", "폐기");
            param.Add("40", "특채");

            //생산불량내역
            grid11.Init();
            grid11.ShowPaging = true;
            grid11.SetPageSize(100);

            grid11.AddColumn("CORP_CD", false);
            grid11.AddColumn("WORK_DT", "검사일자");
            grid11.AddColumn("PDIR_NO", "지시번호");
            grid11.AddColumn("PDIR_SQ", false);
            grid11.AddColumn("PSQ", false);
            grid11.AddColumn("BSQ", false);
            grid11.AddColumn("PDIR_DT", "지시일자");
            grid11.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
            grid11.AddColumn("ITEM_NM", "품목명", HorzAlignment.Center);
            grid11.AddColumn("LOSS_NM", "LOSS명", HorzAlignment.Center);
            grid11.AddColumn("LOSS_QTY", "LOSS수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            grid11.AddColumn("EMP_NM", "작업자", HorzAlignment.Center);
            grid11.AddColumn("INS_EMP_NM", "승인자", HorzAlignment.Center);
            grid11.AddColumn("JUR_CLS", "조치사항");
            grid11.AddColumn("REMK", "조치내역");
            grid11.AddColumn("BUTTON2", "점검표");


            grid11.SetWidth("REMK", 500);

            grid11.SetRepositoryItemRadioGroup("JUR_CLS", param);

            grid11.SetMerge(new List<string>
                {
                   "WORK_DT"
                });

            grid11.SetEditable(new List<string>
                {
                    "JUR_CLS", "REMK"
                });

            //부적합관리 점검표 버튼
            grid11.SetRepositoryItemButtonEdit("BUTTON2", true, "점검표", DevExpress.Images.ImageResourceCache.Default.GetImage("images/business%20objects/boreport_16x16.png"));
            grid11.SetEditable("BUTTON2");

            ((RepositoryItemButtonEdit)grid11.Columns["BUTTON2"].ColumnEdit).ButtonClick += Button_ButtonClick2;

            grid11.BestFitColumns();
        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------

        #region gridEx_PagingChanged
        void gridEx_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion




        #region 

        private void Button_ButtonClick2(object sender, ButtonPressedEventArgs e)
        {
            DataParam data = new DataParam();
            data.Add("CORP_CD", GlobalVar.CorpCd);
            data.Add("R_CRUD", "P10");
            data.Add("PDIR_NO", grid11.GetValue(grid11.FocusedRowHandle, "PDIR_NO"));
            data.Add("PDIR_SQ", grid11.GetValue(grid11.FocusedRowHandle, "PDIR_SQ"));
            data.Add("PSQ", grid11.GetValue(grid11.FocusedRowHandle, "PSQ"));
            data.Add("BSQ", grid11.GetValue(grid11.FocusedRowHandle, "BSQ"));

            new QC610110P10(data);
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

                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_QC610110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                      .DataTableColumnInputData("R_CRUD", "R10")));
                ReturnData rtn2 = ProcCallAndBind(grid11, list);
                if (rtn2.success)
                {
                    DataTable dtMst = rtn2.data.GetData(0).Copy();
                    dtMst.AcceptChanges();
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dtMst);
                    grid11.DataSource = ds.Tables[0];
                    grid11.MainView.ExpandAllRows();
                    grid11.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }

        }


        #endregion

        protected override void DataSave(object arg, SaveCallback callback)
        {
            grid11.MainGrid.MainView.PostEditor();
            grid11.MainGrid.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            DataRequest req2 = null;
            DataResult res2 = null;
            try
            {
                DataTable grid11Save = grid11.DataTable.GetStateAddToDataTable().SetParaRename().
                                                                       DataTableColumnInputData("R_CRUD", "U10");
                req2 = new DataRequest();

                dynamic sendValue2 = new ExpandoObject();
                sendValue2.USP_QC610110L10_R10 = grid11Save;
                req2.ProcParam.sendValue = sendValue2;
                res2 = ServerProcRequest(req2);

                if (!res2.IsError)  // 그룹버튼 저장 이벤트
                {
                    List<string> errorMessages = res2.Data.GetDataErrorMessage(null, true);

                    //한개의 그리드라도 오류나면 에러메세지
                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

                        grid11.MainGrid.MainView.PostEditor();
                        grid11.MainGrid.MainView.UpdateCurrentRow();
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                    }

                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
    }
}