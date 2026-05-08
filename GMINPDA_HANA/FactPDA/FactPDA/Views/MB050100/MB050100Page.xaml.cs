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
using System.Threading.Tasks;


namespace FactPDA.Views
{
    /// <summary>
    /// 발주조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 발주조회 메인
    public partial class MB050100Page : BasePage
    {
        // 뷰모델 선언
        MB050100ViewModel viewModel;

        string Runfile = "";

        // 생성자
        public MB050100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB050100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
            // 초기값할당
            var thisWeek = MobileUtil.ThisWeek();
            dteREQ_STDT.Date = thisWeek[0];
            dteREQ_ENDT.Date = thisWeek[1].AddDays(2);
            
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            viewModel.SelectedItem = listView.SelectedItem as MB050100;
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
            dteREQ_STDT.Date = thisWeek[0].AddDays(-7);
            dteREQ_ENDT.Date = thisWeek[1].AddDays(-5);
        }

        //금주
        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteREQ_STDT.Date = thisWeek[0];
            dteREQ_ENDT.Date = thisWeek[1].AddDays(2);
        }

        //차주
        protected void btnDateNxt_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteREQ_STDT.Date = thisWeek[0].AddDays(7);
            dteREQ_ENDT.Date = thisWeek[1].AddDays(9);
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
            Runfile = "";
        }

        // 재조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        // 일반처리
        protected void btnGenProc_Clicked(object sender, EventArgs e)
        {
        }

        // 특수처리(재고상세조회)
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("발주서를 선택하세요");
                return;
            }
            Navigation.PushAsync(new MB050110Page(viewModel.SelectedItem));
        }

        // 기타처리(입고처리)
        protected void btnOthProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("발주서를 선택하세요");
                return;
            }
            Navigation.PushAsync(new MB050120Page(viewModel.SelectedItem));
        }

        protected void btnBadProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("발주서를 선택하세요");
                return;
            }
            // 중복실행방지
            if (Runfile != "")
            {
                Task.Delay(1000);
                return;
            }
            Runfile = "read";
            Navigation.PushAsync(new MB050130Page(viewModel.SelectedItem));
        }

        // 자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
            if (dteREQ_STDT.Date.ToString("yyyy-MM-dd") == "")
            {
                dteREQ_STDT.Focus();
                return;
            }
            if (dteREQ_ENDT.Date.ToString("yyyy-MM-dd") == "")
            {
                dteREQ_ENDT.Focus();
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
                viewModel.SelectedItem.REQ_STDT = dteREQ_STDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.REQ_ENDT = dteREQ_ENDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.FIND_VEND_NM = txtVEND_NM.Text;
                viewModel.LoadItemsCommand.Execute(null);
                if (viewModel.CntDBCOUNT == 0)
                {
                    DisplayAlert("정보", "자료가 없습니다", "확인");
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("에러", ex.Message, "확인");
            }
            finally
            {
                IsBusy = false;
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
