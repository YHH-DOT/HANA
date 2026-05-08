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
    /// 생산실적등록
    /// </summary>
    public class MB010120ViewModel : BaseViewModel
    {
        public string msg; 
        // 리스트 데이터 선언
        public ObservableCollection<MB010120> Items { get; set; }

        // 선택값 중요 (MB010100에서 선택한 값)
        public MB010100 SelectedItemMaster { get; set; }

        // 자신의 선택값
        //public MB010120 SelectedItem { get; set; }
        // 작업자선택값 저장
        MB010120 _SelectedItem = new MB010120();
        public MB010120 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB010120ViewModel()
        {
            Title = "생산실적등록";
            Items = new ObservableCollection<MB010120>();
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
            msg = null;

            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("USP_MB010120L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_PDIR_NO", SelectedItem.PDIR_NO)
                        .DataTableColumnInputData("V_PDIR_SQ", SelectedItem.PDIR_SQ)
                        .DataTableColumnInputData("V_PROC_CD", SelectedItem.OUT_PROC_CD)
                        .DataTableColumnInputData("V_WORK_EMP_NO_ALL", SelectedItem.WORK_EMP_NO_ALL)
                        .DataTableColumnInputData("V_WORK_DT", SelectedItem.WORK_DT)
                        .DataTableColumnInputData("V_SHIF_CLS", SelectedItem.SHIF_CLS)
                        .DataTableColumnInputData("V_GOD_QTY", SelectedItem.GOD_QTY)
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

