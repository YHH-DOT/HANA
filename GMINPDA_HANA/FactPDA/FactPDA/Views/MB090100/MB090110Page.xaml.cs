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
    public partial class MB090110Page : BasePage
    {
        // 뷰모델 선언
        MB090110ViewModel viewModel;

        // 생성자
        public MB090110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB090110ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
        }

        public MB090110Page(MB090100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB090110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;

            // 콤보초기화
            //rdoITEMM_CLS_1.IsToggled = true;

        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            // 복수선택
            viewModel.SelectedItem = listView.SelectedItem as MB090110;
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
            if (txtFIND_TEXT.Text.GetNullToEmpty() == "")
            {
                Toast.ShortMessage("검색어를 입력하세요");
                txtFIND_TEXT.Focus();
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
                //viewModel.SelectedItem.ITEMM_CLS = rdoITEMM_CLS_1.IsToggled == true ? rdoITEMM_CLS_1.StyleId.GetNullToEmpty() : rdoITEMM_CLS_2.StyleId.GetNullToEmpty();
                viewModel.SelectedItem.ITEMM_CLS = "40";    // 품목구분 40:고객자산
                viewModel.SelectedItem.FIND_TEXT = txtFIND_TEXT.Text.GetNullToEmpty();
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
            viewModel.SelectedItem = listView.SelectedItem as MB090110;
            foreach (var item in viewModel.Items)
            {
                if (item.IsSelected)
                {
                    viewModel.SelectedItemMaster.ITEM_CD = item.ITEM_CD;
                    viewModel.SelectedItemMaster.ITEM_NM = item.ITEM_NM;
                    viewModel.SelectedItemMaster.ITEM_SIZE = item.ITEM_SIZE;

                    viewModel.SelectedItemMaster.EIOB_VEND_NO = item.OBT_CUST_NO;   //품목코드에 정의된 업체
                    viewModel.SelectedItemMaster.EIOB_VEND_NM = item.OBT_CUST_NM;   //품목코드에 정의된 업체
                }
            }
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}
