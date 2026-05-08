#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310310L10
// Description  : 창고이동
// Create By    : 2017-11-28 김영회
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
using GMINMES.View;
using GMINMES.View.UserControls;
using DevExpress.XtraEditors.Controls;


namespace GMINMES.View.PD
{
    public partial class PD310310L10 : BaseForm
    {
        #region Member
        //TODO : Young Control Methode를 쓰기 위한 전역변수 설정
        Control[] controls = null;
        #endregion

        #region Constructor
        public PD310310L10()
        {
            InitializeComponent();

            //TODO : Young Control Methode를 쓰기 위한 GetAllControls
            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //그리드 추가버튼
            gridM10.ActAddClicked += GridM10_ActAddClicked;

            //그리드 삭제버튼
            gridM10.ActDeleteClicked += gridM10_ActDeleteClicked;
        }
        #endregion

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
                Preview = true,
                Refresh = false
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

        #region InitGrid
        protected override void InitGrid()
        {
            //품목선택 Grid
            gridM10.MainGrid.Init();
            gridM10.MainGrid.ShowFooter = true;

            gridM10.MainGrid.AddColumn("ITEM_CD", "품목코드");
            gridM10.MainGrid.AddColumn("ITEM_NM", "품목명");
            gridM10.MainGrid.AddColumn("ITEM_RV", "품목리비전",false);
            gridM10.MainGrid.AddColumn("ITEMM_CLS_NM", "제품구분");
            gridM10.MainGrid.AddColumn("ITEM_SIZE", "규격");
            gridM10.MainGrid.AddColumn("SUB_SIZE", "하위규격");
            gridM10.MainGrid.AddColumn("TEAM_CLS_NM", "관리팀");
            gridM10.MainGrid.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM10.MainGrid.AddColumn("EIOB_NO", "수불전표번호");
            gridM10.MainGrid.AddColumn("EIOB_SQ", "순번",HorzAlignment.Center);
            gridM10.MainGrid.AddColumn("CEIOB_NO", "원인전표번호");
            gridM10.MainGrid.AddColumn("CEIOB_SQ", "순번", HorzAlignment.Center);

            gridM10.MainGrid.SetRepositoryItemSpinEdit("QTY", "n0", null, false, true);
            gridM10.MainGrid.MainView.Columns["QTY"].Tag = ValiType.Require;

            gridM10.MainGrid.SetEditable(new List<string>
                {
                    "ITEM_NM", "QTY"
                });

            gridM10.MainGrid.Columns["QTY"].MinWidth = 100;

            //품목명 검색
            gridM10.MainGrid.SetRepositoryItemButtonEdit("ITEM_NM");
            gridM10.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExItem_KeyDown;
            gridM10.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExItem_EditValueChanged;
            ((RepositoryItemButtonEdit)gridM10.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += Item_ButtonClick;

            //gridM10에 추가 삭제 링크표시
            gridM10.ButtonLinkVisible = false;
            gridM10.ButtonUnlinkVisible = false;
            gridM10.ButtonExportVisible = false;
            gridM10.ButtonAddVisible = true;
            gridM10.ButtonDeleteVisible = true;

            gridM10.MainGrid.EmptyDataTableBinding();
            gridM10.BestFitColumns();
        }

        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //수불구분
                lupEiobCls.SetDefault();
                lupEiobCls.SetNullText("선택");
                lupEiobCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1500", GlobalVar.CorpCd);
                if (lupEiobCls.RowCount > 0) lupEiobCls.SelectedIndex = 0;

                //이동수불구분
                lupMovEiobCls.SetDefault();
                lupMovEiobCls.SetNullText("선택");
                lupMovEiobCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1510", GlobalVar.CorpCd);
                if (lupMovEiobCls.RowCount > 0) lupMovEiobCls.SelectedIndex = 0;

                //창고코드
                lupWacd.SetDefault();
                lupWacd.SetNullText("선택");
                lupWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
                if (lupWacd.RowCount > 0) lupWacd.SelectedIndex = 0;

                //이동창고코드
                lupMovWacd.SetDefault();
                lupMovWacd.SetNullText("선택");
                lupMovWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
                if (lupMovWacd.RowCount > 0) lupMovWacd.SelectedIndex = 0;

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
            //TODO : Young EditMode로 조건 분기
            if (this.EditMode == EditModeEnum.Modify)
            {
                //TODO : Young Controls.CallMethod로 전체 SetEnable
                controls.CallMethod("SetEnable");
            }
            else
            {
                datEiobDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        protected override void ActNew()
        {
            this.EditMode = EditModeEnum.List;
            controls.CallMethod("SetEnable", new Dictionary<Type, object>() {{typeof(bool), true } ,{typeof(Color?), null } });
            controls.CallMethod("Clear");
            datEiobDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
        }
        #endregion

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            //Grid Validation 적용을 위한 구문
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            //TODO : Young 특정 lcGroup 전체를 Tag없이 Validation
            if (DataValidateAllItem(lcGroupData) == false) return;
            //추가된 Row가 있는지 검사
            if (gridM10.MainGrid.MainView.RowCount == 0)
            {
                ShowMsgBox("추가된 품목이 없습니다.");
                return;
            }

            if (DataValidate(gridM10.MainGrid) == false) return;

            //TODO : DataTable Copy의 중요성 (Copy를 안하면, SetParaRename으로 인해 테이블 컬럼이 V_로 바뀌어 새로 추가 시 입력이 되지 않음)
            DataTable gridM10Save = gridM10.MainGrid.DataTable.Copy().SetParaRename()
                .DataTableColumnInputData("V_EIOB_DT", datEiobDt.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_EIOB_CLS", lupEiobCls.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_WACD", lupWacd.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_MOV_EIOB_CLS", lupMovEiobCls.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_MOV_WACD", lupMovWacd.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("R_CRUD", "I10");

            //Master/Detail 그리드에서 Return Key를 받아 저장
            List<SendDataV2> list = new List<SendDataV2>();

            //GUID 보내기
            string guid = Guid.NewGuid().ToString().ToUpper();

            foreach (DataRow row in gridM10Save.Rows)
            {
                DataTable gridM00SaveClone = gridM10Save.Clone();
                gridM00SaveClone.Rows.Add(row.ItemArray);
                gridM00SaveClone = gridM00SaveClone.DataTableColumnInputData("V_GUID_NO", guid);

                list.Add(new SendDataV2("USP_PD310310L10_A10", gridM00SaveClone.Copy().DataTableColumnInputData("R_CRUD", "I10")));
            }

            list.Add(new SendDataV2("USP_PD310310L10_A10", new DataTable().RowAdd().DataTableColumnInputData("R_CRUD", "I11").DataTableColumnInputData("V_GUID_NO", guid).DataTableColumnInputData("V_EIOB_DT", datEiobDt.EditValue.GetNullToEmpty())));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                ShowMsgBox("처리 되었습니다.");
                this.EditMode = EditModeEnum.Modify;
                DataInit();

                //TODO : Young 데이터를 저장 후 CallBack(dataload) 함수에 파라미터 전달하기
                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("V_GUID_NO", guid);

                callback(arg, data);
            }
            else
            {
                ShowErrBox(rtn.errorMessage);
            }
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            try
            {
                //저장 후 수불전표가 있는 Data로 Load
                List<SendDataV2> list = new List<SendDataV2>();
                //TODO : Young 데이터를 저장 후 CallBack함수에 전달받은 파라미터를 GetDictionaryToDataTable로 넣어주기
                list.Add(new SendDataV2("USP_PD310310L10_A10", (param as DataParam).GetDictionaryToDataTable()
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                ));
                ReturnData rtn = ProcCallAndBind(gridM10.MainGrid, list);
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion
        void gridExItem_EditValueChanged(object sender, EventArgs e)
        {
            gridM10.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM10.MainGrid.SetValue(gridM10.MainGrid.FocusedRowHandle, "ITEM_CD", null);
            }
        }

        //품명에 엔터키 치면 팝업창이 뜨도록
        void gridExItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExItemNmFind();
            }
        }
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
                gridM10.MainGrid.MainView.PostEditor();
                int rowHandle = gridM10.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindDataMultiSelect(CodeHelpTypeEnum.GetPd1000m, new List<object> { GlobalVar.CorpCd, gridM10.MainGrid.GetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "ITEM_NM") });
                List<DataParam> selecteRows = data as List<DataParam>;

                if (data == null)
                {
                    return;
                }

                if (selecteRows.GetNullToEmpty() == "")
                {
                    gridM10.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    gridM10.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    gridM10.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                    gridM10.MainGrid.SetValue(rowHandle, "ITEM_SIZE", ((DataParam)data).GetValue("ITEM_SIZE"));
                    gridM10.MainGrid.SetValue(rowHandle, "SUB_SIZE", ((DataParam)data).GetValue("SUB_SIZE"));
                    gridM10.MainGrid.SetValue(rowHandle, "TEAM_CLS_NM", ((DataParam)data).GetValue("TEAM_CLS_NM"));
                    gridM10.MainGrid.SetValue(rowHandle, "ITEMM_CLS_NM", ((DataParam)data).GetValue("ITEMM_CLS_NM"));

                    gridM10.MainGrid.MainView.UpdateCurrentRow();

                    gridM10.MainGrid.Focus();
                    gridM10.MainGrid.SetFocus(rowHandle, "ITEM_NM");
                }
                else
                {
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
                            curRowHandle = gridM10.MainGrid.MainView.RowCount - 1;
                        }

                        gridM10.MainGrid.SetValue(curRowHandle, "ITEM_CD", item["ITEM_CD"].GetNullToEmpty());
                        gridM10.MainGrid.SetValue(curRowHandle, "ITEM_NM", item["ITEM_NM"].GetNullToEmpty());
                        gridM10.MainGrid.SetValue(curRowHandle, "ITEM_RV", item["ITEM_RV"].GetNullToEmpty());
                        gridM10.MainGrid.SetValue(curRowHandle, "ITEM_SIZE", item["ITEM_SIZE"].GetNullToEmpty());
                        gridM10.MainGrid.SetValue(curRowHandle, "SUB_SIZE", item["SUB_SIZE"].GetNullToEmpty());
                        gridM10.MainGrid.SetValue(curRowHandle, "TEAM_CLS_NM", item["TEAM_CLS_NM"].GetNullToEmpty());
                        gridM10.MainGrid.SetValue(curRowHandle, "ITEMM_CLS_NM", item["ITEMM_CLS_NM"].GetNullToEmpty());

                        gridM10.MainGrid.MainView.UpdateCurrentRow();

                        gridM10.MainGrid.Focus();
                        gridM10.BestFitColumns();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        // 셀추가
        private void GridM10_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (lupEiobCls.EditValue.GetNullToEmpty() == "" || lupWacd.EditValue.GetNullToEmpty() == "")
            {
                ShowMsgBox("창고를 선택해 주세요.");
                return;
            }
            AddNewRow();
        }

        private void AddNewRow()
        {
            gridM10.MainGrid.AddNewRow();
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();
            gridM10.MainGrid.MainView.Focus();
        }
        void gridM10_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridM10.MainGrid.FocusedRowHandle < 0)
                return;

            gridM10.MainGrid.MainView.DeleteRow(gridM10.MainGrid.FocusedRowHandle);

        }
    }
}