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
    /// 발주조회
    /// </summary>
    public class MB090100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB090100> Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 선택값 저장
        MB090100 _SelectedItem = new MB090100();
        public MB090100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 생성자
        public MB090100ViewModel()
        {
            Title = "사급입고처리";

            // 데이터 조회
            Items = new ObservableCollection<MB090100>();
            SelectedItem = new MB090100();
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
                list.Add(new SendDataV2("USP_MB090100L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_EIOB_DT", SelectedItem.EIOB_DT)
                        .DataTableColumnInputData("V_ITEM_CD", SelectedItem.ITEM_CD)
                        .DataTableColumnInputData("V_EIOB_VEND_NO", SelectedItem.EIOB_VEND_NO)
                        .DataTableColumnInputData("V_QTY", SelectedItem.QTY)
                        .DataTableColumnInputData("V_REMK", SelectedItem.REMK)
                    ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    SelectedItem.EIOB_NO_SQ = table.Rows[0]["RTN_KEY"].ToString() + "-" + table.Rows[0]["RTN_SQ"].ToString();
                    IsDBOK = true;
                }
                else
                {
                    SelectedItem.EIOB_NO_SQ = "";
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
