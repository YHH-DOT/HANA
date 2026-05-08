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
    // 수입검사현황 
    /// </summary>
    public class MB200100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB200100> Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 선택값 저장
        MB200100 _SelectedItem = new MB200100();
        public MB200100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }


        // 생성자
        public MB200100ViewModel()
        {
            Title = "수입검사현황";

            // 데이터 조회
            Items = new ObservableCollection<MB200100>();
            SelectedItem = new MB200100();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());
        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            //조회를 하면 선택값 초기화
            SelectedItem.IsSelected = false;
            try
            {
                Items.Clear();
                List<SendDataV2> list = new List<SendDataV2>();

                // 조회
                list.Add(new SendDataV2("USP_MB200100L10_R10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PORD_STDT", SelectedItem.PORD_STDT.GetNullToEmpty())
                    .DataTableColumnInputData("V_PORD_ENDT", SelectedItem.PORD_ENDT.GetNullToEmpty())

                //.DataTableColumnInputData("V_NOTI_STDT", SelectedItem.NOTI_STDT.GetNullToEmpty())
                //.DataTableColumnInputData("V_NOTI_ENDT", SelectedItem.NOTI_ENDT.GetNullToEmpty())
                //.DataTableColumnInputData("V_NOTI_TITLE", SelectedItem.NOTI_TITLE.GetNullToEmpty())
                //.DataTableColumnInputData("V_NOTI_SQ", SelectedItem.NOTI_SQ.GetNullToEmpty())

                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB200100>(table);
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
