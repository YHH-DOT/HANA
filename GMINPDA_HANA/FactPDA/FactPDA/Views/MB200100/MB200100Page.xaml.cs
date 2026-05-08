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
    /// 수입검사현황
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 메인
    public partial class MB200100Page : BasePage
    {
        // 뷰모델 선언
        MB200100ViewModel viewModel;

        // 생성자
        public MB200100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB200100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;


            // 초기값할당
            var thisWeek = MobileUtil.ThisWeek();
            dtePORD_STDT.Date = thisWeek[0].AddDays(-7);
            dtePORD_ENDT.Date = thisWeek[1];

        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            viewModel.SelectedItem = listView.SelectedItem as MB200100;
            foreach (var item in viewModel.Items)
            {
                item.IsSelected = false;
            }
            // 단일선택
            viewModel.SelectedItem.IsSelected = true;
        }

        // 발주일자 정리
        protected void btnDate_Clicked(object sender, EventArgs e)
        {
            try
            {
                var thisWeek = MobileUtil.ThisWeek();
                Button button = sender as Button;
                if (button.StyleId == "btnDATE_PRV")
                {
                    dtePORD_STDT.Date = thisWeek[0].AddDays(-7);
                    dtePORD_ENDT.Date = thisWeek[1].AddDays(-5);
                }
                else if (button.StyleId == "btnDATE_NOW")
                {
                    dtePORD_STDT.Date = thisWeek[0];
                    dtePORD_ENDT.Date = thisWeek[1].AddDays(2);
                }
                else if (button.StyleId == "btnDATE_NXT")
                {
                    dtePORD_STDT.Date = thisWeek[0].AddDays(7);
                    dtePORD_ENDT.Date = thisWeek[1].AddDays(9);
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

        // 특수처리(수입검사 상세조회)
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!viewModel.SelectedItem.IsSelected)
                {
                    ShowErrBox("발주서를 선택하세요");
                    return;
                }

                //viewModel.SelectedItem.PORD_NO = PORD_NO.ToString();
                viewModel.SelectedItem.PORD_STDT = dtePORD_STDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.PORD_ENDT = dtePORD_ENDT.Date.ToString("yyyy-MM-dd");

                Navigation.PushAsync(new MB200110Page(viewModel.SelectedItem));

            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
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
                DateTime dteWORK_STDT = new DateTime(dtePORD_STDT.Date.Year, dtePORD_STDT.Date.Month, dtePORD_STDT.Date.Day);
                DateTime dteWORK_ENDT = new DateTime(dtePORD_ENDT.Date.Year, dtePORD_ENDT.Date.Month, dtePORD_ENDT.Date.Day);

                // 전달변수정리
                viewModel.SelectedItem.PORD_STDT = dteWORK_STDT.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.PORD_ENDT = dteWORK_ENDT.ToString("yyyy-MM-dd");
                //viewModel.SelectedItem.PORD_TITLE = txtPORD_TITLE.Text.GetNullToEmpty(); //검색어안씀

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
