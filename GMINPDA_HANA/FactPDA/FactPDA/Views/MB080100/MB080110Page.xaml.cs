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
using System.Globalization;

namespace FactPDA.Views
{
    /// <summary>
    /// 설비이력등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 설비이력등록 메인
    public partial class MB080110Page : BasePage
    {
        // 뷰모델 선언
        MB080110ViewModel viewModel;

        string strISP_DT = "";
        string strEND_DT = "";

        // 생성자
        public MB080110Page()
        {
            InitializeComponent();
            InitControlAsync();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB080110ViewModel();

            // 불량코드 리스트 표시
            viewModel.ExecuteLoadItemsCommand();

            // 리스트 선택 이벤트
            //listView.ItemSelected += List_ItemSelected;

            // 데이터조회
            btnQryProc_Clicked(null, null);
        }

        public MB080110Page(MB080100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB080110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;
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

        // 조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        protected void btnDate_Clicked(object sender, EventArgs e)
        {
            try
            {
                Button button = sender as Button;
                if (button.StyleId == "btnDATE_CLS1")
                {
                    txtISP_DT.Text = "";
                }
                else if (button.StyleId == "btnDATE_NOW")
                {
                    txtISP_DT.Text = DateTime.Now.ToString("yyyy-MM-dd");
                }
                else if (button.StyleId == "btnDATE_CLS2")
                {
                    txtEND_DT.Text = "";
                }
                else if (button.StyleId == "btnDATE_NXT")
                {
                    txtEND_DT.Text = DateTime.Now.AddYears(1).ToString("yyyy-MM-dd");
                }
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
                
                if (viewModel.Selected_HST_CLS.ID.GetNullToEmpty() == "")
                {
                    Toast.ShortMessage("변동코드를 선택하세요");
                    picHST_CLS.Focus();
                    return;
                }

                DateTime dt;
                if (DateTime.TryParseExact(txtISP_DT.Text, "yyyy-MM-dd", null, DateTimeStyles.None, out dt) == false)
                {
                    txtISP_DT.Text = "";
                }
                if (DateTime.TryParseExact(txtEND_DT.Text, "yyyy-MM-dd", null, DateTimeStyles.None, out dt) == false)
                {
                    txtEND_DT.Text = "";
                }

                // Picker는 연산이 안되므로
                DateTime dteWORK_DT = new DateTime(dteEHST_DT.Date.Year, dteEHST_DT.Date.Month, dteEHST_DT.Date.Day);


                // 입력값 저장
                viewModel.SelectedItem.EQUI_CD = viewModel.SelectedItemMaster.EQUI_CD;
                viewModel.SelectedItem.EHST_DT = dteWORK_DT.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.HST_CLS = viewModel.Selected_HST_CLS.ID.GetNullToEmpty();
                viewModel.SelectedItem.HST_CONT = txtHST_CONT.Text;
                viewModel.SelectedItem.CTR_VEND = txtCTR_VEND.Text;
                viewModel.SelectedItem.AMT = intAMT.Text.GetNullToZero();
                viewModel.SelectedItem.REP_TM = Convert.ToInt32(intREP_TM.Text.GetNullToZero());
                viewModel.SelectedItem.REMK = txtREMK.Text;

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
                if (viewModel.Selected_HST_CLS.ID.GetNullToEmpty() == "")
                {
                    picHST_CLS.Focus();
                    return;
                }

                DateTime dt;
                if (txtISP_DT.Text.GetNullToEmpty().Length > 0)
                {
                    if (DateTime.TryParseExact(txtISP_DT.Text, "yyyy-MM-dd", null, DateTimeStyles.None, out dt) == false)
                    {
                        txtISP_DT.Focus();
                        Toast.LongMessage("날짜를 없음 또는 정확히 입력하세요");
                        return;
                    }
                }

                if (txtEND_DT.Text.GetNullToEmpty().Length > 0)
                {
                    if (DateTime.TryParseExact(txtEND_DT.Text, "yyyy-MM-dd", null, DateTimeStyles.None, out dt) == false)
                    {
                        txtEND_DT.Focus();
                        Toast.LongMessage("날짜를 없음 또는 정확히 입력하세요");
                        return;
                    }
                }

                if (txtISP_DT.Text.GetNullToEmpty().Length > 0 && txtEND_DT.Text.GetNullToEmpty().Length == 0)
                {
                    txtEND_DT.Focus();
                    Toast.LongMessage("시작일자가 있으면 종료일자도 입력하세요");
                    return;
                }

                if (txtISP_DT.Text.GetNullToEmpty().Length == 0 && txtEND_DT.Text.GetNullToEmpty().Length > 0)
                {
                    txtEND_DT.Focus();
                    Toast.LongMessage("종료일자가 있으면 시작일자도 입력하세요");
                    return;
                }


                // Picker는 연산이 안되므로
                DateTime dteWORK_DT = new DateTime(dteEHST_DT.Date.Year, dteEHST_DT.Date.Month, dteEHST_DT.Date.Day);

                // 입력값 저장
                viewModel.SelectedItem.EQUI_CD = viewModel.SelectedItemMaster.EQUI_CD;
                viewModel.SelectedItem.EHST_DT = dteWORK_DT.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.HST_CLS = viewModel.Selected_HST_CLS.ID.GetNullToEmpty();
                viewModel.SelectedItem.HST_CONT = txtHST_CONT.Text.GetNullToEmpty();
                viewModel.SelectedItem.CTR_VEND = txtCTR_VEND.Text.GetNullToEmpty();
                viewModel.SelectedItem.AMT = intAMT.Text.GetNullToZero();
                viewModel.SelectedItem.REP_TM = Convert.ToInt32(intREP_TM.Text.GetNullToZero());
                viewModel.SelectedItem.ISP_DT = txtISP_DT.Text.GetNullToEmpty();
                viewModel.SelectedItem.END_DT = txtEND_DT.Text.GetNullToEmpty();
                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();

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


