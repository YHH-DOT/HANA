using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace FactPDA.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainMenuPage : BasePage
    {
        private string runfile = "";
        public MainMenuPage()
        {
            InitializeComponent();

            var tapImage = new TapGestureRecognizer();
            //Binding events
            tapImage.Tapped += tapImage_Tapped;
            //Associating tap events to the image buttons
            main_icon01.GestureRecognizers.Add(tapImage);
            main_icon05.GestureRecognizers.Add(tapImage);
            main_icon20.GestureRecognizers.Add(tapImage);
            main_icon06.GestureRecognizers.Add(tapImage);
            main_icon19.GestureRecognizers.Add(tapImage);
            main_icon07.GestureRecognizers.Add(tapImage);
            main_icon08.GestureRecognizers.Add(tapImage);
            main_icon18.GestureRecognizers.Add(tapImage);
            main_icon17.GestureRecognizers.Add(tapImage);
            main_icon16.GestureRecognizers.Add(tapImage);
            main_icon21.GestureRecognizers.Add(tapImage);

        }

        void tapImage_Tapped(object sender, EventArgs e)
        {
            if (runfile == "run")
                return;

            Image image = sender as Image;
            FileImageSource fileName = image.Source as FileImageSource;
            if (fileName.File == "icon_01.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB010100Page());
            }
            else if (fileName.File == "icon_05.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB050100Page());
            }
            else if (fileName.File == "icon_06.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB060100Page());
            }
            else if (fileName.File == "icon_07.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB070100Page());
            }
            else if (fileName.File == "icon_08.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB080100Page());
            }
            else if (fileName.File == "icon_16.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB160100Page());
            }
            else if (fileName.File == "icon_21.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB160200Page());
            }
            else if (fileName.File == "icon_17.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB170100Page());
            }
            else if (fileName.File == "icon_18.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB180100Page());
            }
            else if (fileName.File == "icon_19.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB190100Page());
            }
            else if (fileName.File == "icon_20.png")
            {
                runfile = "run";
                Navigation.PushAsync(new MB200100Page());
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (Xamarin.Forms.Device.Idiom == TargetIdiom.Phone)
            {
                main_icon01.HeightRequest = 200;
                main_icon05.HeightRequest = 200;
                main_icon20.HeightRequest = 200;
                main_icon06.HeightRequest = 200;
                main_icon19.HeightRequest = 200;
                main_icon07.HeightRequest = 200;
                main_icon08.HeightRequest = 200;
                main_icon18.HeightRequest = 200;
                main_icon17.HeightRequest = 200;


            }
            else if (Xamarin.Forms.Device.Idiom == TargetIdiom.Tablet)
            {
                main_icon01.HeightRequest = 200;
                main_icon05.HeightRequest = 200;
                main_icon20.HeightRequest = 200;
                main_icon06.HeightRequest = 200;
                main_icon19.HeightRequest = 200;
                main_icon07.HeightRequest = 200;
                main_icon08.HeightRequest = 200;
                main_icon18.HeightRequest = 200;
                main_icon17.HeightRequest = 200;


            }
            runfile = "";
        }

        // 재조회
        public override void ReFresh()
        {
            base.ReFresh();
            runfile = "";
        }
    }
}

