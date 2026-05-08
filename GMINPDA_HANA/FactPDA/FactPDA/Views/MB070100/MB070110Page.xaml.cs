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
    /// 재고상세조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 재고상세조회 메인
    public partial class MB070110Page : BasePage
    {
        // 뷰모델 선언
        MB070110ViewModel viewModel;

        // 생성자
        public MB070110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB070110ViewModel();
        }

        public MB070110Page(MB070100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            // 뷰-뷰모델 바인딩
            viewModel = new MB070110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
            // 초기화
         
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            if (IsBusy)
                return;

            IsBusy = true;
            try
            {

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

        // 조회
        public override void ReFresh()
        {
            base.ReFresh();
        }


        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}
