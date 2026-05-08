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
    public partial class MB080120Page : BasePage
    {
        // 뷰모델 선언
        MB080120ViewModel viewModel;
        string strCHEK_ITEM_CD_ALL = "";

        // 생성자
        public MB080120Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB080120ViewModel();

            // 불량코드 리스트 표시
            viewModel.ExecuteLoadItemsCommand();

            // 데이터조회
            btnQryProc_Clicked(null, null);
        }

        public MB080120Page(MB080100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB080120ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // 리스트 선택 이벤트
            //listView.ItemSelected += List_ItemSelected;

            // 데이터조회
            btnQryProc_Clicked(null, null);
            dteCHEK_DT_DATE.Date = DateTime.Now;
            tmeCHEK_DT_TIME.Time = DateTime.Now.TimeOfDay;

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
            dteCHEK_DT_DATE.Date = DateTime.Now;
            tmeCHEK_DT_TIME.Time = DateTime.Now.TimeOfDay;
        }

        // 주간야간구분 이벤트
        protected void OnRadioButtonToggled(object sender, ToggledEventArgs args)
        {
            /*
            if (args.Value)
            {
                XX = ((RadioButtonEx)sender).StyleId;
            }
            */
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
        async void OnSaveClicked(object sender, EventArgs e)
        {
            var answer = await DisplayAlert("확인", "저장하시겠습니까?", "확인", "취소");
            if (answer)
            {
                btnSavProc_Clicked(sender, e);
            }
            else return;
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
                strCHEK_ITEM_CD_ALL = "";
                int CHEK_CNT = 0;
                foreach (var item in viewModel.Items)
                {
                    if (item.rdoCHEK_CLS_1.GetBoolNullToFalse())
                        strCHEK_ITEM_CD_ALL += item.CHEK_ITEM_CD + ':' + "10" + ':' + item.REMK_SUB.GetNullToEmpty() + ',';
                    else if (item.rdoCHEK_CLS_2.GetBoolNullToFalse())
                        strCHEK_ITEM_CD_ALL += item.CHEK_ITEM_CD + ':' + "20" + ':' + item.REMK_SUB.GetNullToEmpty() + ',';
                    else if (item.rdoCHEK_CLS_3.GetBoolNullToFalse())
                        strCHEK_ITEM_CD_ALL += item.CHEK_ITEM_CD + ':' + "30" + ':' + item.REMK_SUB.GetNullToEmpty() + ',';
                    else if (item.rdoCHEK_CLS_4.GetBoolNullToFalse())
                        strCHEK_ITEM_CD_ALL += item.CHEK_ITEM_CD + ':' + "90" + ':' + item.REMK_SUB.GetNullToEmpty() + ',';
                    else
                        strCHEK_ITEM_CD_ALL += item.CHEK_ITEM_CD + ':' + "90" + ':' + item.REMK_SUB.GetNullToEmpty() + ',';

                    CHEK_CNT++;
                }

                if (CHEK_CNT == 0)
                {
                    ShowMsgBox("검사를 1건이상 등록하세요");
                    return;
                }
                //dteCHEK_DT_DATE.Date = DateTime.Now;
                //tmeCHEK_DT_TIME.Time = DateTime.Now.TimeOfDay;

                string dteCHEK_DT = new DateTime(dteCHEK_DT_DATE.Date.Year, dteCHEK_DT_DATE.Date.Month, dteCHEK_DT_DATE.Date.Day,
                                                 tmeCHEK_DT_TIME.Time.Hours, tmeCHEK_DT_TIME.Time.Minutes, 0).ToString("yyyy-MM-dd HH:mm:ss");

                // 입력값 저장
                viewModel.SelectedItem.EQUI_CD = viewModel.SelectedItemMaster.EQUI_CD;
                viewModel.SelectedItem.CHEK_DT = dteCHEK_DT;
                viewModel.SelectedItem.CSEE_DT = dteCHEK_DT;
                viewModel.SelectedItem.CHEK_ITEM_CD_ALL = strCHEK_ITEM_CD_ALL;

                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB080100Page());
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

