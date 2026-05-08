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
    /// 생산실적등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 생산실적등록 메인
    public partial class MB090100Page : BasePage
    {
        // 뷰모델 선언
        MB090100ViewModel viewModel;

        // 생성자
        public MB090100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB090100ViewModel();

            // 초기값할당
            dteEIOB_DT.Date = DateTime.Now;
        }

        protected void btnFind_Clicked(object sender, EventArgs e)
        {
            try
            {
                var thisWeek = MobileUtil.ThisWeek();
                Button button = sender as Button;
                if (button.StyleId == "btnFIND_ITEM_CD")
                {
                    Navigation.PushAsync(new MB090110Page(viewModel.SelectedItem));
                }
                else if (button.StyleId == "btnFIND_VEND_NO")
                {
                    Navigation.PushAsync(new MB090120Page(viewModel.SelectedItem));
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                lblVEND_NO.Value = viewModel.SelectedItem.EIOB_VEND_NO.GetNullToEmpty();
                lblVEND_NM.Value = viewModel.SelectedItem.EIOB_VEND_NM.GetNullToEmpty();
                lblITEM_CD.Value = viewModel.SelectedItem.ITEM_CD.GetNullToEmpty();
                lblITEM_NM.Value = viewModel.SelectedItem.ITEM_NM.GetNullToEmpty();
                lblITEM_SIZE.Value = viewModel.SelectedItem.ITEM_SIZE.GetNullToEmpty();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        // 불량등록
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                lblVEND_NO.Value = "";
                lblVEND_NM.Value = "";
                lblITEM_CD.Value = "";
                lblITEM_NM.Value = "";
                lblITEM_SIZE.Value = "";
                lblEIOB_NO_SQ.Value = "";
                intINP_QTY.Text = "";
                txtREMK.Text = "";
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 특수처리(재고상세조회)
        protected void btnOthProc_Clicked(object sender, EventArgs e)
        {
            if (lblEIOB_NO_SQ.Value.GetNullToEmpty() != "")
            {
                ShowErrBox("입고처리후에 사진등록하세요");
                return;
            }
            Navigation.PushAsync(new MB090130Page(viewModel.SelectedItem));
        }

        // 실사등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 
            if (lblEIOB_NO_SQ.Value.GetNullToEmpty() != "")
            {
                Toast.LongMessage("이미 처리한 전표입니다. 초기화하고 작업하세요");
                return;
            }

            // 품목코드 검증
            if (lblITEM_CD.Value.GetNullToEmpty() == "")
            {
                Toast.ShortMessage("품목을 선택하세요");
                return;
            }

            // 거래처코드 검증
            if (lblVEND_NO.Value.GetNullToEmpty() == "")
            {
                Toast.ShortMessage("거래처를 선택하세요");
                return;
            }

            // 입력데이터 검증
            if (intINP_QTY.Text.GetNullToZero() == 0)
            {
                Toast.ShortMessage("수량을 입력하세요");
                intINP_QTY.Focus();
                return;
            }

            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {
                // 입력값 저장
                viewModel.SelectedItem.EIOB_DT = dteEIOB_DT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.EIOB_VEND_NO = lblVEND_NO.Value.GetNullToEmpty();
                viewModel.SelectedItem.ITEM_CD = lblITEM_CD.Value.GetNullToEmpty();
                viewModel.SelectedItem.QTY = Convert.ToDecimal(intINP_QTY.Text.Replace(",", ""));
                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();

                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    lblEIOB_NO_SQ.Value = viewModel.SelectedItem.EIOB_NO_SQ.GetNullToEmpty();
                    ShowMsgBox("정상처리했습니다.");
                    //Navigation.PopModalAsync();
                    //Navigation.RemovePage(this);
                    //Navigation.PushAsync(new MB080100Page());
                }
                else
                {
                    ShowErrBox("처리중 에러가 발생했습니다.");
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 닫기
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
