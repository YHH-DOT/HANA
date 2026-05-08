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
using Acr.UserDialogs;
using System.Threading.Tasks;

namespace FactPDA.Views
{
    /// <summary>
    /// 출고지시서조회
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 출고지시서조회 메인
    public partial class MB060100Page : BasePage
    {
        // 뷰모델 선언
        MB060100ViewModel viewModel;

        // 재조회방지
        string Runfile = "";

        //스캔여부
        bool isscan = false;

        // 생성자
        public MB060100Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB060100ViewModel();

            // 리스트 선택 이벤트
            listView.ItemSelected += List_ItemSelected;
            // 초기값할당
            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0];
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(2);
            txtEDIR_NO.Completed += TxtEDIR_NO_Completed;
        }

        private void TxtEDIR_NO_Completed(object sender, EventArgs e)
        {           
            ////자료조회 여부 확인
            //if (viewModel.CntDBCOUNT == 0)
            //{
            //    ShowErrBox("자료조회를 먼저 하신 후 진행해 주세요."); 
            //    txtEDIR_NO.Text = "";
            //    txtEDIR_NO.Focus();
            //    return;
            //}                        
            //else 
            //{
            btnQryProc_Clicked(sender, e);
            Xamarin.Forms.Entry entry = sender as Entry;
            string sBarcodeEdirNo = entry.Text;
            bool isYn = false;

            foreach (var item in viewModel.Items)
            {
                if (item.EDIR_NO_SQ == sBarcodeEdirNo.Substring(2))
                {
                    item.IsSelected = true;
                    viewModel.SelectedItem = item;
                    isYn = true;
                    txtEDIR_NO.Text = "";
                    txtEDIR_NO.Focus();
                    Navigation.PushAsync(new MB060110Page(viewModel.SelectedItem));
                    return;
                }
            }

            if (!isYn)
            {
                ShowErrBox("일치하는 출고번호가 없습니다.");
                txtEDIR_NO.Text = "";
                txtEDIR_NO.Focus();
                return;
            }
                //btnQryProc_Clicked(sender, e);
                //데이터 존재 여부
                //if (viewModel.CntDBCOUNT != 0)
                //{
                //    isscan = true;
                //    listView.SelectedItem = viewModel.Items[0];                    
                //    btnGenProc_Clicked(sender, e);                    
                //}
                //else
                //{                    
                //    txtEDIR_NO.Text = "";
                //    txtEDIR_NO.Focus();
                //    return;
                //}
            //}
            
        }

        // 리스트 선택
        private void List_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            viewModel.SelectedItem = listView.SelectedItem as MB060100;
            foreach (var item in viewModel.Items)
            {
                item.IsSelected = false;
            }
            // 단일선택
            viewModel.SelectedItem.IsSelected = true;
        }

        //전주
        protected void btnDatePrv_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0].AddDays(-7);
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(-5);
        }

        //금주
        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0];
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(2);
        }

        //차주
        protected void btnDateNxt_Clicked(object sender, EventArgs e)
        {
            var thisWeek = MobileUtil.ThisWeek();
            dteEDIR_STDT.Date = thisWeek[0].AddDays(7);
            dteEDIR_ENDT.Date = thisWeek[1].AddDays(9);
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
            txtEDIR_NO.Focus();
        }

        // 재조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        // 출고등록
        protected void btnGenProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("출고지시서를 선택하세요");
                return;
            }
            // 중복실행방지
            if (Runfile != "")
            {
                Task.Delay(1000);
                return;
            }
            //Runfile = "read";
            
            Navigation.PushAsync(new MB060110Page(viewModel.SelectedItem));
             
        }

        // 예비
        protected void btnSpcProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("출고지시서를 선택하세요");
                return;
            }
            // 중복실행방지
            if (Runfile != "")
            {
                Task.Delay(1000);
                return;
            }
            //Runfile = "read";
            //Navigation.PushAsync(new MB260120Page(viewModel.SelectedItem));
        }

        // 예비
        protected void btnOthProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("출고지시서를 선택하세요");
                return;
            }
            // 중복실행방지
            if (Runfile != "")
            {
                Task.Delay(1000);
                return;
            }
            //Runfile = "read";
            //Navigation.PushAsync(new MB260130Page(viewModel.SelectedItem));
        }

        // 사진등록
        protected void btnPhoProc_Clicked(object sender, EventArgs e)
        {
            if (!viewModel.SelectedItem.IsSelected)
            {
                ShowErrBox("출고지시서를 선택하세요");
                return;
            }
            // 중복실행방지
            if (Runfile != "")
            {
                Task.Delay(1000);
                return;
            }
            //Runfile = "photo";
            Navigation.PushAsync(new MB060140Page(viewModel.SelectedItem));
        }

        // 자료조회
        protected void btnQryProc_Clicked(object sender, EventArgs e)
        {
            if (dteEDIR_STDT.Date.ToString("yyyy-MM-dd") == "")
            {
                dteEDIR_STDT.Focus();
                return;
            }
            if (dteEDIR_ENDT.Date.ToString("yyyy-MM-dd") == "")
            {
                dteEDIR_ENDT.Focus();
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
                viewModel.SelectedItem.EDIR_STDT = dteEDIR_STDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.EDIR_ENDT = dteEDIR_ENDT.Date.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.FIND_VEND_NM = txtVEND_NM.Text;
                viewModel.SelectedItem.EDIR_NO = txtEDIR_NO.Text;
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
                txtEDIR_NO.Focus();
            }
        }

        // 메인메뉴
        async void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                var result = await DisplayAlert("확인", "메인메뉴로 복귀하겠습니까?", "확인", "취소");
                if (result)
                {
                    Navigation.RemovePage(this);
                    await Navigation.PopAsync();                    
                    await Navigation.PushAsync(new MainMenuPage());
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        
    }
}
