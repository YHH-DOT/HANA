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
using FactPDA.Views;
using System.ComponentModel;
using System.Windows.Input;
using System.Linq;
using System.Dynamic;

namespace FactPDA.ViewModels
{
    /// <summary>
    /// 입고등록
    /// </summary>
    public class MB060110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB060110> Items { get; set; }
        public ObservableCollection<MB060100> MItems { get; set; }

        public List<string> selist { get; set; }

        // 선택값 중요 (MB060100에서 선택한 값)
        public MB060100 SelectedItemMaster { get; set; }

        // 에러메세지
        public string Msg = "";

        //선택수량값
        //public decimal dOutqty = 0;

        // 로트선택값 저장
        MB060110 _SelectedItem = new MB060110();
        public MB060110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; }

        // 저장 명령 선언
        public Command SaveItemsCommand { get; set; }
        //Lot사용 제품 저장 명령 선언
        public Command SaveItemsCommand2 { get; set; }

        //// Text 입력 
        //public Command AddCharCommand { protected set; get; }
        // 생성자
        public MB060110ViewModel()
        {
            Title = "출고등록";
            Items = new ObservableCollection<MB060110>();
            MItems = new ObservableCollection<MB060100>();
            SelectedItem = new MB060110();
            selist = new List<string>();

            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand());    // 조회
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand());    // 저장
            //SaveItemsCommand2 = new Command(() => ExecuteSaveItemsCommand2());    // LOT사용 제품 저장
            //AddCharCommand = new Command<string>((key) =>
            //{
            //    // Add the key to the input string.
            //    InputString += key;
            //});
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
                // 출고지시서 상세
                //list.Add(new SendDataV2("USP_PPU10010L10_R10", new DataTable().RowAdd()
                //                      .DataTableColumnInputData("R_CRUD", "R40")
                //                      .DataTableColumnInputData("V_ITEM_CD", SelectedItemMaster.ITEM_CD)
                //                    ));

                list.Add(new SendDataV2("USP_MB060110L10_A10", new DataTable().RowAdd()
                                      .DataTableColumnInputData("R_CRUD", "R10")
                                      .DataTableColumnInputData("V_ITEM_CD", SelectedItemMaster.ITEM_CD)
                                      .DataTableColumnInputData("V_EDIR_NO", SelectedItemMaster.EDIR_NO)
                                     .DataTableColumnInputData("V_EDIR_SQ", SelectedItemMaster.EDIR_SQ)
                                      .DataTableColumnInputData("V_EOUT_QTY", 0)//SelectedItemMaster.JAN) //Convert.ToDecimal(intOUT_QTY.Text.Replace(",", "")))
                                    ));

                ReturnData rtn = DataCommon.ProcCall(list);
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB060110>(table);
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
                decimal total = 0;
                int Lotinfo = 0;

                DataTable dt = Items.GetDataTable<MB060110>();
                DataTable dt2 = dt.Clone();

                foreach (DataRow row in dt.Rows)
                {
                    if (row["IsSelected"].GetBoolNullToFalse() == true || row["EOUT_QTY"].GetDecimalNullToZero() != 0)
                    {
                        dt2.ImportRow(row);
                    }
                }

                //선택된 LOT가 없다면
                if (dt2.Rows.Count == 0)
                {
                    Msg = "선택된 로트No가 없습니다.";
                    return;
                }

                //LotInfo 채번
                List<SendDataV2> list1 = new List<SendDataV2>();
                list1.Add(new SendDataV2("USP_PD450150L10_A09", new DataTable().RowAdd()));

                ReturnData rtn1 = DataCommon.ProcCall(list1);

                if (rtn1.success)
                {
                    Lotinfo = Convert.ToInt32(rtn1.data.GetData(0).Rows[0]["LOT_INFO"]);
                }

                //선택 Lot정보 저장
                DataTable dtMst = dt2.SetParaRename()
                                   .DataTableColumnInputData("R_CRUD", "I10")
                                   .DataTableColumnInputData("V_EDIR_NO", SelectedItemMaster.EDIR_NO)
                                   .DataTableColumnInputData("V_EDIR_SQ", SelectedItemMaster.EDIR_SQ)
                                   .DataTableColumnInputData("V_LOT_INFO", Lotinfo);

                foreach (DataRow row in dtMst.Rows)
                {
                    //총 선택 수량 구하기
                    total += row["V_EOUT_QTY"].GetDecimalNullToZero();

                    if (row["V_EOUT_QTY"].GetDecimalNullToZero() > row["V_LOT_QTY"].GetDecimalNullToZero())
                    {
                        Msg = "선택수량이 로트수량을 초과합니다.";
                        return;
                    }
                }

                if (total > SelectedItemMaster.JAN)
                {
                    Msg = "선택수량이 미출고수량을 초과합니다.";
                    return;
                }

                List<SendDataV2> list2 = new List<SendDataV2>();
                list2.Add(new SendDataV2("USP_PD450150L10_A10", dtMst));

                ReturnData rtn2 = DataCommon.ProcCall(list2);

                if (rtn2.success)
                {
                    if (CreateOut(Lotinfo))
                    {
                        if (CreateVoucher(dtMst))
                        {
                            IsDBOK = true;
                        }
                        else IsDBOK = false;
                    }
                    else IsDBOK = false;
                }
                else
                {
                    IsDBOK = false;
                    ErrMESSAGE = rtn2.errorMessage;
                    Msg = ErrMESSAGE;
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


        //Lot사용 제품 저장
        public void ExecuteSaveItemsCommand2()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                DataTable dtMst = MItems.ToDataTable().DataTableColumnInputData("R_CRUD", "I10")
                                                                .DataTableColumnInputData("V_UNIT_NM", "BOX")
                                                                .DataTableColumnInputData("V_DEL_YN", "N");
                List<SendDataV2> sendDatas = new List<SendDataV2>();

                sendDatas.Add(new SendDataV2("USP_PD450150L10_A10", new DataTable().RowAdd()
                                .DataTableColumnInputData("R_CRUD", "I10")
                                .DataTableColumnInputData("V_TOT_QTY", SelectedItem.OUT_QTY)
                                .DataTableColumnInputData("V_LOT_NO", SelectedItem.LOT_NO)
                                .DataTableColumnInputData("V_EOUT_QTY", SelectedItem.EOUT_QTY)
                                ));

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

        private bool CreateOut(int Lotinfo)
        {
            decimal totqty = 0;
            totqty = Convert.ToDecimal(SelectedItemMaster.QTY);

            List<SendDataV2> listm = new List<SendDataV2>();

            try
            {

                listm.Add(new SendDataV2("USP_PD460110E10_A10", new DataTable().RowAdd()
                             .DataTableColumnInputData2("R_CRUD", "I10")
                             .DataTableColumnInputData("V_UNIT_NM", "BOX")
                             .DataTableColumnInputData("V_DEL_YN", "N")
                             .DataTableColumnInputData("V_EDIR_VEND_NO", SelectedItemMaster.EDIR_VEND_NO)
                             .DataTableColumnInputData("V_EDIR_DT", SelectedItemMaster.EIOB_DT)
                            , "RTN_KEY", "USP_PD460110E10_A20", "V_PACK_NO"
                            ));

                listm.Add(new SendDataV2("USP_PD460110E10_A20", new DataTable().RowAdd()
                             .DataTableColumnInputData2("R_CRUD", "I10")
                             .DataTableColumnInputData("V_TOT_QTY", totqty)
                             .DataTableColumnInputData("V_ITEM_CD", SelectedItemMaster.ITEM_CD)
                             .DataTableColumnInputData("V_ITEM_RV", SelectedItemMaster.ITEM_RV)
                             .DataTableColumnInputData("V_OUT_QTY", SelectedItemMaster.QTY)
                             .DataTableColumnInputData("V_LOT_INFO", Lotinfo)
                             .DataTableColumnInputData("V_EDIR_NO", SelectedItemMaster.EDIR_NO)
                             .DataTableColumnInputData("V_EDIR_SQ", SelectedItemMaster.EDIR_SQ)
                             .DataTableColumnInputData("V_REMK", SelectedItemMaster.REMK)
                            ));

                ReturnData rtn = DataCommon.ProcCall(listm);

                if (rtn.success)
                {
                    return true;
                }
                else return false;
            }
            catch (Exception ex)
            {
                ErrMESSAGE = ex.ToString();
                return false;
            }
        }

        #region // 출고전표 생성 //
        private bool CreateVoucher(DataTable dt)
        {
            decimal totalOutQty = 0;
            //총 출고 수량 구하기
            foreach (DataRow row in dt.Rows)
            {
                totalOutQty += row["V_EOUT_QTY"].GetDecimalNullToZero();
            }

            List<SendDataV2> listm = new List<SendDataV2>();

            #region POP제품수불전표생성(수불구분 파라미터) - 제품수불전표

            listm.Add(new SendDataV2("USP_MB060110L10_A10", new DataTable().RowAdd()
            .DataTableColumnInputData("R_CRUD", "I10")
            .DataTableColumnInputData("V_EDIR_NO", SelectedItemMaster.EDIR_NO)
            .DataTableColumnInputData("V_EIOB_DT", SelectedItemMaster.EIOB_DT)
            .DataTableColumnInputData("V_EIOB_ORG_NO", SelectedItemMaster.EDIR_ORG_NO)
            .DataTableColumnInputData("V_EIOB_EMP_NO", SelectedItemMaster.EDIR_EMP_NO)
            .DataTableColumnInputData("V_EIOB_VEND_NO", SelectedItemMaster.EDIR_VEND_NO)
            .DataTableColumnInputData("V_EIOB_CLS", "50") //납품출고
            , "RTN_KEY", "USP_MB060110L10_A10", "V_EIOB_NO"
            ));

            listm.Add(new SendDataV2("USP_MB060110L10_A10", new DataTable().RowAdd()
                .DataTableColumnInputData("R_CRUD", "I20")
                .DataTableColumnInputData("V_EIOB_DT", SelectedItemMaster.EIOB_DT)
                .DataTableColumnInputData("V_EOUT_QTY", totalOutQty)
                .DataTableColumnInputData("V_EDIR_NO", SelectedItemMaster.EDIR_NO)
                .DataTableColumnInputData("V_EDIR_SQ", SelectedItemMaster.EDIR_SQ)
            ));

            #endregion
            ReturnData rtnm = DataCommon.ProcCall(listm);
            if (rtnm.success)
            {
                List<SendDataV2> listd = new List<SendDataV2>();

                listd.Add(new SendDataV2("USP_POP_LOT_RNP", dt
                                    .DataTableColumnInputData("R_CLS", "80")
                                    .DataTableColumnInputData("V_EIOB_NO", rtnm.data.GetData(1).Rows[0]["RTN_KEY"].GetNullToEmpty())
                                    .DataTableColumnInputData("V_EIOB_SQ", rtnm.data.GetData(1).Rows[0]["RTN_SQ"].GetNullToEmpty())
                                    ));

                ReturnData rtn = DataCommon.ProcCall(listd);

                if (rtn.success)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        #endregion

        private static DataTable SetParaRename(DataTable dt, string prefix = "V_")
        {
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName != "R_CRUD")
                {
                    col.ColumnName = prefix + col.ColumnName;
                }
            }

            return dt;
        }
    }
}

