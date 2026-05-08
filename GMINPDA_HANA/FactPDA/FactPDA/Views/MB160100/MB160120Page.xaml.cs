using FactPDA.Models;
using FactPDA.ViewModels;
using System;
using System.Collections.Generic;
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
    public partial class MB160120Page : BasePage
    {
        // 뷰모델 선언
        MB160120ViewModel viewModel;
        string strCHEK_ITEM_CD_ALL = "";
        string noticeMsg = "";

        List<RadioButtonEx> rdoButtonList1 = new List<RadioButtonEx>();
        List<RadioButtonEx> rdoButtonList2 = new List<RadioButtonEx>();

        // 생성자
        public MB160120Page()
        {
            InitializeComponent();


            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB160120ViewModel();

            // 점검항목 리스트 로드
            viewModel.ExecuteLoadItemsCommand();

            // 데이터조회
            btnQryProc_Clicked(null, null);
        }

        public MB160120Page(MB160100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB160120ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // 리스트 선택 이벤트
            //listView.ItemSelected += List_ItemSelected;

            // 데이터조회
            btnQryProc_Clicked(null, null);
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

        //확인항목 클릭
        protected void OnRadioButtonToggled(object sender, ToggledEventArgs args)
        {
            /*
            if (args.Value)
            {
                XX = ((RadioButtonEx)sender).StyleId;
            }
            */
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

        async void OnAlertYesNoClicked(object sender, EventArgs e)
        {
            var answer = await DisplayAlert("확인", "미검사 항목이 있습니다. 저장하시겠습니까?", "확인", "취소");
            if (answer == true)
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
                        strCHEK_ITEM_CD_ALL += item.CHEK_ITEM_CD + ':' + "10" + ':' + item.DEV_DATA.GetNullToEmpty() + ':' + item.IMP_DATA.GetNullToEmpty() + ':' + item.TEMP_DATA.GetNullToEmpty() + ':' + item.TIME_DATA.GetNullToEmpty() + ',';
                    else if (item.rdoCHEK_CLS_2.GetBoolNullToFalse())
                        strCHEK_ITEM_CD_ALL += item.CHEK_ITEM_CD + ':' + "20" + ':' + item.DEV_DATA.GetNullToEmpty() + ':' + item.IMP_DATA.GetNullToEmpty() + ':' + item.TEMP_DATA.GetNullToEmpty() + ':' + item.TIME_DATA.GetNullToEmpty() + ',';
                    else
                    {
                        strCHEK_ITEM_CD_ALL += item.CHEK_ITEM_CD + ':' + "90" + ':' + item.DEV_DATA.GetNullToEmpty() + ':' + item.IMP_DATA.GetNullToEmpty() + ':' + item.TEMP_DATA.GetNullToEmpty() + ':' + item.TIME_DATA.GetNullToEmpty() + ',';

                        noticeMsg = "미검사 항목이 있습니다.";
                    }
                        
                    
                    CHEK_CNT++;
                }

                if (CHEK_CNT == 0)
                {
                    ShowMsgBox("검사를 1건이상 등록하세요");
                    return;
                }

                // 입력값 저장
                viewModel.SelectedItem.CHEK_DT = viewModel.SelectedItemMaster.CHEK_DT;
                viewModel.SelectedItem.CSEE_DT = viewModel.SelectedItemMaster.CHEK_DT;
                viewModel.SelectedItem.CHEK_ITEM_CD_ALL = strCHEK_ITEM_CD_ALL;

                // 저장
                viewModel.SaveItemsCommand.Execute(null);

                if (viewModel.IsDBOK)
                {

                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB160100Page());
                }
                else
                {
                    ShowErrBox(viewModel.ErrMESSAGE);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        protected void OnRadioButtonToggled(object sender, EventArgs e)
        {
            RadioButtonEx radioButtonEx = sender as RadioButtonEx;
        }

        //버튼 클릭 이벤트
        protected void btnSelect_Clicked(object sender, EventArgs e)
        {
            Button button = sender as Button;
            var item = viewModel.Items;
            var rdoButton1 = this.rdoButtonList1;
            var rdoButton2 = this.rdoButtonList2;

            if (button.Text == "전체적합")  //전체선택 버튼 클릭
            {
                for (int i = 0; i < item.Count; i++)
                {
                    if (item[i].CHEK_ITEM_NM3.GetNullToEmpty() == "0")  //주기가 매일인 검사항목들만 전체선택 되도록
                    {
                        item[i].rdoCHEK_CLS_1 = true;
                        item[i].rdoCHEK_CLS_2 = false;

                        rdoButton1[i].IsToggled = true;
                    }
                }

                button.Text = "전체해제";
            }
            else    //전체해제 버튼 클릭
            {
                for (int i = 0; i < item.Count; i++)
                {
                    item[i].rdoCHEK_CLS_1 = false;
                    item[i].rdoCHEK_CLS_2 = false;

                    rdoButton1[i].IsToggled = false;
                    rdoButton2[i].IsToggled = false;

                }
   
                button.Text = "전체적합";
            }
        }

        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }

        private void RdoCHEK_CLS_1_BindingContextChanged(object sender, EventArgs e)
        {
            RadioButtonEx rdoButton = sender as RadioButtonEx;
            this.rdoButtonList1.Add(rdoButton);
        }

        private void RdoCHEK_CLS_2_BindingContextChanged(object sender, EventArgs e)
        {
            RadioButtonEx rdoButton = sender as RadioButtonEx;
            this.rdoButtonList2.Add(rdoButton);
        }
    }
}

