using ArkBlock.Controls;
using ArkBlock.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Streams;
using Microsoft.UI.Xaml.Controls;
using IOPath = System.IO.Path;
using Path = Microsoft.UI.Xaml.Shapes.Path;
using System.Numerics;
using System.Runtime.InteropServices.WindowsRuntime;


namespace ArkBlock.Pages
{
    public sealed partial class DatasetPage : Page
    {
        #region 저장 및 복원
        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is ValueTuple<ProjectModel, Models> tuple)
            {
                _currentProject = tuple.Item1;
                _currentUser = tuple.Item2;

                LoadProjectCanvas(_currentProject);
                LoadAllDatasetsFromFolders();
            }
        }
        private void LoadProjectCanvas(ProjectModel project)
        {
            MainCanvas.Children.Clear();
            Items.Clear();

            int nodeIdCounter = 1;

            foreach (var itemData in project.CanvasItems)
            {
                string title = itemData.Title;
                ICanvasNode node = null;

                var allItems = RegressionItems
                    .Concat(ConvolutionItems)
                    .Concat(NormalizationItems)
                    .Concat(PoolingItems)
                    .Concat(RecurrentItems)
                    .Concat(TransformationItems);

                var foundItem = allItems.FirstOrDefault(i => i.Name == title);

                if (foundItem != null)
                {
                    node = new NodeControl(foundItem.Type) { Title = title };
                }
                else
                {
                    node = new NodeControl("Dataset") { Title = title };
                }

                node.Id = nodeIdCounter++;

                node.SetOptions(itemData.Hyperparameters.ToDictionary(kv => kv.Key, kv => (object)kv.Value));

                if (node is UIElement element)
                {
                    element.PointerPressed += Node_PointerPressed;
                    element.PointerMoved += Node_PointerMoved;
                    element.PointerReleased += Node_PointerReleased;
                }

                node.RegisterPortEvents(Port_PointerPressed, Port_PointerEntered, Port_PointerExited);

                var item = new CanvasItem
                {
                    Left = itemData.Left,
                    Top = itemData.Top,
                    Element = (UIElement)node
                };

                MainCanvas.Children.Add((UIElement)node);

                var visual = ElementCompositionPreview.GetElementVisual((UIElement)node);
                visual.Offset = new Vector3((float)item.Left, (float)item.Top, 0);
                visual.Opacity = 0;

                Items.Add(item);
            }

            var pendingConnections = new List<Connection>();
            foreach (var itemData in project.CanvasItems)
            {
                var fromItem = Items[project.CanvasItems.IndexOf(itemData)];

                foreach (var connData in itemData.Connections)
                {
                    if (connData.FromIndex < 0 || connData.FromIndex >= Items.Count) continue;
                    if (connData.ToIndex < 0 || connData.ToIndex >= Items.Count) continue;

                    var toItem = Items[connData.ToIndex];
                    var fromNode = fromItem.Element as ICanvasNode;
                    var toNode = toItem.Element as ICanvasNode;
                    if (fromNode == null || toNode == null) continue;

                    var fromPort = connData.FromPortName == "Top" ? fromNode.TopPortEllipse : fromNode.BottomPortEllipse;
                    var toPort = connData.ToPortName == "Top" ? toNode.TopPortEllipse : toNode.BottomPortEllipse;

                    if (fromPort == null || toPort == null) continue;

                    var path = new Path
                    {
                        Stroke = new SolidColorBrush(Microsoft.UI.Colors.Black),
                        StrokeThickness = 2,
                        Opacity = 0
                    };

                    MainCanvas.Children.Add(path);
                    SendPathToBack(path);

                    var conn = new Connection
                    {
                        From = fromItem,
                        To = toItem,
                        FromPort = fromPort,
                        ToPort = toPort,
                        Line = path
                    };

                    fromItem.Connections.Add(conn);
                    toItem.Connections.Add(conn);
                    pendingConnections.Add(conn);
                }
            }

            async void FinalRefresh()
            {
                await Task.Delay(120);

                foreach (var conn in pendingConnections)
                    UpdateBezier(conn.Line, conn.FromPort, conn.ToPort);

                foreach (var item in Items)
                {
                    var v = ElementCompositionPreview.GetElementVisual(item.Element);
                    var fade = v.Compositor.CreateScalarKeyFrameAnimation();
                    fade.InsertKeyFrame(1f, 1f);
                    fade.Duration = TimeSpan.FromSeconds(0.3);
                    v.StartAnimation(nameof(v.Opacity), fade);
                }

                foreach (var conn in pendingConnections)
                {
                    var pathVisual = ElementCompositionPreview.GetElementVisual(conn.Line);
                    var fade = pathVisual.Compositor.CreateScalarKeyFrameAnimation();
                    fade.InsertKeyFrame(1f, 1f);
                    fade.Duration = TimeSpan.FromSeconds(0.4);
                    pathVisual.StartAnimation(nameof(pathVisual.Opacity), fade);
                }
            }

            MainCanvas.UpdateLayout();
            MainCanvas.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, FinalRefresh);
        }
        private string? SaveCanvasToProject()
        {
            if (_currentProject == null) return null;

            _currentProject.CanvasItems.Clear();

            for (int i = 0; i < Items.Count; i++)
            {
                var item = Items[i];
                if (item.Element is not ICanvasNode node) continue;

                node.NextNodeIds.Clear();
                foreach (var conn in item.Connections.Where(c => c.From == item))
                {
                    if (conn.To.Element is ICanvasNode targetNode)
                        node.NextNodeIds.Add(targetNode.Id);
                }

                var itemData = new CanvasItemData
                {
                    Title = node.Title,
                    Left = item.Left,
                    Top = item.Top,
                    Connections = item.Connections
                        .Where(c => c.From == item)
                        .Select(c => new ConnectionData
                        {
                            FromIndex = i,
                            FromPortName = c.FromPort == node.TopPortEllipse ? "Top" : "Bottom",
                            ToIndex = Items.IndexOf(c.To),
                            ToPortName = (c.To.Element as ICanvasNode)?.TopPortEllipse == c.ToPort ? "Top" : "Bottom"
                        }).ToList(),

                    Hyperparameters = node.GetOptions().ToDictionary(kv => kv.Key, kv => kv.Value?.ToString() ?? "")
                };

                _currentProject.CanvasItems.Add(itemData);
            }

            string json = Control.Control.ModelExporter.ExportToJson(MainCanvas, Items);

            if (_currentUser != null)
                _ = ProjectStorage.UpdateProjectAsync(_currentUser.ID, _currentProject);

            return json;
        }
        private void LoadAllDatasetsFromFolders()
        {
            if (_currentProject == null) return;

            var projectFolder = IOPath.Combine(
                ApplicationData.Current.LocalFolder.Path,
                "Datasets",
                "Custom",
                MakeSafeFilename(_currentProject.Name)
            );
            if (!Directory.Exists(projectFolder)) return;

            foreach (var datasetDir in Directory.GetDirectories(projectFolder))
            {
                var datasetName = IOPath.GetFileName(datasetDir);

                if (DatasetItems.Any(d => d.Name == datasetName))
                    continue;

                DatasetItems.Add(new DatasetItemModel
                {
                    Name = datasetName,
                    Path = datasetDir
                });
            }
        }
        private async Task SaveProjectImageAsync()
        {
            if (_currentProject == null) return;

            string thumbFileName = $"{MakeSafeFilename(_currentProject.Name)}_thumb.png";

            var projectFolder = IOPath.Combine(ApplicationData.Current.LocalFolder.Path, "Datasets", "Custom", MakeSafeFilename(_currentProject.Name));
            Directory.CreateDirectory(projectFolder);

            string filePath = IOPath.Combine(projectFolder, thumbFileName);

            await SaveCanvasImageAsync(MainCanvas, filePath);

            var relativePath = $"ms-appdata:///local/Datasets/Custom/{MakeSafeFilename(_currentProject.Name)}/{thumbFileName}";
            _currentProject.ImagePath = relativePath;

            Console.WriteLine(_currentProject.ImagePath);
        }
        private async Task SaveCanvasImageAsync(UIElement element, string fullPath)
        {
            var renderBitmap = new RenderTargetBitmap();
            await renderBitmap.RenderAsync(element);

            var pixels = await renderBitmap.GetPixelsAsync();

            string? folderPath = IOPath.GetDirectoryName(fullPath);
            if (folderPath == null)
                throw new InvalidOperationException("유효한 폴더 경로가 필요합니다.");
            string fileName = IOPath.GetFileName(fullPath);

            StorageFolder folder = await StorageFolder.GetFolderFromPathAsync(folderPath);

            StorageFile file = await folder.CreateFileAsync(fileName, CreationCollisionOption.ReplaceExisting);

            using (IRandomAccessStream stream = await file.OpenAsync(FileAccessMode.ReadWrite))
            {
                var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, stream);
                encoder.SetPixelData(
                    BitmapPixelFormat.Bgra8,
                    BitmapAlphaMode.Premultiplied,
                    (uint)renderBitmap.PixelWidth,
                    (uint)renderBitmap.PixelHeight,
                    96, 96,
                    pixels.ToArray());
                await encoder.FlushAsync();
            }
        }
        private void LoadProjectBasicInfo()
        {
            // Dataset
            DatasetItems.Add(new DatasetItemModel { Name = "MNIST", Type = "Dataset", Path = "" });
            DatasetItems.Add(new DatasetItemModel { Name = "CIFAR10", Type = "Dataset", Path = "" });
            DatasetItems.Add(new DatasetItemModel { Name = "CIFAR100", Type = "Dataset", Path = "" });
            DatasetItems.Add(new DatasetItemModel { Name = "Fashion MNIST", Type = "Dataset", Path = "" });

            // Regression
            RegressionItems.Add(new DatasetItemModel { Name = "Dense", Type = "Dense", Path = "" });
            RegressionItems.Add(new DatasetItemModel { Name = "Activation", Type = "Activation", Path = "" });

            // Convolution
            ConvolutionItems.Add(new DatasetItemModel { Name = "Conv1D", Type = "Conv1D", Path = "" });
            ConvolutionItems.Add(new DatasetItemModel { Name = "Conv2D", Type = "Conv2D", Path = "" });
            ConvolutionItems.Add(new DatasetItemModel { Name = "Conv3D", Type = "Conv3D", Path = "" });
            ConvolutionItems.Add(new DatasetItemModel { Name = "SeparableConv1D", Type = "SeparableConv1D", Path = "" });
            ConvolutionItems.Add(new DatasetItemModel { Name = "SeparableConv2D", Type = "SeparableConv2D", Path = "" });

            // Pooling
            PoolingItems.Add(new DatasetItemModel { Name = "MaxPooling1D", Type = "MaxPooling1D", Path = "" });
            PoolingItems.Add(new DatasetItemModel { Name = "MaxPooling2D", Type = "MaxPooling2D", Path = "" });
            PoolingItems.Add(new DatasetItemModel { Name = "MaxPooling3D", Type = "MaxPooling3D", Path = "" });
            PoolingItems.Add(new DatasetItemModel { Name = "AveragePooling1D", Type = "AveragePooling1D", Path = "" });
            PoolingItems.Add(new DatasetItemModel { Name = "AveragePooling2D", Type = "AveragePooling2D", Path = "" });
            PoolingItems.Add(new DatasetItemModel { Name = "AveragePooling3D", Type = "AveragePooling3D", Path = "" });

            // Normalization
            NormalizationItems.Add(new DatasetItemModel { Name = "Dropout", Type = "Dropout", Path = "" });
            NormalizationItems.Add(new DatasetItemModel { Name = "BatchNormalization", Type = "BatchNormalization", Path = "" });

            // Transformation
            TransformationItems.Add(new DatasetItemModel { Name = "Flatten", Type = "Flatten", Path = "" });
            TransformationItems.Add(new DatasetItemModel { Name = "Reshape", Type = "Reshape", Path = "" });
            TransformationItems.Add(new DatasetItemModel { Name = "UpSampling1D", Type = "UpSampling1D", Path = "" });
            TransformationItems.Add(new DatasetItemModel { Name = "UpSampling2D", Type = "UpSampling2D", Path = "" });
            TransformationItems.Add(new DatasetItemModel { Name = "UpSampling3D", Type = "UpSampling3D", Path = "" });
            TransformationItems.Add(new DatasetItemModel { Name = "ZeroPadding1D", Type = "ZeroPadding1D", Path = "" });
            TransformationItems.Add(new DatasetItemModel { Name = "ZeroPadding2D", Type = "ZeroPadding2D", Path = "" });
            TransformationItems.Add(new DatasetItemModel { Name = "ZeroPadding3D", Type = "ZeroPadding3D", Path = "" });

            // RNN
            RecurrentItems.Add(new DatasetItemModel { Name = "LSTM", Type = "LSTM", Path = "" });
            RecurrentItems.Add(new DatasetItemModel { Name = "SimpleRNN", Type = "SimpleRNN", Path = "" });
        }
        private string MakeSafeFilename(string name)
        {
            foreach (var c in IOPath.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }
        #endregion
    }
}
