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
    /// 불량실적등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 불량실적등록 메인
    public partial class MB050130Page : BasePage
    {
        // 뷰모델 선언
        MB050130ViewModel viewModel;
        string strSHIF_CLS = "";
        string strBAD_QTY_STR_ALL = "";

        // 생성자
        public MB050130Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB050130ViewModel();

            // 불량코드 리스트 표시
            viewModel.ExecuteLoadItemsCommand();
        }

        public MB050130Page(MB050100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB050130ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;
            // 불량코드 리스트 표시
            viewModel.ExecuteLoadItemsCommand();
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

        async void OnSaveClicked(object sender, EventArgs e)
        {
            var answer = await DisplayAlert("확인", "저장하시겠습니까?", "확인", "취소");
            if (answer)
            {
                btnSavProc_Clicked(sender, e);
            }
            else return;
        }
        // 불량등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {
                strBAD_QTY_STR_ALL = "";
                decimal BAD_CNT = 0;
                decimal BAD_QTY = 0;
                foreach (var item in viewModel.Items)
                {
                    if (Decimal.TryParse(item.BAD_QTY_STR.Trim(), out BAD_QTY))
                    {
                        if (BAD_QTY > 0)
                        {
                            strBAD_QTY_STR_ALL += item.BAD_CD + ":" + item.BAD_QTY_STR + ",";
                            BAD_CNT++;
                        }
                    }
                }

                if (BAD_CNT == 0)
                {
                    ShowMsgBox("불량을 1건이상 등록하세요");
                    return;
                }

                // 입력값 저장
                viewModel.SelectedItem = new MB050130();
                viewModel.SelectedItem.PORD_NO = viewModel.SelectedItemMaster.PORD_NO; //발주번호
                viewModel.SelectedItem.PORD_SQ = viewModel.SelectedItemMaster.PORD_SQ; //발주순번
                viewModel.SelectedItem.VEND_NO = viewModel.SelectedItemMaster.PORD_VEND_NO; //거래처
                viewModel.SelectedItem.ITEM_CD = viewModel.SelectedItemMaster.ITEM_CD; //품목코드
                viewModel.SelectedItem.INP_DT = dteINP_DT.Date.ToString("yyyy-MM-dd"); //입고일자
                //viewModel.SelectedItem.ITEM_RV = viewModel.SelectedItemMaster.ITEM_RV;
                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty(); //비고
                viewModel.SelectedItem.BAD_QTY_STR_ALL = strBAD_QTY_STR_ALL;
                viewModel.SelectedItem.SHIF_CLS = strSHIF_CLS;

                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB050100Page());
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

