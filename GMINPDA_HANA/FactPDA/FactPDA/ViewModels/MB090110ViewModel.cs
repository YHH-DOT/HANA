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
    /// 품목검색
    /// </summary>
    public class MB090110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB090110> Items { get; set; }

        // 선택값 중요 (MB090100에서 선택한 값)
        public MB090100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB090110 _SelectedItem = new MB090110();
        public MB090110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB090110ViewModel()
        {
            Title = "품목코드선택";
            Items = new ObservableCollection<MB090110>();
            SelectedItem = new MB090110();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());    // 조회
        }

        // 데이터 조회
        protected void ExecuteLoadItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                Items.Clear();
                List<SendDataV2> list = new List<SendDataV2>();

                // 조회
                list.Add(new SendDataV2("USP_MB090110L10_R10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_ITEMM_CLS", SelectedItem.ITEMM_CLS)
                    .DataTableColumnInputData("V_FIND_TEXT", SelectedItem.FIND_TEXT)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB090110>(table);
                    CntDBCOUNT = table.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

    }
}

