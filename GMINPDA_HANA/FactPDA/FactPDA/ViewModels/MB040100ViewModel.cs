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
    /// 작업지시서조회
    /// </summary>
    public class MB040100ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB040100> Items { get; set; }

        // 설비코드
        public ObservableCollection<CODEHELP_EQUI_CD> CODEHELP_EQUI_CD_Items { get; set; }

        // 비가동코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_NRUN_COD_Items { get; set; }

        // 비가동원인코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_NRUN_CAU_COD_Items { get; set; }

        // 조회 명령 선언
        public Command SaveItemsCommand { get; set; }
        public Command LoadItemsCommand { get; set; }

        // 선택값 저장
        MB040100 _SelectedItem = new MB040100();
        public MB040100 SelectedItem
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

        CODEHELP_CODE _Selected_NRUN_COD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_NRUN_COD
        {
            get { return _Selected_NRUN_COD; }
            set { SetProperty(ref _Selected_NRUN_COD, value); }
        }

        CODEHELP_CODE _Selected_NRUN_CAU_COD = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_NRUN_CAU_COD
        {
            get { return _Selected_NRUN_CAU_COD; }
            set { SetProperty(ref _Selected_NRUN_CAU_COD, value); }
        }

        // 생성자
        public MB040100ViewModel()
        {
            Title = "가동비가동";

            // 코드헬프 처리
            CODEHELP_EQUI_CD_Items = new ObservableCollection<CODEHELP_EQUI_CD>();
            DataTable dtEQUI_CD = CodeHelp.FindList(CodeHelpTypeEnum.GetMbEqui1000m, GlobalVar.CorpCd, "10");
            CODEHELP_EQUI_CD_Items.SetDataTableModel<CODEHELP_EQUI_CD>(dtEQUI_CD);

            CODEHELP_NRUN_COD_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtNRUN_COD = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2520", GlobalVar.CorpCd);
            // 항목을 개별적으로 추가
            //DataRow drn = dtNRUN_COD.NewRow();
            //drn["ID"] = "";
            //drn["NM"] = "해당없음";
            //dtNRUN_COD.Rows.InsertAt(drn, 0);
            CODEHELP_NRUN_COD_Items.SetDataTableModel<CODEHELP_CODE>(dtNRUN_COD);

            CODEHELP_NRUN_CAU_COD_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtNRUN_CAU_COD = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2530", GlobalVar.CorpCd);
            // 항목을 개별적으로 추가
            //DataRow drc = dtNRUN_CAU_COD.NewRow();
            //drc["ID"] = "";
            //drc["NM"] = "해당없음";
            //dtNRUN_CAU_COD.Rows.InsertAt(drc, 0);
            CODEHELP_NRUN_CAU_COD_Items.SetDataTableModel<CODEHELP_CODE>(dtNRUN_CAU_COD);

            // 데이터 조회
            Items = new ObservableCollection<MB040100>();
            SelectedItem = new MB040100();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());
        }

        // 데이터 조회
        public void ExecuteLoadItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            //조회를 하면 선택값 초기화
            try
            {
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

        public void ExecuteSaveItemsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("USP_MB040100L10_A10", new DataTable().RowAdd()
                       .DataTableColumnInputData("R_CRUD", SelectedItem.CRUD)
                       .DataTableColumnInputData("V_STUS_NO", SelectedItem.STUS_NO)
                       .DataTableColumnInputData("V_STUS_DT", SelectedItem.STUS_DT)
                       .DataTableColumnInputData("V_WORK_DT", SelectedItem.WORK_DT)
                       .DataTableColumnInputData("V_SHIF_CLS", SelectedItem.SHIF_CLS)
                       .DataTableColumnInputData("V_EQUI_CD", SelectedItem.EQUI_CD)
                       .DataTableColumnInputData("V_LINE_CLS", SelectedItem.LINE_CLS)
                       .DataTableColumnInputData("V_RUNS_CLS", SelectedItem.RUNS_CLS)
                       .DataTableColumnInputData("V_STDT", SelectedItem.STDT)
                       .DataTableColumnInputData("V_ENDT", SelectedItem.ENDT)
                       .DataTableColumnInputData("V_NRUN_COD", SelectedItem.NRUN_COD)
                       .DataTableColumnInputData("V_NRUN_CAU_COD", SelectedItem.NRUN_CAU_COD)
                       .DataTableColumnInputData("V_NRUN_REMK", SelectedItem.NRUN_REMK)
                       .DataTableColumnInputData("V_REMK", SelectedItem.REMK)
                    ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    SelectedItem.STUS_NO = table.Rows[0]["RTN_KEY"].ToString();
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
