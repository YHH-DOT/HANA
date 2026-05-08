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
using Acr.UserDialogs;
using System.Threading.Tasks;
using System.IO;
using FactPDA.Interfaces;

using System.Net;



namespace FactPDA.Views
{
    /// <summary>
    /// 재고상세조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 재고상세조회 메인
    public partial class MB110110Page : BasePage
    {
        // 뷰모델 선언
        MB110110ViewModel viewModel;

        // 생성자
        public MB110110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB110110ViewModel();
            viewModel.LoadItemsCommand.Execute(null);
        }

        public MB110110Page(MB110100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB110110ViewModel();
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

        // 실사등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
        }

        protected async Task btnQryProc_Clicked(object sender, EventArgs e)
        {
            viewModel.LoadItemsCommand.Execute(null);
            var stream = new MemoryStream(viewModel.SelectedItem.QDC_DAT);
            //myImage.Source = ImageSource.FromStream(() => stream);
        }

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}
