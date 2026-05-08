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
    /// 재고조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 재고조회 메인
    public partial class MB110100Page : BasePage
    {
        // 뷰모델 선언
        MB110100ViewModel viewModel;

        // 생성자
        public MB110100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB110100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            viewModel.SelectedItem = listView.SelectedItem as MB110100;
            foreach (var item in viewModel.Items)
            {
                item.IsSelected = false;
            }
            // 단일선택
            viewModel.SelectedItem.IsSelected = true;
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

        // 특수처리(재고상세조회)
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
        }

        // 기타처리(재고실사등록)
        protected void btnOthProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("재고목록에서 품목코드를 선택하세요");
                return;
            }
            Navigation.PushAsync(new MB110110Page(viewModel.SelectedItem));
        }

        protected async Task btnQryProc_Clicked(object sender, EventArgs e)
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
                viewModel.SelectedItem.FIND_TEXT = txtFIND_TEXT.Text.GetNullToEmpty();

                // 자료조회
                using (UserDialogs.Instance.Loading("Loading..."))
                {
                    await Task.Run(() =>
                    {
                        viewModel.LoadItemsCommand.Execute(null);
                    });
                }
                if (viewModel.CntDBCOUNT == 0)
                {
                    await DisplayAlert("정보", "자료가 없습니다", "확인");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("에러", ex.Message, "확인");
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
