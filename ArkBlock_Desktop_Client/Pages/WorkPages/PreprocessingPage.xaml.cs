using ArkBlocks.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;
using IOPath = System.IO.Path;

namespace ArkBlocks.Pages
{
    public sealed partial class PreprocessingPage : Page
    {
        public ObservableCollection<ImageClassModel> ImageClasses { get; set; } = new();

        private ProjectModel? _currentProject;
        private Models? _currentUser;
        private preprocessingModel? _currentpreprocessingModel;

        public PreprocessingPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is ValueTuple<ProjectModel, Models> tuple)
            {
                _currentProject = tuple.Item1;
                _currentUser = tuple.Item2;

                ImageClassList.ItemsSource = ImageClasses;
            }
        }

        #region UI 이벤트 핸들러

        private async void AddImageClass_Click(object sender, RoutedEventArgs e)
        {
            string className = ClassNameBox.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(className))
            {
                await ShowMessageAsync("경고", "클래스 이름을 입력하세요.");
                return;
            }

            if (ImageClasses.Any(c => c.Name.Equals(className, StringComparison.OrdinalIgnoreCase)))
            {
                await ShowMessageAsync("중복됨", "이미 존재하는 클래스입니다.");
                return;
            }

            ImageClasses.Add(new ImageClassModel { Name = className });
            ClassNameBox.Text = "";
        }

        private async void UploadImages_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not string className) return;
            var targetClass = ImageClasses.FirstOrDefault(c => c.Name == className);
            if (targetClass == null) return;

            try
            {
                var folder = await PickFolderAsync();
                if (folder == null) return;

                await LoadImagesFromFolder(folder, targetClass);
            }
            catch (Exception ex)
            {
                await ShowMessageAsync("오류", $"이미지 불러오기 실패: {ex.Message}");
            }
        }

        private void DeleteClass_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not string className) return;
            var target = ImageClasses.FirstOrDefault(c => c.Name == className);
            if (target != null)
                ImageClasses.Remove(target);
        }

        private async void SaveDataset_Click(object sender, RoutedEventArgs e)
        {
            string datasetName = DatasetNameTextBox.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(datasetName))
            {
                await ShowMessageAsync("경고", "데이터셋 이름을 입력하세요.");
                return;
            }

            if (ImageClasses.Count == 0)
            {
                await ShowMessageAsync("경고", "저장할 클래스가 없습니다.");
                return;
            }

            try
            {
                var localFolder = ApplicationData.Current.LocalFolder.Path;
                var projectFolder = IOPath.Combine(localFolder, "Datasets", "Custom",
                    MakeSafeFilename(_currentProject?.Name ?? "DefaultProject"));
                Directory.CreateDirectory(projectFolder);

                var safeName = MakeSafeFilename(datasetName);
                var datasetFolder = IOPath.Combine(projectFolder, safeName);
                Directory.CreateDirectory(datasetFolder);

                foreach (var cls in ImageClasses)
                {
                    var classFolderName = MakeSafeFilename(cls.Name);
                    var classFolder = IOPath.Combine(datasetFolder, classFolderName);
                    Directory.CreateDirectory(classFolder);

                    int idx = 0;
                    foreach (var storageFile in cls.ImageFiles)
                    {
                        idx++;
                        var ext = storageFile.FileType;
                        string destFileName = $"{classFolderName}_{idx:D4}{ext}";
                        string destPath = IOPath.Combine(classFolder, destFileName);

                        try
                        {
                            await storageFile.CopyAsync(
                                await StorageFolder.GetFolderFromPathAsync(classFolder),
                                destFileName,
                                NameCollisionOption.ReplaceExisting);
                        }
                        catch
                        {
                            using var src = await storageFile.OpenReadAsync();
                            using var stream = src.AsStreamForRead();
                            using var fs = new FileStream(destPath, FileMode.Create, FileAccess.Write);
                            await stream.CopyToAsync(fs);
                        }
                    }
                }

                if (_currentpreprocessingModel != null)
                {
                    _currentpreprocessingModel.CustomDatasets ??= new System.Collections.Generic.List<DatasetInfo>();

                    if (!_currentpreprocessingModel.CustomDatasets.Any(ds => ds.DatasetName == datasetName))
                    {
                        _currentpreprocessingModel.CustomDatasets.Add(new DatasetInfo
                        {
                            DatasetName = datasetName,
                            DatasetPath = datasetFolder
                        });
                    }

                    await SaveCustomDatasetsAsync();
                }

                await ShowMessageAsync("성공", $"데이터셋 '{datasetName}' 저장 완료!\n{datasetFolder}");

                ImageClasses.Clear();
                DatasetNameTextBox.Text = "";
            }
            catch (Exception ex)
            {
                await ShowMessageAsync("오류", $"저장 중 오류 발생: {ex.Message}");
            }
        }

        #endregion

        #region 헬퍼 메서드

        private async Task ShowMessageAsync(string title, string content)
        {
            var dlg = new ContentDialog
            {
                Title = title,
                Content = content,
                CloseButtonText = "확인",
                XamlRoot = this.Content.XamlRoot
            };
            await dlg.ShowAsync();
        }

        private async Task<StorageFolder?> PickFolderAsync()
        {
            var folderPicker = new FolderPicker();
            folderPicker.FileTypeFilter.Add("*");

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
            WinRT.Interop.InitializeWithWindow.Initialize(folderPicker, hwnd);

            return await folderPicker.PickSingleFolderAsync();
        }

        private async Task LoadImagesFromFolder(StorageFolder folder, ImageClassModel targetClass)
        {
            var files = await folder.GetFilesAsync();
            foreach (var file in files.Where(f => f.FileType is ".jpg" or ".jpeg" or ".png"))
            {
                var bitmap = new BitmapImage();
                using var stream = await file.OpenAsync(FileAccessMode.Read);
                await bitmap.SetSourceAsync(stream);
                targetClass.Images.Add(bitmap);
                targetClass.ImageFiles.Add(file);
            }
        }

        private string MakeSafeFilename(string name)
        {
            foreach (var c in IOPath.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }

        private async Task SaveCustomDatasetsAsync()
        {
            if (_currentpreprocessingModel == null || _currentProject == null) return;

            var projectFolder = IOPath.Combine(
                ApplicationData.Current.LocalFolder.Path,
                "Datasets",
                "Custom",
                MakeSafeFilename(_currentProject.Name)
            );
            Directory.CreateDirectory(projectFolder);

            var jsonPath = IOPath.Combine(projectFolder, "custom_datasets.json");
            var options = new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = System.Text.Json.JsonSerializer.Serialize(
                _currentpreprocessingModel.CustomDatasets ?? new System.Collections.Generic.List<DatasetInfo>(),
                options);
            await File.WriteAllTextAsync(jsonPath, json);
        }

        #endregion
    }
}