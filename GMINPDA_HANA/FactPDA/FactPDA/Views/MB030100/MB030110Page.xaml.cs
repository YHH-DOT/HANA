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
    public partial class MB030110Page : BasePage
    {
        // 뷰모델 선언
        MB030110ViewModel viewModel;

        // 입력데이터 정리용 변수
        string strDATA_ALL = "";

        string strSISP_CLS = "";
        bool IsSISP_YN = false;
        string strSISP_YN = "";
        string strACTI_CONT = "";
        string strSISP_EMP_NO = "";
        string strDEAD_DT = "";

        // 생성자
        public MB030110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB030110ViewModel();

            // 불량코드 리스트 표시
            viewModel.ExecuteLoadItemsCommand();

        }

        public MB030110Page(MB030100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB030110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // 초기데이터 설정
            dteCHEK_DT_DATE.Date = DateTime.Now;
            tmeCHEK_DT_TIME.Time = DateTime.Now.TimeOfDay;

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

        // 현재일자 버튼처리
        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
            dteCHEK_DT_DATE.Date = DateTime.Now;
            tmeCHEK_DT_TIME.Time = DateTime.Now.TimeOfDay;
        }


        protected void OnRadioButtonToggledOn(object sender, ToggledEventArgs args)
        {
            //viewModel.SelectedItem.IsSelected = true;
            //listView.SelectedItem = true;
            //if (args.Value)
            //{
            //    viewModel.Items[]
            //   strSHIF_CLS = ((RadioButtonEx)sender).StyleId;
            //}
        }

        protected void OnRadioButtonToggledOff(object sender, ToggledEventArgs args)
        {
            //if (args.Value)
            //{
            //    strSHIF_CLS = ((RadioButtonEx)sender).StyleId;
            //}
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

        // 검사등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            try
            {
                strDATA_ALL = "";
                int CHEK_CNT = 0;

                foreach (var item in viewModel.Items)
                {
                    // 검사항목
                    strSISP_CLS = item.SISP_CLS;
                    // 검사상태
                    if (item.IsSISP_YN_ON)
                    {
                        IsSISP_YN = true;
                        strSISP_YN = "Y";
                    }
                    else
                    {
                        IsSISP_YN = false;
                        strSISP_YN = "N";
                    }
                    // 조치사항
                    strACTI_CONT = item.ACTI_CONT.GetNullToEmpty();
                    // 책임자
                    if (item.Selected_SISP_EMP_NO == null)
                        strSISP_EMP_NO = "";
                    else
                        strSISP_EMP_NO = item.Selected_SISP_EMP_NO.ID.GetNullToEmpty();
                    // 기한
                    if (item.DEAD_DT_CONV == null)
                        strDEAD_DT = "";
                    else
                        strDEAD_DT = item.DEAD_DT_CONV.Date.ToString("yyyy-MM-dd");

                    // 양호이면 나머지 데이터 지움
                    if (IsSISP_YN)
                    {
                        strACTI_CONT = "";
                        strSISP_EMP_NO = "";
                        strDEAD_DT = "";
                    }

                    // 입력안한항목 체크
                    if (!IsSISP_YN)
                    {
                        if (strACTI_CONT == "" || strSISP_EMP_NO == "" || strDEAD_DT == "")
                        {
                            ShowErrBox("불량인 경우 조치사항, 책임자, 기한을 반드시 입력하세요");
                            return;
                        }
                    }

                    // 값보관
                    strDATA_ALL += strDATA_ALL = strSISP_CLS + ":" + strSISP_YN + ":" + strACTI_CONT + ":" + strSISP_EMP_NO + ":" + strDEAD_DT + ":,";
                    CHEK_CNT++;
                }

                if (CHEK_CNT == 0)
                {
                    ShowMsgBox("검사를 1건이상 등록하세요");
                    return;
                }

                string dteCHEK_DT = new DateTime(dteCHEK_DT_DATE.Date.Year, dteCHEK_DT_DATE.Date.Month, dteCHEK_DT_DATE.Date.Day,
                                                 tmeCHEK_DT_TIME.Time.Hours, tmeCHEK_DT_TIME.Time.Minutes, 0).ToString("yyyy-MM-dd HH:mm:ss");

                // 입력값 저장
                viewModel.SelectedItem.PDIR_NO = viewModel.SelectedItemMaster.PDIR_NO;
                viewModel.SelectedItem.PDIR_SQ = viewModel.SelectedItemMaster.PDIR_SQ;
                viewModel.SelectedItem.WORK_DT = dteCHEK_DT;
                viewModel.SelectedItem.DATA_ALL = strDATA_ALL;

                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB030100Page());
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

