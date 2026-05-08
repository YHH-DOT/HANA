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

namespace FactPDA.Views
{
    /// <summary>
    /// 모바일 공지사항
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 재고조회 메인
    public partial class MB170100Page : BasePage
    {
        // 뷰모델 선언
        MB170100ViewModel viewModel;

        // 생성자
        public MB170100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB170100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;


            // 초기값할당
            var thisWeek = MobileUtil.ThisWeek();
            dteNOTI_STDT.Date = thisWeek[0].AddDays(-7);
            dteNOTI_ENDT.Date = thisWeek[1];

        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            viewModel.SelectedItem = listView.SelectedItem as MB170100;
            foreach (var item in viewModel.Items)
            {
                item.IsSelected = false;
            }
            // 단일선택
            viewModel.SelectedItem.IsSelected = true;
        }

        // 게시일자 정리
        protected void btnDate_Clicked(object sender, EventArgs e)
        {
            try
            {
                var thisWeek = MobileUtil.ThisWeek();
                Button button = sender as Button;
                if (button.StyleId == "btnDATE_PRV")
                {
                    dteNOTI_STDT.Date = thisWeek[0].AddDays(-7);
                    dteNOTI_ENDT.Date = thisWeek[1].AddDays(-5);
                }
                else if (button.StyleId == "btnDATE_NOW")
                {
                    dteNOTI_STDT.Date = thisWeek[0];
                    dteNOTI_ENDT.Date = thisWeek[1].AddDays(2);
                }
                else if (button.StyleId == "btnDATE_NXT")
                {
                    dteNOTI_STDT.Date = thisWeek[0].AddDays(7);
                    dteNOTI_ENDT.Date = thisWeek[1].AddDays(9);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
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

        // 특수처리(공지사항 상세조회)
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("공지사항을 선택하세요");
                return;
            }
            Navigation.PushAsync(new MB170110Page(viewModel.SelectedItem));
        }

        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                DateTime dteWORK_STDT = new DateTime(dteNOTI_STDT.Date.Year, dteNOTI_STDT.Date.Month, dteNOTI_STDT.Date.Day);
                DateTime dteWORK_ENDT = new DateTime(dteNOTI_ENDT.Date.Year, dteNOTI_ENDT.Date.Month, dteNOTI_ENDT.Date.Day);

                // 전달변수정리
                viewModel.SelectedItem.NOTI_STDT = dteWORK_STDT.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.NOTI_ENDT = dteWORK_ENDT.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.NOTI_TITLE = txtNOTI_TITLE.Text.GetNullToEmpty();

                // 자료조회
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
