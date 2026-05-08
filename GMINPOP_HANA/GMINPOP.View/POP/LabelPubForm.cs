using DevExpress.XtraLayout;
using GMINPOP.View.Bases;
using GMINPOP.View.Controls;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GMINPOP.Util;
using System.Dynamic;
using GMINPOP.Models;
using System.Threading;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;

namespace GMINPOP.View.POP
{
    public partial class LabelPubForm : BasePOPForm
    {
        public string PopupMessage
        {
            set
            {
                lblLog.Text = value;
            }
        }

        public LabelPubForm()
        {
            InitializeComponent();

            this.Shown += (sender, args) =>
            {

            };
        }



        protected override void InitControls()
        {
            try
            {
                #region 품목

                //제품구분
                lupItemmCls01.SetDefault();
                lupItemmCls01.SetNullText("ALL");
                lupItemmCls01.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                if (lupItemmCls01.RowCount > 0) lupItemmCls01.SelectedIndex = 0;

                //사업부 
                lupTeamCls01.SetDefault();
                lupTeamCls01.SetNullText("ALL");
                lupTeamCls01.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
                if (lupTeamCls01.RowCount > 0) lupTeamCls01.SelectedIndex = 0;

                #endregion

                #region 입고
                //제품검색
                txtItem_Cd.SetInit(CodeHelpTypeEnum.GetPd1000mv4, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItem_Cd.CodeName });

                //거래처검색
                txtPordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, new List<object> { GlobalVar.CorpCd, txtPordVendNo.CodeName });

                //발주구분 검색
                lupPordCls.SetDefault();
                lupPordCls.SetNullText("ALL");
                lupPordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1180", GlobalVar.CorpCd);
                if (lupPordCls.RowCount > 0) lupPordCls.SelectedIndex = 0;

                //입고일자 검색
                datI_DT.EditFrValue = DateTime.Now.AddDays(-7);
                datI_DT.EditToValue = DateTime.Now;

                #endregion

                #region 생산
                //제품검색
                txtItem_Cd2.SetInit(CodeHelpTypeEnum.GetPd1000mv4, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItem_Cd.CodeName });

                //생산일자 검색
                datP_Dt.EditFrValue = DateTime.Now.AddDays(-7);
                datP_Dt.EditToValue = DateTime.Now;

                #endregion

                #region 출고
                //제품검색
                txtItem_Cd3.SetInit(CodeHelpTypeEnum.GetPd1000mv4, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItem_Cd.CodeName });

                //거래처검색
                txtPordVendNo2.SetInit(CodeHelpTypeEnum.GetCd1600m, new List<object> { GlobalVar.CorpCd, txtPordVendNo.CodeName });

                datO_Dt.EditFrValue = DateTime.Now.AddDays(-7);
                datO_Dt.EditToValue = DateTime.Now.AddDays(+1);

                #endregion

                spnPubCount.EditValue = GlobalVar.PubCount;

                tabGroupGrid.SelectedTabPage = lcGroupIn;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void InitGrid()
        {
            base.InitGrid();


            #region 품목

            grid01.Init();
            grid01.AddColumn("TEAM_CLS_NM", "사업부", HorzAlignment.Center);
            grid01.AddColumn("ITEM_CD", "품명코드");
            grid01.AddColumn("ITEM_NM", "품명");
            grid01.AddColumn("ITEM_RV", "리비전");
            grid01.AddColumn("ITEM_SIZE", "규격");
            grid01.AddColumn("SUB_SIZE", "하위규격");
            grid01.AddColumn("DIM", "직경", false);
            grid01.AddColumn("ITEMM_CLS_NM", "제품구분");
            grid01.AddColumn("ITEM1_CLS_NM", "대분류");
            grid01.AddColumn("ITEM2_CLS_NM", "중분류");
            grid01.AddColumn("UP_ITEM_NM", "하위제품명");
            grid01.AddColumn("OBT_CUST_NO", "납품업체번호", HorzAlignment.Center);
            grid01.AddColumn("MODEL_NM", "모델");
            grid01.AddColumn("CUST_ITEM_CD", "업체제품코드", HorzAlignment.Center);
            grid01.AddColumn("PRIM_ITEM_CD", "고객제품코드", HorzAlignment.Center);
            grid01.AddColumn("DUZN_ITEM_CD", "더존제품코드", HorzAlignment.Center);
            grid01.AddColumn("WACD_NM", "창고");
            grid01.AddColumn("ITEM_PRI", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
            grid01.AddColumn("UNIT_CLS_NM", "단위");
            grid01.AddColumn("PACK_CLS_NM", "포장단위");
            grid01.AddColumn("PACK_CNT", "포장갯수", HorzAlignment.Far, FormatType.Numeric, "n0");
            grid01.AddColumn("SAFE_QTY", "안전재고", HorzAlignment.Far, FormatType.Numeric, "n0");
            grid01.AddColumn("REGN_CLS_NM", "지역구분", HorzAlignment.Center);
            grid01.AddColumn("POSI_CLS_NM", "위치구분", HorzAlignment.Center);
            grid01.AddColumn("PARTS_CNT", "부품갯수", HorzAlignment.Far, FormatType.Numeric, "n0");
            grid01.AddColumn("ITEM_CLS", "제품종류", HorzAlignment.Center);
            grid01.AddColumn("DRW_NO", "도면번호", HorzAlignment.Center);
            grid01.AddColumn("BOX_NM", "전용박스");
            grid01.AddColumn("BOXP_CNT", "전용박스당수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            grid01.AddColumn("LOCA_NO", "보관위치");
            grid01.AddColumn("PROJ_NO", "프로젝트코드");
            grid01.AddColumn("ROUTE_CD", "라우팅코드", false);
            grid01.AddColumn("ROUTE_NM", "라우팅명", HorzAlignment.Center);
            grid01.AddColumn("COLOR_YN_NM", "도장유무", HorzAlignment.Center);
            grid01.AddColumn("COLOR_NM", "도장코드", HorzAlignment.Center);
            grid01.AddColumn("USE_YN_NM", "사용여부", HorzAlignment.Center);

            grid01.SetWidth("ITEM_CD", 80);
            grid01.SetWidth("ITEM_NM", 150);

            grid01.Columns["TEAM_CLS_NM"].Fixed = FixedStyle.Left;
            grid01.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
            grid01.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
            grid01.Columns["ITEM_RV"].Fixed = FixedStyle.Left;

            grid01.BestFitColumns();

            #endregion

            #region 입고

            grid02.Init();
            grid02.AddColumn("LOT_NO", "로트번호");
            grid02.AddColumn("ITEM_CD", "품목코드");
            grid02.AddColumn("ITEM_NM", "품목명");
            grid02.AddColumn("LOT_STDT", "입고일자");
            grid02.AddColumn("VEND_NM", "발주업체");
            grid02.AddColumn("TOT_QTY", "입고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            grid02.AddColumn("LOT_QTY", "현재수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            grid02.AddColumn("UNIT_NM", "단위");
            grid02.BestFitColumns();

            #endregion

            #region 생산

            grid03.Init();

            grid03.AddColumn("LOT_NO", "로트번호");
            grid03.AddColumn("ITEM_CD", "품목코드");
            grid03.AddColumn("ITEM_NM", "품목명");
            grid03.AddColumn("LOT_STDT", "생산일자");
            grid03.AddColumn("TOT_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            grid03.AddColumn("LOT_QTY", "현재수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            grid03.AddColumn("UNIT_NM", "단위");
            grid03.BestFitColumns();

            #endregion

            #region 출고

            grid03.Init();

            grid04.AddColumn("PACK_NO", "출하번호");
            grid04.AddColumn("PACK_SQ", "순번");
            grid04.AddColumn("BARCODE", "출하번호순번",false);
            grid04.AddColumn("ITEM_CD", "품목코드");
            grid04.AddColumn("ITEM_NM", "품목명");
            grid04.AddColumn("ITEM1_CLS_NM", "대분류",false);
            grid04.AddColumn("ITEM2_CLS_NM", "중분류", false);
            grid04.AddColumn("BARCODE_ITEM_NM", "바코드품명",false);
            grid04.AddColumn("MODEL_CD", "원산지");
            grid04.AddColumn("LOT_STDT", "제조일자");
            grid04.AddColumn("PROJ_NO", "유통기한",false);
            grid04.AddColumn("VEND_NM", "납품거래처");
            grid04.AddColumn("PACK_QTY", "내용량", HorzAlignment.Far, FormatType.Numeric, "n2");
            grid04.AddColumn("UNIT_NM", "단위");
            grid04.AddColumn("CORP_NM", "회사명", false);
            grid04.AddColumn("ADDR_MAIN", "제조원", false);
            grid04.AddColumn("TELNO", "전화번호", false);
            grid04.AddColumn("FAXNO", "팩스번호", false);
            grid04.AddColumn("OBT_CUST_NO", "품목보고번호", false);
            grid04.AddColumn("ITEM_TEMP", "보관온도", false);
            grid04.AddColumn("PRIM_ITEM_CD", "보관방법", false);
            grid04.AddColumn("ITEM_SIZE", "규격");

            grid04.BestFitColumns();

            #endregion

            IsGridLoad = true;

        }


        protected override void DataInit()
        {
            base.DataInit();

        }

        /// <summary>
        /// 라벨발행 버튼 클릭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLabelPublish_Click(object sender, EventArgs e)
        {

            if (tabGroupGrid.SelectedTabPage == lcGroupItem)
            {
                PopupMessage = Application.OpenForms.OfType<MainForm>().FirstOrDefault()
                    .LabelPrint2("IT", grid01.GetValue(grid01.FocusedRowHandle, "ITEM_CD").GetNullToEmpty(), grid01.GetValue(grid01.FocusedRowHandle, "ITEM_RV").GetNullToEmpty(), spnPubCount.EditValue.GetIntNullToZero(), txtPordVendNo.EditValue.GetNullToEmpty());

            }
            else if (tabGroupGrid.SelectedTabPage == lcGroupIn)
            {
                DataParam param = new DataParam();
                param.Add("LOT_NO", grid02.GetValue(grid02.FocusedRowHandle, "LOT_NO").GetNullToEmpty());
                param.Add("ITEM_NM", grid02.GetValue(grid02.FocusedRowHandle, "ITEM_NM").GetNullToEmpty());
                param.Add("LOT_STDT", grid02.GetValue(grid02.FocusedRowHandle, "LOT_STDT").GetNullToEmpty());
                param.Add("VEND_NM", grid02.GetValue(grid02.FocusedRowHandle, "VEND_NM").GetNullToEmpty());
                param.Add("QTY", grid02.GetValue(grid02.FocusedRowHandle, "LOT_QTY").GetDecimalNullToZero());
                param.Add("UNIT_NM", grid02.GetValue(grid02.FocusedRowHandle, "UNIT_NM").GetNullToEmpty());

                PopupMessage = Application.OpenForms.OfType<MainForm>().FirstOrDefault()
                    .LabelPrint3("PN", param, spnPubCount.EditValue.GetIntNullToZero());
            }
            else if (tabGroupGrid.SelectedTabPage == lcGroupProd) 
            {
                DataParam param = new DataParam();
                param.Add("LOT_NO", grid03.GetValue(grid03.FocusedRowHandle, "LOT_NO").GetNullToEmpty());
                param.Add("ITEM_NM", grid03.GetValue(grid03.FocusedRowHandle, "ITEM_NM").GetNullToEmpty());
                param.Add("LOT_STDT", grid03.GetValue(grid03.FocusedRowHandle, "LOT_STDT").GetNullToEmpty());
                param.Add("QTY", grid03.GetValue(grid03.FocusedRowHandle, "LOT_QTY").GetDecimalNullToZero());
                param.Add("UNIT_NM", grid03.GetValue(grid03.FocusedRowHandle, "UNIT_NM").GetNullToEmpty());

                PopupMessage = Application.OpenForms.OfType<MainForm>().FirstOrDefault()
                    .LabelPrint3("PP", param, spnPubCount.EditValue.GetIntNullToZero());

            }
            else if (tabGroupGrid.SelectedTabPage == lcGroupOut)
            {
                //선택 발행수량
                int printCnt = spnPubCount.EditValue.GetIntNullToZero();
                //발행 1건 당 내용량
                decimal packQty = spnPackQty.EditValue.GetDecimalNullToZero();
                //원재료및함량
                string materialPer = txtMaterialPer.EditValue.GetNullToEmpty();
                //라벨의 총 수량
                decimal totQty = grid04.GetValue(grid04.FocusedRowHandle, "PACK_QTY").GetDecimalNullToZero();

                if(packQty == 0)
                {
                    ShowErrBox("내용량을 입력해주세요.");
                    return;
                }
                if(printCnt == 0)
                {
                    ShowErrBox("발행수량을 입력해주세요.");
                    return;
                }
                if (packQty * printCnt > totQty)
                {
                    ShowErrBox("발행하고자 하는 수량이 총 수량보다 많습니다.");
                    return;
                }

                DataParam param = new DataParam();
                param.Add("LOT_NO", grid04.GetValue(grid04.FocusedRowHandle, "BARCODE").GetNullToEmpty());
                param.Add("PACK_NO", grid04.GetValue(grid04.FocusedRowHandle, "PACK_NO").GetNullToEmpty());
                param.Add("PACK_SQ", grid04.GetValue(grid04.FocusedRowHandle, "PACK_SQ").GetNullToEmpty());
                param.Add("ITEM_CD", grid04.GetValue(grid04.FocusedRowHandle, "ITEM_CD").GetNullToEmpty());
                param.Add("ITEM_NM", grid04.GetValue(grid04.FocusedRowHandle, "ITEM_NM").GetNullToEmpty());
                param.Add("ITEM1_CLS_NM", grid04.GetValue(grid04.FocusedRowHandle, "ITEM1_CLS_NM").GetNullToEmpty());
                param.Add("ITEM2_CLS_NM", grid04.GetValue(grid04.FocusedRowHandle, "ITEM2_CLS_NM").GetNullToEmpty());
                param.Add("BARCODE_ITEM_NM", grid04.GetValue(grid04.FocusedRowHandle, "BARCODE_ITEM_NM").GetNullToEmpty());
                param.Add("LOT_STDT", grid04.GetValue(grid04.FocusedRowHandle, "LOT_STDT").GetNullToEmpty());
                param.Add("PACK_QTY", grid04.GetValue(grid04.FocusedRowHandle, "PACK_QTY").GetNullToEmpty());
                //param.Add("PROJ_NO", grid04.GetValue(grid04.FocusedRowHandle, "PROJ_NO").GetNullToEmpty());

                //제조일로부터 0일 -> 소비기한으로 변경(제조일자+유효일자)
                DateTime eddt = DateTime.ParseExact(grid04.GetValue(grid04.FocusedRowHandle, "LOT_STDT").GetNullToEmpty(),"yyyy-MM-dd", null);
                DateTime edday = eddt.AddDays(Convert.ToInt32(grid04.GetValue(grid04.FocusedRowHandle, "PROJ_NO").GetNullToEmpty())-1);
                param.Add("PROJ_NO", edday.ToString("yyyy-MM-dd"));

                param.Add("QTY", packQty);
                param.Add("UNIT_NM", grid04.GetValue(grid04.FocusedRowHandle, "UNIT_NM").GetNullToEmpty());
                param.Add("VEND_NM", grid04.GetValue(grid04.FocusedRowHandle, "VEND_NM").GetNullToEmpty());
                param.Add("MODEL_CD", grid04.GetValue(grid04.FocusedRowHandle, "MODEL_CD").GetNullToEmpty());
                param.Add("CORP_NM", grid04.GetValue(grid04.FocusedRowHandle, "CORP_NM").GetNullToEmpty());
                param.Add("ADDR_MAIN", grid04.GetValue(grid04.FocusedRowHandle, "ADDR_MAIN").GetNullToEmpty());
                param.Add("TELNO", grid04.GetValue(grid04.FocusedRowHandle, "TELNO").GetNullToEmpty());
                param.Add("FAXNO", grid04.GetValue(grid04.FocusedRowHandle, "FAXNO").GetNullToEmpty());
                param.Add("OBT_CUST_NO", grid04.GetValue(grid04.FocusedRowHandle, "OBT_CUST_NO").GetNullToEmpty());
                param.Add("ITEM_TEMP", grid04.GetValue(grid04.FocusedRowHandle, "ITEM_TEMP").GetNullToEmpty());
                param.Add("PRIM_ITEM_CD", grid04.GetValue(grid04.FocusedRowHandle, "PRIM_ITEM_CD").GetNullToEmpty());
                param.Add("ITEM_SIZE", grid04.GetValue(grid04.FocusedRowHandle, "ITEM_SIZE").GetNullToEmpty());
                param.Add("DUZN_ITEM_CD", grid04.GetValue(grid04.FocusedRowHandle, "DUZN_ITEM_CD").GetNullToEmpty());

                if (grid04.GetValue(grid04.FocusedRowHandle, "UNIT_NM").GetNullToEmpty() == "EA")
                {
                    if (grid04.GetValue(grid04.FocusedRowHandle, "PRIM_ITEM_CD").GetNullToEmpty() == "냉동")
                    {
                        param.Add("Day", "개월");
                    }
                    else
                    {
                        param.Add("Day", "일");
                    }
                    //품목의 대분류가 절임류일때 양식 변경
                    if (grid04.GetValue(grid04.FocusedRowHandle, "ITEM1_CLS_NM").GetNullToEmpty() == "절임류")
                    {
                        if (materialPer == string.Empty)
                        {
                            ShowErrBox("원재료 및 함량을 입력해주세요.");
                            return;
                        }

                        param.Add("MATERIAL_PER", materialPer);

                        PopupMessage = Application.OpenForms.OfType<MainForm>().FirstOrDefault()
                            .LabelPrint3("PO2_EA", param, printCnt);
                    }
                    else if (grid04.GetValue(grid04.FocusedRowHandle, "ITEM1_CLS_NM").GetNullToEmpty() == "과채가공품")
                    {
                        PopupMessage = Application.OpenForms.OfType<MainForm>().FirstOrDefault()
                            .LabelPrint3("POF_EA", param, printCnt);
                    }
                    else
                    {
                        PopupMessage = Application.OpenForms.OfType<MainForm>().FirstOrDefault()
                            .LabelPrint3("PO_EA", param, printCnt);
                    }
                }
                else
                {
                    if (grid04.GetValue(grid04.FocusedRowHandle, "PRIM_ITEM_CD").GetNullToEmpty() == "냉동")
                    {
                        param.Add("Day", "개월");
                    }
                    else
                    {
                        param.Add("Day", "일");
                    }
                    //품목의 대분류가 절임류일때 양식 변경
                    if (grid04.GetValue(grid04.FocusedRowHandle, "ITEM1_CLS_NM").GetNullToEmpty() == "절임류")
                    {
                        if (materialPer == string.Empty)
                        {
                            ShowErrBox("원재료 및 함량을 입력해주세요.");
                            return;
                        }

                        param.Add("MATERIAL_PER", materialPer);

                        PopupMessage = Application.OpenForms.OfType<MainForm>().FirstOrDefault()
                            .LabelPrint3("PO2", param, printCnt);
                    }
                    else if (grid04.GetValue(grid04.FocusedRowHandle, "ITEM1_CLS_NM").GetNullToEmpty() == "과채가공품")
                    {
                        //if (materialPer == string.Empty)
                        //{
                        //    ShowErrBox("원재료 및 함량을 입력해주세요.");
                        //    return;
                        //}

                        //param.Add("MATERIAL_PER", materialPer);

                        PopupMessage = Application.OpenForms.OfType<MainForm>().FirstOrDefault()
                            .LabelPrint3("POF", param, printCnt);
                    }
                    else
                    {
                        PopupMessage = Application.OpenForms.OfType<MainForm>().FirstOrDefault()
                            .LabelPrint3("PO", param, printCnt);
                    }
                }
                
            }
        }

        private void CalculatePackQty(decimal spnPackQty)
        {
           var totalQty = grid04.GetValue(grid04.FocusedRowHandle, "PACK_QTY").GetDecimalNullToZero();
            
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (this.Modal)
            {
                this.DialogResult = DialogResult.Cancel;
            }
            else
            {
                this.Close();
            }
        }

        /// <summary>
        /// 품목 검색
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnItemSearch_Click(object sender, EventArgs e)
        {
            ItemSearch();
        }

        private void ItemSearch()
        {
            if (string.IsNullOrEmpty(txtFindText01.EditValue.GetNullToEmpty()))
            {
                PopupMessage = $"검색어를 입력하여 주십시오.";
                return;
            }
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PD110110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchItem)
                .DataTableColumnInputData("R_CRUD", "R10")
                .DataTableColumnInputData("V_PAGE_NO", 1)
                .DataTableColumnInputData("V_PAGE_SIZE", 10000000)
                .DataTableColumnInputData("V_FIND_TEXT", txtFindText01.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_ITEMM_CLS", lupItemmCls01.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_TEAM_CLS", lupTeamCls01.EditValue.GetNullToEmpty())
            ));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                grid01.DataSource = rtn.data.GetData(0);
                grid01.BestFitColumns();
            }
        }

        /// <summary>
        /// 입고Lot 검색
        /// </summary>
        /// 
        private void btnInSearch_Click(object sender, EventArgs e)
        {
            InSearch();
        }

        private void InSearch()
        {
            List<SendDataV2> list = new List<SendDataV2>();

            //list.Add(new SendDataV2("USP_PD210250L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearchIn)
            //    .DataTableColumnInputData("R_CRUD", "R10")
            //    .DataTableColumnInputData("V_DIRE_CLS", "10")
            //    .DataTableColumnInputData("V_FIND_TEXT", txtFindText01.EditValue.GetNullToEmpty())
            //    .DataTableColumnInputData("V_COM_YN", "")
            //));

            list.Add(new SendDataV2("USP_POP_LABEL_PRINT", FuncEx.lcGroupToDataTable(lcGroupSearchIn)
                .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                .DataTableColumnInputData("R_CRUD", "R10")
                .DataTableColumnInputData("V_ITEM_CD", txtItem_Cd.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_PORD_VEND_NO", txtPordVendNo.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_LOT_NO", txtLot_No.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_I_DT_ST", datI_DT.DateFrEdit.Text.GetNullToEmpty())
                .DataTableColumnInputData("V_I_DT_ED", datI_DT.DateToEdit.Text.GetNullToEmpty())
            ));


            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                DataTable dt = rtn.data.GetData(0);
                grid02.DataSource = dt;
                grid02.BestFitColumns();
            }
        }

        /// <summary>
        /// 생산Lot 검색
        /// </summary>

        private void btnPSearch_Click_Click(object sender, EventArgs e)
        {
            ProdSearch();
        }

        private void ProdSearch()
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_POP_LABEL_PRINT", FuncEx.lcGroupToDataTable(lcGroupProd)
                .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                .DataTableColumnInputData("R_CRUD", "R20")
                .DataTableColumnInputData("V_ITEM_CD", txtItem_Cd2.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_LOT_NO", txtLot_No2.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_P_DT_ST", datP_Dt.DateFrEdit.Text.GetNullToEmpty())
                .DataTableColumnInputData("V_P_DT_ED", datP_Dt.DateToEdit.Text.GetNullToEmpty())
            ));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                grid03.DataSource = rtn.data.GetData(0);
                grid03.BestFitColumns();
            }
        }

        /// <summary>
        /// 출고Lot 검색
        /// </summary>
 
        private void btnOSearch_Click_Click(object sender, EventArgs e)
        {
            OutSearch();
        }

        private void OutSearch()
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_POP_LABEL_PRINT", FuncEx.lcGroupToDataTable(lcGroupOut)
                .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                .DataTableColumnInputData("R_CRUD", "R30")
                .DataTableColumnInputData("V_ITEM_CD", txtItem_Cd3.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_VEND_NO", txtPordVendNo2.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_PACK_NO", txtPack_No.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_O_DT_ST", datO_Dt.DateFrEdit.Text.GetNullToEmpty())
                .DataTableColumnInputData("V_O_DT_ED", datO_Dt.DateToEdit.Text.GetNullToEmpty())
            ));

            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                grid04.DataSource = rtn.data.GetData(0);
                grid04.BestFitColumns();
            }
        }


        public void Port1Rcv(string data)
        {
            Scan(data);
        }

        public void Port2Rcv(string data)
        {
            Scan(data);
        }


        private void Scan(string data)
        {
            string reScanData = string.Empty;
            reScanData = data;
            try
            {
                try
                {
                    BarcodeInfo info = new BarcodeInfo(data);
                    string sData = data.ToString();
                    
                    if (info.PreFix == "IT")
                    {
                        reScanData = info.AIOB_NO;
                        tabGroupGrid.SelectedTabPage = lcGroupItem;
                    }
                    else if (info.PreFix == "PN")
                    {
                        reScanData = info.AIOB_NO;
                        tabGroupGrid.SelectedTabPage = lcGroupIn;
                        
                    }
                    else if (sData.Substring(0, 3).ToString() == "LOT")
                    {
                        if(sData.Substring(3,2).ToString() == "RM")
                        {
                            reScanData = info.LOT_NO;
                            tabGroupGrid.SelectedTabPage = lcGroupIn;
                        }
                        else if(sData.Substring(3, 2).ToString() == "PD")
                        {
                            reScanData = info.LOT_NO;
                            tabGroupGrid.SelectedTabPage = lcGroupProd;
                        }
                    }
                    else if (info.PreFix == "PP")
                    {
                        reScanData = info.AIOB_NO;
                        tabGroupGrid.SelectedTabPage = lcGroupProd;
                    }
                    else if (info.PreFix == "PO")
                    {
                        reScanData = info.AIOB_NO;
                        tabGroupGrid.SelectedTabPage = lcGroupOut;
                    }
                }
                catch{}

                
                if (tabGroupGrid.SelectedTabPage == lcGroupItem)
                {
                    txtFindText01.EditValue = reScanData;
                    Thread.Sleep(1000);
                    ItemSearch();
                }
                else if (tabGroupGrid.SelectedTabPage == lcGroupIn)
                {
                    txtLot_No.EditValue = reScanData;
                    Thread.Sleep(1000);
                    InSearch();
                }
                else if (tabGroupGrid.SelectedTabPage == lcGroupProd)
                {
                    txtLot_No2.EditValue = reScanData;
                    Thread.Sleep(1000);
                    ProdSearch();
                }
                else if (tabGroupGrid.SelectedTabPage == lcGroupOut)
                {
                    txtPack_No.EditValue = reScanData;
                    Thread.Sleep(1000);
                    OutSearch();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        public void barcodeinit(string label)
        {
            ShowWait();

            DataTable dt = new DataTable();
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPara2 = new DataTable().RowAdd()
                  .DataTableColumnInputData("R_CRUD", "R10")
                  .DataTableColumnInputData("V_CLS1", "PRINT")
                  .DataTableColumnInputData("V_CLS2", label)
                  ;


                dynamic sendValue = new ExpandoObject();

                sendValue.Tool_ETCINFO = dtPara2;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    dt = res.GetData(0);

                    if (dt.Rows.Count > 0)
                    {
                        GlobalVar.LabelCommand = res.GetData(0).Rows[0]["VAR1"].ToString();
                    }
                }
                else
                {
                    Message = LogMessage(FuncEx.LogType.ERROR, res.Message);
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
                CloseWait();
            }
        }

        private void tabGroupGrid_Click(object sender, EventArgs e)
        {
            if(tabGroupGrid.SelectedTabPage == lcGroupItem)
            {
                barcodeinit("LABEL");
            }
            else if(tabGroupGrid.SelectedTabPage == lcGroupIn)
            {
                barcodeinit("LABELI");
            }
            else if (tabGroupGrid.SelectedTabPage == lcGroupProd)
            {
                barcodeinit("LABELP");
            }
            else if (tabGroupGrid.SelectedTabPage == lcGroupOut)
            {
                barcodeinit("LABELO");
            }
        }

        private void tabGroupGrid_SelectedPageChanged(object sender, LayoutTabPageChangedEventArgs e)
        {
            if (tabGroupGrid.SelectedTabPage == lcGroupOut)
            {
                //출하일때만 포장 수량 필드 보여지게
                lcItemPackQty.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
            else
            {
                lcItemPackQty.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
        }
    }
}
