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
    /// 작업사진등록
    /// </summary>
    public class MB010140ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB010140> Items { get; set; }

        // 선택값 중요 (MB010100에서 선택한 값)
        public MB010100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB010140 _SelectedItem = new MB010140();
        public MB010140 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB010140ViewModel()
        {
            Title = "작업사진등록";
            Items = new ObservableCollection<MB010140>();
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());    // 저장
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
                list.Add(new SendDataV2("USP_MB010140L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_PDIR_NO", SelectedItem.PDIR_NO)
                        .DataTableColumnInputData("V_PDIR_SQ", SelectedItem.PDIR_SQ)
                        .DataTableColumnInputData("V_IMG_DAT", SelectedItem.IMG_DAT)
                        .DataTableColumnInputData("V_FILE_NM", SelectedItem.FILE_NM)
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
