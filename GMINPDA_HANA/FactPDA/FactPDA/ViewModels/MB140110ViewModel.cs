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
    /// 구매입고등록_4
    /// </summary>
    public class MB140110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB140110> Items { get; set; }

        // 메인선택값 중요 (MB140100에서 선택한 값)
        public MB140100 SelectedItemMaster { get; set; }

        // 자신선택값 저장
        MB140110 _SelectedItem = new MB140110();
        public MB140110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB140110ViewModel()
        {
            Title = "구매입고등록_4";
            Items = new ObservableCollection<MB140110>();
            SelectedItem = new MB140110();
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
                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("USP_MB140110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_PORD_NO", SelectedItem.PORD_NO)
                        .DataTableColumnInputData("V_PORD_SQ", SelectedItem.PORD_SQ)
                        .DataTableColumnInputData("V_EIOB_DT", SelectedItem.EIOB_DT)
                        .DataTableColumnInputData("V_ITEM_CD", SelectedItem.ITEM_CD)
                        .DataTableColumnInputData("V_VEND_NO", SelectedItem.VEND_NO)
                        .DataTableColumnInputData("V_QTY", SelectedItem.INP_QTY)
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