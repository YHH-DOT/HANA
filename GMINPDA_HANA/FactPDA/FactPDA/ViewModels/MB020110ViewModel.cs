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
    /// 공정검사등록
    /// </summary>
    public class MB020110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB020110> Items { get; set; }
        public ObservableCollection<MB020110SUB> ItemsSub { get; set; }
        // 설비코드
        public ObservableCollection<CODEHELP_EQUI_CD> CODEHELP_EQUI_CD_Items { get; set; }
        // 항목구분
        public ObservableCollection<CODEHELP_CODE> CODEHELP_ISPI_CLS_Items { get; set; }
        // 검사구분
        public ObservableCollection<CODEHELP_CODE> CODEHELP_ISPT_CLS_Items { get; set; }
        // 사원코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_EMP_NO_Items { get; set; }



        // 선택값 중요 (MB020100에서 선택한 값)
        public MB020100 SelectedItemMaster { get; set; }

        // 작업자선택값 저장
        MB020110 _SelectedItem = new MB020110();
        public MB020110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_EQUI_CD _Selected_EQUI_CD = new CODEHELP_EQUI_CD();
        public CODEHELP_EQUI_CD Selected_EQUI_CD
        {
            get { return _Selected_EQUI_CD; }
            set { SetProperty(ref _Selected_EQUI_CD, value); }
        }

        CODEHELP_CODE _Selected_ISPI_CLS = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_ISPI_CLS
        {
            get { return _Selected_ISPI_CLS; }
            set { SetProperty(ref _Selected_ISPI_CLS, value); }
        }
        CODEHELP_CODE _Selected_ISPT_CLS = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_ISPT_CLS
        {
            get { return _Selected_ISPT_CLS; }
            set { SetProperty(ref _Selected_ISPT_CLS, value); }
        }

        CODEHELP_CODE _Selected_EMP_NO = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_EMP_NO
        {
            get { return _Selected_EMP_NO; }
            set { SetProperty(ref _Selected_EMP_NO, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB020110ViewModel()
        {
            Title = "불량실적등록";

            // 코드핼프처리
            CODEHELP_EQUI_CD_Items = new ObservableCollection<CODEHELP_EQUI_CD>();
            DataTable dtEQUI_CD = CodeHelp.FindList(CodeHelpTypeEnum.GetMbEqui1000m, GlobalVar.CorpCd, "10");
            CODEHELP_EQUI_CD_Items.SetDataTableModel<CODEHELP_EQUI_CD>(dtEQUI_CD);

            CODEHELP_ISPI_CLS_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtISPI_CLS = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2540", GlobalVar.CorpCd);
            CODEHELP_ISPI_CLS_Items.SetDataTableModel<CODEHELP_CODE>(dtISPI_CLS);

            CODEHELP_ISPT_CLS_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtISPT_CLS = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2550", GlobalVar.CorpCd);
            CODEHELP_ISPT_CLS_Items.SetDataTableModel<CODEHELP_CODE>(dtISPT_CLS);

            CODEHELP_EMP_NO_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtEMP_NO = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1400m, GlobalVar.CorpCd, "");
            CODEHELP_EMP_NO_Items.SetDataTableModel<CODEHELP_CODE>(dtEMP_NO);

            Items = new ObservableCollection<MB020110>();
            ItemsSub = new ObservableCollection<MB020110SUB>();
            SelectedItem = new MB020110();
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
                list.Add(new SendDataV2("USP_MB020110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "R10")
                        .DataTableColumnInputData("V_PROC_CD", SelectedItemMaster.PROC_CD)
                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    ItemsSub.SetDataTableModel<MB020110SUB>(table);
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
                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("USP_MB020110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_PDIR_QTY", SelectedItem.PDIR_QTY)
                        .DataTableColumnInputData("V_PDIR_NO", SelectedItem.PDIR_NO)
                        .DataTableColumnInputData("V_PDIR_SQ", SelectedItem.PDIR_SQ)
                        .DataTableColumnInputData("V_PROC_CD", SelectedItem.PROC_CD)
                        .DataTableColumnInputData("V_WORK_DT", SelectedItem.WORK_DT)
                        .DataTableColumnInputData("V_EQUI_CD", SelectedItem.EQUI_CD)
                        .DataTableColumnInputData("V_ISPI_CLS", SelectedItem.ISPI_CLS)
                        .DataTableColumnInputData("V_ISPT_CLS", SelectedItem.ISPT_CLS)
                        .DataTableColumnInputData("V_DATA_ALL", SelectedItem.DATA_ALL)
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

