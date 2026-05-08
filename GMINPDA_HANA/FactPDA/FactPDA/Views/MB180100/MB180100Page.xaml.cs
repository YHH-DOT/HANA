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
    /// 방충방서점검표 등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    //  방충방서점검표 등록 메인
    public partial class MB180100Page : BasePage
    {
        // 뷰모델 선언
        MB180100ViewModel viewModel;

        // 생성자
        public MB180100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB180100ViewModel();

            // Picker 이벤트
            picPROC_SEQ.SelectedIndexChanged += picPROC_SEQ_SelectedIndexChanged;

            //초기값 설정
            picPROC_SEQ.SelectedIndex = 0;
        }

        //점검일자 선택 이벤트
        private void DteCHEK_YMD_DateSelected(object sender, DateChangedEventArgs e)
        {
            try
            {
                viewModel.SelectedItem = listView.SelectedItem as MB180100;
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

        //설비위치 선택 이벤트
        private void picPROC_SEQ_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_PROC_SEQ = picPROC_SEQ.SelectedItem as CODEHELP_CODE;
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
                //Validation Check , 설비위치
                if(picPROC_SEQ.SelectedItem == null)
                {
                    DisplayAlert("정보", "설비위치를 선택해주세요.", "확인");                    
                    return;
                }
                else
                { 
                    viewModel.SelectedItem.PROC_SEQ = viewModel.Selected_PROC_SEQ.ID.ToString();
                    viewModel.SelectedItem.PROC_SEQ_NM = viewModel.Selected_PROC_SEQ.NM.ToString();
                }
                //Validation Check , 설비
                if (viewModel.SelectedItem.EQUI_CD == null)
                {
                    DisplayAlert("정보", "자료 조회 후 설비를 선택해주세요.", "확인");
                    return;
                }
                else
                {
                    Navigation.PushAsync(new MB180110Page(viewModel.SelectedItem));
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
            if (viewModel.Selected_PROC_SEQ.ID == null || viewModel.Selected_PROC_SEQ.ID.GetNullToEmpty() == string.Empty)
            {
                Toast.ShortMessage("설비위치를 선택하세요");
                picPROC_SEQ.Focus();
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
                viewModel.SelectedItem.PROC_SEQ = viewModel.Selected_PROC_SEQ.ID.ToString();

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


