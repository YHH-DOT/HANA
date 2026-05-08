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
    /// 공지사항 상세조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 공지사항 상세조회 메인
    public partial class MB170110Page : BasePage
    {
        // 뷰모델 선언
        MB170110ViewModel viewModel;

        // 생성자
        public MB170110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB170110ViewModel();
        }

        public MB170110Page(MB170100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            // 뷰-뷰모델 바인딩
            viewModel = new MB170110ViewModel();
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


        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}
