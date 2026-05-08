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
    /// 작업자선택
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 작업자선택 메인
    public partial class MB090120Page : BasePage
    {
        // 뷰모델 선언
        MB090120ViewModel viewModel;

        // 생성자
        public MB090120Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB090120ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
        }

        public MB090120Page(MB090100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB090120ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            // 복수선택
            viewModel.SelectedItem = listView.SelectedItem as MB090120;
            if (viewModel.SelectedItem.IsSelected)
            {
                viewModel.SelectedItem.IsSelected = false;
            }
            else
            {
                viewModel.SelectedItem.IsSelected = true;
            }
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
            if (txtVEND_NM.Text.GetNullToEmpty() == "")
            {
                Toast.ShortMessage("검색어를 입력하세요");
                txtVEND_NM.Focus();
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
                viewModel.SelectedItem.FIND_VEND_NM = txtVEND_NM.Text.GetNullToEmpty();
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

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            // 선택값 정리
            viewModel.SelectedItem = listView.SelectedItem as MB090120;
            foreach (var item in viewModel.Items)
            {
                if (item.IsSelected)
                {
                    viewModel.SelectedItemMaster.EIOB_VEND_NO = item.VEND_NO;
                    viewModel.SelectedItemMaster.EIOB_VEND_NM = item.VEND_NM;
                }
            }
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}
