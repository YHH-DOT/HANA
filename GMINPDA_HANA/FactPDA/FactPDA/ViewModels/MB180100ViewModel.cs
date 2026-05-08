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
    /// 관리문서조회
    /// </summary>
    public class MB180100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB180100> Items { get; set; }

        // 점검구분
        public ObservableCollection<CODEHELP_CODE> CODEHELP_PROC_SEQ_Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 선택값 저장
        MB180100 _SelectedItem = new MB180100();
        public MB180100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _Selected_PROC_SEQ = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_PROC_SEQ
        {
            get { return _Selected_PROC_SEQ; }
            set { SetProperty(ref _Selected_PROC_SEQ, value); }
        }
        
        // 생성자
        public MB180100ViewModel()
        {
            Title = "점검기록조회";

            // 코드헬프 처리
            CODEHELP_PROC_SEQ_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtPROC_SEQ = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1070", GlobalVar.CorpCd);
            CODEHELP_PROC_SEQ_Items.SetDataTableModel<CODEHELP_CODE>(dtPROC_SEQ);

            // 데이터 조회
            Items = new ObservableCollection<MB180100>();
            SelectedItem = new MB180100();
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
                list.Add(new SendDataV2("USP_MB180100L10_R10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PROC_SEQ", Selected_PROC_SEQ.ID.GetNullToEmpty())
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB180100>(table);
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
