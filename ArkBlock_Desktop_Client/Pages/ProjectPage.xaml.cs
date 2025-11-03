using ArkBlocks.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using IOPath = System.IO.Path;

namespace ArkBlocks.Pages
{
    public sealed partial class ProjectPage : Page
    {
        private Models _currentUser;

        // UI에 바인딩될 프로젝트 리스트
        public ObservableCollection<ProjectModel> Projects { get; set; } = new ObservableCollection<ProjectModel>();

        public ProjectPage()
        {
            this.InitializeComponent();
            this.Loaded += ProjectPage_Loaded;
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is Models user)
                _currentUser = user;
        }

        // 페이지 로드 시 프로젝트 불러오기
        private async void ProjectPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (_currentUser != null)
            {
                try
                {
                    await LoadProjectsAsync();
                }
                catch (Exception ex)
                {
                    await ShowErrorAsync("프로젝트 로드 실패", ex);
                }
            }
        }

        // 프로젝트 불러오기
        private async Task LoadProjectsAsync()
        {
            Projects.Clear();
            var list = await ProjectStorage.LoadProjectsAsync(_currentUser.ID);

            foreach (var p in list)
                Projects.Add(p);
        }

        // 새 프로젝트 만들기
        private async void CreateProject_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null) return;

            var nameBox = new TextBox { PlaceholderText = "프로젝트 이름" };
            var descBox = new TextBox { PlaceholderText = "설명" };
            var stack = new StackPanel { Spacing = 8 };
            stack.Children.Add(nameBox);
            stack.Children.Add(descBox);

            var dialog = new ContentDialog
            {
                Title = "새 프로젝트",
                Content = stack,
                PrimaryButtonText = "저장",
                CloseButtonText = "취소",
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result != ContentDialogResult.Primary)
                return;

            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                await ShowErrorAsync("입력 오류", "프로젝트 이름은 비어 있을 수 없습니다.");
                return;
            }

            var project = new ProjectModel
            {
                Name = nameBox.Text.Trim(),
                Description = descBox.Text.Trim()
            };

            try
            {
                await ProjectStorage.AddProjectAsync(_currentUser.ID, project);
                Projects.Add(project); 
            }
            catch (Exception ex)
            {
                await ShowErrorAsync("프로젝트 저장 실패", ex);
            }
        }

        // 프로젝트 열기
        private void OpenProject_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is ProjectModel project)
            {
                Frame.Navigate(typeof(DatasetPage), (project, _currentUser));
            }
        }

        // 예외 및 메시지 표시용
        private async Task ShowErrorAsync(string title, Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"{title}: {ex.Message}\n{ex.StackTrace}");
            var dialog = new ContentDialog
            {
                Title = title,
                Content = ex.Message,
                CloseButtonText = "확인",
                XamlRoot = this.XamlRoot
            };
            await dialog.ShowAsync();
        }

        private async Task ShowErrorAsync(string title, string message)
        {
            System.Diagnostics.Debug.WriteLine($"{title}: {message}");
            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "확인",
                XamlRoot = this.XamlRoot
            };
            await dialog.ShowAsync();
        }

        private async void Share_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is ProjectModel project)
            {
                if (_currentUser == null) return;
                project.OwnerID = _currentUser.ID;

                try
                {
                    await ProjectStorage.ShareProjectAsync(_currentUser.ID, project);

                    var dlg = new ContentDialog
                    {
                        Title = "공유 완료",
                        Content = $"'{project.Name}' 프로젝트를 공유했습니다.",
                        CloseButtonText = "확인",
                        XamlRoot = this.XamlRoot
                    };
                    await dlg.ShowAsync();
                }
                catch
                {
                    var dlg = new ContentDialog
                    {
                        Title = "오류",
                        Content = "프로젝트 공유 중 오류가 발생했습니다.",
                        CloseButtonText = "확인",
                        XamlRoot = this.XamlRoot
                    };
                    await dlg.ShowAsync();
                }
            }
        }

        // 파일 이름 안전하게 변환
        private string MakeSafeFilename(string name)
        {
            foreach (var c in IOPath.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }
    }
}
