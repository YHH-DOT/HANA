using FactPDA.Models;
using FactPDA.ViewModels;
using FactPOP.Models;
using FactPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Threading;
using System.Threading.Tasks;
using Plugin.Settings;
using Plugin.Settings.Abstractions;
using Acr.UserDialogs;


namespace FactPDA.Views
{
    public partial class LoginPage : ContentPage
    {
        public static string SetLOGIN_ID
        {
            get => CrossSettings.Current.GetValueOrDefault("SetLOGIN_ID", "");
            set => CrossSettings.Current.AddOrUpdateValue("SetLOGIN_ID", value);
        }

        public static string SetPWD
        {
            get => CrossSettings.Current.GetValueOrDefault("SetPWD", "");
            set => CrossSettings.Current.AddOrUpdateValue("SetPWD", value);
        }

        public static string SetIsSave
        {
            get => CrossSettings.Current.GetValueOrDefault("SetIsSave", "");
            set => CrossSettings.Current.AddOrUpdateValue("SetIsSave", value);
        }

        public static string FontSize
        {
            get => CrossSettings.Current.GetValueOrDefault("SetFontSize", "");
            set => CrossSettings.Current.AddOrUpdateValue("SetFontSize", value);
        }

        public LoginPage()
        {
            InitializeComponent();
            IsBusy = false;

            // 폰트정리
            if (FontSize.GetNullToEmpty() != "")
            {
                Application.Current.Resources["DefaultFontSize"] = Convert.ToDouble(FontSize);
                Application.Current.Resources["GroupCaptionLabelFontSize"] = Convert.ToDouble(FontSize) + 2;
                Application.Current.Resources["MiddleTitleLabelFontSize"] = Convert.ToDouble(FontSize);
                OnAppearing();
            }

            // 레지스트의 값 가져와서 표시
            if (SetIsSave == "True")
            {
                LOGIN_ID.Text = SetLOGIN_ID;
                PWD.Text = SetPWD;
                swiIsSave.IsToggled = true;
            }
        }

        async void btnLogin_Clicked(object sender, EventArgs e)
        {
            // 입력자료검사
            if (LOGIN_ID.Text.GetNullToEmpty() == "")
            {
                Toast.LongMessage("ID를 입력하세요");
                return;
            }

            if (PWD.Text.GetNullToEmpty() == "")
            {
                Toast.LongMessage("비밀번호를 입력하세요");
                return;
            }

            if (IsBusy)
            {
                Toast.LongMessage("이미 실행중입니다.");
                await Task.Delay(3000);
                return;
            }

            IsBusy = true;
            try
            {

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_MB000100L10_R10", new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_LOGIN_ID", LOGIN_ID.Text)
                    //.DataTableColumnInputData("V_PWD", PWD.Text)
                    .DataTableColumnInputData("V_PWD", AES.AESEncrypt128(PWD.Text.Trim(), null)
                    )
                ));

                // 자료조회
                ReturnData rtn = new ReturnData();
                using (UserDialogs.Instance.Loading("Loading..."))
                {
                    await Task.Run(() =>
                    {
                        rtn = DataCommon.ProcCall(list);
                    });
                }

                if (rtn.success)
                {
                    DataTable table = rtn.data.GetData(0);
                    GlobalVar.EmpNo = table.Rows[0]["EMP_NO"].ToString();
                    GlobalVar.EmpNm = table.Rows[0]["EMP_NM"].ToString();
                    GlobalVar.OrgNo = table.Rows[0]["ORG_NO"].ToString();
                    GlobalVar.OrgNm = table.Rows[0]["ORG_NM"].ToString();

                    // TODO 레지스트에 값 저장
                    if (swiIsSave.IsToggled)
                    {
                        SetLOGIN_ID = LOGIN_ID.Text;
                        SetPWD = PWD.Text;
                        SetIsSave = "True";
                    }
                    else
                    {
                        SetLOGIN_ID = LOGIN_ID.Text;
                        SetPWD = PWD.Text;
                        SetIsSave = "False";
                    }

                    // 메인메뉴로 이동
                    MobileUtil.Playsound("OK");
                    Navigation.InsertPageBefore(new MainMenuPage(), this);
                    await Navigation.PopAsync();
                }
                else
                {
                    MobileUtil.Playsound("NG");
                    await DisplayAlert("오류", "ID 또는 비밀번호를 입력하세요", "확인");
                }
            }
            catch (Exception ex)
            {
                MobileUtil.Playsound("NG");
                await DisplayAlert("오류", ex.Message, "확인");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void btnFontChange_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new FontChangePage());
        }

        public void btnSetting_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new SettingPage());
        }
    }
}
