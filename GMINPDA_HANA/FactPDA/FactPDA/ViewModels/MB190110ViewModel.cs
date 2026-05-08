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
using System.Linq;

namespace FactPDA.ViewModels
{
    /// <summary>
    /// 자재출고 확정
    /// </summary>
    public class MB190110ViewModel : BaseViewModel
    {
        // 리스트 데이터 선언
        public ObservableCollection<MB190110> Items { get; set; }

        // 선택값 중요 (MB190100에서 선택한 값)
        public MB190100 SelectedItemMaster { get; set; }

        // 선택값 저장
        MB190110 _SelectedItem = new MB190110();

        public string Msg = "";

        public MB190110 SelectedItem
        {
            get { return _SelectedItem; }
            set { SetProperty(ref _SelectedItem, value); }
        }

        // 조회 명령 선언
        public Command LoadItemsCommand { get; set; } //조회
        public Command LoadItemsCommand2 { get; set; } //재조회
        public Command SaveItemsCommand { get; set; } //저장






        // 생성자
        public MB190110ViewModel()
        {
            Title = "자재출고 확정";
            Items = new ObservableCollection<MB190110>();
            SelectedItem = new MB190110();
            LoadItemsCommand = new Command(() => ExecuteLoadItemsCommand()); //조회(확정)
            LoadItemsCommand2 = new Command(() => ExecuteLoadItemsCommand2()); //재조회
            SaveItemsCommand = new Command(() => ExecuteSaveItemsCommand()); // 저장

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
                

                //요청번호-순번 분할
                string mtrq_no = SelectedItemMaster.MTRQ_NO.Substring(0, 12);
                string mtrq_sq = SelectedItemMaster.MTRQ_NO.Substring(13, 2);


                // 조회
                list.Add(new SendDataV2("USP_MB190110L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_MTRQ_NO", mtrq_no)
                    .DataTableColumnInputData("V_MTRQ_SQ", mtrq_sq)
                    .DataTableColumnInputData("V_PART_CD", SelectedItemMaster.PART_CD)
                    .DataTableColumnInputData("V_PART_RV", "")
                    .DataTableColumnInputData("V_QTY", SelectedItemMaster.QTY)

                ));

                ReturnData rtn = DataCommon.ProcCall(list);
                
                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB190110>(table);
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

        //LOT 재조회버튼(선입선출이 아닌 선택할 수 있는 모든 LOT)
        public void ExecuteLoadItemsCommand2()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                Items.Clear();
                List<SendDataV2> list = new List<SendDataV2>();

                //요청번호-순번 분할
                string mtrq_no = SelectedItemMaster.MTRQ_NO.Substring(0, 12);
                string mtrq_sq = SelectedItemMaster.MTRQ_NO.Substring(13, 2);

                // 조회
                list.Add(new SendDataV2("USP_MB190110L10_A10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R20")
                    .DataTableColumnInputData("V_MTRQ_NO", mtrq_no)
                    .DataTableColumnInputData("V_MTRQ_SQ", mtrq_sq)
                    .DataTableColumnInputData("V_PART_CD", SelectedItemMaster.PART_CD)
                    .DataTableColumnInputData("V_PART_RV", "")
                    .DataTableColumnInputData("V_QTY", SelectedItemMaster.QTY)

                ));

                ReturnData rtn = DataCommon.ProcCall(list);

                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    Items.SetDataTableModel<MB190110>(table);
                    CntDBCOUNT = table.Rows.Count;
                }
                
                if (rtn.errorMessage != "")
                {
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

        public void ExecuteSaveItemsCommand()
        {

            if (IsBusy)
                return;

            IsBusy = true;                       

            try
            {
                int Lotinfo = 0;
                decimal total = 0;
                //MES에서 LOT지정 여부   
                string lotnoYN = SelectedItemMaster.LOT_NO;
                //요청번호-순번 분할
                string mtrq_no = SelectedItemMaster.MTRQ_NO.Substring(0, 12);
                string mtrq_sq = SelectedItemMaster.MTRQ_NO.Substring(13, 2);

                //1)지정된 로트가 있는 경우
                if (lotnoYN == "Y")
                {
                    DataTable dtTemp = Items.GetDataTable<MB190110>();
                    DataTable dtDetail = dtTemp.Clone();

                    //선택된 LOT만 테이블에 INSERT
                    foreach (DataRow row in dtTemp.Rows)
                    {
                        if (row["IsSelected"].GetBoolNullToFalse() == true)
                        {
                            dtDetail.ImportRow(row);
                        }
                    }

                    if (dtDetail.Rows.Count == 0)
                    {
                        Msg = "선택된 로트No가 없습니다.";
                        return;
                    }

                    foreach (DataRow row in dtDetail.Rows)
                    {
                        if (row["PUT_QTY"].GetNullToZero() > row["LOT_QTY"].GetNullToZero())
                        {
                            Msg = "LOT 요청수량이 잔여수량을 초과합니다.";
                            return;
                        }
                    }

                    //선택한 LOT수량들의 합
                    foreach (DataRow row in dtDetail.Rows)
                    {
                        total += row["PUT_QTY"].GetNullToZero();
                    }

                    //요청수량과 총 LOT수량이 일치하지 않다면
                    if (Math.Ceiling(SelectedItemMaster.QTY * 100) / 100 != total.GetDecimalNullToZero())
                    {
                        Msg = "요청수량과 LOT 총 수량이 일치하지 않습니다.";
                        return;
                    }

                    //1-1) 지정된 로트와 일치한 로트를 선택하였는지 검사
                    List<SendDataV2> list = new List<SendDataV2>();
                    list.Add(new SendDataV2("USP_MB190110L10_A20", dtDetail.SetParaRename()
                                    .DataTableColumnInputData("R_CRUD","I10")
                                    .DataTableColumnInputData("V_MTRQ_NO", mtrq_no)
                                    .DataTableColumnInputData("V_MTRQ_SQ", mtrq_sq)
                            ));

                    ReturnData rtn = DataCommon.ProcCall(list);
                    if (!rtn.success)
                    {
                        IsDBOK = false;
                        ErrMESSAGE = rtn.errorMessage;
                        Msg = ErrMESSAGE;
                        return;
                    }
                    else
                    {
                        //1-2) 지정된 로트로 수불 발생
                        DataTable dtMaster = new DataTable();

                        List<SendDataV2> list2 = new List<SendDataV2>();
                        list2.Add(new SendDataV2("USP_MB190110L10_A20", dtMaster.RowAdd()
                                        .DataTableColumnInputData("R_CRUD", "I20")
                                        .DataTableColumnInputData("V_MTRQ_NO", mtrq_no)
                                        .DataTableColumnInputData("V_MTRQ_SQ", mtrq_sq)
                                  ));

                        ReturnData rtn2 = DataCommon.ProcCall(list2);
                        if (rtn2.success)
                        {
                            IsDBOK = true;
                        }
                        else
                        {
                            IsDBOK = false;
                            ErrMESSAGE = rtn2.errorMessage;
                            Msg = ErrMESSAGE;
                            return;
                        }
                    }
                }
                //2)지정된 로트가 없는 경우
                else
                {
                    //2-1) 로트인포 채번
                    DataTable dtLotInfo = new DataTable();

                    List<SendDataV2> list1 = new List<SendDataV2>();
                    list1.Add(new SendDataV2("USP_MB110150L10_A09", dtLotInfo.RowAdd()
                            .DataTableColumnInputData("V_MTRQ_NO", mtrq_no)
                            .DataTableColumnInputData("V_MTRQ_SQ", mtrq_sq)
                            ));

                    ReturnData rtn3 = DataCommon.ProcCall(list1);

                    if (rtn3.success)
                    {
                        Lotinfo = Convert.ToInt32(rtn3.data.GetData(0).Rows[0]["RTN_KEY"]);

                        //2-2) 선택한 로트 번호와 수량 저장
                        DataTable dtTemp = Items.GetDataTable<MB190110>();
                        DataTable dtDetail = dtTemp.Clone();

                        foreach (DataRow row in dtTemp.Rows)
                        {
                            if (row["IsSelected"].GetBoolNullToFalse() == true)
                            {
                                dtDetail.ImportRow(row);
                            }
                        }

                        if (dtDetail.Rows.Count == 0)
                        {
                            Msg = "선택된 로트No가 없습니다.";
                            return;
                        }

                        foreach (DataRow row in dtDetail.Rows)
                        {
                            if (row["PUT_QTY"].GetNullToZero() > row["LOT_QTY"].GetNullToZero())
                            {
                                Msg = "LOT 요청수량이 잔여수량을 초과합니다.";
                                return;
                            }
                        }

                        //선택한 LOT수량들의 합
                        foreach (DataRow row in dtDetail.Rows)
                        {
                            total += row["PUT_QTY"].GetNullToZero();
                        }

                        //요청수량과 총 LOT수량이 일치하지 않다면
                        if (Math.Ceiling(SelectedItemMaster.QTY * 100) / 100 != total.GetDecimalNullToZero())
                        {
                            Msg = "요청수량과 LOT 총 수량이 일치하지 않습니다.";
                            return;
                        }

                        List<SendDataV2> list2 = new List<SendDataV2>();
                        list2.Add(new SendDataV2("USP_MB190110L10_A30",dtDetail.SetParaRename()
                                    .DataTableColumnInputData("R_CRUD", "I10")
                                    .DataTableColumnInputData("V_LOT_INFO",Lotinfo)
                                    .DataTableColumnInputData("V_MTRQ_NO", mtrq_no)
                                    .DataTableColumnInputData("V_MTRQ_SQ", mtrq_sq)
                                    ));

                        ReturnData rtn4 = DataCommon.ProcCall(list2);
                        if (!rtn4.success)
                        {
                            IsDBOK = false;
                            ErrMESSAGE = rtn4.errorMessage;
                            Msg = ErrMESSAGE;
                            return;
                        }
                        else
                        {
                            //2-3) 수불 발생
                            DataTable dtMaster = new DataTable();

                            List<SendDataV2> list3 = new List<SendDataV2>();
                            list3.Add(new SendDataV2("USP_MB190110L10_A30", dtMaster.RowAdd()
                                            .DataTableColumnInputData("R_CRUD", "I20")
                                            .DataTableColumnInputData("V_MTRQ_NO", mtrq_no)
                                            .DataTableColumnInputData("V_MTRQ_SQ", mtrq_sq)
                                      ));

                            ReturnData rtn5 = DataCommon.ProcCall(list3);

                            if (rtn5.success)
                            {
                                IsDBOK = true;
                            }
                            else
                            {
                                IsDBOK = false;
                                ErrMESSAGE = rtn4.errorMessage;
                                Msg = ErrMESSAGE;
                                return;
                            }
                        }
                    }
                    else return;       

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
