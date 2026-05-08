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

namespace FactPDA.ViewModels
{
    /// <summary>
    /// 방충방서점검표등록
    /// </summary>
    public class MB180110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB180110> Items { get; set; }

        // 선택값 중요 (MB160100에서 선택한 값)
        public MB180100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB180110 _SelectedItem = new MB180110();
        public MB180110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB180110ViewModel()
        {
            Title = "방충방서점검등록";
            Items = new ObservableCollection<MB180110>();
            SelectedItem = new MB180110();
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



            IsBusy = true;
            try
            {
                List<SendDataV2> mlist = new List<SendDataV2>();

                mlist.Add(new SendDataV2("USP_MB180110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_CHEK_DT", SelectedItem.CHEK_DT)
                        .DataTableColumnInputData("V_EQUI_CD", SelectedItem.EQUI_CD)
                        .DataTableColumnInputData("V_PROC_SEQ", SelectedItem.PROC_SEQ)
                         .DataTableColumnInputData("V_CHEK_EMP_NO", GlobalVar.EmpNo)
                        .DataTableColumnInputData("V_BUG1", SelectedItem.BUG1)
                        .DataTableColumnInputData("V_BUG2", SelectedItem.BUG2)
                        .DataTableColumnInputData("V_BUG3", SelectedItem.BUG3)
                        .DataTableColumnInputData("V_BUG4", SelectedItem.BUG4)
                        .DataTableColumnInputData("V_BUG5", SelectedItem.BUG5)
                        .DataTableColumnInputData("V_BUG6", SelectedItem.BUG6)
                        .DataTableColumnInputData("V_BUG7", SelectedItem.BUG7)
                        .DataTableColumnInputData("V_BUG8", SelectedItem.BUG8)
                        .DataTableColumnInputData("V_BUG9", SelectedItem.BUG9)
                        .DataTableColumnInputData("V_BUG10", SelectedItem.BUG10)
                        .DataTableColumnInputData("V_BUG11", SelectedItem.BUG11)
                        .DataTableColumnInputData("V_BUG12", SelectedItem.BUG12)
                        .DataTableColumnInputData("V_BUG13", SelectedItem.BUG13)
                        .DataTableColumnInputData("V_BUG14", SelectedItem.BUG14)
                        .DataTableColumnInputData("V_BUG15", SelectedItem.BUG15)
                        .DataTableColumnInputData("V_TRAP1", SelectedItem.TRAP1)
                        .DataTableColumnInputData("V_TRAP2", SelectedItem.TRAP2)
                        .DataTableColumnInputData("V_TRAP3", SelectedItem.TRAP3)
                        .DataTableColumnInputData("V_TRAP4", SelectedItem.TRAP4)
                        .DataTableColumnInputData("V_LIGHT", SelectedItem.LIGHT)
                    ));

                ReturnData rtn = DataCommon.ProcCall(mlist);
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

