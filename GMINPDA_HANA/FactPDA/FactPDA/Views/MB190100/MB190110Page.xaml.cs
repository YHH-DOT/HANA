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
    ///  자재출고 확정
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 자재출고 확정 메인
    public partial class MB190110Page : BasePage
    {
        // 뷰모델 선언
        MB190110ViewModel viewModel;

        // 생성자
        public MB190110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB190110ViewModel();


            viewModel.ExecuteLoadItemsCommand();
            viewModel.ExecuteLoadItemsCommand2();


        }

        public MB190110Page(MB190100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            // 뷰-뷰모델 바인딩
            viewModel = new MB190110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            //txtLotNo.Completed += TxtLotNo_Completed;

            BindingContext = viewModel;

            btnQryProc_Clicked(null, null);

        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
            //txtLotNo.Focus();

        }

        // 조회
        public override void ReFresh()
        {
            base.ReFresh();
            txtLotNo.Focus();

        }


        // 닫기
        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
            //Navigation.PushAsync(new MainMenuPage());
        }


        private void TxtLotNo_Completed(object sender, EventArgs e)
        {
            string lotno = txtLotNo.Text;

            int istrue = 0;

            foreach (var item in viewModel.Items)
            {
                if (item.LOT_NO == lotno)
                {
                    item.IsSelected = true;

                    istrue = 1;
                    //viewModel.SelectedItem = item;
                    txtLotNo.Text = "";
                    //txtLotNo.Focus();
                    //return;
                }
            }

            if (istrue == 0)
            {
                ShowErrBox("일치하는 LOT번호가 없습니다.");
                txtLotNo.Text = "";
                txtLotNo.Focus();
                return;
            }

        }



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

        protected void btnReroad_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";
            txtLotNo.Focus();

            
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                viewModel.LoadItemsCommand2.Execute(null);
                if (viewModel.CntDBCOUNT == 0)
                {
                    if (viewModel.ErrMESSAGE != "")
                    {
                        DisplayAlert("정보", viewModel.ErrMESSAGE, "확인");
                        viewModel.LoadItemsCommand.Execute(null);

                    }
                    else
                    {
                        DisplayAlert("정보", "자료가 없습니다", "확인");
                    }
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
                btnsave_Clicked(sender, e);
            }
            else return;
        }
        //LOT저장
        protected void btnsave_Clicked(object sender, EventArgs e)
        {
            //초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {

                // 저장
                viewModel.SaveItemsCommand.Execute(null);

                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                                      
                    Navigation.PushAsync(new MB190100Page());
                }
                else
                {
                    if (viewModel.Msg != "")
                    {
                        ShowErrBox(viewModel.Msg);
                        txtLotNo.Focus();
                    }
                    else
                    {
                        ShowErrBox("처리중 에러가 발생했습니다.");
                        txtLotNo.Focus();
                    }
                }


            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

    }
}
