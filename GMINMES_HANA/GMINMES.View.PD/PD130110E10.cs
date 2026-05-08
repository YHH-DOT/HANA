#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD130110E10
// Description  : 도면대장 등록
// Create By    : 2017.11.02 안경은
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

namespace GMINMES.View.PD
{
    public partial class PD130110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PD130110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridE10.ActAddClicked += gridE10_ActAddClicked;
            gridE10.ActDeleteClicked += gridE10_ActDeleteClicked;
        }
        

        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Confirm = false,
                Refresh = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Preview = false,
                Print = false,
                Cancel = false,
                Delete = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            // 필수항목
            lcItemDrwNo.Tag = true;
            lcItemDrwNm.Tag = true;
            lcItemWgtCls.Tag = true;
            lcItemAplModel.Tag = true;

            //레이블 명칭 설정
            SetFieldNames();

            txtDataRegnt.SetEnable();
            txtDataRegdt.SetEnable();
            spnWgt.SetFormat("n4");
            spnWgt.Properties.Buttons.Clear();

            txtDrwNo.Focus();

            //사업부 
            lupAplModel.SetDefault();
            lupAplModel.SetNullText("선택");
            lupAplModel.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
            if (lupAplModel.RowCount > 0) lupAplModel.SelectedIndex = 0;

        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            try
            {
                gridE10.MainGrid.Init();
                gridE10.MainGrid.AddColumn("DRW_NO", "레시피번호", false);
                gridE10.MainGrid.AddColumn("DRW_SQ", "레시피순번", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("ASS_CLS", "등록구분", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("DRAW_EMP", "제도자", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("DESN_EMP", "설계자", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("CHEK_EMP", "검도자", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("ASSI_EMP", "승인자", HorzAlignment.Center);
                gridE10.MainGrid.AddColumn("ASSI_DT", "승인일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                gridE10.MainGrid.AddColumn("CHNG_CONT", "변경내용");
                gridE10.MainGrid.AddColumn("REMK", "비고");
                gridE10.MainGrid.AddColumn("BTNGU", "버튼구분", false);
                gridE10.MainGrid.AddColumn("IMG_DAT", "이미지");
                gridE10.MainGrid.AddColumn("IMG_NM", "파일명");
                
                gridE10.MainGrid.SetRepositoryItemImage("IMG_DAT");               

                //이미지파일 첨부버튼 클릭시
                (gridE10.MainGrid.MainView.Columns["IMG_DAT"].ColumnEdit as RepositoryItemImageEdit).ButtonClick += (object sender, ButtonPressedEventArgs e) =>
                {
                    if (e.Button.Index == 1)
                    {
                        try
                        {
                            string filter = "Image files (*.jpg, *.jpeg, *.jpe, *.jfif, *.png) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png";
                            OpenFileDialog ofd = new OpenFileDialog();
                            ofd.Filter = filter;
                            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                            {
                                gridE10.MainGrid.SetValue(gridE10.MainGrid.FocusedRowHandle, "IMG_DAT", Bitmap.FromFile(ofd.FileName));
                                gridE10.MainGrid.SetValue(gridE10.MainGrid.FocusedRowHandle, "IMG_NM", Path.GetFileName(ofd.FileName));
                                gridE10.BestFitColumns();
                            }
                        }
                        catch (Exception ex)
                        {
                            MsgBox.ErrorShow(ex);
                        }
                    }
                };
                
                gridE10.MainGrid.SetEditable(new List<string>
                {
                     "ASS_CLS",  "ASSI_DT", "DRAW_EMP", "DESN_EMP", "CHEK_EMP", "ASSI_EMP"
                    , "REMK", "ASSI_DT", "CHNG_CONT", "IMG_DAT", "IMG_NM"
                });

                gridE10.MainGrid.EmptyDataTableBinding(true);
                gridE10.MainGrid.DataTable.Columns["IMG_DAT"].DataType = typeof(Image);
                gridE10.MainGrid.SetWidth("ASSI_DT", 120);
                gridE10.MainGrid.SetWidth("CHNG_CONT", 130);
                gridE10.MainGrid.SetWidth("REMK", 130);

                //변동코드
                gridE10.MainGrid.SetRepositoryItemLookUpEdit("ASS_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PD1430", GlobalVar.CorpCd, gridE10.MainGrid.GetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "ASS_CLS") });

                //gridE10.MainGrid.Editable = true;
                //gridE10.ButtonLinkVisible = false;
                //gridE10.ButtonDeleteVisible = true;
                //gridE10.ButtonAddVisible = true;
                //gridE10.ButtonUnlinkVisible = false;
                //gridE10.ButtonExportVisible = false;

                gridE10.SetToolbarVisible(true);
                gridE10.ButtonAddVisible = true;
                gridE10.ButtonAddEnabled = true;
                gridE10.ButtonDeleteVisible = true;
                gridE10.ButtonDeleteEnabled = true;
                gridE10.ButtonLinkVisible = false;
                gridE10.ButtonUnlinkVisible = false;
                gridE10.ButtonExportVisible = false;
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
                //지역구분
                lupWgtCls.SetDefault();
                lupWgtCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CJ1230", GlobalVar.CorpCd);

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
            txtDrwNo.Focus();
            this.EditMode = Enums.EditModeEnum.New;
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                DataInit();
                return;
            }
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD130110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);
                        if (!string.IsNullOrEmpty(txtDrwNo.Text))
                        {
                            txtDrwNo.SetEnable();
                            txtDrwNm.Focus();
                            this.EditMode = EditModeEnum.Modify;
                        }
                        ListView_Load(dtParams.Rows[0]["V_DRW_NO"].GetNullToEmpty());
                    }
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
        void ListView_Load(string DrwNo)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("DRW_NO", DrwNo);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD130110E10_A11 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    //이미지 데이터 불러오기
                    DataTable dtImage = res.GetData(0);
                    dtImage.Columns.Add("IMG_DAT", typeof(Image));

                    foreach (DataRow row in dtImage.Rows)
                    {
                        if (row["IMG_BIN"].GetNullToEmpty().Count() > 0)
                        {
                            row["IMG_DAT"] = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty());
                            TileItem item = new TileItem() { BackgroundImage = FuncEx.StringToImage(row["IMG_BIN"].GetNullToEmpty()), BackgroundImageScaleMode = TileItemImageScaleMode.Squeeze, BackgroundImageAlignment = TileItemContentAlignment.MiddleCenter };
                        }                        
                    }
                    gridE10.DataSource = dtImage;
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

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridE10.MainGrid.MainView.PostEditor();
            gridE10.MainGrid.MainView.UpdateCurrentRow();
            if (DataValidate(lc) == false) return;
            if (gridE10tDataValidate() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_DEL_YN", "N");
                DataTable dtDtl = gridE10.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();

                //Img데이터를 String으로 변환하기 위한 컬럼 추가
                if (!dtDtl.Columns.Contains("V_IMG_STR"))
                {
                    dtDtl.Columns.Add("V_IMG_STR");
                }
                //Img데이터 String으로 변환
                foreach (DataRow row in dtDtl.Rows)
                {
                    if (row["V_IMG_DAT"].GetNullToEmpty().Count() > 0)
                    {
                        row["V_IMG_STR"] = FuncEx.ImageToString(row["V_IMG_DAT"] as Image);
                    }
                }

                sendValue.USP_PD130110E10_A10 = new object[] { dtMst, "V_DRW_NO" };
                sendValue.USP_PD130110E10_A11 = dtDtl;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataParam data = new DataParam();
                        data.Add("DRW_NO", res.GetData(0).Rows[0]["RTN_KEY"].ToString());

                        this.EditMode = Enums.EditModeEnum.Modify;
                        callback(arg, data);
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                    }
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
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion

        #region DataDelete
        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                dynamic sendValue = new ExpandoObject();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc).DataTableColumnInputData("R_CRUD", "D10")
                    .DataTableColumnInputData("V_DEL_YN", "Y");

                sendValue.USP_PD130110E10_A10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));
                        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                    }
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
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion

        #region // 그리드 추가, 삭제 //
        void gridE10_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }
        void gridE10_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridE10.MainGrid.FocusedRowHandle < 0)
                return;

            gridE10.MainGrid.MainView.DeleteRow(gridE10.MainGrid.FocusedRowHandle);

        }
        private void AddNewRow()
        {
            gridE10.MainGrid.MainView.PostEditor();
            gridE10.MainGrid.MainView.AddNewRow();
            gridE10.MainGrid.MainView.Focus();
            gridE10.MainGrid.MainView.UpdateCurrentRow();
            gridE10.MainGrid.MainView.FocusedRowHandle = gridE10.MainGrid.MainView.RowCount - 1;
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "BTNGU", "N");
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "DRW_NO", txtDrwNo.EditValue.GetNullToEmpty());
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "ASSI_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            gridE10.MainGrid.SetValue(gridE10.MainGrid.MainView.FocusedRowHandle, "ASS_CLS", "10");
         

        }
        #endregion

        #region // 필수체크 //

        private bool gridE10tDataValidate()
        {
            if (gridE10.MainGrid.RecordCount > 0)
            {
                for (int i = 0; i < gridE10.MainGrid.MainView.DataRowCount; i++)
                {
                    string ASS_CLS = gridE10.MainGrid.GetValue(i, "ASS_CLS").GetNullToEmpty();
                    string DRAW_EMP = gridE10.MainGrid.GetValue(i, "DRAW_EMP").GetNullToEmpty();
                    string DESN_EMP = gridE10.MainGrid.GetValue(i, "DESN_EMP").GetNullToEmpty();
                    string CHEK_EMP = gridE10.MainGrid.GetValue(i, "CHEK_EMP").GetNullToEmpty();
                    string ASSI_EMP = gridE10.MainGrid.GetValue(i, "ASSI_EMP").GetNullToEmpty();
                    string ASSI_DT = gridE10.MainGrid.GetValue(i, "ASSI_DT").GetNullToEmpty();

                    
                    if (ASS_CLS == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 등록구분을 선택해주세요.: ", i + 1));
                        return false;
                    }
                    if (DRAW_EMP == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 제도자를 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHEK_EMP == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 설계자를 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (CHEK_EMP == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 검도자를 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (ASSI_EMP == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 승인자를 기입해주세요.: ", i + 1));
                        return false;
                    }
                    if (ASSI_DT == "")
                    {
                        MsgBox.Show(string.Format("{0}행의 승인일자를 기입해주세요.: ", i + 1));
                        return false;
                    }


                }
            }
            return true;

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