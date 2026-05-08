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
    /// 작업지시서조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 작업지시서조회 메인
    public partial class MB020100Page : BasePage
    {
        // 뷰모델 선언
        MB020100ViewModel viewModel;

        // 생성자
        public MB020100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB020100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;

            // Picker 이벤트
            picPROC_CD.SelectedIndexChanged += PicPROC_CD_SelectedIndexChanged;

            // 초기값할당
            var thisWeek = MobileUtil.ThisWeek();
            dtePDIR_STDT.Date = thisWeek[0].AddDays(-7);
            dtePDIR_ENDT.Date = thisWeek[1];
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            viewModel.SelectedItem = listView.SelectedItem as MB020100;
            foreach (var item in viewModel.Items)
            {
                item.IsSelected = false;
            }
            // 단일선택
            viewModel.SelectedItem.IsSelected = true;
        }

        // 공정 팝업
        private void PicPROC_CD_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewModel.Selected_PROC_CD = picPROC_CD.SelectedItem as CODEHELP_CODE;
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

        // 날짜버튼
        protected void btnDate_Clicked(object sender, EventArgs e)
        {
            try
            {
                var thisWeek = MobileUtil.ThisWeek();
                Button button = sender as Button;
                if (button.StyleId == "btnDATE_PRM")
                {
                    dtePDIR_STDT.Date = thisWeek[0].AddDays(-30);
                    dtePDIR_ENDT.Date = thisWeek[1];
                }
                else if (button.StyleId == "btnDATE_PRV")
                {
                    dtePDIR_STDT.Date = thisWeek[0].AddDays(-7);
                    dtePDIR_ENDT.Date = thisWeek[1];
                }
                else if (button.StyleId == "btnDATE_NOW")
                {
                    dtePDIR_STDT.Date = thisWeek[0];
                    dtePDIR_ENDT.Date = thisWeek[1];
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 작업자선택
        protected void btnGenProc_Clicked(object sender, EventArgs e)
        {
        }

        // 실적등록
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
        }

        // 불량등록
        protected void btnOthProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("작업지시서를 선택하세요");
                return;
            }
            Navigation.PushAsync(new MB020110Page(viewModel.SelectedItem));
        }

        // 자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
            // 공정코드
            if (viewModel.Selected_PROC_CD.ID == null || viewModel.Selected_PROC_CD.ID.ToString() == "")
            {
                picPROC_CD.Focus();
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
                // Picker는 연산이 안되므로
                DateTime dteWORK_STDT = new DateTime(dtePDIR_STDT.Date.Year, dtePDIR_STDT.Date.Month, dtePDIR_STDT.Date.Day);
                DateTime dteWORK_ENDT = new DateTime(dtePDIR_ENDT.Date.Year, dtePDIR_ENDT.Date.Month, dtePDIR_ENDT.Date.Day);

                // 전달변수정리
                viewModel.SelectedItem.PDIR_STDT = dteWORK_STDT.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.PDIR_ENDT = dteWORK_ENDT.ToString("yyyy-MM-dd");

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
