using ArkBlocks.Model;
using Microsoft.UI.Composition;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using System;
using Windows.Graphics;
using Windows.System;
using WinRT;

namespace ArkBlocks.View
{
    public sealed partial class MainWindow : Window
    {
        private MicaController _micaController;
        private Models _currentUser;
        public MainWindow(Models user)
        {
            this.InitializeComponent();
            _currentUser = user;

            if (MicaController.IsSupported())
            {
                _micaController = new MicaController
                {
                    Kind = MicaKind.BaseAlt
                };
                _micaController.AddSystemBackdropTarget(this.As<ICompositionSupportsSystemBackdrop>());
            }

            this.ExtendsContentIntoTitleBar = true;
            this.SetTitleBar(CustomTitleBar);
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
            var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);

            appWindow.Resize(new SizeInt32(1400, 700));
            var displayInfo = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(windowId,
                Microsoft.UI.Windowing.DisplayAreaFallback.Primary);
            var centerX = (displayInfo.WorkArea.Width - 1400) / 2;
            var centerY = (displayInfo.WorkArea.Height - 700) / 2;
            appWindow.Move(new PointInt32(centerX, centerY));

            ContentFrame.Navigate(typeof(Pages.ProjectPage), _currentUser, new EntranceNavigationTransitionInfo());
        }

        private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.InvokedItemContainer is NavigationViewItem item)
            {
                switch (item.Tag?.ToString())
                {
                    case "작업":
                        ContentFrame.Navigate(typeof(Pages.DatasetPage), _currentUser, new EntranceNavigationTransitionInfo());
                        break;
                    case "프로젝트":
                        ContentFrame.Navigate(typeof(Pages.ProjectPage), _currentUser, new EntranceNavigationTransitionInfo());
                        break;
                    case "공유":
                        ContentFrame.Navigate(typeof(Pages.SharePage), _currentUser, new EntranceNavigationTransitionInfo());
                        break;
                }
            }
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e) { }
        private void OnProfileClicked(object sender, RoutedEventArgs e) { }
        private void OnSettingsClicked(object sender, RoutedEventArgs e) { }
        private void OnLogoutClicked(object sender, RoutedEventArgs e) { }
    }
}
