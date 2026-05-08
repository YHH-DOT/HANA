using FactPDA.Models;
using FactPDA.ViewModels;
using System;
using System.Collections.Generic;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace FactPDA.Views
{
    /// <summary>
    /// 방충방서 점검 등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 방충방서 점검 등록 메인
    public partial class MB180110Page : BasePage
    {
        // 뷰모델 선언
        MB180110ViewModel viewModel;
        

        // 생성자
        public MB180110Page()
        {
            InitializeComponent();
            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB180110ViewModel();

            // 점검항목 리스트 로드
            viewModel.ExecuteLoadItemsCommand();

            // 데이터조회
            btnQryProc_Clicked(null, null);
        }

        public MB180110Page(MB180100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB180110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // 데이터조회
            btnQryProc_Clicked(null, null);
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        // 조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        // 자료조회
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

        // 검사등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            DateTime dteWORK_DT = new DateTime(dteCHEK_DT.Date.Year, dteCHEK_DT.Date.Month, dteCHEK_DT.Date.Day);

            try
            {
                
                // 입력값 저장
                viewModel.SelectedItem.CHEK_DT = dteWORK_DT.ToString("yyyy-MM-dd"); 
                viewModel.SelectedItem.EQUI_CD = viewModel.SelectedItemMaster.EQUI_CD;
                viewModel.SelectedItem.PROC_SEQ = viewModel.SelectedItemMaster.PROC_SEQ;
                viewModel.SelectedItem.BUG1 = intBUG1.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG2 = intBUG2.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG3 = intBUG3.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG4 = intBUG4.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG5 = intBUG5.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG6 = intBUG6.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG7 = intBUG7.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG8 = intBUG8.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG9 = intBUG9.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG10 = intBUG10.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG11 = intBUG11.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG12 = intBUG12.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG13 = intBUG13.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG14 = intBUG14.Text.GetIntNullToZero();
                viewModel.SelectedItem.BUG15 = intBUG15.Text.GetIntNullToZero();

                //viewModel.SelectedItem.TRAP1 = intTRAP1.Text.GetIntNullToZero();
                //viewModel.SelectedItem.TRAP2 = intTRAP2.Text.GetIntNullToZero();
                //viewModel.SelectedItem.TRAP3 = intTRAP3.Text.GetIntNullToZero();
                //viewModel.SelectedItem.TRAP4 = intTRAP4.Text.GetIntNullToZero();
                //viewModel.SelectedItem.LIGHT = intLIGHT.Text.GetIntNullToZero();
                viewModel.SelectedItem.TRAP1 = rdoCHEK_TRAP1_O.IsToggled ? "10" : rdoCHEK_TRAP1_X.IsToggled ? "20" : "90";   //화면 O,X 에 라디오 버튼표시, O :10 저장, X: 20 저장  아무것도 선택안하면 90 저장
                viewModel.SelectedItem.TRAP2 = rdoCHEK_TRAP2_O.IsToggled ? "10" : rdoCHEK_TRAP2_X.IsToggled ? "20" : "90";   //화면 O,X 에 라디오 버튼표시, O :10 저장, X: 20 저장  아무것도 선택안하면 90 저장
                viewModel.SelectedItem.TRAP3 = rdoCHEK_TRAP3_O.IsToggled ? "10" : rdoCHEK_TRAP3_X.IsToggled ? "20" : "90";   //화면 O,X 에 라디오 버튼표시, O :10 저장, X: 20 저장  아무것도 선택안하면 90 저장
                viewModel.SelectedItem.TRAP4 = rdoCHEK_TRAP4_1.IsToggled ? "10" : 
                    rdoCHEK_TRAP4_2.IsToggled ? "20" : 
                    rdoCHEK_TRAP4_3.IsToggled ? "30" : "90";   
                //화면 1,2,3 에 라디오 버튼표시, 1 :10 저장, 2: 20 저장, 3: 30저장  아무것도 선택안하면 90 저장
                viewModel.SelectedItem.LIGHT = rdoCHEK_LIGHT_O.IsToggled ? "10" : rdoCHEK_LIGHT_X.IsToggled ? "20" : "90";   //화면 O,X 에 라디오 버튼표시, O :10 저장, X: 20 저장  아무것도 선택안하면 90 저장

                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB180100Page());
                }
                else
                {
                    ShowErrBox(viewModel.ErrMESSAGE);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }
        
        protected void OnRadioButtonToggled(object sender, EventArgs e)
        {
            RadioButtonEx radioButtonEx = sender as RadioButtonEx;
        }

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}

