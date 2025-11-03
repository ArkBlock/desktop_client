using ArkBlocks.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ArkBlocks.View
{
    public sealed partial class Project : Window
    {
        private Models _currentUser;

        public Project(Models user)
        {
            this.InitializeComponent();
            _currentUser = user;

            // 초기 페이지로 ProjectPage 열기
            ContentFrame.Navigate(typeof(Pages.ProjectPage), _currentUser);
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem item)
            {
                switch (item.Tag.ToString())
                {
                    case "projectPage":
                        ContentFrame.Navigate(typeof(Pages.ProjectPage), _currentUser);
                        break;
                    case "settingsPage":
                        ContentFrame.Navigate(typeof(Pages.SettingsPage));
                        break;
                   
                }
            }
        }
    }
}
