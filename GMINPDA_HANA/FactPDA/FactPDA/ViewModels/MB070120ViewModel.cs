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
    /// 실사재고등록
    /// </summary>
    public class MB070120ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB070120> Items { get; set; }

        // 선택값 중요 (MB070100에서 선택한 값)
        public MB070100 SelectedItemMaster { get; set; }

        // 선택값 저장
        MB070120 _SelectedItem = new MB070120();
        public MB070120 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB070120ViewModel()
        {
            Title = "재고실사등록";
            Items = new ObservableCollection<MB070120>();
            SelectedItem = new MB070120();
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
                Items.Clear();
                List<SendDataV2> list = new List<SendDataV2>();

                // 조회
                list.Add(new SendDataV2("USP_MB070120L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_CHEK_DT", SelectedItem.CHEK_DT)
                        .DataTableColumnInputData("V_ITEM_CD", SelectedItemMaster.ITEM_CD)
                        .DataTableColumnInputData("V_ITEM_RV", SelectedItemMaster.ITEM_RV)
                        .DataTableColumnInputData("V_WACD", SelectedItemMaster.WACD)
                        .DataTableColumnInputData("V_INVN_YM", SelectedItemMaster.INVN_YM)
                        .DataTableColumnInputData("V_JQTY", SelectedItemMaster.JQTY)
                        .DataTableColumnInputData("V_CQTY", SelectedItem.JQTY)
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
