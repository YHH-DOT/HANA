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
    /// 공정검사등록
    /// </summary>
    public class MB030110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB030110> Items { get; set; }

        // 사원코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_SISP_EMP_NO_Items { get; set; }


        // 선택값 중요 (MB030100에서 선택한 값)
        public MB030100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB030110 _SelectedItem = new MB030110();
        public MB030110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _Selected_SISP_EMP_NO = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_SISP_EMP_NO
        {
            get { return _Selected_SISP_EMP_NO; }
            set { SetProperty(ref _Selected_SISP_EMP_NO, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB030110ViewModel()
        {
            Title = "순차검사등록";

            // 코드핼프처리
            CODEHELP_SISP_EMP_NO_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtEMP_NO = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1400m, GlobalVar.CorpCd, "");
            CODEHELP_SISP_EMP_NO_Items.SetDataTableModel<CODEHELP_CODE>(dtEMP_NO);


            Items = new ObservableCollection<MB030110>();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());    // 조회
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());    // 저장

        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                Items.Clear();
                List<SendDataV2> list = new List<SendDataV2>();

                // 조회
                list.Add(new SendDataV2("USP_MB030110L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB030110>(table);
                    CntDBCOUNT = table.Rows.Count;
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

        // 자료저장
        public void ExecuteSaveItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("USP_MB030110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_PDIR_NO", SelectedItem.PDIR_NO)
                        .DataTableColumnInputData("V_PDIR_SQ", SelectedItem.PDIR_SQ)
                        .DataTableColumnInputData("V_WORK_DT", SelectedItem.WORK_DT)
                        .DataTableColumnInputData("V_DATA_ALL", SelectedItem.DATA_ALL)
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

