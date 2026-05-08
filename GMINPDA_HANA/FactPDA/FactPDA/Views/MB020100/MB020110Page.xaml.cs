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
    /// 공정검사
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 생산실적등록 메인
    public partial class MB020110Page : BasePage
    {
        // 뷰모델 선언
        MB020110ViewModel viewModel;
        string DATA_ALL = string.Empty;

        // 생성자
        public MB020110Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB020110ViewModel();
        }

        public MB020110Page(MB020100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB020110ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;

            // 기초설정
            picISPI_CLS.SelectedIndex = 0;
            picISPT_CLS.SelectedIndex = 0;

            // 일자정리
            dteWORK_DT.Date = DateTime.Now;                 // 작업일자
            tmeWORK_DT_TIME.Time = DateTime.Now.TimeOfDay;
            ROW5602.Date = DateTime.Now;                    // 작업일자

            // 여부정리
            ROW3902N.IsToggled = true;      // 내부표면 육안검사
            ROW4302N.IsToggled = true;      // 이바리 육안검사

            // 기본데이터 조회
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

        protected void btnDateNow_Clicked(object sender, EventArgs e)
        {
            //ROW5602.Text = DateTime.Now.ToString("yyyy-MM-dd");

        }

        protected void btnDateCls_Clicked(object sender, EventArgs e)
        {
            //ROW5602.Text = "";
        }

        // 주간야간구분 이벤트
        protected void OnRadioButtonToggled(object sender, ToggledEventArgs args)
        {
            //if (args.Value)
            //{
            //    strSHIF_CLS = ((RadioButtonEx)sender).StyleId;
            //}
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
                // 자료조회
                viewModel.LoadItemsCommand.Execute(null);
                if (viewModel.CntDBCOUNT == 0)
                {
                    DisplayAlert("정보", "자료가 없습니다", "확인");
                }
                else
                {
                    foreach (var item in viewModel.ItemsSub)
                    {
                        switch (item.CD_V2)
                        {
                            case "100":
                                if (item.CD_V5 == "Y") ROW100.IsVisible = true;
                                ROW1001.Value = item.CD_NM;
                                ROW1003.Value = item.CD_V4;
                                break;
                            case "110":
                                if (item.CD_V5 == "Y") ROW110.IsVisible = true;
                                ROW1101.Value = item.CD_NM;
                                ROW1103.Value = item.CD_V4;
                                break;
                            case "120":
                                if (item.CD_V5 == "Y") ROW120.IsVisible = true;
                                ROW1201.Value = item.CD_NM;
                                ROW1203.Value = item.CD_V4;
                                break;
                            case "130":
                                if (item.CD_V5 == "Y") ROW130.IsVisible = true;
                                ROW1301.Value = item.CD_NM;
                                ROW1303.Value = item.CD_V4;
                                break;
                            case "140":
                                if (item.CD_V5 == "Y") ROW140.IsVisible = true;
                                ROW1401.Value = item.CD_NM;
                                ROW1403.Value = item.CD_V4;
                                break;
                            case "150":
                                if (item.CD_V5 == "Y") ROW150.IsVisible = true;
                                ROW1501.Value = item.CD_NM;
                                ROW1503.Value = item.CD_V4;
                                break;
                            case "160":
                                if (item.CD_V5 == "Y") ROW160.IsVisible = true;
                                ROW1601.Value = item.CD_NM;
                                ROW1603.Value = item.CD_V4;
                                break;
                            case "170":
                                if (item.CD_V5 == "Y") ROW170.IsVisible = true;
                                ROW1701.Value = item.CD_NM;
                                ROW1703.Value = item.CD_V4;
                                break;
                            case "180":
                                if (item.CD_V5 == "Y") ROW180.IsVisible = true;
                                ROW1801.Value = item.CD_NM;
                                ROW1803.Value = item.CD_V4;
                                break;
                            case "190":
                                if (item.CD_V5 == "Y") ROW190.IsVisible = true;
                                ROW1901.Value = item.CD_NM;
                                ROW1903.Value = item.CD_V4;
                                break;
                            case "200":
                                if (item.CD_V5 == "Y") ROW200.IsVisible = true;
                                ROW2001.Value = item.CD_NM;
                                ROW2003.Value = item.CD_V4;
                                break;
                            case "210":
                                if (item.CD_V5 == "Y") ROW210.IsVisible = true;
                                ROW2101.Value = item.CD_NM;
                                ROW2103.Value = item.CD_V4;
                                break;
                            case "220":
                                if (item.CD_V5 == "Y") ROW220.IsVisible = true;
                                ROW2201.Value = item.CD_NM;
                                ROW2203.Value = item.CD_V4;
                                break;
                            case "230":
                                if (item.CD_V5 == "Y") ROW230.IsVisible = true;
                                ROW2301.Value = item.CD_NM;
                                ROW2303.Value = item.CD_V4;
                                break;
                            case "240":
                                if (item.CD_V5 == "Y") ROW240.IsVisible = true;
                                ROW2401.Value = item.CD_NM;
                                ROW2403.Value = item.CD_V4;
                                break;
                            case "250":
                                if (item.CD_V5 == "Y") ROW250.IsVisible = true;
                                ROW2501.Value = item.CD_NM;
                                ROW2503.Value = item.CD_V4;
                                break;
                            case "260":
                                if (item.CD_V5 == "Y") ROW260.IsVisible = true;
                                ROW2601.Value = item.CD_NM;
                                ROW2603.Value = item.CD_V4;
                                break;
                            case "270":
                                if (item.CD_V5 == "Y") ROW270.IsVisible = true;
                                ROW2701.Value = item.CD_NM;
                                ROW2703.Value = item.CD_V4;
                                break;
                            case "280":
                                if (item.CD_V5 == "Y") ROW280.IsVisible = true;
                                ROW2801.Value = item.CD_NM;
                                ROW2803.Value = item.CD_V4;
                                break;
                            case "290":
                                if (item.CD_V5 == "Y") ROW290.IsVisible = true;
                                ROW2901.Value = item.CD_NM;
                                ROW2903.Value = item.CD_V4;
                                break;
                            case "300":
                                if (item.CD_V5 == "Y") ROW300.IsVisible = true;
                                ROW3001.Value = item.CD_NM;
                                ROW3003.Value = item.CD_V4;
                                break;
                            case "310":
                                if (item.CD_V5 == "Y") ROW310.IsVisible = true;
                                ROW3101.Value = item.CD_NM;
                                ROW3103.Value = item.CD_V4;
                                break;
                            case "320":
                                if (item.CD_V5 == "Y") ROW320.IsVisible = true;
                                ROW3201.Value = item.CD_NM;
                                ROW3203.Value = item.CD_V4;
                                break;
                            case "330":
                                if (item.CD_V5 == "Y") ROW330.IsVisible = true;
                                ROW3301.Value = item.CD_NM;
                                ROW3303.Value = item.CD_V4;
                                break;
                            case "340":
                                if (item.CD_V5 == "Y") ROW340.IsVisible = true;
                                ROW3401.Value = item.CD_NM;
                                ROW3403.Value = item.CD_V4;
                                break;
                            case "350":
                                if (item.CD_V5 == "Y") ROW350.IsVisible = true;
                                ROW3501.Value = item.CD_NM;
                                ROW3503.Value = item.CD_V4;
                                break;
                            case "360":
                                if (item.CD_V5 == "Y") ROW360.IsVisible = true;
                                ROW3601.Value = item.CD_NM;
                                ROW3603.Value = item.CD_V4;
                                break;
                            case "370":
                                if (item.CD_V5 == "Y") ROW370.IsVisible = true;
                                ROW3701.Value = item.CD_NM;
                                ROW3703.Value = item.CD_V4;
                                break;
                            case "380":
                                if (item.CD_V5 == "Y") ROW380.IsVisible = true;
                                ROW3801.Value = item.CD_NM;
                                ROW3803.Value = item.CD_V4;
                                break;
                            case "390":
                                if (item.CD_V5 == "Y") ROW390.IsVisible = true;
                                ROW3901.Value = item.CD_NM;
                                ROW3903.Value = item.CD_V4;
                                break;
                            case "400":
                                if (item.CD_V5 == "Y") ROW400.IsVisible = true;
                                ROW4001.Value = item.CD_NM;
                                ROW4003.Value = item.CD_V4;
                                break;
                            case "410":
                                if (item.CD_V5 == "Y") ROW410.IsVisible = true;
                                ROW4101.Value = item.CD_NM;
                                ROW4103.Value = item.CD_V4;
                                break;
                            case "420":
                                if (item.CD_V5 == "Y") ROW420.IsVisible = true;
                                ROW4201.Value = item.CD_NM;
                                ROW4203.Value = item.CD_V4;
                                break;
                            case "430":
                                if (item.CD_V5 == "Y") ROW430.IsVisible = true;
                                ROW4301.Value = item.CD_NM;
                                ROW4303.Value = item.CD_V4;
                                break;
                            case "440":
                                if (item.CD_V5 == "Y") ROW440.IsVisible = true;
                                ROW4401.Value = item.CD_NM;
                                ROW4403.Value = item.CD_V4;
                                break;
                            case "450":
                                if (item.CD_V5 == "Y") ROW450.IsVisible = true;
                                ROW4501.Value = item.CD_NM;
                                ROW4503.Value = item.CD_V4;
                                break;
                            case "460":
                                if (item.CD_V5 == "Y") ROW460.IsVisible = true;
                                ROW4601.Value = item.CD_NM;
                                ROW4603.Value = item.CD_V4;
                                break;
                            case "470":
                                if (item.CD_V5 == "Y") ROW470.IsVisible = true;
                                ROW4701.Value = item.CD_NM;
                                ROW4703.Value = item.CD_V4;
                                break;
                            case "480":
                                if (item.CD_V5 == "Y") ROW480.IsVisible = true;
                                ROW4801.Value = item.CD_NM;
                                ROW4803.Value = item.CD_V4;
                                break;
                            case "490":
                                if (item.CD_V5 == "Y") ROW490.IsVisible = true;
                                ROW4901.Value = item.CD_NM;
                                ROW4903.Value = item.CD_V4;
                                break;
                            case "500":
                                if (item.CD_V5 == "Y") ROW500.IsVisible = true;
                                ROW5001.Value = item.CD_NM;
                                ROW5003.Value = item.CD_V4;
                                break;
                            case "510":
                                if (item.CD_V5 == "Y") ROW510.IsVisible = true;
                                ROW5101.Value = item.CD_NM;
                                ROW5103.Value = item.CD_V4;
                                break;
                            case "520":
                                if (item.CD_V5 == "Y") ROW520.IsVisible = true;
                                ROW5201.Value = item.CD_NM;
                                ROW5203.Value = item.CD_V4;
                                break;
                            case "530":
                                if (item.CD_V5 == "Y") ROW530.IsVisible = true;
                                ROW5301.Value = item.CD_NM;
                                ROW5303.Value = item.CD_V4;
                                break;
                            case "540":
                                if (item.CD_V5 == "Y") ROW540.IsVisible = true;
                                ROW5401.Value = item.CD_NM;
                                ROW5403.Value = item.CD_V4;
                                break;
                            case "550":
                                if (item.CD_V5 == "Y") ROW550.IsVisible = true;
                                ROW5501.Value = item.CD_NM;
                                ROW5503.Value = item.CD_V4;
                                break;
                            case "560":
                                if (item.CD_V5 == "Y") ROW560.IsVisible = true;
                                ROW5601.Value = item.CD_NM;
                                ROW5603.Value = item.CD_V4;
                                break;
                            case "570":
                                if (item.CD_V5 == "Y") ROW570.IsVisible = true;
                                ROW5701.Value = item.CD_NM;
                                ROW5703.Value = item.CD_V4;
                                break;
                            case "580":
                                if (item.CD_V5 == "Y") ROW580.IsVisible = true;
                                ROW5801.Value = item.CD_NM;
                                ROW5803.Value = item.CD_V4;
                                break;
                            case "590":
                                if (item.CD_V5 == "Y") ROW590.IsVisible = true;
                                ROW5901.Value = item.CD_NM;
                                ROW5903.Value = item.CD_V4;
                                break;
                            case "600":
                                if (item.CD_V5 == "Y") ROW600.IsVisible = true;
                                ROW6001.Value = item.CD_NM;
                                ROW6003.Value = item.CD_V4;
                                break;
                            case "610":
                                if (item.CD_V5 == "Y") ROW610.IsVisible = true;
                                ROW6101.Value = item.CD_NM;
                                ROW6103.Value = item.CD_V4;
                                break;
                        }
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

        // 실사등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            int CHKCNT = 0;
            DATA_ALL = string.Empty;
            string Cls = string.Empty;
            Dictionary<string, string> Data = new Dictionary<string, string>();
            string Dmy = string.Empty;
            try
            {
                // 입력사항 검증
                if (viewModel.Selected_EQUI_CD == null || picEQUI_CD.SelectedIndex < 0)
                {
                    Toast.ShortMessage("설비코드를 반드시 선택하세요");
                    picEQUI_CD.Focus();
                    return;
                }

                if (viewModel.Selected_ISPI_CLS == null || picISPI_CLS.SelectedIndex < 0)
                {
                    Toast.ShortMessage("항목구분를 반드시 선택하세요");
                    picISPI_CLS.Focus();
                    return;
                }

                if (viewModel.Selected_ISPT_CLS == null || picISPT_CLS.SelectedIndex < 0)
                {
                    Toast.ShortMessage("검사구분을 반드시 선택하세요");
                    picISPT_CLS.Focus();
                    return;
                }

                // 세부데이터보관
                Data.Add(ROW1001.Value.ToString().Substring(0, 1) + "100", ROW1002.Text.GetNullToEmpty());
                Data.Add(ROW1101.Value.ToString().Substring(0, 1) + "110", ROW1102.Text.GetNullToEmpty());
                Data.Add(ROW1201.Value.ToString().Substring(0, 1) + "120", ROW1202.Text.GetNullToEmpty());
                Data.Add(ROW1301.Value.ToString().Substring(0, 1) + "130", ROW1302.Text.GetNullToEmpty());
                Data.Add(ROW1401.Value.ToString().Substring(0, 1) + "140", ROW1402.Text.GetNullToEmpty());
                Data.Add(ROW1501.Value.ToString().Substring(0, 1) + "150", ROW1502.Text.GetNullToEmpty());

                if (ROW1602Y.IsToggled == false && ROW1602N.IsToggled == false)
                    Dmy = "";
                else if (ROW1602Y.IsToggled)
                    Dmy = ROW1602Y.StyleId.GetNullToEmpty();
                else
                    Dmy = ROW1602N.StyleId.GetNullToEmpty();
                Data.Add(ROW1601.Value.ToString().Substring(0, 1) + "160", Dmy);  // YN

                Data.Add(ROW1701.Value.ToString().Substring(0, 1) + "170", ROW1702.Text.GetNullToEmpty());
                Data.Add(ROW1801.Value.ToString().Substring(0, 1) + "180", ROW1802.Text.GetNullToEmpty());

                if (ROW1902Y.IsToggled == false && ROW1902N.IsToggled == false)
                    Dmy = "";
                else if (ROW1902Y.IsToggled)
                    Dmy = ROW1902Y.StyleId.GetNullToEmpty();
                else
                    Dmy = ROW1902N.StyleId.GetNullToEmpty();
                Data.Add(ROW1901.Value.ToString().Substring(0, 1) + "190", Dmy);  // YN  

                if (ROW2002Y.IsToggled == false && ROW2002N.IsToggled == false)
                    Dmy = "";
                else if (ROW2002Y.IsToggled)
                    Dmy = ROW2002Y.StyleId.GetNullToEmpty();
                else
                    Dmy = ROW2002N.StyleId.GetNullToEmpty();
                Data.Add(ROW2001.Value.ToString().Substring(0, 1) + "200", Dmy);  // YN

                Data.Add(ROW2101.Value.ToString().Substring(0, 1) + "210", ROW2102.Text.GetNullToEmpty());
                Data.Add(ROW2201.Value.ToString().Substring(0, 1) + "220", ROW2202.Text.GetNullToEmpty());
                Data.Add(ROW2301.Value.ToString().Substring(0, 1) + "230", ROW2302.Text.GetNullToEmpty());
                Data.Add(ROW2401.Value.ToString().Substring(0, 1) + "240", ROW2402.Text.GetNullToEmpty());
                Data.Add(ROW2501.Value.ToString().Substring(0, 1) + "250", ROW2502.Text.GetNullToEmpty());
                Data.Add(ROW2601.Value.ToString().Substring(0, 1) + "260", ROW2602.Text.GetNullToEmpty());
                Data.Add(ROW2701.Value.ToString().Substring(0, 1) + "270", ROW2702.Text.GetNullToEmpty());
                Data.Add(ROW2801.Value.ToString().Substring(0, 1) + "280", ROW2802.Text.GetNullToEmpty());
                Data.Add(ROW2901.Value.ToString().Substring(0, 1) + "290", ROW2902.Text.GetNullToEmpty());
                Data.Add(ROW3001.Value.ToString().Substring(0, 1) + "300", ROW3002.Text.GetNullToEmpty());
                Data.Add(ROW3101.Value.ToString().Substring(0, 1) + "310", ROW3102.Text.GetNullToEmpty());
                Data.Add(ROW3201.Value.ToString().Substring(0, 1) + "320", ROW3202.Text.GetNullToEmpty());
                Data.Add(ROW3301.Value.ToString().Substring(0, 1) + "330", ROW3302.Text.GetNullToEmpty());
                Data.Add(ROW3401.Value.ToString().Substring(0, 1) + "340", ROW3402.Text.GetNullToEmpty());
                Data.Add(ROW3501.Value.ToString().Substring(0, 1) + "350", ROW3502.Text.GetNullToEmpty());
                Data.Add(ROW3601.Value.ToString().Substring(0, 1) + "360", ROW3602.Text.GetNullToEmpty());

                if (ROW3702Y.IsToggled == false && ROW3702N.IsToggled == false)
                    Dmy = "";
                else if (ROW3702Y.IsToggled)
                    Dmy = ROW3702Y.StyleId.GetNullToEmpty();
                else
                    Dmy = ROW3702N.StyleId.GetNullToEmpty();
                Data.Add(ROW3701.Value.ToString().Substring(0, 1) + "370", Dmy);  // YN  

                if (ROW3802Y.IsToggled == false && ROW3802N.IsToggled == false)
                    Dmy = "";
                else if (ROW3802Y.IsToggled)
                    Dmy = ROW3802Y.StyleId.GetNullToEmpty();
                else
                    Dmy = ROW3802N.StyleId.GetNullToEmpty();
                Data.Add(ROW3801.Value.ToString().Substring(0, 1) + "380", Dmy);  // YN

                if (ROW3902Y.IsToggled == false && ROW3902N.IsToggled == false)
                    Dmy = "";
                else if (ROW3902Y.IsToggled)
                    Dmy = ROW3902Y.StyleId.GetNullToEmpty();
                else
                    Dmy = ROW3902N.StyleId.GetNullToEmpty();
                Data.Add(ROW3901.Value.ToString().Substring(0, 1) + "390", Dmy);  // YN

                Data.Add(ROW4001.Value.ToString().Substring(0, 1) + "400", ROW4002.Text.GetNullToEmpty());
                Data.Add(ROW4101.Value.ToString().Substring(0, 1) + "410", ROW4102.Text.GetNullToEmpty());
                Data.Add(ROW4201.Value.ToString().Substring(0, 1) + "420", ROW4202.Text.GetNullToEmpty());

                if (ROW4302Y.IsToggled == false && ROW4302N.IsToggled == false)
                    Dmy = "";
                else if (ROW4302Y.IsToggled)
                    Dmy = ROW4302Y.StyleId.GetNullToEmpty();
                else
                    Dmy = ROW4302N.StyleId.GetNullToEmpty();
                Data.Add(ROW4301.Value.ToString().Substring(0, 1) + "430", Dmy);  // YN

                Data.Add(ROW4401.Value.ToString().Substring(0, 1) + "440", ROW4402.Text.GetNullToEmpty());
                Data.Add(ROW4501.Value.ToString().Substring(0, 1) + "450", ROW4502.Text.GetNullToEmpty());
                Data.Add(ROW4601.Value.ToString().Substring(0, 1) + "460", ROW4602.Text.GetNullToEmpty());
                Data.Add(ROW4701.Value.ToString().Substring(0, 1) + "470", ROW4702.Text.GetNullToEmpty());
                Data.Add(ROW4801.Value.ToString().Substring(0, 1) + "480", ROW4802.Text.GetNullToEmpty());
                Data.Add(ROW4901.Value.ToString().Substring(0, 1) + "490", ROW4902.Text.GetNullToEmpty());
                Data.Add(ROW5001.Value.ToString().Substring(0, 1) + "500", ROW5002.Text.GetNullToEmpty());
                Data.Add(ROW5101.Value.ToString().Substring(0, 1) + "510", ROW5102.Text.GetNullToEmpty());
                Data.Add(ROW5201.Value.ToString().Substring(0, 1) + "520", ROW5202.Text.GetNullToEmpty());
                Data.Add(ROW5301.Value.ToString().Substring(0, 1) + "530", ROW5302.Text.GetNullToEmpty());
                Data.Add(ROW5401.Value.ToString().Substring(0, 1) + "540", ROW5402.Text.GetNullToEmpty());
                Data.Add(ROW5501.Value.ToString().Substring(0, 1) + "550", ROW5502.Text.GetNullToEmpty());
                DateTime cnvINP_DT = new DateTime(ROW5602.Date.Year, ROW5602.Date.Month, ROW5602.Date.Day);
                string inpINP_DT = "";
                if (ROW5501.Value.ToString().Substring(0, 1) == "*")
                    inpINP_DT = cnvINP_DT.ToString("yyyy-MM-dd");
                Data.Add(ROW5601.Value.ToString().Substring(0, 1) + "560", inpINP_DT);  // 입고일자  
                string inpINP_EMP_NO = "";
                if (viewModel.Selected_EMP_NO == null)
                    inpINP_EMP_NO = viewModel.Selected_EMP_NO.ID.GetNullToEmpty();
                Data.Add(ROW5701.Value.ToString().Substring(0, 1) + "570", inpINP_EMP_NO);  // 입고자
                Data.Add(ROW5801.Value.ToString().Substring(0, 1) + "580", ROW5802.Text.GetNullToEmpty().Trim());
                Data.Add(ROW5901.Value.ToString().Substring(0, 1) + "590", ROW5902.Text.GetNullToEmpty().Trim());
                Data.Add(ROW6001.Value.ToString().Substring(0, 1) + "600", ROW6002.Text.GetNullToEmpty().Trim());
                Data.Add(ROW6101.Value.ToString().Substring(0, 1) + "610", ROW6102.Text.GetNullToEmpty().Trim());

                foreach (KeyValuePair<string, string> pair in Data)
                {
                    // 필수여부체크
                    if (pair.Key.ToString().Substring(0, 1) == "*" && pair.Value.ToString() == "")
                        CHKCNT++;
                    DATA_ALL += pair.Key.ToString().Substring(1, 3) + ":" + pair.Value.ToString() + ",";
                }

                // 항목누락여부
                if (CHKCNT > 0)
                {
                    ShowErrBox("검사항목중에 누락된 항목이 있습니다.");
                    return;
                }

                //DateTime cnvWORK_DT = new DateTime(dteWORK_DT.Date.Year, dteWORK_DT.Date.Month, dteWORK_DT.Date.Day);
                DateTime cnvWORK_DT = new DateTime(dteWORK_DT.Date.Year, dteWORK_DT.Date.Month, dteWORK_DT.Date.Day,
                                                   tmeWORK_DT_TIME.Time.Hours, tmeWORK_DT_TIME.Time.Minutes, 0);


                // 입력값 저장
                viewModel.SelectedItem = new MB020110();
                viewModel.SelectedItem.PDIR_QTY = viewModel.SelectedItemMaster.PDIR_QTY;
                viewModel.SelectedItem.PDIR_NO = viewModel.SelectedItemMaster.PDIR_NO;
                viewModel.SelectedItem.PDIR_SQ = viewModel.SelectedItemMaster.PDIR_SQ;
                viewModel.SelectedItem.PROC_CD = viewModel.SelectedItemMaster.PROC_CD;                              // 지시공정                              
                viewModel.SelectedItem.WORK_DT = cnvWORK_DT.ToString("yyyy-MM-dd HH:mm:ss");                        // 작업일자                              
                viewModel.SelectedItem.EQUI_CD = viewModel.Selected_EQUI_CD.EQUI_CD.ToString().GetNullToEmpty();    // 설비코드
                viewModel.SelectedItem.ISPI_CLS = viewModel.Selected_ISPI_CLS.ID.ToString().GetNullToEmpty();       // 항목구분
                viewModel.SelectedItem.ISPT_CLS = viewModel.Selected_ISPT_CLS.ID.ToString().GetNullToEmpty();       // 검사구분
                viewModel.SelectedItem.DATA_ALL = DATA_ALL;

                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB020100Page());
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


        protected void btnRtnProc_Clicked(object sender, EventArgs e)
        {
            Navigation.RemovePage(this);
            Navigation.PopModalAsync();            
        }

    }
}
