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
    /// 구매입고_4
    /// </summary>
    public class MB140100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB140100> Items { get; set; }

        // 라인구분
        public ObservableCollection<CODEHELP_CODE> CODEHELP_LINE_CLS_Items { get; set; }
        // 공정코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_PROC_CD_Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 선택값 저장
        MB140100 _SelectedItem = new MB140100();
        public MB140100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _Selected_LINE_CLS = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_LINE_CLS
        {
            get { return _Selected_LINE_CLS; }
            set { SetProperty(ref _Selected_LINE_CLS, value); }
        }

        CODEHELP_CODE _Selected_PROC_CD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_PROC_CD
        {
            get { return _Selected_PROC_CD; }
            set { SetProperty(ref _Selected_PROC_CD, value); }
        }

        // 생성자
        public MB140100ViewModel()
        {
            Title = "구매입고_4";

            // 코드헬프 처리
            CODEHELP_LINE_CLS_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtLINE_CLS = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2040", GlobalVar.CorpCd);
            CODEHELP_LINE_CLS_Items.SetDataTableModel<CODEHELP_CODE>(dtLINE_CLS);

            CODEHELP_PROC_CD_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtPROC_CD = CodeHelp.FindList(CodeHelpTypeEnum.GetMbCd4000mProcCd, GlobalVar.CorpCd);
            CODEHELP_PROC_CD_Items.SetDataTableModel<CODEHELP_CODE>(dtPROC_CD);

            // 데이터 조회
            Items = new ObservableCollection<MB140100>();
            SelectedItem = new MB140100();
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
                list.Add(new SendDataV2("USP_MB140100L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_REQ_STDT", SelectedItem.REQ_STDT)
                    .DataTableColumnInputData("V_REQ_ENDT", SelectedItem.REQ_ENDT)
                    .DataTableColumnInputData("V_FIND_VEND_NM",SelectedItem.FIND_VEND_NM)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB140100>(table);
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