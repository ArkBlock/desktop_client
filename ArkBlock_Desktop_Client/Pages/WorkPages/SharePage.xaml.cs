using ArkBlocks.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace ArkBlocks.Pages
{
    public sealed partial class SharePage : Page
    {
        private Models? _currentUser;
        private ProjectModel? _selectedProject;

        public ObservableCollection<ProjectModel> SharedProjects { get; set; } = new();

        public SharePage()
        {
            this.InitializeComponent();
            this.Loaded += SharePage_Loaded;
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is Models user)
                _currentUser = user;
        }

        private async void SharePage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadSharedProjectsAsync();
        }

        private async Task LoadSharedProjectsAsync()
        {
            SharedProjects.Clear();
            if (_currentUser == null) return;

            var allShared = await ProjectStorage.LoadAllSharedProjectsAsync();

            foreach (var p in allShared)
            {
                if (string.IsNullOrEmpty(p.OwnerID)) continue;
                SharedProjects.Add(p);
            }
        }

        private async void OnProjectClicked(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is ProjectModel project)
            {
                _selectedProject = project;

                var contentStack = new StackPanel
                {
                    Orientation = Orientation.Vertical,
                    Spacing = 10
                };

                // 작성자
                contentStack.Children.Add(new TextBlock
                {
                    Text = $"작성자: {project.OwnerID}",
                    FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
                });

                // 이미지 (Viewbox 사용, 모달 최대 높이 기준)
                contentStack.Children.Add(new Viewbox
                {
                    Stretch = Stretch.Uniform,
                    MaxHeight = this.XamlRoot.Size.Height * 0.7, // 화면의 70%까지
                    Child = new Image
                    {
                        Source = new BitmapImage(new Uri(project.ImagePath ?? "ms-appx:///Assets/placeholder.png")),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    }
                });

                // 설명 (ScrollViewer, 최대 높이 모달 남은 공간)
                contentStack.Children.Add(new ScrollViewer
                {
                    Content = new TextBlock
                    {
                        Text = string.IsNullOrEmpty(project.Description) ? "설명 없음" : project.Description,
                        TextWrapping = TextWrapping.Wrap
                    },
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    MaxHeight = this.XamlRoot.Size.Height * 0.25 // 나머지 25% 정도
                });

                // 모달 생성
                var dialog = new ContentDialog
                {
                    Title = project.Name,
                    Content = contentStack,
                    PrimaryButtonText = "내 프로젝트에 추가",
                    CloseButtonText = "닫기",
                    XamlRoot = this.XamlRoot,
                    MaxHeight = this.XamlRoot.Size.Height * 0.95 // 모달 최대 높이
                };

                dialog.PrimaryButtonClick += OnAddToMyProjects;
                await dialog.ShowAsync();
            }
        }

        private async void OnAddToMyProjects(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            if (_selectedProject == null || _currentUser == null)
                return;

            var newProject = new ProjectModel
            {
                Name = _selectedProject.Name,
                Description = _selectedProject.Description,
                CanvasItems = _selectedProject.CanvasItems, // Canvas 정보 그대로 복사
                ImagePath = _selectedProject.ImagePath,
                OwnerID = _currentUser.ID,
                IsShared = false
            };

            await ProjectStorage.AddProjectAsync(_currentUser.ID, newProject);

            // 완료 메시지
            var msg = new ContentDialog
            {
                Title = "✅ 추가 완료",
                Content = $"프로젝트 '{newProject.Name}'이(가) 내 프로젝트에 저장되었습니다.",
                CloseButtonText = "확인",
                XamlRoot = this.XamlRoot
            };
            await msg.ShowAsync();
        }
    }
}
