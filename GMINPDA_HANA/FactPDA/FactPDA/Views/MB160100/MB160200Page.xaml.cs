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
    public partial class MB160200Page : BasePage
    {
        // 뷰모델 선언
        MB160200ViewModel viewModel;

        // 생성자
        public MB160200Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB160200ViewModel();

            // 리스트 선택 이벤트
            dteCHEK_YMD.DateSelected += DteCHEK_YMD_DateSelected;

            // Picker 이벤트
            picCHEK_CLS.SelectedIndexChanged += PicCHEK_CLS_SelectedIndexChanged;

            //초기값 설정
            dteCHEK_YMD.Date = DateTime.Now;
            picCHEK_CLS.SelectedIndex = 0;
        }

        //점검일자 선택 이벤트
        private void DteCHEK_YMD_DateSelected(object sender, DateChangedEventArgs e)
        {
            try
            {
                viewModel.SelectedItem = listView.SelectedItem as MB160200;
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

        //점검구분 선택 이벤트
        private void PicCHEK_CLS_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_CHEK_CLS = picCHEK_CLS.SelectedItem as CODEHELP_CODE;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        //점검일자 버튼 이벤트
        protected void btnDate_Clicked(object sender, EventArgs e)
        {
            try
            {
                var thisWeek = MobileUtil.ThisWeek();
                Button button = sender as Button;
                if (button.StyleId == "btnDATE_PRV")
                {
                    dteCHEK_YMD.Date = DateTime.Now.AddMonths(-1);
                }
                else if (button.StyleId == "btnDATE_NOW")
                {
                    dteCHEK_YMD.Date = DateTime.Now;
                }
                else if (button.StyleId == "btnDATE_CLS")
                {
                    picCHEK_CLS.SelectedIndex = -1;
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

        // 검사등록
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (dteCHEK_YMD.GetNullToEmpty() == string.Empty)
                {
                    ShowErrBox("점검일자를 선택하세요");
                    return;
                }
                if(picCHEK_CLS.SelectedItem == null)
                {
                    ShowErrBox("점검구분을 선택하세요");
                }

                viewModel.SelectedItem.CHEK_DT = dteCHEK_YMD.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.CHEK_CLS = viewModel.Selected_CHEK_CLS.ID.ToString();
                viewModel.SelectedItem.CHEK_CLS_NM = viewModel.Selected_CHEK_CLS.NM.ToString();

                var chek_cls = viewModel.Selected_CHEK_CLS.ID.ToString();

                switch (chek_cls)
                {
                    //case "10":      //이물관리 점검표
                    //    Navigation.PushAsync(new MB160110Page(viewModel.SelectedItem));
                    //    break;
                    //case "20":      //위생관리 점검표
                    //    Navigation.PushAsync(new MB160120Page(viewModel.SelectedItem));
                    //    break;
                    //case "30":      //중요관리점(CCP) 검증점검표
                    //    Navigation.PushAsync(new MB160130Page(viewModel.SelectedItem));
                    //    break;
                    case "40":      //중요관리점(CCP) 검증점검표
                        Navigation.PushAsync(new MB160140Page(viewModel.SelectedItem));
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
            // 점검구분
            if (viewModel.Selected_CHEK_CLS.ID == null || viewModel.Selected_CHEK_CLS.ID.GetNullToEmpty() == string.Empty)
            {
                Toast.ShortMessage("점검구분을 선택하세요");
                picCHEK_CLS.Focus();
                return;
            }
            //점검일자
            else if (dteCHEK_YMD.GetNullToEmpty() == string.Empty)
            {
                Toast.ShortMessage("점검일자를 선택하세요");
                dteCHEK_YMD.Focus();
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
                viewModel.SelectedItem.CHEK_DT = dteCHEK_YMD.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.CHEK_CLS = viewModel.Selected_CHEK_CLS.ID.ToString();
                viewModel.SelectedItem.CHEK_CLS_NM = viewModel.Selected_CHEK_CLS.NM.ToString();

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


