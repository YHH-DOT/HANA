#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : QC710110E10
// Description  : CCP모니터링일지-금속검출기(모돈상사)
// Create By    : 2021-05-10 NDH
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
using System.Globalization;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid;
using DevExpress.XtraBars;
using DevExpress.XtraLayout;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.View.Controls;
using GMINMES.View.ZipCode;
using GMINMES.View.Handler;
using GMINMES.View.GridControls;
using GMINMES.Util;
using System.IO;

#endregion

namespace GMINMES.View.QC
{
    public partial class QC710110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public QC710110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //전체체크
            chkSelect.Click += chkSelect_Click;

        }


        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Confirm = false,
                Refresh = true,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Preview = false,
                Print = false,
                Cancel = false,
                Delete = false,
                New = false
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            // 필수항목
            lcItemChkDt.Tag = true;

            //레이블 명칭 설정
            SetFieldNames();

            txtChkMdNo.SetEnable();
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                gridE10.Init();
                gridE10.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridE10.AddColumn("CORP_CD", "회사코드", false);
                gridE10.AddColumn("CHK_MD_NO", "일지번호", false);
                gridE10.AddColumn("METAL_ITEM", "금속검출품목명", false);
                //gridE10.AddColumn("CHK_MD_SQ", "순번", HorzAlignment.Center);
                gridE10.AddColumn("ITEM_NM", "품명", HorzAlignment.Center);
                gridE10.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                //gridE10.AddColumn("CHK_TT", "통과시간", HorzAlignment.Center, FormatType.DateTime, "HH:mm");
                gridE10.AddColumn("CHK_TT", "통과시간", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd HH:mm:ss.fff");
                //gridE10.AddColumn("CHK_TT", "통과시간", HorzAlignment.Center);
                gridE10.AddColumn("CHK_DT", "조회일자", false);
                //gridE10.AddColumn("CHK_FE", "FE만통과", HorzAlignment.Center);
                //gridE10.AddColumn("CHK_SUS", "SUS만통과", HorzAlignment.Center);
                //gridE10.AddColumn("CHK_ITEM", "제품만통과", HorzAlignment.Center);
                //gridE10.AddColumn("CHK_FE2", "FE+제품통과", HorzAlignment.Center);
                //gridE10.AddColumn("CHK_SUS2", "SUS+제품통과", HorzAlignment.Center);
                gridE10.AddColumn("METAL_TYPE", "금속종류");
                gridE10.AddColumn("METAL_POSITION_VERTICAL", "검출위치(세로)");
                gridE10.AddColumn("METAL_POSITION_HORIZON", "검출위치(가로)");
                gridE10.AddColumn("GUBUN", "구분코드", false);
                //gridE10.AddColumn("CHK_RESULT", "판정", HorzAlignment.Center);

                gridE10.SetRepositoryItemCheckEdit("CHK");
                gridE10.SetEditable("CHK");
                gridE10.Columns["CHK"].Fixed = FixedStyle.Left;

                //gridE10.SetEditable(new List<string>
                //{
                //    "ITEM_NM", "CHK_TT",  "CHK_FE", "CHK_SUS", "CHK_ITEM", "CHK_FE2", "CHK_SUS2", "CHK_RESULT"
                //});

                //gridE10.SetEditable(new List<string>
                //{
                //    "ITEM_NM", "CHK_TT", "METAL_TYPE", "METAL_POSITION_VERTICAL", "METAL_POSITION_HORIZON"
                //});

                gridE10.EmptyDataTableBinding(true);

                gridE10.EmptyDataTableBinding();
                gridE10.BestFitColumns();
                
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
            this.EditMode = Enums.EditModeEnum.New;

            dteChkDt.DateTime = DateTime.Now;
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10");


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QC710110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    gridE10.DataSource = res.GetData(0);

                    gridE10.MainView.ExpandAllGroups();
                    gridE10.BestFitColumns();
                    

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
            }
        }
       
        #endregion


        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridE10.MainView.PostEditor();
            gridE10.MainView.UpdateCurrentRow();

            var checkedRows = gridE10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
            if (checkedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridE10) == false) return;

                DataTable gridE10Save = checkedRows.CopyToDataTable();
                gridE10Save.AcceptChanges();

                //Master/Detail 그리드에서 Return Key를 받아 저장
                List<SendDataV2> list = new List<SendDataV2>();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lcGroupSearch).DataTableColumnInputData("R_CRUD", "I10")
                                    .DataTableColumnInputData("R_CORP_CD",GlobalVar.CorpCd)
                                    .DataTableColumnInputData("V_GUBUN", "20")
                                    .DataTableColumnInputData("V_EMP_NO", GlobalVar.EmpNo);
                list.Add(new SendDataV2("USP_QC710110E10_A10", dtMst));

                foreach (DataRow row in gridE10Save.Rows)
                {
                    try
                    {
                        DataTable gridE10SaveClone = gridE10Save.Clone();
                        gridE10SaveClone.Rows.Add(row.ItemArray);
                        
                        list.Add(new SendDataV2("USP_QC710110E10_A10", gridE10SaveClone.Copy()
                                                                      .DataTableColumnInputData("R_CRUD", "I11").SetParaRename()
                                                                      .DataTableColumnInputData("R_EMP_NO", GlobalVar.EmpNo)
                                                                      .DataTableColumnInputData("V_IF_TT", Convert.ToDateTime(row["CHK_TT"]).ToString("yyyy-MM-dd HH:mm:ss.fff"))));
                        //"yyyy-MM-dd HH:mm:ss.fff"
                    }
                    catch (Exception)
                    {
                        throw new Exception("승인 중 오류 발생");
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
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
        }
        #endregion

        //#region DataDelete
        //protected override void DataDelete(object arg, DeleteCallback callback)
        //{
        //    DataRequest req = null;
        //    DataResult res = null;

        //    try
        //    {
        //        req = new DataRequest();

        //        dynamic sendValue = new ExpandoObject();

        //        DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "D10");

        //        sendValue.USP_QC710110E10_A10 = dtMst;
        //        req.ProcParam.sendValue = sendValue;
        //        res = ServerProcRequest(req);

        //        if (!res.IsError)
        //        {
        //            List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

        //            if (errorMessages.Count == 0)
        //            {
        //                ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));
        //                callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
        //            }
        //            else
        //            {
        //                ShowErrBox(string.Join(Environment.NewLine, errorMessages));
        //            }

        //        }
        //        else
        //        {
        //            ShowErrBox(res.Message, res.ErrorObject);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex);
        //    }
        //    finally
        //    {
        //        if (req != null) { req.Dispose(); req = null; }
        //        if (res != null) { res.Dispose(); res = null; }
        //    }
        //}
        //#endregion
        //상단그리드

        #region 전체선택
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect.Text = "전체해제";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridE10.RecordCount; i++)
            {
                gridE10.SetValue(i, "CHK", CHK);
            }

        }
        #endregion

        #region // 필수체크 //

        //private bool gridE10tDataValidate()
        //{
        //    if (gridE10.RecordCount > 0)
        //    {
        //        for (int i = 0; i < gridE10.MainView.DataRowCount; i++)
        //        {
        //            string ITEM_CD =    gridE10.GetValue(i, "ITEM_CD").GetNullToEmpty();
        //            string CHK_TT =     gridE10.GetValue(i, "CHK_TT").GetNullToEmpty();
        //            string CHK_FE =     gridE10.GetValue(i, "CHK_FE").GetNullToEmpty();
        //            string CHK_SUS =    gridE10.GetValue(i, "CHK_SUS").GetNullToEmpty();
        //            string CHK_ITEM =   gridE10.GetValue(i, "CHK_ITEM").GetNullToEmpty();
        //            string CHK_FE2 =    gridE10.GetValue(i, "CHK_FE2").GetNullToEmpty();
        //            string CHK_SUS2 =   gridE10.GetValue(i, "CHK_SUS2").GetNullToEmpty();
        //            string CHK_RESULT = gridE10.GetValue(i, "CHK_RESULT").GetNullToEmpty();


        //            if (ITEM_CD == "")
        //            {
        //                MsgBox.Show(string.Format("{0}행의 품목코드를 입력해주세요.: ", i + 1));
        //                return false;
        //            }
        //            if (CHK_TT == "")
        //            {
        //                MsgBox.Show(string.Format("{0}행의 통과시간을 입력해주세요.: ", i + 1));
        //                return false;
        //            }
        //            if (CHK_FE == "")
        //            {
        //                MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
        //                return false;
        //            }
        //            if (CHK_SUS == "")
        //            {
        //                MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
        //                return false;
        //            }
        //            if (CHK_ITEM == "")
        //            {
        //                MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
        //                return false;
        //            }
        //            if (CHK_FE2 == "")
        //            {
        //                MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
        //                return false;
        //            }
        //            if (CHK_SUS2 == "")
        //            {
        //                MsgBox.Show(string.Format("{0}행의 통과결과를 선택해주세요.: ", i + 1));
        //                return false;
        //            }
        //            if (CHK_RESULT == "")
        //            {
        //                MsgBox.Show(string.Format("{0}행의 판정결과를 선택해주세요.: ", i + 1));
        //                return false;
        //            }

        //        }
        //    }
        //    return true;

        //}
        //상단그리드

        private void gridExPart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExItemNmFind();
            }
        }

        void gridExPart_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExItemNmFind();
            }
        }

        private void gridExItemNmFind()
        {
            try
            {
                gridE10.MainView.PostEditor();
                int rowHandle = gridE10.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000m_Rm1000m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridE10.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    gridE10.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    gridE10.MainView.UpdateCurrentRow();

                    gridE10.Focus();
                }
            }

            catch
            {
                //catch
            }
        }

        private void gridExPart_EditValueChanged(object sender, EventArgs e)
        {
            gridE10.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridE10.SetValue(gridE10.FocusedRowHandle, "ITEM_CD", null);
            }
        }

        #endregion

        #region Export & Print
        protected override void ActExport()
        {
            lc.ExportToXlsx();
        }
        protected override void ActPreview()
        {
            lc.ShowPrintPreview();
        }
        protected override void ActPrint()
        {
            lc.Print();
        }
        #endregion

    }
}