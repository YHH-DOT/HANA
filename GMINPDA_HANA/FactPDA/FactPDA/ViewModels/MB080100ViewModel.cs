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
    /// 설비조회
    /// </summary>
    public class MB080100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB080100> Items { get; set; }

        // 설비구분
        public ObservableCollection<CODEHELP_CODE> CODEHELP_EQUI_CLS_Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 선택값 저장
        MB080100 _SelectedItem = new MB080100();
        public MB080100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _Selected_EQUI_CLS = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_EQUI_CLS
        {
            get { return _Selected_EQUI_CLS; }
            set { SetProperty(ref _Selected_EQUI_CLS, value); }
        }

        // 설비명조회
        public string Selected_EQUI_NM = "";


        // 생성자
        public MB080100ViewModel()
        {
            Title = "설비조회";

            // 코드헬프 처리
            CODEHELP_EQUI_CLS_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtEQUI_CLS = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1010", GlobalVar.CorpCd);
            CODEHELP_EQUI_CLS_Items.SetDataTableModel<CODEHELP_CODE>(dtEQUI_CLS);

            // 데이터 조회
            Items = new ObservableCollection<MB080100>();
            SelectedItem = new MB080100();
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
                list.Add(new SendDataV2("USP_MB080100L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_EQUI_CLS", Selected_EQUI_CLS.ID.ToString())
                    .DataTableColumnInputData("V_EQUI_NM", Selected_EQUI_NM)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB080100>(table);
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
