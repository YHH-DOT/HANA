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
using FactPDA;

namespace FactPDA.ViewModels
{
    /// <summary>
    /// 설비이력등록
    /// </summary>
    public class MB080110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB080110> Items { get; set; }

        // 변동코드
        public ObservableCollection<CODEHELP_CODE> CODEHELP_HST_CLS_Items { get; set; }

        // 메인선택값 중요 (MB080100에서 선택한 값)
        public MB080100 SelectedItemMaster { get; set; }

        // 자신선택값 저장
        MB080110 _SelectedItem = new MB080110();
        public MB080110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        CODEHELP_CODE _Selected_HST_CLS = new CODEHELP_CODE();
        public CODEHELP_CODE Selected_HST_CLS
        {
            get { return _Selected_HST_CLS; }
            set { SetProperty(ref _Selected_HST_CLS, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }

        // 생성자
        public MB080110ViewModel()
        {
            Title = "설비이력등록";

            // 코드헬프 처리
            CODEHELP_HST_CLS_Items = new ObservableCollection<CODEHELP_CODE>();
            DataTable dtEQUI_CLS = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "EM1050", GlobalVar.CorpCd);
            CODEHELP_HST_CLS_Items.SetDataTableModel<CODEHELP_CODE>(dtEQUI_CLS);
            /*
            // 항목을 개별적으로 추가하는 경우에 사용
            DataRow dr = dtEQUI_CLS.NewRow();
            dr["ID"] = "";
            dr["NM"] = "전체선택";
            dtEQUI_CLS.Rows.InsertAt(dr, 0);

            // 필요없는 항목 삭제
            for (int i = 0; i < dtEQUI_CLS.Rows.Count; i++ )
            {
                if (dtEQUI_CLS.Rows[i]["ID"].ToString() == "FIND")
                    dtEQUI_CLS.Rows[i].Delete();
            }
            dtEQUI_CLS.AcceptChanges();
            */

            Items = new ObservableCollection<MB080110>();
            SelectedItem = new MB080110();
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
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {

                List<SendDataV2> list = new List<SendDataV2>();
                // 조회
                list.Add(new SendDataV2("USP_MB080110L10_A10", new DataTable().RowAdd()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("V_EQUI_CD", SelectedItem.EQUI_CD)
                        .DataTableColumnInputData("V_EHST_DT", SelectedItem.EHST_DT)
                        .DataTableColumnInputData("V_HST_CLS", SelectedItem.HST_CLS)
                        .DataTableColumnInputData("V_HST_CONT", SelectedItem.HST_CONT)
                        .DataTableColumnInputData("V_CTR_VEND", SelectedItem.CTR_VEND)
                        .DataTableColumnInputData("V_AMT", SelectedItem.AMT)
                        .DataTableColumnInputData("V_REP_TM", SelectedItem.REP_TM)
                        .DataTableColumnInputData("V_ISP_DT", SelectedItem.ISP_DT)
                        .DataTableColumnInputData("V_END_DT", SelectedItem.END_DT)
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
