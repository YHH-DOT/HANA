#region Header
//---------------------------------------------------------------------------
//
// Class Name   : SM110160L10
// Description  : 거래처별 단가 조회
// Create By    : 2017-10-30 정동식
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

using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;
using DevExpress.XtraGrid.Columns;
using GMINMES.View.Controls;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.Handler;
using GMINMES.View.SM;
using GMINMES.View;
using GMINMES.View.UserControls;  
using DevExpress.XtraEditors.Controls;


namespace GMINMES.View.SM
{
    public partial class SM110160L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public SM110160L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += SM110160L10_Shown;

            //좌측 그리드 클릭 이벤트
            gridM00.RowCellClick += gridM00_RowCellClick;

            //우측 그리드 추가버튼 이벤트
            gridM01.ActAddClicked += GridM01_ActAddClicked;

            //우측 그리드 삭제버튼 이벤트
            gridM01.ActDeleteClicked += GridM01_ActDeleteClicked;
            
            //등록된 품명은 수정 못하게 하는 함수.
            gridM01.MainGrid.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
            {
                if (gridM01.MainGrid.MainView.FocusedRowHandle < 0)
                    return;

                string org = (gridM01.MainGrid.MainView.DataSource as DataView).Table.Rows[gridM01.MainGrid.MainView.FocusedRowHandle]["ISEDIT"].GetNullToEmpty();

                if (org == "Y" && (
                       gridM01.MainGrid.MainView.FocusedColumn.FieldName == "ITEM_NM"
                    ))
                {
                    e.Cancel = true;
                }

            };

            //등록된 품명은 수정 못하게 품명 검색 못하는 함수.
            gridM01.MainGrid.MainView.CustomRowCellEdit += (object sender, CustomRowCellEditEventArgs e) =>
            {
                if (e.RowHandle < 0)
                    return;

                string org = (gridM01.MainGrid.MainView.DataSource as DataView).Table.Rows[e.RowHandle]["ISEDIT"].GetNullToEmpty();

                if (e.Column.FieldName == "ITEM_NM")
                {
                    if (org != "N")
                    {
                        e.RepositoryItem = gridM01.MainGrid.GetEmptyTextRepositoryItem();
                    }
                }
            };

            //전체체크
            chkSelect.Click += chkSelect_Click;

            //조회구분 이벤트
            rdoEffCls.Click += rdoViewTp_Click;

            //날짜적용 이벤트
            btnStrDt.Click += btnStrDt_Click;
            btnEffDt.Click += btnEffDt_Click;

            //삭제 이벤트
            btnDelet.Click += btnDelet_Click;
        }

        #region InitButtons
        protected override void InitButtons()
        {
            //가용버튼 설정
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = true,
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
            //거래처코드
            txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtVendNo.CodeName });
            //품목분류
            lupItemmCls.SetDefault();
            lupItemmCls.SetNullText("선택");
            lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
            
            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                //Grid 내 시작일자, 종료일자
                datStrDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
                datEffDt.EditValue = DateTime.Now.ToString("9999-12-31");

                //품목구분 초기화
                if (lupItemmCls.RowCount > 0) lupItemmCls.SelectedIndex = 0;
                //조회구분 초기화
                rdoEffCls.SelectedIndex = 0;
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
            gridM01.MainGrid.Init();


            //좌측 Grid
            gridM00.AddColumn("VEND_NO", "거래처코드", false);
            gridM00.AddColumn("VEND_NM", "거래처명");
            gridM00.AddColumn("VEND_SM", "거래처약명", false);
            gridM00.AddColumn("EXCUT_NM", "대표자");
            gridM00.AddColumn("REG_YN", "등록", HorzAlignment.Center);
            gridM00.MainView.OptionsView.ShowGroupPanel = true;
            gridM00.SetWidth("VEND_NM", 200);
            gridM00.SetWidth("EXCUT_NM", 100);


            //우측 Grid
            gridM01.MainGrid.AddColumn("CHK");

            //수불거래처, 수불거래처명은 Hidden 처리
            gridM01.MainGrid.AddColumn("VEND_NO", "거래처코드", false);
            gridM01.MainGrid.AddColumn("VEND_NM", "거래처명");
            gridM01.MainGrid.AddColumn("VEND_SM", "거래처약명", false);
            gridM01.MainGrid.AddColumn("ITEM_CD", "품목코드");
            gridM01.MainGrid.AddColumn("ITEM_NM", "품목명");
            gridM01.MainGrid.AddColumn("ITEM_RV", "품목리비전",false);
            gridM01.MainGrid.AddColumn("ITEM_SIZE", "규격");
            gridM01.MainGrid.AddColumn("SUB_SIZE", "하위규격");
            gridM01.MainGrid.AddColumn("CPRI_TYP", "단가구분", false);
            gridM01.MainGrid.AddColumn("CPRI_TYP_NM", "단가구분");
            gridM01.MainGrid.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridM01.MainGrid.AddColumn("EFF_STDT", "시작일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            gridM01.MainGrid.AddColumn("EFF_ENDT", "종료일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            gridM01.MainGrid.AddColumn("EFF_ENDT_ORG", "종료일자", false);
            gridM01.MainGrid.AddColumn("REMK", "비고");
            gridM01.MainGrid.AddColumn("ISEDIT", "ISEDIT", false);

            gridM01.MainGrid.Columns["CHK"].Fixed = FixedStyle.Left;
            gridM01.MainGrid.Columns["VEND_NO"].Fixed = FixedStyle.Left;
            gridM01.MainGrid.Columns["VEND_NM"].Fixed = FixedStyle.Left;

            //설정(BestFit 적용시 커서가 벗어나는 이슈가있어 설정)
            gridM01.MainGrid.Columns["UPR"].MinWidth = 100;
            gridM01.MainGrid.Columns["VEND_NM"].MinWidth = 100;
            gridM01.MainGrid.Columns["ITEM_NM"].MinWidth = 100;

            gridM01.MainGrid.SetWidth("EFF_STDT", 100);
            gridM01.MainGrid.SetWidth("EFF_ENDT", 100);
            gridM01.MainGrid.SetWidth("REMK", 200);

            //Check, Edit able
            gridM01.MainGrid.SetRepositoryItemCheckEdit("CHK");
            gridM01.MainGrid.SetEditable(new List<string>
                {
                    "CHK", "UPR", "EFF_STDT", "EFF_ENDT", "REMK",
                });
            //품목명
            gridM01.MainGrid.SetMerge(new List<string> { "VEND_NM" });
            gridM01.MainGrid.MainView.OptionsFind.AllowFindPanel = true;
            gridM01.MainGrid.MainView.OptionsFind.AlwaysVisible = true;
            gridM00.MainView.OptionsFind.AllowFindPanel = true;
            gridM00.MainView.OptionsFind.AlwaysVisible = true;

            //gridM01에 추가 삭제 링크표시
            gridM01.ButtonLinkVisible = false;
            gridM01.ButtonUnlinkVisible = false;
            gridM01.ButtonExportVisible = false;
            gridM01.ButtonAddVisible = true;
            gridM01.ButtonDeleteVisible = false;

            //품목명 검색
            gridM01.MainGrid.SetRepositoryItemButtonEdit("ITEM_NM");
            gridM01.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExItem_KeyDown;
            gridM01.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExItem_EditValueChanged;
            ((RepositoryItemButtonEdit)gridM01.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += Item_ButtonClick;

            gridM01.MainGrid.SetEditable(true, "ITEM_NM");

            //단가 Validation
            gridM01.MainGrid.SetRepositoryItemSpinEdit("UPR", "n2", null, true, true);
            gridM01.MainGrid.EmptyDataTableBinding();
            gridM01.MainGrid.BestFitColumns();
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
           
        }
        #endregion

        #region ShowEdit
        protected override void ShowEdit(object data)
        {

        }
        #endregion

        #region
        protected override void DataSave(object arg, SaveCallback callback)
        {
            try
            {
                //Grid Validation 적용을 위한 구문=
                gridM01.MainGrid.MainView.PostEditor();
                gridM01.MainGrid.MainView.UpdateCurrentRow();

                if (DataValidate(lc) == false) return;
                if (DataValidate(gridM01.MainGrid) == false) return;

                DateTime sEffdt = datEffDt.DateTime.Date;
                DateTime sStrdt = datStrDt.DateTime.Date;

                if (sEffdt < sStrdt)
                {
                    MsgBox.Show("종료일자를 확인해주세요.");
                    return;
                }

                DataTable testcopyDt = gridM01.MainGrid.DataTable;

                //var rows = testcopyDt.AsEnumerable().ToList();

                //for (int i = 0; i < rows.Count; i++)
                //{
                //    var startA = rows[i].Field<DateTime>("EFF_STDT");
                //    var endA = rows[i].Field<DateTime>("EFF_ENDT");

                //    for (int j = i + 1; j < rows.Count; j++)
                //    {
                //        var startB = rows[j].Field<DateTime>("EFF_STDT");
                //        var endB = rows[j].Field<DateTime>("EFF_ENDT");

                //        // 기간 중복 조건
                //        if (startA <= endB && endA >= startB)
                //        {
                //            MsgBox.Show("시작일자가 중복되었습니다.");
                //            return;
                //        }
                //    }
                //}



                var groups = testcopyDt.AsEnumerable()
                   .GroupBy(r => r.Field<string>("ITEM_CD"));

                foreach (var grp in groups)
                {
                    var rows = grp.ToList();

                    for (int i = 0; i < rows.Count; i++)
                    {
                        DateTime startA = rows[i].Field<DateTime>("EFF_STDT");
                        DateTime endA = rows[i].Field<DateTime>("EFF_ENDT");

                        for (int j = i + 1; j < rows.Count; j++)
                        {
                            DateTime startB = rows[j].Field<DateTime>("EFF_STDT");
                            DateTime endB = rows[j].Field<DateTime>("EFF_ENDT");

                            // 기간 중복 조건
                            if (startA <= endB && endA >= startB)
                            {
                                MsgBox.Show("시작일자가 중복되었습니다.");
                                return;
                            }
                        }
                    }
                }


                DataTable copyDt = gridM01.MainGrid.DataTable.GetStateAddToDataTable();
                DataTable DtSave = null;
                List<SendDataV2> list = new List<SendDataV2>();
                //저장버튼이 한개이기때문에 insert와 update를 나누워 프로시저 옵션 부여

                DtSave = copyDt.SetParaRename();
                list.Add(new SendDataV2("USP_SM110160L10_A10", DtSave));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox("처리 되었습니다.");
                    vendReload();
                    DataLoad(null);
                }
                else
                {
                    ShowMsgBox(rtn.errorMessage);
                    return;
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion


        #region DataLoad
        protected override void DataLoad(object param)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_SM110160L10_A10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                ));

                ReturnData rtn = ProcCallAndBind(gridM01.MainGrid, list);
                if (rtn.success)
                {
                    DataTable dtMst = rtn.data.GetData(0).Copy();
                    dtMst.AcceptChanges();
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dtMst);
                    gridM01.DataSource = ds.Tables[0].GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("EFF_STDT", typeof(DateTime)), new KeyValuePair<string, Type>("EFF_ENDT", typeof(DateTime)) });
                    gridM01.MainGrid.MainView.ExpandAllRows();
                    gridM01.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }

        }
        #endregion

        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion
        

        // 선택된 ROW 삭제
        private void GridM01_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            int max = gridM01.MainGrid.MainView.RowCount;

            for (int i = (max - 1); i >= 0; i--)
            {
                if (gridM01.MainGrid.GetValue(i, "CHK").GetNullToEmpty() == "Y")
                {
                    gridM01.MainGrid.MainView.DeleteRow(i);
                }
            }
            gridM01.MainGrid.PostEditor();
        }

        // 셀추가
        private void GridM01_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            gridM01.MainGrid.MainView.AddNewRow();
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "CHK", "Y");
            gridM01.MainGrid.SetValue(gridM01.MainGrid.FocusedRowHandle, "ISEDIT", "N");
            gridM01.MainGrid.SetValue(gridM01.MainGrid.MainView.FocusedRowHandle, "VEND_NO", gridM00.GetValue(gridM00.FocusedRowHandle, "VEND_NO"));
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "VEND_NM", gridM00.GetValue(gridM00.FocusedRowHandle, "VEND_NM"));
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "EFF_STDT", DateTime.Now.ToString("yyyy-MM-dd"));
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT", DateTime.Now.ToString("9999-12-31"));
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT_ORG", DateTime.Now.ToString("9999-12-31"));
        }

        // 품목 조회찾기
        private void Item_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {   
                gridExItemNmFind();
            }
        }

        void gridExItemNmFind()
        {
            try
            {
                gridM01.MainGrid.MainView.PostEditor();
                int rowHandle = gridM01.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetPd1000m, new List<object> { GlobalVar.CorpCd, gridM01.MainGrid.GetValue(gridM01.MainGrid.MainView.FocusedRowHandle, "ITEM_NM") }); 
                List<DataParam> selecteRows = data as List<DataParam>;

                if (data == null)
                {
                    return;
                }

                if(selecteRows.GetNullToEmpty() == "")
                {
                    gridM01.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    gridM01.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    gridM01.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                    gridM01.MainGrid.SetValue(rowHandle, "ITEM_SIZE", ((DataParam)data).GetValue("ITEM_SIZE"));
                    gridM01.MainGrid.SetValue(rowHandle, "SUB_SIZE", ((DataParam)data).GetValue("SUB_SIZE"));
                    gridM01.MainGrid.SetValue(rowHandle, "UPR", 0);
                    gridM01.MainGrid.SetValue(rowHandle, "CPRI_TYP", 0);
                    gridM01.MainGrid.SetValue(rowHandle, "CPRI_TYP_NM", 0);

                    gridM01.MainGrid.MainView.UpdateCurrentRow();

                    gridM01.MainGrid.Focus();
                    gridM01.MainGrid.SetFocus(rowHandle, "ITEM_NM");
                }
                else
                {
                    //DataRow의 경우 Collection(List) 형태로 가지고 있으므로 item으로 값을 컨트롤 할 수 있음.
                    // 즉 item[0], item[1] 형태로 되어있음
                    foreach (var item in selecteRows)
                    {
                        int curRowHandle = 0;

                        if (selecteRows.IndexOf(item) == 0)
                        {
                            //현재 RowHandle 지정 
                            curRowHandle = rowHandle;
                        }
                        else
                        {
                            //rowHandle이 0 이상이면 Row를 추가한다. rowCount는 2이므로 -1 처리
                            AddNewRow();
                            curRowHandle = gridM01.MainGrid.MainView.RowCount - 1;
                        }


                        gridM01.MainGrid.SetValue(curRowHandle, "ITEM_CD", item["ITEM_CD"].GetNullToEmpty());
                        gridM01.MainGrid.SetValue(curRowHandle, "ITEM_NM", item["ITEM_NM"].GetNullToEmpty());
                        gridM01.MainGrid.SetValue(curRowHandle, "ITEM_RV", item["ITEM_RV"].GetNullToEmpty());
                        gridM01.MainGrid.SetValue(curRowHandle, "ITEM_SIZE", item["ITEM_SIZE"].GetNullToEmpty());
                        gridM01.MainGrid.SetValue(curRowHandle, "SUB_SIZE", item["SUB_SIZE"].GetNullToEmpty());
                        gridM01.MainGrid.SetValue(curRowHandle, "UPR", 0);
                        gridM01.MainGrid.SetValue(curRowHandle, "CPRI_TYP", 0);
                        gridM01.MainGrid.SetValue(curRowHandle, "CPRI_TYP_NM", 0);

                        //txtEiobVendNo.CodeId = item["PORD_VEND_NO"].GetNullToEmpty();
                        //txtEiobVendNo.CodeName = item["PORD_VEND_NO_NM"].GetNullToEmpty();

                        gridM01.MainGrid.MainView.UpdateCurrentRow();

                        gridM01.MainGrid.Focus();
                        gridM01.MainGrid.SetFocus(curRowHandle, "ITEM_NM");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void AddNewRow()
        {
            gridM01.MainGrid.AddNewRow();
            //gridM01.MainGrid.MainView.FocusedRowHandle = gridM01.MainGrid.MainView.RowCount - 1;
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "CHK", "Y");
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "VEND_NO", gridM00.GetValue(gridM00.FocusedRowHandle, "VEND_NO"));
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "VEND_NM", gridM00.GetValue(gridM00.FocusedRowHandle, "VEND_NM"));
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "EFF_STDT", DateTime.Now.ToString("yyyy-MM-dd"));
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT", DateTime.Now.ToString("9999-12-31"));
            gridM01.MainGrid.MainView.SetRowCellValue(gridM01.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT_ORG", DateTime.Now.ToString("9999-12-31"));
            gridM01.MainGrid.MainView.PostEditor();
            gridM01.MainGrid.MainView.UpdateCurrentRow();
            gridM01.MainGrid.MainView.Focus();
        }

        //화면 작동시 업체명을 자동 검색되는 함수
        private void SM110160L10_Shown(object sender, EventArgs e)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_SM110160L10_A10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R11")
                                ));
            ReturnData rtn = ProcCallAndBind(gridM00, list);

            //조회시 그리드 클리어 및 과세구분 Default 처리
            //gridM00.Clear();
        }
        #endregion

        #region //  좌측 그리드 클릭 이벤트  //
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect.Text = "전체해제";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridM01.MainGrid.RecordCount; i++)
            {
                gridM01.MainGrid.SetValue(i, "CHK", CHK);
            }

        }
        //좌측그리드에서 업체 선택시 우측 그리드 상세화면 함수
        void gridM00_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                if (e.RowHandle < 0)
                    return;
                txtVendNo.CodeId = gridM00.GetValue(gridM00.FocusedRowHandle, "VEND_NO").GetNullToEmpty();
                txtVendNo.CodeName = gridM00.GetValue(gridM00.FocusedRowHandle, "VEND_NM").GetNullToEmpty();

                DataLoad(null);
            }
        }
        private void rdoViewTp_Click(object sender, EventArgs e)
        {
            DataLoad(null);
        }

        //삭제 버튼 클릭시
        private void btnDelet_Click(object sender, EventArgs e)
        {

            //Grid Validation 적용을 위한 구문=
            gridM01.MainGrid.MainView.PostEditor();
            gridM01.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DelDataValidate() == false) return;

            DataTable dtDtlDel = gridM01.MainGrid.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y").CopyToDataTable().SetParaRename()
                .DataTableColumnInputData("R_CRUD", "D10");
            if (dtDtlDel.Rows.Count != 0)
            {
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_SM110160L10_A10", dtDtlDel));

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
                MsgBox.Show("데이터를 입력해주세요.");
            }

        }

        //삭제후 벨리데이션 체크
        private bool DelDataValidate()
        {
            try
            {
                var vali = gridM01.MainGrid.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

                if (vali.Any())
                {
                    MsgBox.Show("선택한 데이터는 삭제됩니다.");
                    return true;
                }
                else
                {
                    MsgBox.Show("삭제할 데이터를 선택해주세요.");
                    return false;
                }
            }
            catch
            {
                return false;
            }

        }

        //시작날자 체크된곳에 일괄적용
        private void btnStrDt_Click(object sender, EventArgs e)
        {
            DateTime sEffdt = datEffDt.DateTime.Date;
            DateTime sStrdt = datStrDt.DateTime.Date;

            if (sEffdt >= sStrdt)
            {
                //체크가 된것만 저장
                var selectedRows = gridM01.MainGrid.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

                if (selectedRows.Any())
                {
                    for (int i = 0; i < gridM01.MainGrid.MainView.RowCount; i++)
                    {
                        if (gridM01.MainGrid.GetValue(i, "CHK").GetNullToEmpty() == "Y")
                        {
                            gridM01.MainGrid.SetValue(i, "EFF_STDT", datStrDt.EditValue.GetDateTimeConvert("yyyy-MM-dd"));
                        }
                    }
                }
                else
                {
                    MsgBox.Show("선택된 항목이 없습니다.");
                    return;
                }
            }
            else
            {
                MsgBox.Show("시작일자를 확인해주세요.");
                return;
            }
        }

        //끝날자 체크된곳에 일괄적용
        private void btnEffDt_Click(object sender, EventArgs e)
        {
            DateTime sEffdt = datEffDt.DateTime.Date;
            DateTime sStrdt = datStrDt.DateTime.Date;

            if (sEffdt >= sStrdt)
            {
                //체크가 된것만 저장
                var selectedRows = gridM01.MainGrid.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

                if (selectedRows.Any())
                {
                    for (int i = 0; i < gridM01.MainGrid.MainView.RowCount; i++)
                    {
                        if (gridM01.MainGrid.GetValue(i, "CHK").GetNullToEmpty() == "Y")
                        {
                            gridM01.MainGrid.SetValue(i, "EFF_ENDT", datEffDt.EditValue.GetDateTimeConvert("yyyy-MM-dd"));
                        }
                    }
                }
                else
                {
                    MsgBox.Show("선택된 항목이 없습니다.");
                    return;
                }
            }
            else
            {
                MsgBox.Show("종료일자를 확인해주세요.");
                return;
            }
        }

        //저장후 업체 Reload
        private void vendReload()
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_SM110160L10_A10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R11")
                                ));
            ReturnData rtn = ProcCallAndBind(gridM00, list);
        }

        //품명에 엔터키 치면 팝업창이 뜨도록
        void gridExItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExItemNmFind();
            }
        }

        void gridExItem_EditValueChanged(object sender, EventArgs e)
        {
            gridM01.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM01.MainGrid.SetValue(gridM01.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }

        #endregion            
    }
}