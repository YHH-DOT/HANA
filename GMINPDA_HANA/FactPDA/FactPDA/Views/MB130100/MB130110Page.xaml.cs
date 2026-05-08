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
    public partial class MB130110Page : BasePage
    {
        // 뷰모델 선언
        MB130110ViewModel viewModel;

        // 생성자
        public MB130110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB130110ViewModel();
        }

        public MB130110Page(MB130100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB130110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;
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

        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
        }

        // 주간야간구분 이벤트
        protected void OnRadioButtonToggled(object sender, ToggledEventArgs args)
        {
        }

        // 실사등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {
                // 입력데이터 검증
                if (intINP_QTY.Text == null)
                {
                    Toast.ShortMessage("수량을 입력하세요");
                    intINP_QTY.Focus();
                    return;
                }

                // 입력값 저장
                viewModel.SelectedItem.PORD_NO = viewModel.SelectedItemMaster.PORD_NO;
                viewModel.SelectedItem.PORD_SQ = viewModel.SelectedItemMaster.PORD_SQ;
                viewModel.SelectedItem.EIOB_DT = dteEIOB_DT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.ITEM_CD = viewModel.SelectedItemMaster.ITEM_CD;
                viewModel.SelectedItem.VEND_NO = viewModel.SelectedItemMaster.PORD_VEND_NO;
                viewModel.SelectedItem.INP_QTY = Convert.ToDecimal(intINP_QTY.Text.Replace(",", ""));
                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();

                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB130100Page());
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
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}
