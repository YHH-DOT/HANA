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
    public partial class MB070120Page : BasePage
    {
        // 뷰모델 선언
        MB070120ViewModel viewModel;

        // 생성자
        public MB070120Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB070120ViewModel();
            viewModel.LoadItemsCommand.Execute(null);
        }

        public MB070120Page(MB070100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB070120ViewModel();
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
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {
                if (inpJQTY.Text == null)
                {
                    Toast.ShortMessage("수량을 입력하세요");
                    inpJQTY.Focus();
                    return;
                }

                string trsCHEK_DT = new DateTime(dteCHEK_DT.Date.Year, dteCHEK_DT.Date.Month, dteCHEK_DT.Date.Day).ToString("yyyy-MM-dd");

                // 입력값 저장
                viewModel.SelectedItem.CHEK_DT = trsCHEK_DT;
                viewModel.SelectedItem.JQTY = inpJQTY.Text.GetNullToZero();
                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB070100Page());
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
