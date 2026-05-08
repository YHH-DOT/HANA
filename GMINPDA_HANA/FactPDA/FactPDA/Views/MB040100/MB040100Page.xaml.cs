using FactPOP.Models;
using FactPOP.Win.Utils;
using FactPDA.Models;
using FactPDA.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;


namespace FactPDA.Views
{
    /// <summary>
    /// 가동비가동
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 가동비가동 메인
    public partial class MB040100Page : BasePage
    {
        // 타이머이벤트
        private StoppableTimer stoppableTimer;

        // 뷰모델 선언
        MB040100ViewModel viewModel;

        // 상태구분
        public string CRUD = "";
        public string STUS_NO = "";             // 상태번호

        public int Count = 0;
        public DateTime Previous_DT;
        public DateTime Current_DT;
        public string RUNS_CLS;                 // 10:가동중 20:비가동 30:대기중
        public string RUNS_CLS_NM;

        TimeSpan timeDiff;
        int diffHoures;
        int diffMiniute;
        int diffSecond;

        // 생성자
        public MB040100Page()
        {
            InitializeComponent();
            InitControlAsync();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB040100ViewModel();

            // Picker 이벤트
            picEQUI_CD.SelectedIndexChanged += PicEQUI_CD_SelectedIndexChanged;
            picNRUN_COD.SelectedIndexChanged += PicNRUN_COD_SelectedIndexChanged;
            picNRUN_CAU_COD.SelectedIndexChanged += PicNRUN_CAU_COD_SelectedIndexChanged;

            // 초기값할당
            CRUD = "";
            STUS_NO = "";
            Count = 0;
            Previous_DT = DateTime.Now;
            Current_DT = Previous_DT;
            RUNS_CLS = "30";
            RUNS_CLS_NM = "대기중";

            // 차이계산
            timeDiff = Current_DT - Previous_DT;
            diffHoures = timeDiff.Hours;
            diffMiniute = timeDiff.Minutes;
            diffSecond = timeDiff.Seconds;

            // 기본색상 지정
            lblCHA_DT.TextColor = Color.Orange;
            lblSTATUS.TextColor = Color.Orange;

            // 기본내용 표시
            lblSTA_DT.Value = Previous_DT.ToString("yyyy-MM-dd HH:mm");
            lblEND_DT.Value = Current_DT.ToString("HH:mm");
            lblCHA_DT.Text = string.Format("{0:00}:{1:00}:{2:00}", diffHoures, diffMiniute, diffSecond);
            lblSTATUS.Text = RUNS_CLS_NM;

            // 입력값 초기값 할당
            dteWORK_DT_DATE.Date = DateTime.Now;        // 작업일자
            tmeWORK_DT_TIME.Time = DateTime.Now.TimeOfDay;
            rdoSHIFT_CLS_1.IsToggled = true;
            if (Current_DT.TimeOfDay.Hours >= 18)       // 야간조
                rdoSHIFT_CLS_2.IsToggled = true;

            // 비가동원인은 선택안함으로
            picNRUN_COD.SelectedIndex = -1;
            picNRUN_CAU_COD.SelectedIndex = -1;

            // 타이머시작
            stoppableTimer = new StoppableTimer(TimeSpan.FromSeconds(1), CountWorking);
            stoppableTimer.Start();
            stoppableTimer.Stop();
            btnWAIT.IsEnabled = false;      // 대기상태이므로 변환안함
        }

        // 설비 팝업
        private void PicEQUI_CD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_EQUI_CD = picEQUI_CD.SelectedItem as CODEHELP_EQUI_CD;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 비가동 코드
        private void PicNRUN_COD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_NRUN_COD = picNRUN_COD.SelectedItem as CODEHELP_CODE;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 비가동 원인 코드
        private void PicNRUN_CAU_COD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                viewModel.Selected_NRUN_CAU_COD = picNRUN_CAU_COD.SelectedItem as CODEHELP_CODE;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 작업일자 날짜팝업
        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
            try
            {
                dteWORK_DT_DATE.Date = DateTime.Now;        // 작업일자
                tmeWORK_DT_TIME.Time = DateTime.Now.TimeOfDay;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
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

        public override void InitControlAsync()
        {
            try
            {
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }

        // 화면 진입시
        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        // 재조회
        public override void ReFresh()
        {
            base.ReFresh();
        }

        protected void CountWorking()
        {
            Count++;
            if (RUNS_CLS == "30")
                return;

            try
            {
                Current_DT = DateTime.Now;
                timeDiff = Current_DT - Previous_DT;
                diffHoures = timeDiff.Hours;
                diffMiniute = timeDiff.Minutes;
                diffSecond = timeDiff.Seconds;
                lblEND_DT.Value = Current_DT.ToString("HH:mm");
                lblCHA_DT.Text = string.Format("{0:00}:{1:00}:{2:00}", diffHoures, diffMiniute, diffSecond);

                // 3분마다처리
                if (Count > 180)
                {
                    Count = 0;
                    StatusCheckAndUpdate("U10");     // DB저장
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("오류", ex.Message, "확인");
                // 비정상적인 에러이면 강제대기처리
                ErrorToWaitMode();
            }
        }

        // 3분마다 종료시간 갱신
        protected void StatusCheckAndUpdate(string StatusType)
        {
            if (RUNS_CLS == "30")
                return;

            // 타이머 중지
            stoppableTimer.Stop();
            try
            {
                CRUD = StatusType;
                Current_DT = DateTime.Now;

                // 초기화
                viewModel.IsDBOK = false;
                viewModel.CntDBCOUNT = 0;
                viewModel.ErrMESSAGE = "";

                // Picker는 연산이 안되므로
                DateTime dteWORK_DT = new DateTime(dteWORK_DT_DATE.Date.Year, dteWORK_DT_DATE.Date.Month, dteWORK_DT_DATE.Date.Day,
                                                 tmeWORK_DT_TIME.Time.Hours, tmeWORK_DT_TIME.Time.Minutes, 0);

                if (RUNS_CLS == "10")
                {
                    viewModel.SelectedItem.EQUI_CD = viewModel.Selected_EQUI_CD.EQUI_CD.GetNullToEmpty();
                    viewModel.SelectedItem.LINE_CLS = "00";
                    viewModel.SelectedItem.NRUN_COD = "";
                    viewModel.SelectedItem.NRUN_CAU_COD = "";
                }
                else if (RUNS_CLS == "20")
                {
                    viewModel.SelectedItem.EQUI_CD = viewModel.Selected_EQUI_CD.EQUI_CD.GetNullToEmpty();
                    viewModel.SelectedItem.LINE_CLS = "00";
                    viewModel.SelectedItem.NRUN_COD = viewModel.Selected_NRUN_COD.ID.GetNullToEmpty();
                    viewModel.SelectedItem.NRUN_CAU_COD = viewModel.Selected_NRUN_CAU_COD.ID.GetNullToEmpty();
                }

                // 입력값 저장
                viewModel.SelectedItem.CRUD = CRUD;
                viewModel.SelectedItem.STUS_NO = lblSTUS_NO.Text.GetNullToEmpty();
                viewModel.SelectedItem.STUS_DT = dteWORK_DT.ToString("yyyy-MM-dd");
                viewModel.SelectedItem.WORK_DT = dteWORK_DT.ToString("yyyy-MM-dd HH:mm:ss");
                viewModel.SelectedItem.SHIF_CLS = rdoSHIFT_CLS_1.IsToggled ? rdoSHIFT_CLS_1.StyleId : rdoSHIFT_CLS_2.StyleId;
                viewModel.SelectedItem.RUNS_CLS = RUNS_CLS;
                viewModel.SelectedItem.STDT = Current_DT.ToString("yyyy-MM-dd HH:mm:ss");
                viewModel.SelectedItem.ENDT = Current_DT.AddMinutes(2).ToString("yyyy-MM-dd HH:mm:ss");
                viewModel.SelectedItem.NRUN_REMK = txtNRUN_REMK.Text.GetNullToEmpty();
                viewModel.SelectedItem.REMK = txtREMK.Text.GetNullToEmpty();

                // DB저장프로시저 호출
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    lblSTUS_NO.Text = viewModel.SelectedItem.STUS_NO;
                    Toast.LongMessage("정상처리했습니다.");
                    // 타이머시작
                    stoppableTimer.Start();
                }
                else
                {
                    Toast.LongMessage("처리중 에러가 발생했습니다.");
                    // 비정상적인 에러이면 강제대기처리
                    ErrorToWaitMode();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
                // 비정상적인 에러이면 강제대기처리
                ErrorToWaitMode();
            }
        }

        // 에러발생하면 처리루틴
        protected void ErrorToWaitMode()
        {
            try
            {
                picEQUI_CD.IsEnabled = true;
                imgMain.Source = "step_yellow_b.png";
                stoppableTimer.Stop();
                // 버튼정리
                btnWORK.IsEnabled = true;
                btnDOWN.IsEnabled = true;
                btnWAIT.IsEnabled = false;

                // 상태변경 화면갱신
                RUNS_CLS_NM = "대기중";
                lblCHA_DT.TextColor = Color.Orange;
                lblSTATUS.TextColor = Color.Orange;
                lblSTATUS.Text = RUNS_CLS_NM;
                lblCHA_DT.Text = "00:00:00";

                // 순서중요(변경금지)
                RUNS_CLS = "30";                // 순서중요
                picNRUN_COD.SelectedIndex = -1;                 // 비가동코드 선택안함
                picNRUN_CAU_COD.SelectedIndex = -1;             // 비가동원인코드 선택안함

                // 상태변경
                Previous_DT = Current_DT;
                lblSTUS_NO.Text = "";
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
            }
        }


        // 가동버튼클릭
        protected void btnWorkProc_Clicked(object sender, EventArgs e)
        {
            // 상태(위치중요)
            RUNS_CLS = "10";

            // 상태점검
            if (picEQUI_CD.SelectedIndex < 0)
            {
                picEQUI_CD.Focus();
                return;
            }

            picNRUN_COD.SelectedIndex = -1;                 // 비가동코드 선택안함
            picNRUN_CAU_COD.SelectedIndex = -1;             // 비가동원인코드 선택안함
            try
            {
                picEQUI_CD.IsEnabled = false;
                imgMain.Source = "step_green_b.png";
                stoppableTimer.Stop();

                // 버튼정리
                btnWORK.IsEnabled = false;
                btnDOWN.IsEnabled = false;
                btnWAIT.IsEnabled = true;

                // DB저장프로시저 호출 (3010:가동INSERT, 2010:비가동Update, 가동Insert)
                StatusCheckAndUpdate("I10");
                if (viewModel.IsDBOK)
                {
                    // 상태변경 화면갱신
                    RUNS_CLS_NM = "가동중";
                    lblCHA_DT.TextColor = Color.Green;
                    lblSTATUS.TextColor = Color.Green;
                    lblSTATUS.Text = RUNS_CLS_NM;

                    // 상태변경
                    Previous_DT = Current_DT;

                    // 작업일자변경
                    dteWORK_DT_DATE.Date = DateTime.Now;        // 작업일자
                    tmeWORK_DT_TIME.Time = DateTime.Now.TimeOfDay;
                }
                else
                {
                    // 비정상적인 에러이면 강제대기처리
                    ErrorToWaitMode();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
                // 비정상적인 에러이면 강제대기처리
                ErrorToWaitMode();
            }
        }

        // 비가동버튼클릭
        protected void btnDownProc_Clicked(object sender, EventArgs e)
        {
            // 상태(위치중요)
            RUNS_CLS = "20";

            //picNRUN_COD.SelectedIndex = -1;                 // 비가동코드 선택안함
            picNRUN_CAU_COD.SelectedIndex = 0;             // 비가동원인코드 선택안함

            // 상태점검
            if (picEQUI_CD.SelectedIndex < 0)
            {
                picEQUI_CD.Focus();
                return;
            }

            if (picNRUN_COD.SelectedIndex < 0)
            {
                picNRUN_COD.Focus();
                return;
            }

            if (picNRUN_CAU_COD.SelectedIndex < 0)
            {
                picNRUN_CAU_COD.Focus();
                return;
            }

            try
            {
                picEQUI_CD.IsEnabled = false;
                imgMain.Source = "step_red_b.png";
                stoppableTimer.Stop();

                // 버튼정리
                btnWORK.IsEnabled = false;
                btnDOWN.IsEnabled = false;
                btnWAIT.IsEnabled = true;

                // DB저장프로시저 호출 (3020:비가동INSERT, 1020:가동Update, 비가동Insert)
                StatusCheckAndUpdate("I10");
                if (viewModel.IsDBOK)
                {
                    // 상태변경 화면갱신
                    RUNS_CLS_NM = "비가동";
                    lblCHA_DT.TextColor = Color.Red;
                    lblSTATUS.TextColor = Color.Red;
                    lblSTATUS.Text = RUNS_CLS_NM;


                    // 상태변경
                    Previous_DT = Current_DT;

                    // 작업일자변경
                    dteWORK_DT_DATE.Date = DateTime.Now;        // 작업일자
                    tmeWORK_DT_TIME.Time = DateTime.Now.TimeOfDay;
                }
                else
                {
                    // 비정상적인 에러이면 강제대기처리
                    ErrorToWaitMode();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
                // 비정상적인 에러이면 강제대기처리
                ErrorToWaitMode();
            }
        }

        // 대기중버튼클릭
        protected void btnWaitProc_Clicked(object sender, EventArgs e)
        {
            try
            {
                picEQUI_CD.IsEnabled = true;
                imgMain.Source = "step_yellow_b.png";
                stoppableTimer.Stop();

                // 버튼정리
                btnWORK.IsEnabled = true;
                btnDOWN.IsEnabled = true;
                btnWAIT.IsEnabled = false;

                // 상태변경 화면갱신
                RUNS_CLS_NM = "대기중";
                lblCHA_DT.TextColor = Color.Orange;
                lblSTATUS.TextColor = Color.Orange;
                lblSTATUS.Text = RUNS_CLS_NM;
                lblCHA_DT.Text = "00:00:00";

                // DB저장프로시저 호출 (1030:가동Update, 2030:비가동Update)
                StatusCheckAndUpdate("U10");
                if (viewModel.IsDBOK)
                {
                    // 순서중요(변경금지)
                    RUNS_CLS = "30";                // 순서중요
                    picNRUN_COD.SelectedIndex = -1;                 // 비가동코드 선택안함
                    picNRUN_CAU_COD.SelectedIndex = -1;             // 비가동원인코드 선택안함

                    // 상태변경
                    Previous_DT = Current_DT;
                    lblSTUS_NO.Text = "";
                    stoppableTimer.Stop();
                }
                else
                {
                    // 비정상적인 에러이면 강제대기처리
                    ErrorToWaitMode();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.Message);
                // 비정상적인 에러이면 강제대기처리
                ErrorToWaitMode();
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
                    stoppableTimer.Stop();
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
