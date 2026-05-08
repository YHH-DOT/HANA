// FactPDA.ViewModels 폴더
// MB130100ViewModel.cs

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
    /// 구매입고(재)
    /// </summary>
    public class MB130100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB130100> Items { get; set; }

        // 라인구분
        public ObservableCollection<CODEHELP_CODE> CODEHELP_LINE_CLS_Items { get; set; }
        // 공정코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_PROC_CD_Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 선택값 저장
        MB130100 _SelectedItem = new MB130100();
        public MB130100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        

        // 생성자
        public MB130100ViewModel()
        {
            Title = "구매입고(재)";
            

            // 데이터 조회
            Items = new ObservableCollection<MB130100>();
            SelectedItem = new MB130100();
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
                list.Add(new SendDataV2("USP_MB130100L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_LINE_CLS", "")
                    .DataTableColumnInputData("V_PROC_CD", "")
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB130100>(table);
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