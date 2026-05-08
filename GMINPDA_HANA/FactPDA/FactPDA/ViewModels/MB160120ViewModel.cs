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
    /// 공정검사등록
    /// </summary>
    public class MB160120ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB160120> Items { get; set; }

        // 선택값 중요 (MB160100에서 선택한 값)
        public MB160100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB160120 _SelectedItem = new MB160120();
        public MB160120 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB160120ViewModel()
        {
            Title = "점검표등록";
            Items = new ObservableCollection<MB160120>();
            SelectedItem = new MB160120();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());    // 조회
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());    // 저장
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
                list.Add(new SendDataV2("USP_MB160120L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_CHEK_CLS", SelectedItemMaster.CHEK_CLS)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB160120>(table);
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

        // 자료저장
        public void ExecuteSaveItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                List<SendDataV2> mlist = new List<SendDataV2>();

                mlist.Add(new SendDataV2("USP_MB160120L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_CHEK_CLS",SelectedItemMaster.CHEK_CLS)
                        .DataTableColumnInputData("V_CHEK_DT", SelectedItemMaster.CHEK_DT)
                        .DataTableColumnInputData("V_CHEK_EMP_NO", GlobalVar.EmpNo)
                        .DataTableColumnInputData("V_APP_YN","N")
                        .DataTableColumnInputData("V_CSEE_DT",SelectedItem.CSEE_DT)
                        .DataTableColumnInputData("V_CHEK_ITEM_CD_ALL", SelectedItem.CHEK_ITEM_CD_ALL)
                    ));

                ReturnData rtn = DataCommon.ProcCall(mlist);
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

