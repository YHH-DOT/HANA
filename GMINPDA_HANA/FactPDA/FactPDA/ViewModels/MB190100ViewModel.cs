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
    /// 발주조회
    /// </summary>
    public class MB190100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB190100> Items { get; set; }

        public ObservableCollection<CODEHELP_CODE> CODEHELP_W_Before_Items { get; set; }

        public ObservableCollection<CODEHELP_CODE> CODEHELP_W_Put_Items { get; set; }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }
        public Command ConfirmItemsCommand { get; set; }
        

        // 선택값 저장
        MB190100 _SelectedItem = new MB190100();
        public MB190100 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        ////기존창고
        //CODEHELP_CODE _Selected_W_Before = new CODEHELP_CODE();
        //public CODEHELP_CODE Selected_W_Before
        //{
        //    get { return _Selected_W_Before; }
        //    set { SetProperty(ref _Selected_W_Before, value); }
        //}

        ////투입창고
        //CODEHELP_CODE _Selected_W_Put = new CODEHELP_CODE();
        //public CODEHELP_CODE Selected_W_Put
        //{
        //    get { return _Selected_W_Put; }
        //    set { SetProperty(ref _Selected_W_Put, value); }
        //}

        // 생성자
        public MB190100ViewModel()
        {
            Title = "자재출고조회";

            // 코드헬프 처리
            //CODEHELP_W_Before_Items = new ObservableCollection<CODEHELP_CODE>();
            //DataTable dtW_Before = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv3, "PD1200", GlobalVar.CorpCd, "1");
            //CODEHELP_W_Before_Items.SetDataTableModel<CODEHELP_CODE>(dtW_Before);

            //CODEHELP_W_Put_Items = new ObservableCollection<CODEHELP_CODE>();
            //DataTable dtW_Put = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv3, "PD1200", GlobalVar.CorpCd, "3");
            //CODEHELP_W_Put_Items.SetDataTableModel<CODEHELP_CODE>(dtW_Put);

            // 데이터 조회
            Items = new ObservableCollection<MB190100>();
            SelectedItem = new MB190100();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());
            //ConfirmItemsCommand = new Command(() => ExecuteConfItemsCommand());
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
                list.Add(new SendDataV2("USP_MB190100L10_R10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_MTRQ_DT_ST", SelectedItem.MTRQ_STDT)
                    .DataTableColumnInputData("V_MTRQ_DT_ED", SelectedItem.MTRQ_ENDT)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB190100>(table);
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
        /*
        public void ExecuteConfItemsCommand()
        {
            if (IsBusy)
                return;

            
            IsBusy = true;

            try
            {
                
                DataTable dt = Items.GetDataTable<MB190100>();
                if (dt.Rows.Count != 0)
                {
                    List<SendDataV2> list = new List<SendDataV2>();

                    // 조회
                    list.Add(new SendDataV2("USP_MB160110L10_R10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "U10")
                        .DataTableColumnInputData("V_MTRQ_DT_ST", SelectedItem.MTRQ_STDT)
                        .DataTableColumnInputData("V_MTRQ_DT_ED", SelectedItem.MTRQ_ENDT)
                        .DataTableColumnInputData("V_FROM_WACD", (Selected_W_Before.ID == null) ? "" : Selected_W_Before.ID)
                        .DataTableColumnInputData("V_TO_WACD", (Selected_W_Put.ID == null) ? "" : Selected_W_Put.ID)
                        .DataTableColumnInputData("V_PART_CD", dt.Rows[0]["PART_CD"])
                        .DataTableColumnInputData("V_PART_RV", dt.Rows[0]["PART_RV"])
                        .DataTableColumnInputData("V_QTY", dt.Rows[0]["QTY"])
                        .DataTableColumnInputData("V_LOT_NO", dt.Rows[0]["LOT_NO"])
                        .DataTableColumnInputData("V_MCONF_YN", "Y")
                    ));

                    ReturnData rtn = DataCommon.ProcCall(list);
                    if (rtn.success)
                    {
                        DataTable table = rtn.data.GetData(0);
                        Items.SetDataTableModel<MB190100>(table);
                        CntDBCOUNT = table.Rows.Count;
                    }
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
        */
    }
}
