using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using DevExpress.XtraBars;
using DevExpress.Utils;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using GMINMES.View.Bases;
using GMINMES.Win.Comm.HttpClients;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors;
using GMINMES.CL;
using GMINMES.View.Helper;
using GMINMES.View.Enums;

namespace GMINMES.View.UserControls
{
    public partial class MaterialRequestControl : UserControl
    {
        public Editmode Editmode;


        public delegate void FormSendDataHandler(Object obj);

        public event FormSendDataHandler FormSendEvent;


        //버튼 세팅 멤버 변수
        private Dictionary<BarButtonItem, BarItemVisibility> mShowButtons = new Dictionary<BarButtonItem, BarItemVisibility>();

        private string mPdirNo;      //작업지시번호
        private decimal mItemQty;        //작업지시서의 지시수량
        private string mItemCd;      //작업지시서의 품목
        private string mItemRv;      //작업지시서의 품목리비전
        private string mMtrqNo;      //자재요청번호

        public MaterialRequestControl()
        {
            InitializeComponent();

            barButtonAdd.ItemClick += BarButtonAdd_ItemClick;
            barButtonDelete.ItemClick += BarButtonDelete_ItemClick;
            this.gridLink.CellValueChanged += GridLink_CellValueChanged;
        }

        #region 이벤트
        /// <summary>
        /// 추가버튼 클릭이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BarButtonAdd_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.gridLink.MainView.PostEditor();
            this.gridLink.MainView.AddNewRow();
            this.gridLink.MainView.Focus();
            this.gridLink.MainView.UpdateCurrentRow();
            this.gridLink.MainView.FocusedRowHandle = this.gridLink.MainView.RowCount - 1;
            this.gridLink.SetValue(this.gridLink.FocusedRowHandle, "REQ_QTY", 1);
            this.gridLink.SetValue(this.gridLink.FocusedRowHandle, "TREQ_QTY", 1 * mItemQty);
        }

        /// <summary>
        /// 삭제버튼 클릭이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BarButtonDelete_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (this.gridLink.FocusedRowHandle < 0)
                return;

            this.gridLink.MainView.DeleteRow(this.gridLink.FocusedRowHandle);
            this.gridLink.PostEditor();
            this.gridLink.UpdateCurrentRow();
        }

        /// <summary>
        /// 자재코드 선택 이벤트
        /// </summary>
        private void gridExPart_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExPartNmFind();
            }
        }

        /// <summary>
        /// 값 변경 이벤트
        /// </summary>
        private void GridLink_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            try
            {
                if (e.RowHandle < 0)
                    return;

                if (e.Column.FieldName == "REQ_QTY")
                {
                    gridLink.PostEditor();
                    setQty(mItemQty);
                }
                if (e.Column.FieldName == "TREQ_QTY")
                {
                    foreach (DataRow row in gridLink.DataTable.Rows)
                    {
                        if (row.RowState == DataRowState.Deleted)
                            continue;
                        decimal TREQ_QTY = row["TREQ_QTY"].GetDecimalNullToZero();
                        row["REQ_QTY"] = TREQ_QTY / mItemQty;
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void gridExPart_EditValueChanged(object sender, EventArgs e)
        {
            gridLink.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridLink.SetValue(gridLink.FocusedRowHandle, "PART_CD", null);
                gridLink.SetValue(gridLink.FocusedRowHandle, "PART_NM", null);
                gridLink.SetValue(gridLink.FocusedRowHandle, "PART_SIZE", null);
            }
        }

        private void gridExPart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExPartNmFind();
            }
        }

        private void gridExPartNmFind()
        {
            try
            {
                gridLink.MainView.PostEditor();
                int rowHandle = gridLink.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000m_Rm1000m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridLink.SetValue(rowHandle, "PART_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    gridLink.SetValue(rowHandle, "PART_RV", ((DataParam)data).GetValue("ITEM_RV"));
                    gridLink.SetValue(rowHandle, "PART_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    gridLink.SetValue(rowHandle, "PART_SIZE", ((DataParam)data).GetValue("ITEM_SIZE"));
                    gridLink.MainView.UpdateCurrentRow();

                    gridLink.Focus();
                }
            }

            catch
            {
                //catch
            }
        }

        /// <summary>
        /// 출고공정코드 선택 이벤트
        /// </summary>
        private void gridExProc_EditValueChanged(object sender, EventArgs e)
        {
            gridLink.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridLink.SetValue(gridLink.FocusedRowHandle, "OUT_PROC_CD", null);
                gridLink.SetValue(gridLink.FocusedRowHandle, "OUT_PROC_CD_NM", null);
            }
        }

        private void gridExProc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExProcNmFind();
            }
        }

        private void gridExProc_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExProcNmFind();
            }
        }

        private void gridExProcNmFind()
        {
            try
            {
                gridLink.PostEditor();
                int rowHandle = gridLink.FocusedRowHandle;

                object data = null;

                //전체라우팅코드 나옴
                //data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd4000mProcCd, new List<object> { "PM1010",GlobalVar.CorpCd });
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd4000mProcv3, new List<object> { GlobalVar.CorpCd, this.mItemCd, this.mItemRv });

                if (data != null)
                {
                    gridLink.SetValue(rowHandle, "OUT_PROC_CD", ((DataParam)data).GetValue("ID"));
                    gridLink.SetValue(rowHandle, "OUT_PROC_CD_NM", ((DataParam)data).GetValue("NM"));

                    gridLink.MainView.UpdateCurrentRow();
                    gridLink.BestFitColumns();
                }

            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        #region 메소드
        public void Init()
        {
            this.gridLink.Init();

            bool useLotYn = false;

            useLotYn = CL_MaterialRequest.UseLotYn(GlobalVar.CorpCd);

            this.gridLink.AddColumn("CORP_CD", false);
            this.gridLink.AddColumn("MTRQ_NO", "요청번호");
            this.gridLink.AddColumn("MTRQ_SQ", "요청순번");
            this.gridLink.AddColumn("ITEM_CD", "제품코드", false);
            this.gridLink.AddColumn("ITEM_NM", "품목명", false);
            this.gridLink.AddColumn("ITEM_RV", "품목리비전", false);
            this.gridLink.AddColumn("PART_NM", "자재명");
            this.gridLink.AddColumn("PART_CD", "자재코드");
            this.gridLink.AddColumn("PART_RV", "자재리비전",false);
            this.gridLink.AddColumn("PART_SIZE", "자재규격");
            this.gridLink.AddColumn("REQ_QTY", "소요량", HorzAlignment.Far, FormatType.Numeric, "n2");
            this.gridLink.AddColumn("TREQ_QTY", "요청수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            this.gridLink.AddColumn("OUT_PROC_CD", "출고공정코드");
            this.gridLink.AddColumn("OUT_PROC_CD_NM", "출고공정");
            this.gridLink.AddColumn("INS_CLS", "투입구분",false);
            this.gridLink.AddColumn("LOT_INFO", "LOT정보", false);
            this.gridLink.SetRepositoryItemButtonEdit("LOT_INFO", true, "LOT정보");
            this.gridLink.SetEditable("LOT_INFO");
            //((RepositoryItemButtonEdit)this.gridLink.Columns["LOT_INFO"].ColumnEdit).ButtonClick += MaterialRequestControl_ButtonClick;

            this.gridLink.AddColumn("SERIAL_INFO", "시리얼정보",false);
            this.gridLink.AddColumn("MTRQ_REMK", "비고");

            //TODO : 로트정보, 시리얼정보, 비고 컬럼 추가

            //현재 사용안함 나중에 추가할 시 RM2020M 테이블 수정해야 함.
            //this.gridLink.AddColumn("WORK_CLS", "자작구분", false);
            //this.gridLink.AddColumn("WORK_CLS_NM", "자작구분");
            //this.gridLink.AddColumn("PROV_CLS", "사급구분", false);
            //this.gridLink.AddColumn("PROV_CLS_NM", "사급구분");
            //this.gridLink.AddColumn("OUT_PROC_CD_NM", "출고공정");
            //this.gridLink.AddColumn("OUT_PROC_CD", "출고공정코드", false);
            //this.gridLink.AddColumn("OUT_ORG_NO_NM", "출고부서");
            //this.gridLink.AddColumn("OUT_ORG_NO", "출고부서코드", false);
            //this.gridLink.AddColumn("OUT_VEND_NO_NM", "출고외주업체명");
            //this.gridLink.AddColumn("OUT_VEND_NO", "출고외주업체", false);


            EditInit();

            //자재코드
            this.gridLink.SetRepositoryItem("PART_NM", new RepositoryItemButtonEdit());
            this.gridLink.Columns["PART_NM"].ColumnEdit.KeyDown += gridExPart_KeyDown;
            this.gridLink.Columns["PART_NM"].ColumnEdit.EditValueChanged += gridExPart_EditValueChanged;
            ((RepositoryItemButtonEdit)this.gridLink.Columns["PART_NM"].ColumnEdit).ButtonClick += gridExPart_ButtonClick;

            //공정코드
            this.gridLink.SetRepositoryItem("OUT_PROC_CD_NM", new RepositoryItemButtonEdit());
            this.gridLink.Columns["OUT_PROC_CD_NM"].ColumnEdit.KeyDown += gridExProc_KeyDown;
            this.gridLink.Columns["OUT_PROC_CD_NM"].ColumnEdit.EditValueChanged += gridExProc_EditValueChanged;
            ((RepositoryItemButtonEdit)this.gridLink.Columns["OUT_PROC_CD_NM"].ColumnEdit).ButtonClick += gridExProc_ButtonClick;

            //자재창고 (시작창고)
            lupFromWacd.SetDefault();
            lupFromWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv3, "PD1200", GlobalVar.CorpCd, "1");

            //현장창고 (투입창고)
            lupToWacd.SetDefault();
            lupToWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv3, "PD1200", GlobalVar.CorpCd, "3");

            this.gridLink.SetRepositoryItemLookUpEdit("INS_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "PD2200", GlobalVar.CorpCd });

            if (lupFromWacd.RowCount > 0) lupFromWacd.ItemIndex = 0;
            if (lupToWacd.RowCount > 0) lupToWacd.ItemIndex = 0;

            txtMtrqNm.Clear();
            txtMtrqRemk.Clear();

            this.Editmode = Editmode.Lock;
            this.ControlEnable(this.Editmode);

            this.gridLink.EmptyDataTableBinding(true);

            this.gridLink.BestFitColumns();
        }

        public void EditInit()
        {
            this.barButtonAdd.Enabled = true;
            this.barButtonDelete.Enabled = true;

            if(this.ParentForm.Name.Contains("PM160110E20"))
            {
                this.gridLink.SetEditable(new List<string>
                {
                   "PART_NM","TREQ_QTY","OUT_PROC_CD_NM","MTRQ_REMK","INS_CLS"
                });
            }
            else
            {
                this.gridLink.SetEditable(new List<string>
                {
                   "PART_NM","REQ_QTY","TREQ_QTY","OUT_PROC_CD_NM","MTRQ_REMK","INS_CLS"
                });
            }
        }

        private void MaterialRequestControl_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            int i = 1;
            this.FormSendEvent(i);
        }




        /// <summary>
        /// EditMode  그리드 수정 불가
        /// </summary>
        private void ControlLock()
        {
            this.barButtonAdd.Enabled = false;
            this.barButtonDelete.Enabled = false;

            this.txtMtrqNm.Enabled = false;
            this.txtMtrqRemk.Enabled = false;
            this.lupFromWacd.Enabled = false;
            this.lupToWacd.Enabled = false;
        }

        public void ControlEnable(Editmode editmode)
        {
            if (editmode == Editmode.Lock)
            {
                this.gridLink.Clear();

                this.barButtonAdd.Enabled = false;
                this.barButtonDelete.Enabled = false;

                this.txtMtrqNm.Enabled = false;
                this.txtMtrqRemk.Enabled = false;
                this.lupFromWacd.Enabled = false;
                this.lupToWacd.Enabled = false;
            }

            else
            {
                if (lupFromWacd.RowCount > 0) lupFromWacd.ItemIndex = 0;
                if (lupToWacd.RowCount > 0) lupToWacd.ItemIndex = 0;

                this.barButtonAdd.Enabled = true;
                this.barButtonDelete.Enabled = true;

                this.txtMtrqNm.Enabled = true;
                this.txtMtrqRemk.Enabled = true;
                this.lupFromWacd.Enabled = true;
                this.lupToWacd.Enabled = true;
            }
        }

        /// <summary>
        /// 데이터 로드
        /// </summary>
        /// <param name="pdirNo">작업지시번호</param>
        /// <param name="itemCd">품목코드</param>
        /// <param name="itemRv">품목리비전</param>"
        /// <param name="qty">지시수량</param>
        /// <returns></returns>
        public bool DataLoad(string pdirNo, string itemCd, string itemRv, decimal qty, string BomRv = "")
        {
            if (string.IsNullOrEmpty(itemCd)) return true;

            this.mItemQty = qty;
            this.mPdirNo = pdirNo;
            this.mItemCd = itemCd;
            this.mItemRv = itemRv;

            try
            {
                //현재 자재정보
                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("PDIR_NO", this.mPdirNo);
                data.Add("ITEM_CD", mItemCd);
                data.Add("ITEM_RV", mItemRv);
                data.Add("PDIR_QTY", mItemQty);
                data.Add("BOM_RV", BomRv);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable()
                    .DataTableColumnInputData("R_CRUD", "R10").SetParaRename();

                DataTable dtParams2 = (data as DataParam).GetDictionaryToDataTable()
                    .DataTableColumnInputData("R_CRUD", "R11").SetParaRename();

                //그리드값 저장
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_MATERIAL_REQUEST", dtParams));
                list.Add(new SendDataV2("USP_MATERIAL_REQUEST", dtParams2));

                ReturnData rtn = ProcCall(list);



                if (rtn.success)
                {
                    gridLink.DataSource = rtn.data.GetData(2);

                    this.mMtrqNo = rtn.data.GetData(1).Rows[0].ItemArray[0].GetNullToEmpty();
                    gridLink.BestFitColumns();

                    if (!string.IsNullOrEmpty(mMtrqNo))
                    {
                        this.Editmode = Editmode.Modify;
                        this.ControlEnable(this.Editmode);

                        //TODO : 데이터 로드 시 RM2000M 테이블 정보불러오기
                        DataRow dr = rtn.data.GetData(0).Rows[0];
                        dr.lcGroupBind(lcEx);

                        txtMtrqNm.Text = dr["MTRQ_NM"].GetNullToEmpty();
                        txtMtrqRemk.Text = dr["MTRQ_REMK"].GetNullToEmpty();
                        lupFromWacd.EditValue = dr["FROM_WACD"];
                        lupToWacd.EditValue = dr["TO_WACD"];


                        if (this.Editmode == Editmode.Modify)
                        {
                            this.barButtonAdd.Enabled = false;
                            this.barButtonDelete.Enabled = false;

                            this.txtMtrqNm.Enabled = false;
                            this.txtMtrqRemk.Enabled = false;
                            this.lupFromWacd.Enabled = false;
                            this.lupToWacd.Enabled = false;

                            this.gridLink.SetEditable(false, "PART_NM", "REQ_QTY", "TREQ_QTY", "OUT_PROC_CD_NM", "MTRQ_REMK", "INS_CLS");
                        }


                    }
                    else
                    {
                        this.Editmode = Editmode.New;
                        this.ControlEnable(this.Editmode);
                    }

                    return true;
                }

            }

            catch (Exception ex)
            {
                //잘 안될 때
                return false;
            }
            return true;
        }

        public bool DataLoad_Add(string pdirNo, string itemCd, string itemRv, decimal qty, string BomRv = "")
        {
            if (string.IsNullOrEmpty(itemCd)) return true;

            this.mItemQty = qty;
            this.mPdirNo = pdirNo;
            this.mItemCd = itemCd;
            this.mItemRv = itemRv;

            try
            {
                //현재 자재정보
                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("PDIR_NO", this.mPdirNo);
                data.Add("ITEM_CD", mItemCd);
                data.Add("ITEM_RV", mItemRv);
                data.Add("PDIR_QTY", mItemQty);
                data.Add("BOM_RV", BomRv);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable()
                    .DataTableColumnInputData("R_CRUD", "R10").SetParaRename();

                //DataTable dtParams2 = (data as DataParam).GetDictionaryToDataTable()
                //    .DataTableColumnInputData("R_CRUD", "R11").SetParaRename();

                //그리드값 저장
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_MATERIAL_REQUEST", dtParams));
                //list.Add(new SendDataV2("USP_MATERIAL_REQUEST", dtParams2));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    //DataTable dt = rtn.data.GetData(2);

                    //foreach (DataRow row in dt.Rows)
                    //{
                    //    row["MTRQ_NO"] = string.Empty;
                    //    row["MTRQ_SQ"] = 0;
                    //}

                    //gridLink.DataSource = dt;
                    //gridLink.BestFitColumns();

                    this.Editmode = Editmode.New;
                    this.ControlEnable(this.Editmode);

                    return true;
                }
            }

            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public void DataSave(string pdirNo)
        {
            ReturnData rtn;

            try
            {
                DataParam data = new DataParam();
                data.Add("R_CRUD", this.Editmode == Editmode.New ? "I11" : "U11");
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("MTRQ_NO", this.Editmode == Editmode.New ? "" : this.mMtrqNo);
                data.Add("PDIR_NO", pdirNo);
                data.Add("MTRQ_NM", txtMtrqNm.EditValue.GetNullToEmpty());
                data.Add("FROM_WACD", lupFromWacd.EditValue.GetNullToEmpty());
                data.Add("TO_WACD", lupToWacd.EditValue.GetNullToEmpty());
                data.Add("MTRQ_REMK", txtMtrqRemk.EditValue.GetNullToEmpty());
                data.Add("DATA_REGNT", GlobalVar.EmpNo);

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                //그리드값 저장
                List<SendDataV2> mlist = new List<SendDataV2>();
                List<SendDataV2> dlist = new List<SendDataV2>();

                mlist.Add(new SendDataV2("USP_MATERIAL_REQUEST", dtParams));

                rtn = ProcCall(mlist);

                if (this.Editmode == Editmode.New)
                {
                    this.mMtrqNo = rtn.data.GetData(0).Rows[0].ItemArray[0].ToString();
                }

                DataTable gridLinkSave = gridLink.DataTable;
                //if (ValidateLot() == false && this.Editmode == Editmode.Modify)
                //    throw new Exception("LOT관리 자재의 LOT정보가 등록되지 않았습니다.");
                gridLinkSave = gridLinkSave.GetStateAddToDataTable();
                if (gridLinkSave.Rows.Count == 0)
                {
                    gridLinkSave = gridLink.DataTable;
                }

                foreach (DataRow row in gridLinkSave.Rows)
                {
                    DataTable gridLinkClone = gridLinkSave.Clone();
                    gridLinkClone.Rows.Add(row.ItemArray);

                    if (gridLinkSave.Columns["R_CRUD"] == null)
                    {
                        gridLinkClone.DataTableColumnInputData("R_CRUD", getCRUD(row.RowState));
                    }

                    if (Editmode == Editmode.New)
                    {
                        //신규입력일 경우 UPDATE가 아닌 INSERT로
                        if (gridLinkClone.Rows[0].Field<string>("R_CRUD").GetNullToEmpty().Equals("U10"))
                        {
                            gridLinkClone.DataTableColumnInputData("R_CRUD", "I10");
                        }
                    }

                    dlist.Add(new SendDataV2("USP_MATERIAL_REQUEST", gridLinkClone.DataTableColumnInputData("CORP_CD", GlobalVar.CorpCd)
                                                                                  .DataTableColumnInputData("MTRQ_NO", mMtrqNo)
                                                                                  .DataTableColumnInputData("PDIR_NO", pdirNo)
                                                                                  .SetParaRename()
                                                                                  ));
                }

                if (dlist != null)
                {
                    rtn = ProcCall(dlist);

                    if (!rtn.success)
                    {
                        throw new Exception("자재요청실패");
                    }
                }

                //잘 저장 될때
                this.Editmode = Editmode.Modify;
            }
            catch (Exception ex)
            {
                //안될때
                throw ex;
            }
        }

        public void setQty(decimal PdirQty)
        {
            mItemQty = PdirQty;

            if (gridLink.FocusedRowHandle < 0)
                return;

            foreach (DataRow row in gridLink.DataTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;
                decimal REQ_QTY = row["REQ_QTY"].GetDecimalNullToZero();
                row["TREQ_QTY"] = REQ_QTY * PdirQty;
            }
        }

        public void SetEnable(bool bEnable = false, Color? backColor = null)
        {
            if (mShowButtons.Count == 0)
            {
                foreach (BarButtonItemLink item in barTools.ItemLinks)
                {
                    BarButtonItem btn = item.Item as BarButtonItem;
                    if (btn.Tag == null && btn.Visibility == BarItemVisibility.Always)
                    {
                        btn.Tag = true;
                        mShowButtons.Add(btn, BarItemVisibility.Always);
                    }
                }
            }

            foreach (KeyValuePair<BarButtonItem, BarItemVisibility> item in mShowButtons)
            {
                if (!bEnable)
                {
                    item.Key.Visibility = BarItemVisibility.Never;
                }
                else
                {
                    item.Key.Visibility = BarItemVisibility.Always;
                }
            }

            gridLink.MainView.OptionsBehavior.ReadOnly = !bEnable;
            gridLink.SetEnable(bEnable);
            barTools.Visible = bEnable;
        }

        public ReturnData ProcCall(List<SendDataV2> para)
        {
            using (ReturnData returnData = new ReturnData())
            {

                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();

                    req.ProcParam.sendValueV2 = para;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.Data == null || res.Data.GetData(0) == null && res.Data.GetData(0).Rows.Count < 1)
                        {
                            returnData.success = false;
                        }
                        else
                        {
                            returnData.errorMessages = res.Data.GetDataErrorMessage(null, true);
                            returnData.data = res.Data;
                            if (returnData.errorMessages.Count == 0)
                            {
                                returnData.success = true;
                            }
                            else
                            {
                                returnData.success = false;
                            }
                        }
                    }
                    else
                    {
                        returnData.success = false;
                    }
                }
                catch (Exception ex)
                {
                    returnData.success = false;
                }
                finally
                {
                    if (req != null) { req.Dispose(); req = null; }
                    if (res != null) { res.Dispose(); res = null; }
                }

                if (!returnData.success && returnData.errorMessages != null && returnData.errorMessages.Count > 0)
                {
                    returnData.errorMessage = string.Join(Environment.NewLine, returnData.errorMessages);
                }

                return returnData;
            }
        }

        protected virtual DataResult ServerProcRequest(DataRequest request)
        {
            try
            {
                return (new ProcHttpClient()).Execute(request);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        private string getCRUD(DataRowState state)
        {
            switch (state)
            {
                case DataRowState.Added:
                    return "I10";
                case DataRowState.Deleted:
                    return "D10";
                case DataRowState.Modified:
                    if (Editmode == Editmode.New)
                        return "I10";
                    return "U10";
                case DataRowState.Unchanged:
                    if (Editmode == Editmode.New) { return "U10"; }
                    else { return "U10"; }
                default:
                    return "U10";
            }
        }

        public bool isLot()
        {
            DataTable dt = ((DataView)gridLink.MainGrid.MainView.DataSource).ToTable();
            dt.AcceptChanges();
            DataRow dx = dt.Rows[gridLink.FocusedRowHandle];

            object lotYn = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000mLot, new List<object> { GlobalVar.CorpCd, dx["PART_CD"].GetNullToEmpty(), dx["PART_RV"].GetNullToEmpty() });
            bool islot;
            if (((DataParam)lotYn).GetValue("LOT_YN").Equals("Y"))
            {
                islot = true;
            }
            else
            {
                islot = false;
            }

            return islot;
        }

        public bool ValidateLot()
        {
            DataTable gridLinkSave = (DataTable)gridLink.DataTable;
            gridLinkSave = gridLinkSave.GetStateAddToDataTable();
            if (gridLinkSave.Rows.Count == 0)
            {
                gridLinkSave = gridLink.DataTable;
            }

            int cnt = 0;

            if (gridLinkSave.Rows.Count < 1)
            {
                return true;
            }

            foreach (DataRow row in gridLinkSave.Rows)
            {
                if (gridLinkSave.Columns["ROWSTATE"] != null && row["ROWSTATE"].GetNullToEmpty() == "DELETE")
                    continue;
                if (string.IsNullOrEmpty(row["PART_CD"].GetNullToEmpty()) || string.IsNullOrEmpty(row["PART_RV"].GetNullToEmpty()))
                    return false;

                object lotYn = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000mLot, new List<object> { GlobalVar.CorpCd, row["PART_CD"].GetNullToEmpty(), row["PART_RV"].GetNullToEmpty() });

                //LOT사용하는 품목일 경우
                if (((DataParam)lotYn).GetValue("LOT_YN").Equals("Y"))
                {
                    //LOT정보가 없으면 FALSE반환
                    if (row["LOT_INFO"].GetNullToEmpty() == string.Empty)
                        cnt++;
                }
            }

            if (cnt != 0)
                return false;
            else
                return true;
        }

        public string ValidateData()
        {
            //if (ValidateLot() == false)
            //    return false;

            this.gridLink.MainView.PostEditor();
            this.gridLink.MainView.UpdateCurrentRow();

            if (this.gridLink.MainView.RowCount < 1)
            {
                return "1개 이상의 자재요청을 입력해주세요";
            }

            DataTable dt = gridLink.DataTable.GetStateAddToDataTable();

            foreach (DataRow row in dt.Rows)
            {
                if (row["ROWSTATE"].GetNullToEmpty() != "DELETE")
                {
                    if (row["OUT_PROC_CD"].GetNullToEmpty() == string.Empty)
                    {
                        return "출고공정을 선택해주세요";
                    }
                    //if (row["INS_CLS"].GetNullToEmpty() == string.Empty)
                    //{
                    //    return "투입구분을 선택해주세요";
                    //}
                }
            }

            return string.Empty;
        }

        public void Clear()
        {
            if (this.gridLink.DataSource != null && this.gridLink.DataTable is DataTable)
            {
                (this.gridLink.DataTable as DataTable).Rows.Clear();
                this.gridLink.MainView.RefreshData();
            }

            lupFromWacd.Clear();
            lupToWacd.Clear();
            txtMtrqNm.Clear();
            txtMtrqRemk.Clear();
        }
        #endregion
    }

    public enum Editmode
    {
        New,
        Modify,
        Lock
    }
}
