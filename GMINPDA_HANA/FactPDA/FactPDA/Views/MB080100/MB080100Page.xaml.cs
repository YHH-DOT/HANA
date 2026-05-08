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
    /// 설비조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 설비조회 메인
    public partial class MB080100Page : BasePage
    {
        // 뷰모델 선언
        MB080100ViewModel viewModel;

        // 생성자
        public MB080100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB080100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;

            // Picker 이벤트
            picEQUI_CLS.SelectedIndexChanged += PicEQUI_CLS_SelectedIndexChanged;
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                viewModel.SelectedItem = listView.SelectedItem as MB080100;
                foreach (var item in viewModel.Items)
                {
                    item.IsSelected = false;
                }
                // 단일선택
                viewModel.SelectedItem.IsSelected = true;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 설비구분팝업
        private void PicEQUI_CLS_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_EQUI_CLS = picEQUI_CLS.SelectedItem as CODEHELP_CODE;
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

        // 작업자선택
        protected void btnGenProc_Clicked(object sender, EventArgs e)
        {
            try
            {
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 불량등록
        protected void btnOthProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!viewModel.SelectedItem.IsSelected)
                {
                    ShowErrBox("해당설비를 선택하세요");
                    return;
                }
                Navigation.PushAsync(new MB080110Page(viewModel.SelectedItem));
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 검사등록
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!viewModel.SelectedItem.IsSelected)
                {
                    ShowErrBox("해당설비를 선택하세요");
                    return;
                }
                Navigation.PushAsync(new MB080120Page(viewModel.SelectedItem));
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
            // 설비분류
            if (viewModel.Selected_EQUI_CLS.ID == null || viewModel.Selected_EQUI_CLS.ID.ToString() == "")
            {
                Toast.ShortMessage("설비코드를 선택하세요");
                picEQUI_CLS.Focus();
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
                viewModel.Selected_EQUI_NM = txtEQUI_NM.Text.GetNullToEmpty();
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


