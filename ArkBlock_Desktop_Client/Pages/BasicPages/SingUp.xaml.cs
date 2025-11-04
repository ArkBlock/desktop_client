using ArkBlocks.Model;
using ArkBlocks.ViewModel;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Graphics;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ArkBlocks.View
{
    public sealed partial class SingUp : Window
    {
        public ViewModels ViewModel { get; }

        public SingUp()
        {
            this.ExtendsContentIntoTitleBar = true;

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
            var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);

            appWindow.Resize(new SizeInt32(400, 530));

            var displayInfo = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(windowId, Microsoft.UI.Windowing.DisplayAreaFallback.Primary);
            var centerX = (displayInfo.WorkArea.Width - 460) / 2;
            var centerY = (displayInfo.WorkArea.Height - 650) / 2;
            appWindow.Move(new PointInt32(centerX, centerY));

            this.InitializeComponent();
            ViewModel = new ViewModels();
            RootGrid.DataContext = ViewModel;

            PasswordBox.PasswordChanged += PasswordBox_PasswordChanged;
            ViewModel.SignUpSucceeded += OnSignUpSucceeded;
            RootGrid.Background = null;
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ViewModel.Password = PasswordBox.Password;
        }

        private void OnSignUpSucceeded()
        {
            var loginWindow = new Login();
            loginWindow.Activate();

            this.Close();
        }
    }
}
