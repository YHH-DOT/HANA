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
    public partial class WeightForm : BasePOPForm
    {
        public string PopupMessage
        {
            set
            {
                lblLog.Text = value;
            }
        }

        public WeightForm()
        {
            InitializeComponent();
        }



        protected override void InitControls()
        {
            try
            {
                #region 생산
                //제품검색
                txtItem_Cd.SetInit(CodeHelpTypeEnum.GetPd1000mv4, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItem_Cd.CodeName });

                //거래처검색
                //txtPordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, new List<object> { GlobalVar.CorpCd, txtPordVendNo.CodeName });
                
                //생산일자 검색
                datI_DT.EditFrValue = DateTime.Now.AddDays(-7);
                datI_DT.EditToValue = DateTime.Now;

                #endregion
                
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
            
            #region 생산

            grid02.Init();
            grid02.AddColumn("PDIR_NO", "생산지시번호");
            grid02.AddColumn("PDIR_SQ", "지시순번");
            grid02.AddColumn("PDIR_DT", "지시일자");
            grid02.AddColumn("ITEM_CD", "품목코드");
            grid02.AddColumn("ITEM_NM", "품목명");
            grid02.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            grid02.AddColumn("WEIGHT_GUBUN","저울종류");
            grid02.AddColumn("PDIR_WEIGHT", "무게", HorzAlignment.Far, FormatType.Numeric, "n2");
            grid02.AddColumn("WEIGHT_AUTO", "자동입력");
            grid02.BestFitColumns();

            #endregion

            IsGridLoad = true;

        }


        protected override void DataInit()
        {
            base.DataInit();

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
        /// 생산 저울 무게 검색
        /// </summary>
        /// 
        private void btnInSearch_Click(object sender, EventArgs e)
        {
            InSearch();
        }

        private void InSearch()
        {
            List<SendDataV2> list = new List<SendDataV2>();

            //무게 조회 프로시저 생성 후 수정해야됨
            list.Add(new SendDataV2("USP_POP_WEIGHT", FuncEx.lcGroupToDataTable(lcGroupSearchIn)
                .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                .DataTableColumnInputData("R_CRUD", "R10")
                .DataTableColumnInputData("V_ITEM_CD", txtItem_Cd.EditValue.GetNullToEmpty())
                .DataTableColumnInputData("V_PDIR_DT_ST", datI_DT.DateFrEdit.Text.GetNullToEmpty())
                .DataTableColumnInputData("V_PDIR_DT_ED", datI_DT.DateToEdit.Text.GetNullToEmpty())
            ));


            ReturnData rtn = ProcCall(list);

            if (rtn.success)
            {
                DataTable dt = rtn.data.GetData(0);
                grid02.DataSource = dt;
                grid02.BestFitColumns();
            }
        }
        
    }
}
