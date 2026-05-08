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
using Acr.UserDialogs;
using System.Threading.Tasks;

namespace FactPDA.Views
{
    /// <summary>
    /// 출고지시서조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 출고지시서조회 메인
    public partial class MB190100Page : BasePage
    {
        // 뷰모델 선언
        MB190100ViewModel viewModel;

        // 재조회방지
        string Runfile = "";

        // 생성자
        public MB190100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB190100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
            
            // 초기값할당
            var thisWeek = MobileUtil.ThisWeek();
            dteMTRQ_STDT.Date = thisWeek[0];
            dteMTRQ_ENDT.Date = thisWeek[1].AddDays(2);
            txtMtrq_No.Completed += TxtMtrq_No_Completed;
            
        }

        //요청번호 스캔이 끝날 때
        private void TxtMtrq_No_Completed(object sender, EventArgs e)
        {

            btnQryProc_Clicked(sender, e); //자료조회 후

            string mtrqbarcode = txtMtrq_No.Text;
            int istrue = 0;

            foreach (var item in viewModel.Items)
            {
                if (item.MTRQ_NO == mtrqbarcode)
                {
                    item.IsSelected = true;
                    istrue = 1;
                    viewModel.SelectedItem = item;
                    txtMtrq_No.Text = "";
                    txtMtrq_No.Focus();
                    Navigation.PushAsync(new MB190110Page(viewModel.SelectedItem));
                    //return;
                }
            }

            if (istrue == 0)
            {
                ShowErrBox("일치하는 요청번호가 없습니다.");
                txtMtrq_No.Text = "";
                txtMtrq_No.Focus();
                return;
            }

        }
         

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            viewModel.SelectedItem = listView.SelectedItem as MB190100;
            foreach (var item in viewModel.Items)
            {
                item.IsSelected = false;
            }
            // 단일선택
            viewModel.SelectedItem.IsSelected = true;
        }

        //전주
        protected void btnDatePrv_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteMTRQ_STDT.Date = thisWeek[0].AddDays(-7);
            dteMTRQ_ENDT.Date = thisWeek[1].AddDays(-5);
            txtMtrq_No.Focus();
        }

        //금주
        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteMTRQ_STDT.Date = thisWeek[0];
            dteMTRQ_ENDT.Date = thisWeek[1].AddDays(2);
            txtMtrq_No.Focus();
        }

        //차주
        protected void btnDateNxt_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteMTRQ_STDT.Date = thisWeek[0].AddDays(7);
            dteMTRQ_ENDT.Date = thisWeek[1].AddDays(9);
        }

        // 폼 콘트롤 초기화
        public override void InitControlAsync()
        {
            base.InitControlAsync();
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
            //txtMtrq_No.Focus();
        }

        // 재조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        // 확정
        protected void btnConfProc_Clicked(object sender, EventArgs e) // protected 아닌 async ??
        {

           if( !viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("요청번호를 선택하세요");
                return;
            }

            if (Runfile != "")
            {
                Task.Delay(1000);
                return;
            }

            Navigation.PushAsync(new MB190110Page(viewModel.SelectedItem));
            
        }

        // 자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
            if (dteMTRQ_STDT.Date.ToString("yyyy-MM-dd") == "")
            {
                dteMTRQ_STDT.Focus();
                return;
            }
            if (dteMTRQ_ENDT.Date.ToString("yyyy-MM-dd") == "")
            {
                dteMTRQ_ENDT.Focus();
                return;
            }

            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                viewModel.SelectedItem.MTRQ_STDT = dteMTRQ_STDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.MTRQ_ENDT = dteMTRQ_ENDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.LOT_NO = txtMtrq_No.Text;

                viewModel.LoadItemsCommand.Execute(null);
                if (viewModel.CntDBCOUNT == 0)
                {
                    DisplayAlert("정보", "자료가 없습니다", "확인");
                    txtMtrq_No.Text = "";
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("에러", ex.Message, "확인");
            }
            finally
            {
                IsBusy = false;
                txtMtrq_No.Focus();
            }
        }

        // 메인메뉴
        async void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                var result = await DisplayAlert("확인", "메인메뉴로 복귀하겠습니까?", "확인", "취소");
                if (result)
                {
                    Navigation.RemovePage(this);
                    await Navigation.PopAsync();
                    await Navigation.PushAsync(new MainMenuPage());
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }
    }
}
