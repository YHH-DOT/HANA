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
    /// 재고조회
    /// </summary>
    public class MB070100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB070100> Items { get; set; }

        // 품목구분/구분명
        public ObservableCollection<CODEHELP_CODE> CODEHELP_ITEMM_CLS_Items { get; set; }
        // 창고코드/창고명
        public ObservableCollection<CODEHELP_CODE> CODEHELP_WACD_Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 선택값 저장
        MB070100 _SelectedItem = new MB070100();
        public MB070100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _SelectedI_TEMM_CLS = new CODEHELP_CODE();
        public CODEHELP_CODE SelectedI_TEMM_CLS
        {
            get { return _SelectedI_TEMM_CLS; }
            set { SetProperty(ref _SelectedI_TEMM_CLS, value); }
        }

        CODEHELP_CODE _Selected_WACD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_WACD
        {
            get { return _Selected_WACD; }
            set { SetProperty(ref _Selected_WACD, value); }
        }

        // 생성자
        public MB070100ViewModel()
        {
            Title = "재고조회";

            // 코드헬프 처리
            CODEHELP_ITEMM_CLS_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtITEMM_CLS = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
            CODEHELP_ITEMM_CLS_Items.SetDataTableModel<CODEHELP_CODE>(dtITEMM_CLS);

            CODEHELP_WACD_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtWACD = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
            CODEHELP_WACD_Items.SetDataTableModel<CODEHELP_CODE>(dtWACD);

            // 데이터 조회
            Items = new ObservableCollection<MB070100>();
            SelectedItem = new MB070100();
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
                list.Add(new SendDataV2("USP_MB070100L10_A20", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    //.datatablecolumninputdata("v_invn_ym", selecteditem.invn_ym.getnulltoempty())
                    .DataTableColumnInputData("V_ITEMM_CLS", SelectedI_TEMM_CLS.ID)
                    .DataTableColumnInputData("V_WACD", Selected_WACD.ID)
                    .DataTableColumnInputData("V_ITEM_NM", SelectedItem.FIND_TEXT.GetNullToEmpty())
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB070100>(table);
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
