using FactPOP.Models;
using FactPOP.Win.Utils;
using FactPDA.Models;
using FactPDA.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace FactPDA.Views
{
    /// <summary>
    /// 생산실적등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 생산실적등록 메인
    public partial class MB060110Page : BasePage
    {
        // 뷰모델 선언
        MB060110ViewModel viewModel;

        bool islot, isload = false;
        //decimal dOutqty = 0;

        public bool IsSelected { get; set; }

        public string LOT_NO { get; set; }

        public string LOT_QTY { get; set; }

        public string EOUT_QTY { get; set; }
        // 생성자
        public MB060110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB060110ViewModel();
        }

        public MB060110Page(MB060100 TransedItem)
        {
            InitializeComponent();
            //bool isload = false;
            // 뷰-뷰모델 바인딩
            viewModel = new MB060110ViewModel();
            //txtlotno.Completed += Txtlotno_Completed;
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;
            //dOutqty = Convert.ToDecimal(REQ_QTY.Value.GetNullToEmpty().Replace(",", ""));
            //viewModel.dOutqty = dOutqty;
            islot = isLot();
            //islot = false;
            if (islot)
            {
                viewModel.LoadItemsCommand.Execute(null);
            }
            else
            {
                lotgrid.IsVisible = false;
                listView.IsVisible = false;
            }
        }

        private void Txtlotno_Completed(object sender, EventArgs e)
        {
            Xamarin.Forms.Entry eLotNo = sender as Entry;
            bool chkLot = false;
            foreach (var item in viewModel.Items)
            {
                if (item.LOT_NO == eLotNo.Text && eLotNo.Text != "")
                {
                    item.IsSelected = true;
                    CheckLot();
                    chkLot = true;
                    txtlotno.Text = "";
                    txtlotno.Focus();
                }
            }
            if (chkLot == false && eLotNo.Text != "")
            {
                ShowMsgBox("일치하는 LOT번호가 없습니다.");
                txtlotno.Text = "";
                txtlotno.Focus();
            }
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
            txtlotno.Focus();
            isload = true;
        }

        // 조회
        public override void ReFresh()
        {
            base.ReFresh();
            txtlotno.Focus();
        }

        //출하등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            //초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            DateTime dtEIOB_DT = new DateTime(dteEIOB_DT.Date.Year, dteEIOB_DT.Date.Month, dteEIOB_DT.Date.Day);
            // 전달변수정리
            viewModel.SelectedItemMaster.EIOB_DT = dtEIOB_DT.ToString("yyyy-MM-dd");


            try
            {
                // 저장
                viewModel.SaveItemsCommand.Execute(null);

                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();
                    Navigation.PushAsync(new MB060100Page());
                }
                else
                {
                    if (viewModel.Msg != "")
                    {
                        ShowErrBox(viewModel.Msg);
                        //txtLotNo.Focus();
                    }
                    else
                    {
                        ShowErrBox("처리중 에러가 발생했습니다.");
                        //txtLotNo.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();
        }

        private void SwitchSelected_Toggled(object sender, ToggledEventArgs e)
        {
            Xamarin.Forms.Switch swCheck = sender as Switch;
            CheckLot();
        }
        private void CheckLot()
        {
            int cnt = 0;
            decimal dOut_qty = viewModel.SelectedItemMaster.JAN;
            decimal dEout_qty = 0;

            foreach (var item in viewModel.Items)
            {
                dEout_qty = dEout_qty + item.EOUT_QTY.GetDecimalNullToZero();
            }
            if (dEout_qty != 0)
            {
                dOut_qty = dOut_qty - dEout_qty;
            }
            foreach (var item in viewModel.Items)
            {
                if (item.IsSelected)
                {
                    if (item.INDEX - 1 != cnt)        //이전 LOT 제품 여부 확인
                    {
                        ShowMsgBox("먼저 생산된 제품(LOT)이 있습니다.");
                    }
                    if (dOut_qty > 0 && item.EOUT_QTY.GetDecimalNullToZero() == 0)           //미출고수량 확인
                    {
                        if (dOut_qty <= item.LOT_QTY)       //미출고수량 <= LOT수량
                        {
                            item.EOUT_QTY = dOut_qty.GetDecimalNullToZero();
                            dOut_qty = dOut_qty - dOut_qty;
                        }
                        else                                //미출고수량 > LOT수량
                        {
                            item.EOUT_QTY = item.LOT_QTY.GetDecimalNullToZero();
                            dOut_qty = dOut_qty - item.LOT_QTY;
                        }
                        cnt++;
                    }
                    //else
                    //{
                    //    if (item.EOUT_QTY.GetDecimalNullToZero() == 0) // 기존 선택된 LOT가 아닌 항목에 대해서만 체크
                    //    {
                    //        ShowMsgBox("미출고 수량을 확인해주세요.");
                    //        item.IsSelected = false;
                    //    }
                    //    else
                    //    {
                    //        cnt++;
                    //    }
                    //}
                }
                else
                {
                    item.EOUT_QTY = 0;
                }
            }
            txtlotno.Text = "";
            txtlotno.Focus();
        }
        public DataTable ToTable()
        {
            if (listView.ItemsSource == null)
                return null;
            else
                return ((DataView)listView.ItemsSource).Table;
        }

        //public decimal dOutQty()
        //{
        //    return dOutqty;
        //}

        private void EOUT_QTY_TextChanged(object sender, TextChangedEventArgs e)
        {
            //Xamarin.Forms.Entry entry = sender as Entry;
            //OUT_QTY.Text = "0";
            //foreach (var item in viewModel.Items)
            //{
            //    OUT_QTY.Text = (OUT_QTY.Text.GetDecimalNullToZero() + item.EOUT_QTY.GetDecimalNullToZero()).GetNullToEmpty();
            //}
            //dOutqty = OUT_QTY.Text.GetDecimalNullToZero();
            //if (OUT_QTY.Text.GetDecimalNullToZero() > viewModel.SelectedItemMaster.JAN.GetDecimalNullToZero())
            //{
            //    ShowMsgBox("미출고 수량을 확인해주세요.");
            //    entry.Text = "0";
            //    return;
            //}
        }

        public bool isLot()
        {
            object lotYn = CodeHelp.FindList(CodeHelp.CodeHelpTypeEnum.GetPd1000mLot, new List<object> { GlobalVar.CorpCd, viewModel.SelectedItemMaster.ITEM_CD.GetNullToEmpty(), viewModel.SelectedItemMaster.ITEM_RV.GetNullToEmpty() });
            DataTable dt = lotYn as DataTable;
            bool islot;
            if (dt.Rows[0]["LOT_YN"].ToString() == "Y")
            {
                islot = true;
            }
            else
            {
                islot = false;
            }

            return islot;
        }
    }
}
