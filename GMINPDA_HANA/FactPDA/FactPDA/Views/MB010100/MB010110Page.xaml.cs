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
    public partial class MB010110Page : BasePage
    {
        // 뷰모델 선언
        MB010110ViewModel viewModel;

        // 생성자
        public MB010110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB010110ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
        }

        public MB010110Page(MB010100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB010110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;

            // 데이터조회
            btnQryProc_Clicked(null, null);
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            // 복수선택
            viewModel.SelectedItem = listView.SelectedItem as MB010110;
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

        // 초기화
        async void btnOthProc_Clicked(object sender, EventArgs e)
        {
            var result = await DisplayAlert("확인", "선택자료를 초기화하겠습니까?", "확인", "취소");
            if (result)
            {
                foreach (var item in viewModel.Items)
                {
                    item.IsSelected = false;
                }
            }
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

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            GlobalVar.SelectedEMP_NO = "";
            GlobalVar.SelectedEMP_NM = "";

            // 선택값 정리
            viewModel.SelectedItem = listView.SelectedItem as MB010110;
            foreach (var item in viewModel.Items)
            {
                if (item.IsSelected)
                {
                    GlobalVar.SelectedEMP_NO += item.EMP_NO + ",";
                    GlobalVar.SelectedEMP_NM += item.EMP_NM + ",";
                }
            }
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();           
        }
    }
}
