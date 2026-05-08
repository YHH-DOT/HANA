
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
    /// 구매입고등록(나)
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 구매입고등록(나) 메인
    public partial class MB120110Page : BasePage
    {
        // 뷰모델 선언
        MB120110ViewModel viewModel;
        string strCHEK_COD_ALL = "";

        //생성자
        //public MB120110page()
        //{
        //    initializecomponent();

        //    // 뷰-뷰모델 바인딩
        //    bindingcontext = viewmodel = new mb120110viewmodel();

        //    불량코드 리스트 표시
        //    viewmodel.executeloaditemscommand();

        //    // 리스트 선택 이벤트
        //    //listview.itemselected += list_itemselected;

        //    // 데이터조회
        //    btnqryproc_clicked(null, null);
        //}

        public MB120110Page(MB120100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB120110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // 리스트 선택 이벤트
            //listView.ItemSelected += List_ItemSelected;

            // 데이터조회
        //    btnQryProc_Clicked(null, null);
        //    dteCHEK_DT_DATE.Date = DateTime.Now;
        //    tmeCHEK_DT_TIME.Time = DateTime.Now.TimeOfDay;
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


        // 주간야간구분 이벤트
        protected void OnRadioButtonToggled(object sender, ToggledEventArgs args)
        {
            try
            {
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 초기화
        async void btnOthProc_Clicked(object sender, EventArgs e)
        {
            try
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
                viewModel.LoadItemsCommand.Execute(null);
                if (viewModel.CntDBCOUNT == 0)
                {
                    ShowMsgBox("자료가 없습니다");
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        // 검사등록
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

                // 입력값 저장
                viewModel.SelectedItem.PORD_NO = viewModel.SelectedItemMaster.PORD_NO;
                viewModel.SelectedItem.PORD_SQ = viewModel.SelectedItemMaster.PORD_SQ;
                viewModel.SelectedItem.EIOB_DT = dteEIOB_DT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.ITEM_CD = viewModel.SelectedItemMaster.ITEM_CD;
                viewModel.SelectedItem.VEND_NO = viewModel.SelectedItemMaster.PORD_VEND_NO;
                viewModel.SelectedItem.INP_QTY = Convert.ToDecimal(intINP_QTY.Text.Replace(",", ""));
                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();

                //저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB120100Page());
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