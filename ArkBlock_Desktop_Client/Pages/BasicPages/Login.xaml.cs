using ArkBlocks.Model;
using ArkBlocks.View;
using ArkBlocks.ViewModel;
using CommunityToolkit.WinUI;
using CommunityToolkit.WinUI.Lottie;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using Windows.Foundation;
using Windows.Graphics;
using Windows.Storage;

namespace ArkBlocks
{
    public sealed partial class Login : Window
    {
        public ViewModels ViewModel { get; }
        public Login()
        {
            this.ExtendsContentIntoTitleBar = true;

            this.InitializeComponent();
            LoadLottieAsync();

            ViewModel = new ViewModels();
            RootGrid.DataContext = ViewModel;

            PasswordBox.PasswordChanged += PasswordBox_PasswordChanged;
            ViewModel.LoginSucceeded += OnLoginSucceeded;
            ViewModel.SignUpRequested += OnSignUpRequested;

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
            var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
            appWindow.Resize(new SizeInt32(1000, 530));

            var displayInfo = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(windowId, Microsoft.UI.Windowing.DisplayAreaFallback.Primary);
            var centerX = (displayInfo.WorkArea.Width - 460) / 2;
            var centerY = (displayInfo.WorkArea.Height - 650) / 2;
            appWindow.Move(new PointInt32(centerX, centerY));
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                ViewModel.Password = passwordBox.Password;
            }
        }
        private void OnSignUpRequested()
        {
            var signUpWindow = new SingUp();
            signUpWindow.Activate();
            this.Close();
        }
        private void OnLoginSucceeded(Models user)
        {
            var mainWindow = new MainWindow(user);
            App.MainWindow = mainWindow; 
            mainWindow.Activate();
            this.Close();
        }
        private async void LoadLottieAsync()
        {
            try
            {
                await DispatcherQueue.EnqueueAsync(async () =>
                {
                    // Lottie 파일 불러오기
                    var file = await StorageFile.GetFileFromApplicationUriAsync(
                        new Uri("ms-appx:///Assets/log.json")
                    );

                    var lottie = new LottieVisualSource();
                    await lottie.SetSourceAsync(file);

                    // AnimatedVisualPlayer에 연결
                    LottiePlayer.Source = lottie;
                    LottiePlayer.PlaybackRate = 1.0;
                    LottiePlayer.AutoPlay = true;
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lottie 로드 실패: {ex.Message}");
            }
        }
    }
}
