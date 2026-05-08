using FactPOP.Models;
using FactPOP.Win.Utils;
using FactPDA.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;
using Xamarin.Forms;
using static FactPDA.CodeHelp;

namespace FactPDA.ViewModels
{
    /// <summary>
    /// 입고등록
    /// </summary>
    public class MB050110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB050110> Items { get; set; }

        // 운송방법
        public ObservableCollection<CODEHELP_CODE> CODEHELP_TRANS_CD_Items { get; set; }

        // 입고창고
        public ObservableCollection<CODEHELP_CODE> CODEHELP_WACD_Items { get; set; }

        // 표시사항
        public ObservableCollection<CODEHELP_CODE> CODEHELP_WACD_Items2 { get; set; }

        // 선택값 중요 (MB050100에서 선택한 값)
        public MB050100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB050110 _SelectedItem = new MB050110();
        public MB050110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        //멤버변수
        public string msg;

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }


        CODEHELP_CODE _Selected_TRANS_CD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_TRANS_CD
        {
            get { return _Selected_TRANS_CD; }
            set { SetProperty(ref _Selected_TRANS_CD, value); }
        }

        CODEHELP_CODE _Selected_WACD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_WACD
        {
            get { return _Selected_WACD; }
            set { SetProperty(ref _Selected_WACD, value); }
        }

        CODEHELP_CODE _Selected_WACD2 = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_WACD2
        {
            get { return _Selected_WACD2; }
            set { SetProperty(ref _Selected_WACD2, value); }
        }

        // 생성자
        public MB050110ViewModel()
        {
            Title = "입고등록";

            // 코드헬프 처리
            //1. 입고창고
            CODEHELP_WACD_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtWACD = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
            CODEHELP_WACD_Items.SetDataTableModel<CODEHELP_CODE>(dtWACD);

            //2. 표시사항 
            CODEHELP_WACD_Items2 = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtWACD2 = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD2060", GlobalVar.CorpCd);
            CODEHELP_WACD_Items2.SetDataTableModel<CODEHELP_CODE>(dtWACD2);

            //3. 운송방법
            CODEHELP_TRANS_CD_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtTRANS_CD = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD5120", GlobalVar.CorpCd);
            CODEHELP_TRANS_CD_Items.SetDataTableModel<CODEHELP_CODE>(dtTRANS_CD);

            Items = new ObservableCollection<MB050110>();
            SelectedItem = new MB050110();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());    // 조회
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());    // 저장
        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
        }

        // 자료저장
        public void ExecuteSaveItemsCommand()
        {
            if (IsBusy)
                return;

            msg = null;

            IsBusy = true;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("USP_MB050110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_PORD_NO", SelectedItem.PORD_NO)
                        .DataTableColumnInputData("V_PORD_SQ", SelectedItem.PORD_SQ)
                        .DataTableColumnInputData("V_EIOB_DT", SelectedItem.EIOB_DT)
                        .DataTableColumnInputData("V_ITEM_CD", SelectedItem.ITEM_CD)
                       //.DataTableColumnInputData("V_ITEM_RV", SelectedItem.ITEM_CD)
                        .DataTableColumnInputData("V_VEND_NO", SelectedItem.VEND_NO)
                        .DataTableColumnInputData("V_INP_QTY", SelectedItem.INP_QTY)
                         .DataTableColumnInputData("V_WACD", SelectedItem.WACD)
                         .DataTableColumnInputData("V_WACD2", SelectedItem.WACD2)
                        .DataTableColumnInputData("V_TEMPERATURE", SelectedItem.TEMPERATURE)
                        .DataTableColumnInputData("V_TRANS_CD", SelectedItem.TRANS_CD)
                        .DataTableColumnInputData("V_REMK", SelectedItem.REMK)
                    ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    IsDBOK = true;
                }
                else
                {
                    IsDBOK = false;
                    ErrMESSAGE = rtn.errorMessage;

                    msg = ErrMESSAGE;
                }
            }
            catch (Exception ex)
            {
                ErrMESSAGE = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

    }
}

