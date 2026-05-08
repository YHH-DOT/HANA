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
    public partial class MB010120Page : BasePage
    {
        // 뷰모델 선언
        MB010120ViewModel viewModel;
        string strSHIF_CLS = "";

        // 생성자
        public MB010120Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB010120ViewModel();
        }

        public MB010120Page(MB010100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB010120ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
            lblEMP_NM.Value = GlobalVar.SelectedEMP_NM;
            rdoSHIFT_CLS_1.IsToggled = true;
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
            if (args.Value)
            {
                strSHIF_CLS = ((RadioButtonEx)sender).StyleId;
            }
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
        // 실적등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {
                // 입력데이터 검증
                if (Convert.ToDecimal(intSGOD_QTY.Text.Replace(",", "")) == 0)
                {
                    ShowMsgBox("수량을 입력하세요");
                    intSGOD_QTY.Focus();
                    return;
                }

                // 입력값 저장
                viewModel.SelectedItem = new MB010120();
                viewModel.SelectedItem.PDIR_NO = viewModel.SelectedItemMaster.PDIR_NO;
                viewModel.SelectedItem.PDIR_SQ = viewModel.SelectedItemMaster.PDIR_SQ;
                viewModel.SelectedItem.OUT_PROC_CD  = viewModel.SelectedItemMaster.PROC_CD;
                viewModel.SelectedItem.WORK_EMP_NO_ALL = GlobalVar.SelectedEMP_NO;
                viewModel.SelectedItem.WORK_DT = dteProcData.Date.ToString("yyyy-MM-dd"); 
                viewModel.SelectedItem.GOD_QTY = Convert.ToDecimal(intSGOD_QTY.Text.Replace(",", ""));
                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();
                viewModel.SelectedItem.SHIF_CLS = strSHIF_CLS;


                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");                    
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();
                    Navigation.PushAsync(new MB010100Page());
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

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }
    }
}
