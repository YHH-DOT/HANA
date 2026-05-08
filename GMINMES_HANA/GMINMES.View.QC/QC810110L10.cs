#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : QC810110L10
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
    public partial class QC810110L10 : BaseForm
    {
        #region Member

        Control[] controls = null;
        DataTable ds;

        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public QC810110L10()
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
                New = true,
                Save = true,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = true,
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
                //최종판정(조치사항) 코드
                lupJurCls.SetDefault();
                lupJurCls.SetNullText("All");
                lupJurCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QC1500", GlobalVar.CorpCd);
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
            dteDiscardDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
            dteDiscardDt.DateToEdit.DateTime = DateTime.Now;
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {

            DataParam param = new DataParam();
            param.Add("Y", "승인");
            param.Add("N", "미승인");

            //폐기내역
            grid11.Init();
            grid11.ShowPaging = true;
            grid11.SetPageSize(100);

            grid11.AddColumn("CHK");
            grid11.AddColumn("CORP_CD", false);
            grid11.AddColumn("DOC_NO", "문서번호");
            grid11.AddColumn("VEND_NO", "고객사 코드",false);
            grid11.AddColumn("VEND_NM", "고객사명");
            grid11.AddColumn("LOT_NO", "LOT번호");
            grid11.AddColumn("RETURN_DT", "반품일자");
            grid11.AddColumn("RETURN_QTY", "반품수량");
            grid11.AddColumn("DISCARD_DT", "폐기일자");
            grid11.AddColumn("ITEM_CD", "품목코드", false);
            grid11.AddColumn("ITEM_NM", "품목명", HorzAlignment.Center);
            grid11.AddColumn("DISCARD_QTY", "폐기수량", HorzAlignment.Far, FormatType.Numeric, "n4");
            grid11.AddColumn("DATA_REGNT", "작성자", HorzAlignment.Center);
            grid11.AddColumn("DATA_REGDT", "작성일자", HorzAlignment.Center);
            grid11.AddColumn("JUR_CLS", "조치사항");
            grid11.AddColumn("CONFIRM_YN", "승인여부", HorzAlignment.Center);
            grid11.AddColumn("CONFIRM_EMP_NO", "승인자코드", false);
            grid11.AddColumn("CONFIRM_EMP_NM", "승인자", HorzAlignment.Center);
            grid11.AddColumn("CONFIRM_DT", "승인일자", HorzAlignment.Center);
            grid11.AddColumn("REMARK", "조치내역");
            grid11.AddColumn("BUTTON2", "점검표");
            
            grid11.SetRepositoryItemRadioGroup("CONFIRM_YN", param);

            grid11.SetWidth("REMARK", 200);

            grid11.SetRepositoryItemCheckEdit("CHK");
            grid11.SetEditable("CHK");

            

            //grid11.SetMerge(new List<string>
            //    {
            //       "WORK_DT"
            //    });

            grid11.SetEditable(new List<string>
                {
                    "CONFIRM_YN"
                });

            //점검표 버튼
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
            data.Add("DOC_NO", grid11.GetValue(grid11.FocusedRowHandle, "DOC_NO"));

            new QC810110P10(data);  //일지
        }

        #endregion


        //---------------------------------------------------------------------
        // 데이터 핸들링
        //---------------------------------------------------------------------
        #region DataLoad
        protected override void DataLoad(object param)
        {
            ShowWait();

            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_QC810110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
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
            
            DataRequest req2 = null;
            DataResult res2 = null;
            try
            {
                DataTable grid11Save = grid11.DataTable.GetStateAddToDataTable().SetParaRename().
                                                                       DataTableColumnInputData("R_CRUD", "U10")
                                                                       .DataTableColumnInputData("R_EMP_NO",GlobalVar.EmpNo);
                req2 = new DataRequest();

                dynamic sendValue2 = new ExpandoObject();
                sendValue2.USP_QC810110L10_R10 = grid11Save;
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
                    DataLoad(null);
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        #region DataDelete
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                var checkedRows = grid11.DataTable.Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

                if (checkedRows.Any())
                {
                    DataTable grid11Delete = checkedRows.CopyToDataTable();
                    grid11Delete.AcceptChanges();

                    List<SendDataV2> list = new List<SendDataV2>();

                    foreach (DataRow row in grid11Delete.Rows)
                    {
                        try
                        {
                            if (row["CONFIRM_YN"].GetNullToEmpty() == "N")
                            {
                                list.Add(new SendDataV2("USP_QC810110L10_R10", grid11Delete.Copy().DataTableColumnInputData("R_CRUD", "D10").SetParaRename()));
                            }
                            else
                            {
                                ShowErrBox("승인된 폐기내역은 삭제할 수 없습니다.");
                                return;
                            }
                        }
                        catch(Exception ex)
                        {
                            ShowErrBox(ex);
                        }
                    }

                    ReturnData rtn = ProcCall(list);

                    if (rtn.success)
                    {
                        ShowMsgBox("처리 되었습니다.");
                        DataLoad(null);
                    }
                    else
                    {
                        ShowErrBox(rtn.errorMessage);
                    }
                }

                DataLoad(null);

                //req = new DataRequest();

                //dynamic sendValue = new ExpandoObject();

                //DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "D10");

                //sendValue.USP_QC810110L10_A10 = dtMst;

                //req.ProcParam.sendValue = sendValue;

                //res = ServerProcRequest(req);

                //if (!res.IsError)
                //{
                //    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                //    if (errorMessages.Count == 0)
                //    {
                //        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));    //처리되었습니다
                //        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                //    }
                //    else
                //    {
                //        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                //    }
                //}
                //else
                //{
                //    ShowErrBox(res.Message, res.ErrorObject);
                //}
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion


        #region 버튼핸들링
        protected override void ActNew()
        {
            ShowEdit(null);
        }

        protected override void ShowEdit(object data)
        {
            try
            {
                QC810110E10 form = new QC810110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();// 더블클릭 창열기

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion
    }
}