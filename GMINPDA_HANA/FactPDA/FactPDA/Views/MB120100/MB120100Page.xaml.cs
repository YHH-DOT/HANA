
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
    /// 구매입고(나)
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 재고조회 메인
    public partial class MB120100Page : BasePage

    {
        // 뷰모델 선언
        MB120100ViewModel viewModel;

        // 생성자
        public MB120100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB120100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;

            //// Picker 이벤트
            //picLINE_CLS.SelectedIndexChanged += PicLINE_CLS_SelectedIndexChanged;
            //picPROC_CD.SelectedIndexChanged += PicPROC_CD_SelectedIndexChanged;

            var thisWeek = MobileUtil.ThisWeek();
            dtePORD_STDT.Date = thisWeek[0];
            dtePORD_ENDT.Date = thisWeek[1].AddDays(2);
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            try
            {
                viewModel.SelectedItem = listView.SelectedItem as MB120100;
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

        //// 라인 팝업
        //private void PicLINE_CLS_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        //viewModel.Selected_LINE_CLS = picLINE_CLS.SelectedItem as CODEHELP_CODE;
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex.Message);
        //    }
        //}

        //// 창고코드 팝업
        //private void PicPROC_CD_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        //viewModel.Selected_PROC_CD = picPROC_CD.SelectedItem as CODEHELP_CODE;
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowErrBox(ex.Message);
        //    }
        //}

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

        // 입고등록
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!viewModel.SelectedItem.IsSelected)
                {
                    ShowErrBox("작업지시서를 선택하세요");
                    return;
                }
                Navigation.PushAsync(new MB120110Page(viewModel.SelectedItem));
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 사진등록
        protected void btnOthProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!viewModel.SelectedItem.IsSelected)
                {
                    ShowErrBox("작업지시서를 선택하세요");
                    return;
                }
                Navigation.PushAsync(new MB120110Page(viewModel.SelectedItem));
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
                viewModel.SelectedItem.PORD_STDT = dtePORD_STDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.PORD_ENDT = dtePORD_ENDT.Date.ToString("yyyy-MM-dd");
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