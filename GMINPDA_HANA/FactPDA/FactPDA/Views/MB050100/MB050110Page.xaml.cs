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
    /// 생산실적등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 생산실적등록 메인
    public partial class MB050110Page : BasePage
    {
        // 뷰모델 선언
        MB050110ViewModel viewModel;

        // 생성자
        public MB050110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB050110ViewModel();

            // Picker 이벤트
            picTRANS_CD.SelectedIndexChanged += PicTRANS_CD_SelectedIndexChanged;
            picWACD.SelectedIndexChanged += PicWACD_SelectedIndexChanged;
            picWACD2.SelectedIndexChanged += PicWACD_SelectedIndexChanged2;


        }


        public MB050110Page(MB050100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB050110ViewModel();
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

        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
        }

        // 주간야간구분 이벤트
        protected void OnRadioButtonToggled(object sender, ToggledEventArgs args)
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
        // 실사등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {                
                // 입력데이터 검증
                if (intINP_QTY.Text == null)
                {
                    Toast.ShortMessage("수량을 입력하세요");
                    intINP_QTY.Focus();
                    return;
                }

                if (viewModel.Selected_WACD.ID == null)
                {
                    Toast.ShortMessage("입고창고를 선택하세요");
                    return;
                }

                // 입력값 저장
                viewModel.SelectedItem.PORD_NO = viewModel.SelectedItemMaster.PORD_NO;
                viewModel.SelectedItem.PORD_SQ = viewModel.SelectedItemMaster.PORD_SQ;
                viewModel.SelectedItem.EIOB_DT = dteEIOB_DT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.ITEM_CD = viewModel.SelectedItemMaster.ITEM_CD;
                //viewModel.SelectedItem.ITEM_RV = viewModel.SelectedItemMaster.ITEM_RV;
                viewModel.SelectedItem.VEND_NO = viewModel.SelectedItemMaster.PORD_VEND_NO;
                viewModel.SelectedItem.INP_QTY = Convert.ToDecimal(intINP_QTY.Text.Replace(",", ""));
                viewModel.SelectedItem.WACD = viewModel.Selected_WACD.ID.ToString();
                viewModel.SelectedItem.WACD_NM = viewModel.Selected_WACD.NM.ToString();
                viewModel.SelectedItem.WACD2 = viewModel.Selected_WACD2.ID.ToString();
                viewModel.SelectedItem.WACD_NM2 = viewModel.Selected_WACD2.NM.ToString();
                viewModel.SelectedItem.TEMPERATURE = Convert.ToDecimal(intTEMPERATURE.Text);
                viewModel.SelectedItem.TRANS_CD = viewModel.Selected_TRANS_CD.ID;
                viewModel.SelectedItem.TRANS_CD_NM = viewModel.Selected_TRANS_CD.NM;

                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();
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
                    if (viewModel.msg != null)
                    {
                        ShowErrBox(viewModel.msg);
                    }
                    else
                    {
                        ShowErrBox("처리중 에러가 발생했습니다.");
                    }
                }
              
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        //창고코드 선택 이벤트
        private void PicWACD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_WACD = picWACD.SelectedItem as CODEHELP_CODE;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        //창고코드 선택 이벤트
        private void PicWACD_SelectedIndexChanged2(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_WACD2 = picWACD2.SelectedItem as CODEHELP_CODE;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        //운송방법 선택 이벤트
        private void PicTRANS_CD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_TRANS_CD = picTRANS_CD.SelectedItem as CODEHELP_CODE;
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
