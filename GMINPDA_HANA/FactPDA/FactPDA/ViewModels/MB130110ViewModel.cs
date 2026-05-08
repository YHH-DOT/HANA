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
    /// 입고등록
    /// </summary>
    public class MB130110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB130110> Items { get; set; }

        // 선택값 중요 (MB130100에서 선택한 값)
        public MB130100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB130110 _SelectedItem = new MB130110();
        public MB130110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB130110ViewModel()
        {
            Title = "입고등록";
            Items = new ObservableCollection<MB130110>();
            SelectedItem = new MB130110();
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
                list.Add(new SendDataV2("USP_MB130110L10_A10", new DataTable().RowAdd()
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

