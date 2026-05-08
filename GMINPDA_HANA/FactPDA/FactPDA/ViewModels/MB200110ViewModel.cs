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
    /// 수입검사현황 상세조회
    /// </summary>
    public class MB200110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB200110> Items { get; set; }

        // 선택값 중요 (MB200100에서 선택한 값)
        public MB200100 SelectedItemMaster { get; set; }

        // 선택값 저장
        MB200110 _SelectedItem = new MB200110();


        public MB200110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 생성자
        public MB200110ViewModel()
        {
            Title = "수입검사현황 상세조회";
            Items = new ObservableCollection<MB200110>();
            SelectedItem = new MB200110();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());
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
                list.Add(new SendDataV2("USP_MB200110L10_R10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PORD_NO", SelectedItemMaster.PORD_NO)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB200110>(table);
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

    }
}
