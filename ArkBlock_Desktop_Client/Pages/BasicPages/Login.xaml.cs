using ArkBlock.Model;
using ArkBlock.View;
using CommunityToolkit.WinUI;
using CommunityToolkit.WinUI.Lottie;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using Windows.Graphics;
using Windows.Storage;

namespace ArkBlock
{
    public sealed partial class Login : Window
    {
        public Login()
        {
            this.ExtendsContentIntoTitleBar = true;
            this.InitializeComponent();

            LoadLottieAsync();
            ProjectStorage.CreateAIFolderAsync();

            // 창 크기 및 위치 설정
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
            var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
            appWindow.Resize(new SizeInt32(800, 700));

            var displayInfo = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(windowId, Microsoft.UI.Windowing.DisplayAreaFallback.Primary);
            var centerX = (displayInfo.WorkArea.Width - 800) / 2;
            var centerY = (displayInfo.WorkArea.Height - 700) / 2;
            appWindow.Move(new PointInt32(centerX, centerY));
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            // 기본 사용자 생성 (필요한 경우)
            var defaultUser = new Models
            {
                ID = "default_user",
                Name = "사용자"
                // 필요한 다른 속성들 추가
            };

            var mainWindow = new MainWindow(defaultUser);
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
                    var file = await StorageFile.GetFileFromApplicationUriAsync(
                        new Uri("ms-appx:///Assets/log.json")
                    );

                    var lottie = new LottieVisualSource();
                    await lottie.SetSourceAsync(file);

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