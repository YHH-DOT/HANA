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
    /// 작업지시서조회
    /// </summary>
    public class MB030100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB030100> Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 선택값 저장
        MB030100 _SelectedItem = new MB030100();
        public MB030100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _Selected_PROC_CD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_PROC_CD
        {
            get { return _Selected_PROC_CD; }
            set { SetProperty(ref _Selected_PROC_CD, value); }
        }

        // 생성자
        public MB030100ViewModel()
        {
            Title = "작업지시서조회";

            // 데이터 조회
            Items = new ObservableCollection<MB030100>();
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
                list.Add(new SendDataV2("USP_MB030100L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PDIR_STDT", SelectedItem.PDIR_STDT)
                    .DataTableColumnInputData("V_PDIR_ENDT", SelectedItem.PDIR_ENDT)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB030100>(table);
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
