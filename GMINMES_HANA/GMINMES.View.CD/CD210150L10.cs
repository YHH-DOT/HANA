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

namespace GMINMES.View.CD
{
    public partial class CD210150L10 : BaseForm
    {
        #region Constructor
		public CD210150L10()
        {
            InitializeComponent();

            gridList.CustomDrawCell += GridList_CustomDrawCell;
            gridList.RowStyle += GridList_RowStyle;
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
                //Refresh = false,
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
				SetFieldNames();

				spnStYear.SetFormat("0000");
				spnStYear.Properties.MinValue = 2000;
				spnStYear.Properties.MaxValue = 2999;
				spnStYear.EditValue = DateTime.Now.Year;
				spnStYear.Properties.Appearance.Options.UseTextOptions = true;
				spnStYear.Properties.Appearance.TextOptions.HAlignment = HorzAlignment.Near;

                DataTable tb = new DataTable();
                tb.Columns.Add("id", typeof(string));
                tb.Columns.Add("code", typeof(string));
                tb.Columns.Add("name", typeof(string));

                DataRow dr = tb.NewRow();
                //dr["code"] = "";
                //dr["name"] = "선택";
                //tb.Rows.Add(dr);

                for (int i = 1; i < 13; i++)
                {
                    string strMm = "0" + i.ToString();
                    strMm = strMm.Substring(strMm.Length - 2, 2);

                    dr = tb.NewRow();
                    dr["code"] = strMm;
                    dr["name"] = i.ToString();
                    tb.Rows.Add(dr);
                }

                cboMonth.DisplayMember = "name";
                cboMonth.ValueMember = "code";
                cboMonth.DataSource = tb;
                //cboMonth.SelectedIndex = 0; // System.DateTime.Today.Month;
                cboMonth.SelectedIndex = System.DateTime.Today.Month - 1;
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
			try
			{
				gridList.Init();
				gridList.AddColumn("CORP_CD", "회사코드", false);
                //20.09.25 PMJ 연월과 일자 내용이 겹쳐 연월 컬럼 비활성화
				gridList.AddColumn("WORK_YM", "연월", false);
				gridList.AddColumn("WORK_DT", "일자", HorzAlignment.Center);
                gridList.AddColumn("WORK_WJ", "연주차", HorzAlignment.Center);
                gridList.AddColumn("WORK_WK", "월주차", HorzAlignment.Center);
				gridList.AddColumn("WEEK_CD", "요일", HorzAlignment.Center);
				gridList.AddColumn("WEEK_NM", "요일명칭", HorzAlignment.Center);
				gridList.AddColumn("HOLI_YN", "공휴여부", HorzAlignment.Center);
                gridList.SetRepositoryItemCheckEdit("HOLI_YN");

                gridList.AddColumn("HOLI_NM", "공휴명칭");
				gridList.AddColumn("WORK_CLS", "근무구분", HorzAlignment.Center);
                gridList.AddColumn("REMK", "비고");
				//gridList.AddColumn("DATA_REGDT", "등록수정일", HorzAlignment.Center);
				//gridList.AddColumn("DATA_REGNT", "등록수정자", HorzAlignment.Center);

                
                #region RepositoryItemLookUpEdit
                //근무구분
                DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1090", GlobalVar.CorpCd);
                RepositoryItemLookUpEdit crdtLvlTp = new RepositoryItemLookUpEdit() { DataSource = dt, DisplayMember = "NM", ValueMember = "ID" };
                crdtLvlTp.Columns.AddRange(new LookUpColumnInfo[]
                    {
                    new LookUpColumnInfo("ID"),
                    new LookUpColumnInfo("NM", DomainResourceHandler.GetFieldName("근무구분"))
                    });
                crdtLvlTp.Columns["ID"].Visible = false;
                crdtLvlTp.NullText = "선택";
                gridList.Columns["WORK_CLS"].ColumnEdit = crdtLvlTp;
                #endregion

                //gridEx.SetRepositoryItemSpinEdit("CRDT_LIMIT_AMT", "n0");
                //gridEx.SetRepositoryItemDateEdit("CRDT_END_DT", "d");

                gridList.SetWidth("HOLI_NM", 200);
                //gridList.SetWidth("WORK_CLS", 100);
                gridList.SetWidth("REMK", 200);

                gridList.SetEditable(new List<string> { "HOLI_YN", "HOLI_NM", "WORK_CLS", "REMK" });

            }
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                /*
				using (CD210150E10 form = new CD210150E10())
				{
					if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
					{

					}
				}
                */
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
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
            if (spnStYear.Value.ToString() == "")
            {
                MessageBox.Show("근무년도를 입력하세요.", "확인");
                spnStYear.Focus();
                return;
            }

            if (cboMonth.EditValue.ToString() == "")
            {
                MessageBox.Show("근무월을 선택하세요.", "확인");
                cboMonth.Focus();
                return;
            }

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                //string strMm = ((GMINMES.View.Controls.ComboItem)cboMonth.EditValue).Value;

                string strYm = spnStYear.Value.ToString() + "-" + cboMonth.SelectedValue.ToString();

                DataTable dtParams = (new DataParam() {
                                        { "V_WORK_YM", strYm }
                                       ,{ "R_CORP_CD", GlobalVar.CorpCd }
                                    }).GetDictionaryToDataTable();

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD210150L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
					gridList.DataSource = res.GetData(0);
					gridList.BestFitColumns();
					if (res.GetData(0) != null)
						SetRecords(res.GetData(0).Rows.Count);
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

        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            ShowWait();
            //그리드 상태 업데이트
            gridList.MainGrid.MainView.PostEditor();
            gridList.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                //20.09.24 PMJ 변동사항 없이 저장 버튼 클릭 시 공백의 에러메세지 뜨던 부분 수정 (변경된 내용이 없습니다 메세지 띄우도록 변경)
                var selectedRow = gridList.DataTable.GetStateAddToDataTable().AsEnumerable();

                if(selectedRow.Any())
                {
                    DataTable dt = gridList.DataTable.GetStateAddToDataTable().SetParaRename();

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_CD210150E10_A10 = dt;

                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.GetErrorNumber() == 0)
                        {
                            ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                            callback(arg, res.GetReturnValue());
                        }
                        else
                        {
                            ShowErrBox(res.GetErrorMessage());
                        }
                    }
                    else
                    {
                        ShowErrBox(res.Message, res.ErrorObject);
                    }
                }
            else
                {
                    ShowMsgBox("변경된 내용이 없습니다.");
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }

        #region
        //그리드 뷰 커스터마이징     
        private void GridList_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            GridView view = sender as GridView;

            if(e.Column.FieldName == "WORK_CLS")
            {
                string value = view.GetRowCellValue(e.RowHandle, "WORK_CLS").ToString();

                if (value.Equals("10"))
                {
                    e.Appearance.ForeColor = Color.Red;
                }
            }
        }

        private void GridList_RowStyle(object sender, RowStyleEventArgs e)
        {
            GridView view = sender as GridView;
            if (e.RowHandle > 0)
            {
                string value = view.GetRowCellValue(e.RowHandle, "WORK_CLS").ToString();

                if (value.Equals("10"))
                {
                    e.Appearance.Options.UseBackColor = true;
                    e.Appearance.BackColor = Color.Red;
                }
            }
            e.HighPriority = true;
        }
        #endregion
    }
}