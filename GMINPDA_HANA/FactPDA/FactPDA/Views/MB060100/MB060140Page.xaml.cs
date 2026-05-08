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

using System.IO;
using System.Drawing;
using System.IO.Compression;

using Plugin.Media;
using Plugin.Media.Abstractions;
using Android.Graphics;


namespace FactPDA.Views
{
    /// <summary>
    /// 작업사진등록
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    // 작업사진등록 메인
    public partial class MB060140Page : BasePage
    {
        // 뷰모델 선언
        MB060140ViewModel viewModel;

        public string base64FILE = null;
        public string strFILE_NM = "";

        // 생성자
        public MB060140Page()
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            BindingContext = viewModel = new MB060140ViewModel();
            viewModel.LoadItemsCommand.Execute(null);
        }

        public MB060140Page(MB060100 TransedItem)
        {
            InitializeComponent();

            // 뷰-뷰모델 바인딩
            viewModel = new MB060140ViewModel();
            viewModel.SelectedItemMaster = TransedItem;
            BindingContext = viewModel;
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

        async void OnSaveClicked(object sender, EventArgs e)
        {
            var answer = await DisplayAlert("확인", "저장하시겠습니까?", "확인", "취소");
            if (answer)
            {
                btnSavProc_Clicked(sender, e);
            }
            else return;
        }
        // 사진촬영
        async void btnSpcProc_Clicked(object sender, EventArgs args)
        {
            if (!CrossMedia.Current.IsCameraAvailable || !CrossMedia.Current.IsTakePhotoSupported)
            {
                await DisplayAlert("No Camera", ":( No camera avaialble.", "OK");
                return;
            }

            var file = await CrossMedia.Current.TakePhotoAsync(new Plugin.Media.Abstractions.StoreCameraMediaOptions
            {
                Directory = "Test",
                SaveToAlbum = true,
                CompressionQuality = 75,
                CustomPhotoSize = 50,
                PhotoSize = PhotoSize.MaxWidthHeight,
                MaxWidthHeight = 1000,
                DefaultCamera = CameraDevice.Front
            });

            if (file == null)
                return;

            // 저장용
            var streambase = file.GetStream();
            var bytes = new byte[streambase.Length];
            await streambase.ReadAsync(bytes, 0, (int)streambase.Length);
            base64FILE = System.Convert.ToBase64String(bytes);
            strFILE_NM = file.Path;

            // 화면표시용
            //await DisplayAlert("File Location", file.Path, "OK");
            image.Source = ImageSource.FromStream(() =>
            {
                var stream = file.GetStream();
                file.Dispose();
                return stream;
            });
        }

        // 불러오기
        async void btnOthProc_Clicked(object sender, EventArgs e)
        {
            if (!CrossMedia.Current.IsPickPhotoSupported)
            {
                await DisplayAlert("Photos Not Supported", ":( Permission not granted to photos.", "OK");
                return;
            }
            var file = await Plugin.Media.CrossMedia.Current.PickPhotoAsync(new Plugin.Media.Abstractions.PickMediaOptions
            {
                PhotoSize = Plugin.Media.Abstractions.PhotoSize.Small,

            });

            if (file == null)
                return;

            // 저장용
            var streambase = file.GetStream();
            var bytes = new byte[streambase.Length];
            await streambase.ReadAsync(bytes, 0, (int)streambase.Length);
            base64FILE = System.Convert.ToBase64String(bytes);
            strFILE_NM = file.Path;

            // 화면표시
            image.Source = ImageSource.FromStream(() =>
            {
                var stream = file.GetStream();
                file.Dispose();
                return stream;
            });
        }

        // 사진등록
        protected void btnSavProc_Clicked(object sender, EventArgs e)
        {
            // 초기화
            viewModel.IsDBOK = false;
            viewModel.CntDBCOUNT = 0;
            viewModel.ErrMESSAGE = "";

            if (strFILE_NM == "")
            {
                ShowErrBox("파일을 선택하세요.");
                return;
            }

            try
            {
                // 입력값 저장
                viewModel.SelectedItem = new MB060140();
                viewModel.SelectedItem.IMG_DAT = base64FILE;
                viewModel.SelectedItem.FILE_NM = strFILE_NM;
                viewModel.SelectedItem.EDIR_NO = viewModel.SelectedItemMaster.EDIR_NO;
                viewModel.SelectedItem.EDIR_SQ = viewModel.SelectedItemMaster.EDIR_SQ;
                viewModel.SelectedItem.REMK = txtREMK.Text;
                // 저장
                viewModel.SaveItemsCommand.Execute(null);
                if (viewModel.IsDBOK)
                {
                    ShowMsgBox("정상처리했습니다.");
                    image.Source = null;
                    Navigation.RemovePage(this);
                    Navigation.PopModalAsync();                    
                    Navigation.PushAsync(new MB060100Page());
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
