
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
    /// 구매입고등록(나)
    /// </summary>
    public class MB120110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB120110> Items { get; set; }

        // 메인선택값 중요 (MB120100에서 선택한 값)
        public MB120100 SelectedItemMaster { get; set; }

        // 자신선택값 저장
        MB120110 _SelectedItem = new MB120110();
        public MB120110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB120110ViewModel()
        {
            Title = "구매입고등록(나)";
            Items = new ObservableCollection<MB120110>();
            SelectedItem = new MB120110();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());    // 조회
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());    // 저장
        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
            //if (IsBusy)
            //    return;

            //IsBusy = true;
            //try
            //{
            //    Items.Clear();
            //    List<SendDataV2> list = new List<SendDataV2>();

            //    // 조회
            //    list.Add(new SendDataV2("USP_MB120110L10_A10", new DataTable().RowAdd()
            //    .DataTableColumnInputData("R_CRUD", "R10")
            //));

            //    ReturnData rtn = DataCommon.ProcCall(list);
            //    if (rtn.success)
            //    {
            //        DataTable table = rtn.data.GetData(0);
            //        Items.SetDataTableModel<MB120110>(table);
            //        CntDBCOUNT = table.Rows.Count;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ErrMESSAGE = ex.Message;
            //}
            //finally
            //{
            //    IsBusy = false;
            //}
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
                list.Add(new SendDataV2("USP_MB120110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_ITEM_CD", SelectedItem.ITEM_CD)
                        .DataTableColumnInputData("V_PORD_NO", SelectedItem.PORD_NO)
                        .DataTableColumnInputData("V_PORD_SQ", SelectedItem.PORD_SQ)
                        .DataTableColumnInputData("V_EIOB_DT", SelectedItem.EIOB_DT)
                        .DataTableColumnInputData("V_VEND_NO", SelectedItem.VEND_NO)
                        .DataTableColumnInputData("V_QTY", SelectedItem.QTY)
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

