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
    /// 재고조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 재고조회 메인
    public partial class MB070100Page : BasePage
    {
        // 뷰모델 선언
        MB070100ViewModel viewModel;

        // 생성자
        public MB070100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB070100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;

            // Picker 이벤트            
            picITEMM_CLS.SelectedIndexChanged += PicITEMM_CLS_SelectedIndexChanged;
            picWACD.SelectedIndexChanged += PicWACD_SelectedIndexChanged;

            // 초기값할당
            //dteINVN_YM.Date = DateTime.Now;
            //picITEMM_CLS.SelectedIndex = 0;
            //picWACD.SelectedIndex = 0;
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            viewModel.SelectedItem = listView.SelectedItem as MB070100;
            foreach (var item in viewModel.Items)
            {
                item.IsSelected = false;
            }
            // 단일선택
            viewModel.SelectedItem.IsSelected = true;
        }

        // 재고년월정리
        //protected void btnDate_Clicked(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        var thisWeek = MobileUtil.ThisWeek();
        //        Button button = sender as Button;
        //        if (button.StyleId == "btnDATE_PRV")
        //        {
        //            dteINVN_YM.Date = DateTime.Now.AddMonths(-1);
        //        }
        //        else if (button.StyleId == "btnDATE_NOW")
        //        {
        //            dteINVN_YM.Date = DateTime.Now;
        //        }
        //        else if (button.StyleId == "btnDATE_CLS")
        //        {
        //            picITEMM_CLS.SelectedIndex = -1;
        //            picWACD.SelectedIndex = -1;
        //            txtFIND_TEXT.Text = "";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex.Message);
        //    }
        //}


        // 품목구분 팝업
        private void PicITEMM_CLS_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.SelectedI_TEMM_CLS = picITEMM_CLS.SelectedItem as CODEHELP_CODE;
        }

        // 창고코드 팝업
        private void PicWACD_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_WACD = picWACD.SelectedItem as CODEHELP_CODE;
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
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("재고목록에서 품목코드를 선택하세요");
                return;
            }
            Navigation.PushAsync(new MB070110Page(viewModel.SelectedItem));
        }

        // 기타처리(재고실사등록)
        //protected void btnOthProc_Clicked(object sender, EventArgs e)
        //{
        //    if (!viewModel.SelectedItem.IsSelected)
        //    {
        //        ShowErrBox("재고목록에서 품목코드를 선택하세요");
        //        return;
        //    }
        //    Navigation.PushAsync(new MB070120Page(viewModel.SelectedItem));
        //}

        //자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
            if (picITEMM_CLS.SelectedIndex < 0)
            {
                Toast.ShortMessage("품목구분을 입력하세요");
                picITEMM_CLS.Focus();
                return;
            }

            if (picWACD.SelectedIndex < 0)
            {
                Toast.ShortMessage("창고코드를 입력하세요");
                picWACD.Focus();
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
                //viewModel.SelectedItem.INVN_YM = dteINVN_YM.Date.ToString("yyyy-MM");
                viewModel.SelectedItem.FIND_TEXT = txtFIND_TEXT.Text.GetNullToEmpty();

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
