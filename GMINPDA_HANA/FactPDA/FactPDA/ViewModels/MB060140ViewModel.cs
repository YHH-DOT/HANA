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
    /// 납품출고사진등록
    /// </summary>
    public class MB060140ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB060140> Items { get; set; }

        // 선택값 중요 (MB060100에서 선택한 값)
        public MB060100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB060140 _SelectedItem = new MB060140();
        public MB060140 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB060140ViewModel()
        {
            Title = "출고사진등록";
            Items = new ObservableCollection<MB060140>();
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
                list.Add(new SendDataV2("USP_MB060140L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_IMG_DAT", SelectedItem.IMG_DAT)
                        .DataTableColumnInputData("V_FILE_NM", SelectedItem.FILE_NM)
                        .DataTableColumnInputData("V_EDIR_NO", SelectedItem.EDIR_NO)
                        .DataTableColumnInputData("V_EDIR_SQ", SelectedItem.EDIR_SQ)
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
