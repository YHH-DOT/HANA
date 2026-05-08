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
    /// 불량실적등록
    /// </summary>
    public class MB010130ViewModel : BaseViewModel
    {
        public string msg;

        // 리스트 데이터 선언
        public ObservableCollection<MB010130> Items { get; set; }

        // 선택값 중요 (MB010100에서 선택한 값)
        public MB010100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB010130 _SelectedItem = new MB010130();
        public MB010130 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB010130ViewModel()
        {
            Title = "불량실적등록";
            Items = new ObservableCollection<MB010130>();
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
                list.Add(new SendDataV2("USP_MB010130L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB010130>(table);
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
            msg = null;

            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("USP_MB010130L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_PDIR_NO", SelectedItem.PDIR_NO)
                        .DataTableColumnInputData("V_PDIR_SQ", SelectedItem.PDIR_SQ)
                        .DataTableColumnInputData("V_PROC_CD", SelectedItem.PROC_CD)
                        .DataTableColumnInputData("V_WORK_EMP_NO_ALL", SelectedItem.WORK_EMP_NO_ALL)
                        .DataTableColumnInputData("V_WORK_DT", SelectedItem.WORK_DT)
                        .DataTableColumnInputData("V_SHIF_CLS", SelectedItem.SHIF_CLS)
                        .DataTableColumnInputData("V_BAD_QTY_STR_ALL", SelectedItem.BAD_QTY_STR_ALL)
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
                    msg = ErrMESSAGE;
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

