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
    /// 구매입고_4
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 구매입고_4 메인
    public partial class MB130100Page : BasePage
    {
        // 뷰모델 선언
        MB130100ViewModel viewModel;

        // 생성자
        public MB130100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB130100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
            // 초기값할당
            var thisWeek = MobileUtil.ThisWeek();
            dteOrder_STDT.Date = thisWeek[0];
            dteOrder_ENDT.Date = thisWeek[1].AddDays(2);
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                viewModel.SelectedItem = listView.SelectedItem as MB130100;
                foreach (var item in viewModel.Items)
                {
                    item.IsSelected = false;
                }
                // 단일선택
                viewModel.SelectedItem.IsSelected = true;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 재고년월 팝업
        void dteProcData_DateSelected(object sender, DateChangedEventArgs e)
        {
            try
            {
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }
        
        // 폼 콘트롤 초기화
        public override void InitControlAsync()
        {
            base.InitControlAsync();
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        // 재조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        // 작업자선택
        protected void btnGenProc_Clicked(object sender, EventArgs e)
        {
            try
            {
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 실적등록
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            try
            {
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 불량등록
        protected void btnOthProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!viewModel.SelectedItem.IsSelected)
                {
                    ShowErrBox("작업지시서를 선택하세요");
                    return;
                }
                //Navigation.PushAsync(new MB140110Page(viewModel.SelectedItem));
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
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
                viewModel.SelectedItem.Order_STDT = dteOrder_STDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.Order_ENDT = dteOrder_ENDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.FIND_VEND_NM = txtVEND_NM.Text;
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

        // 메인메뉴
        public void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                Navigation.RemovePage(this);
                Navigation.PopModalAsync();                
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }
    }
}