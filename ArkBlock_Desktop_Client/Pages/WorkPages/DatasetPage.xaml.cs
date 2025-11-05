using ArkBlocks.Controls;
using ArkBlocks.Model;
using CommunityToolkit.WinUI;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http.Json;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;
using WinRT;
using IOPath = System.IO.Path;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace ArkBlocks.Pages
{
    public sealed partial class DatasetPage : Page
    {
        public ObservableCollection<CanvasItem> Items { get; } = new();
        public ObservableCollection<ImageClassModel> ImageClasses { get; set; } = new();
        public ObservableCollection<DatasetInfo> CustomDatasetItems { get; } = new ObservableCollection<DatasetInfo>();

        private static readonly string DatasetRootPath = IOPath.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ArkBlocks", "Datasets", "Custom");

        private CanvasItem? _draggingItem;
        private Point _dragStartPointer;
        private Vector3 _dragStartOffset;

        private CanvasItem? _startPortItem;
        private Ellipse? _startPortElement;
        private Microsoft.UI.Xaml.Shapes.Path? _previewPath;
        private Ellipse? _hoveredPort;
        private bool _isPortDragging = false;
        
        private ProjectModel? _currentProject;
        private Models? _currentUser;

        private preprocessingModel? _currentpreprocessingModel;

        public ObservableCollection<DatasetItemModel> DatasetItems { get; set; } = new();
        public ObservableCollection<DatasetItemModel> RegressionItems { get; set; } = new();
        public ObservableCollection<DatasetItemModel> ConvolutionItems { get; set; } = new();
        public ObservableCollection<DatasetItemModel> PoolingItems { get; set; } = new();
        public ObservableCollection<DatasetItemModel> NormalizationItems { get; set; } = new();
        public ObservableCollection<DatasetItemModel> TransformationItems { get; set; } = new();
        public ObservableCollection<DatasetItemModel> RecurrentItems { get; set; } = new();

        public DatasetPage()
        {
            InitializeComponent();

            LoadProjectBasicInfo();
        }
        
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

            foreach (var itemData in project.CanvasItems)
            {
                string title = itemData.Title;
                ICanvasNode node = null;

                if (RegressionItems.Any(r => r.Name == title))
                    node = new RegressionNode(RegressionItems.First(r => r.Name == title).Type) { Title = title };
                else if (ConvolutionItems.Any(c => c.Name == title))
                    node = new ConvolutionNode(ConvolutionItems.First(c => c.Name == title).Type) { Title = title };
                else if (NormalizationItems.Any(n => n.Name == title))
                    node = new NormalizationNode(NormalizationItems.First(n => n.Name == title).Type) { Title = title };
                else if (PoolingItems.Any(p => p.Name == title))
                    node = new PoolingNode(PoolingItems.First(p => p.Name == title).Type) { Title = title };
                else if (RecurrentItems.Any(r => r.Name == title))
                    node = new RecurrentNode(RecurrentItems.First(r => r.Name == title).Type) { Title = title };
                else if (TransformationItems.Any(t => t.Name == title))
                    node = new TransformationNode(TransformationItems.First(t => t.Name == title).Type) { Title = title };
                else
                    node = new DatasetNode { Title = title };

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
        private string GetProjectDatasetJsonPath()
        {
            if (_currentProject == null) return "";

            var projectFolder = IOPath.Combine(
                ApplicationData.Current.LocalFolder.Path, 
                "Datasets",
                "Custom",
                MakeSafeFilename(_currentProject.Name)
            );
            Directory.CreateDirectory(projectFolder);

            return IOPath.Combine(projectFolder, "custom_datasets.json");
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

                // 중복 방지: 이미 DatasetItems에 있는 이름이면 추가하지 않음
                if (DatasetItems.Any(d => d.Name == datasetName))
                    continue;

                // 커스텀 데이터셋 추가
                DatasetItems.Add(new DatasetItemModel
                {
                    Name = datasetName,
                    Path = datasetDir
                });
            }
        }
        private async Task SaveCustomDatasetsAsync()
        {
            if (_currentpreprocessingModel == null || _currentProject == null) return;

            var jsonPath = GetProjectDatasetJsonPath();
            var options = new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = System.Text.Json.JsonSerializer.Serialize(_currentpreprocessingModel.CustomDatasets ?? new List<DatasetInfo>(), options);
            await File.WriteAllTextAsync(jsonPath, json);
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

        #endregion

        #region 추가
        private async void AddCanvasItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            var name = btn.Tag?.ToString() ?? "Node";

            ICanvasNode node = null;

            var categoryMap = new (IEnumerable<DatasetItemModel> Items, Func<string, ICanvasNode> Factory)[]
            {
        (RegressionItems, type => new RegressionNode(type)),
        (ConvolutionItems, type => new ConvolutionNode(type)),
        (NormalizationItems, type => new NormalizationNode(type)),
        (PoolingItems, type => new PoolingNode(type)),
        (RecurrentItems, type => new RecurrentNode(type)),
        (TransformationItems, type => new TransformationNode(type))
            };

            foreach (var (items, factory) in categoryMap)
            {
                var found = items.FirstOrDefault(i => i.Name == name);
                if (found != null)
                {
                    node = factory(found.Type);
                    break;
                }
            }

            if (node == null)
                node = new DatasetNode { Title = name };
            else
                node.Title = name;

            if (node is UIElement element)
            {
                element.PointerPressed += Node_PointerPressed;
                element.PointerMoved += Node_PointerMoved;
                element.PointerReleased += Node_PointerReleased;
            }

            node.RegisterPortEvents(Port_PointerPressed, Port_PointerEntered, Port_PointerExited);

            var item = new CanvasItem
            {
                Left = 50 + 30 * Items.Count,
                Top = 50 + 30 * Items.Count,
                Element = (UIElement)node
            };

            MainCanvas.Children.Add((UIElement)node);
            var visual = ElementCompositionPreview.GetElementVisual((UIElement)node);
            visual.Offset = new Vector3((float)item.Left, (float)item.Top, 0);

            Items.Add(item);
            SaveCanvasToProject();
            await SaveProjectImageAsync();
        }

        #endregion

        #region 드래그
        private void Node_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (_isPortDragging) return;

            if (sender is UIElement element && Items.FirstOrDefault(i => i.Element == element) is CanvasItem found)
            {
                _draggingItem = found;
                _dragStartPointer = e.GetCurrentPoint(MainCanvas).Position;
                _dragStartOffset = ElementCompositionPreview.GetElementVisual(element).Offset;
                element.CapturePointer(e.Pointer);
            }
        }
        private void Node_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (_draggingItem == null) return;

            var pos = e.GetCurrentPoint(MainCanvas).Position;
            var visual = ElementCompositionPreview.GetElementVisual(_draggingItem.Element);

            var delta = new Vector3((float)(pos.X - _dragStartPointer.X), (float)(pos.Y - _dragStartPointer.Y), 0);
            visual.Offset = _dragStartOffset + delta;
            _draggingItem.Left = _dragStartOffset.X + delta.X;
            _draggingItem.Top = _dragStartOffset.Y + delta.Y;

            foreach (var conn in _draggingItem.Connections)
                UpdateBezier(conn.Line, conn.FromPort, conn.ToPort);
        }
        private async void Node_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            _draggingItem?.Element.ReleasePointerCapture(e.Pointer);
            _draggingItem = null;

            SaveCanvasToProject();
            await SaveProjectImageAsync();
        }
        #endregion

        #region 연결
        private void Port_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (sender is not Ellipse port || _isPortDragging) return;

            _isPortDragging = true;
            _startPortElement = port;

            _startPortItem = Items.FirstOrDefault(i =>
            {
                if (i.Element is ICanvasNode node)
                    return node.TopPortEllipse == port || node.BottomPortEllipse == port;
                return false;
            });

            _previewPath = new Path
            {
                Stroke = new SolidColorBrush(Microsoft.UI.Colors.Gray),
                StrokeThickness = 2,
                StrokeDashArray = new DoubleCollection { 4, 2 },
                Data = new PathGeometry()
            };

            MainCanvas.Children.Add(_previewPath);
            SendPathToBack(_previewPath);

            port.CapturePointer(e.Pointer);
            MainCanvas.PointerMoved += MainCanvas_PointerMovedForLine;
            MainCanvas.PointerReleased += MainCanvas_PointerReleasedForLine;
        }

        private void MainCanvas_PointerMovedForLine(object sender, PointerRoutedEventArgs e)
        {
            if (!_isPortDragging || _previewPath == null || _startPortElement == null) return;

            var pos = e.GetCurrentPoint(MainCanvas).Position;
            UpdateBezierPreview(_previewPath, _startPortElement, pos);

            Ellipse? nearestPort = null;
            double nearestDist = double.MaxValue;
            double margin = 20;

            foreach (var item in Items)
            {
                if (item.Element is ICanvasNode node)
                {
                    foreach (var port in new[] { node.TopPortEllipse, node.BottomPortEllipse })
                    {
                        if (port == null || port == _startPortElement) continue;

                        var portCenter = port.TransformToVisual(MainCanvas)
                                             .TransformPoint(new Point(port.Width / 2, port.Height / 2));

                        var dist = Math.Sqrt(Math.Pow(portCenter.X - pos.X, 2) + Math.Pow(portCenter.Y - pos.Y, 2));
                        double radius = port.Width / 2 + margin;

                        if (dist <= radius && dist < nearestDist)
                        {
                            nearestPort = port;
                            nearestDist = dist;
                        }
                    }
                }
            }

            if (_hoveredPort != null && _hoveredPort != nearestPort)
                ResetPortFill(_hoveredPort);

            if (nearestPort != null)
                nearestPort.Fill = new SolidColorBrush(Microsoft.UI.Colors.LightSkyBlue);

            _hoveredPort = nearestPort;
        }
        private void ResetPortFill(Ellipse port)
        {
            if (port.Name.Contains("TopPort"))
                port.Fill = new SolidColorBrush(Microsoft.UI.Colors.HotPink);
            else
                port.Fill = new SolidColorBrush(Microsoft.UI.Colors.DeepSkyBlue);
        }

        private void MainCanvas_PointerReleasedForLine(object sender, PointerRoutedEventArgs e)
        {
            if (_startPortElement != null)
                _startPortElement.ReleasePointerCapture(e.Pointer);

            var pos = e.GetCurrentPoint(MainCanvas).Position;
            Ellipse? nearestPort = null;
            double nearestDist = double.MaxValue;
            double margin = 20;

            foreach (var item in Items)
            {
                if (item.Element is ICanvasNode node)
                {
                    foreach (var port in new[] { node.TopPortEllipse, node.BottomPortEllipse })
                    {
                        if (port == null || port == _startPortElement) continue;

                        var portCenter = port.TransformToVisual(MainCanvas)
                                             .TransformPoint(new Point(port.Width / 2, port.Height / 2));
                        var dist = Math.Sqrt(Math.Pow(portCenter.X - pos.X, 2) + Math.Pow(portCenter.Y - pos.Y, 2));
                        double radius = port.Width / 2 + margin;

                        if (dist <= radius && dist < nearestDist)
                        {
                            nearestPort = port;
                            nearestDist = dist;
                        }
                    }
                }
            }

            _hoveredPort = nearestPort;

            if (_hoveredPort != null && _startPortElement != null && _hoveredPort != _startPortElement)
            {
                var endItem = Items.FirstOrDefault(i =>
                {
                    if (i.Element is ICanvasNode node)
                        return node.TopPortEllipse == _hoveredPort || node.BottomPortEllipse == _hoveredPort;
                    return false;
                });

                if (endItem != null && _startPortItem != null)
                {
                    var path = new Path
                    {
                        Stroke = new SolidColorBrush(Microsoft.UI.Colors.Black),
                        StrokeThickness = 2,
                    };

                    MainCanvas.Children.Add(path);
                    SendPathToBack(path);
                    path.PointerPressed += Path_PointerPressed;

                    var conn = new Connection
                    {
                        From = _startPortItem,
                        To = endItem,
                        FromPort = _startPortElement,
                        ToPort = _hoveredPort,
                        Line = path
                    };

                    _startPortItem.Connections.Add(conn);
                    endItem.Connections.Add(conn);

                    UpdateBezier(path, _startPortElement, _hoveredPort);

                    // 🔹 NextNodeIds 자동 갱신
                    if (_startPortItem.Element is ICanvasNode fromNode &&
                        endItem.Element is ICanvasNode toNode)
                    {
                        if (!fromNode.NextNodeIds.Contains(toNode.Id))
                            fromNode.NextNodeIds.Add(toNode.Id);
                    }
                }
            }

            if (_hoveredPort != null)
                ResetPortFill(_hoveredPort);

            _isPortDragging = false;

            if (_previewPath != null)
                MainCanvas.Children.Remove(_previewPath);

            _previewPath = null;
            _hoveredPort = null;

            MainCanvas.PointerMoved -= MainCanvas_PointerMovedForLine;
            MainCanvas.PointerReleased -= MainCanvas_PointerReleasedForLine;

            // 🔹 연결 후 바로 프로젝트 저장 & JSON 갱신
            SaveCanvasToProject();
        }

        private void Port_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Ellipse port)
            {
                _hoveredPort = port;
                port.Fill = new SolidColorBrush(Microsoft.UI.Colors.LightSkyBlue);
            }
        }

        private void Port_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            if (!_isPortDragging && sender is Ellipse port)
            {
                if (_hoveredPort == port)
                    _hoveredPort = null;
                ResetPortFill(port);
            }
        }

        private async void Path_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Path path)
            {
                foreach (var item in Items)
                {
                    var conn = item.Connections.FirstOrDefault(c => c.Line == path);
                    if (conn != null)
                    {
                        MainCanvas.Children.Remove(path);
                        conn.From.Connections.Remove(conn);
                        conn.To.Connections.Remove(conn);
                        break;
                    }
                }
            }

            SaveCanvasToProject();
            await SaveProjectImageAsync();
        }
        #endregion

        #region 선
        private void UpdateBezier(Path path, UIElement fromPort, UIElement toPort)
        {
            var start = fromPort.TransformToVisual(MainCanvas)
                .TransformPoint(new Point(fromPort.RenderSize.Width / 2, fromPort.RenderSize.Height / 2));
            var end = toPort.TransformToVisual(MainCanvas)
                .TransformPoint(new Point(toPort.RenderSize.Width / 2, toPort.RenderSize.Height / 2));

            double dx = end.X - start.X;
            double dy = end.Y - start.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            var figure = new PathFigure { StartPoint = start };

            if (distance < 30)
            {
                figure.Segments.Add(new LineSegment { Point = end });
            }
            else
            {
                double horizontalRatio = Math.Abs(dx) / (Math.Abs(dy) + 1);
                double curvature = Math.Clamp(horizontalRatio * 0.3, 0.1, 0.5);

                double offsetX = distance * curvature;

                var control1 = new Point(start.X + offsetX, start.Y);
                var control2 = new Point(end.X - offsetX, end.Y);

                figure.Segments.Add(new BezierSegment
                {
                    Point1 = control1,
                    Point2 = control2,
                    Point3 = end
                });
            }

            path.Data = new PathGeometry { Figures = { figure } };
            path.Stroke = new SolidColorBrush(Microsoft.UI.Colors.Black);
            path.StrokeThickness = 2.5;
            path.StrokeStartLineCap = PenLineCap.Round;
            path.StrokeEndLineCap = PenLineCap.Round;
            path.Opacity = 0.9;

            SendPathToBack(path);
        }
        private void UpdateBezierPreview(Path path, UIElement fromPort, Point mousePos)
        {
            var start = fromPort.TransformToVisual(MainCanvas)
                .TransformPoint(new Point(fromPort.RenderSize.Width / 2, fromPort.RenderSize.Height / 2));
            var end = mousePos;

            double dx = end.X - start.X;
            double dy = end.Y - start.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            var figure = new PathFigure { StartPoint = start };

            if (distance < 30)
            {
                figure.Segments.Add(new LineSegment { Point = end });
            }
            else
            {
                double horizontalRatio = Math.Abs(dx) / (Math.Abs(dy) + 1);
                double curvature = Math.Clamp(horizontalRatio * 0.3, 0.1, 0.5);

                double offsetX = distance * curvature;

                var control1 = new Point(start.X + offsetX, start.Y);
                var control2 = new Point(end.X - offsetX, end.Y);

                figure.Segments.Add(new BezierSegment
                {
                    Point1 = control1,
                    Point2 = control2,
                    Point3 = end
                });
            }

            path.Data = new PathGeometry { Figures = { figure } };

            path.Stroke = new SolidColorBrush(Microsoft.UI.Colors.Gray);
            path.StrokeThickness = 2;
            path.StrokeDashArray = new DoubleCollection { 4, 2 };
            path.Opacity = 0.8;

            SendPathToBack(path);
        }
        private void SendPathToBack(Path path)
        {
            if (MainCanvas.Children.Contains(path))
            {
                MainCanvas.Children.Remove(path);
                MainCanvas.Children.Insert(0, path);
                Canvas.SetZIndex(path, 0);
            }
        }
        #endregion

        #region 정렬/삭제/검색/정보
        private void DeleteAll_Click(object sender, RoutedEventArgs e)
        {
            MainCanvas.Children.Clear();
            Items.Clear();

            SaveCanvasToProject();
        }
        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            float top = 50;
            foreach (var item in Items)
            {
                AnimateMove(item, 50, top);
                top += (float)item.Height + 20;

                foreach (var conn in item.Connections)
                    UpdateBezier(conn.Line, conn.FromPort, conn.ToPort);
            }
        }
        private async void AnimateMove(CanvasItem item, float newLeft, float newTop)
        {
            var visual = ElementCompositionPreview.GetElementVisual(item.Element);
            var anim = visual.Compositor.CreateVector3KeyFrameAnimation();
            anim.InsertKeyFrame(1f, new Vector3(newLeft, newTop, 0));
            anim.Duration = TimeSpan.FromSeconds(0.3);
            visual.StartAnimation(nameof(visual.Offset), anim);

            item.Left = newLeft;
            item.Top = newTop;

            await Task.Delay(310);

            MainCanvas.DispatcherQueue.TryEnqueue(() =>
            {
                foreach (var conn in item.Connections)
                    UpdateBezier(conn.Line, conn.FromPort, conn.ToPort);
            });
        }
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var query = SearchBox.Text.ToLower();
            foreach (ListViewItem item in DatasetListView.Items)
            {
                if (item.Content is StackPanel sp && sp.Children[0] is TextBlock tb)
                    item.Visibility = tb.Text.ToLower().Contains(query) ? Visibility.Visible : Visibility.Collapsed;
            }
        }
        private void InfoButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                InfoCard.Visibility = Visibility.Visible;
                InfoTitle.Text = btn.Tag?.ToString();
                InfoText.Text = $"{btn.Tag} 데이터셋 설명";
            }
        }
        private async void CodeConversionButton_Click(object sender, RoutedEventArgs e)
        {
            string json = SaveCanvasToProject();
            if (string.IsNullOrWhiteSpace(json))
            {
                var errorDialog = new ContentDialog
                {
                    Title = "오류",
                    Content = "모델 데이터가 비어 있습니다. 캔버스를 확인해주세요.",
                    CloseButtonText = "확인",
                    XamlRoot = this.Content.XamlRoot
                };
                await errorDialog.ShowAsync();
                return;
            }
            var codeDialog = new ContentDialog
            {
                Title = "코드 변환 기능은 현재 지원되지 않습니다.",
                Content = "이 기능은 향후 업데이트에서 제공될 예정입니다.",
                CloseButtonText = "확인",
                XamlRoot = this.Content.XamlRoot
            };
            await codeDialog.ShowAsync();
        }
        private async void TrainButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. JSON 생성
            string json = SaveCanvasToProject();

            if (string.IsNullOrWhiteSpace(json))
            {
                var errorDialog = new ContentDialog
                {
                    Title = "오류",
                    Content = "모델 데이터가 비어 있습니다. 캔버스를 확인해주세요.",
                    CloseButtonText = "확인",
                    XamlRoot = this.Content.XamlRoot
                };
                await errorDialog.ShowAsync();
                return;
            }

            // 2. JSON 미리보기 모달
            var jsonDialog = new ContentDialog
            {
                Title = "모델 JSON 확인",
                Content = new ScrollViewer
                {
                    Content = new TextBlock
                    {
                        Text = json,
                        TextWrapping = TextWrapping.Wrap,
                        FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas"),
                        FontSize = 13
                    },
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    Height = 400,
                    Width = 600
                },
                PrimaryButtonText = "이대로 학습 시작",
                CloseButtonText = "취소",
                XamlRoot = this.Content.XamlRoot
            };

            var confirmResult = await jsonDialog.ShowAsync();

            if (confirmResult != ContentDialogResult.Primary)
                return;
            var trainingDialog = new ContentDialog
            {
                Title = "학습 중...",
                Content = new StackPanel
                {
                    Spacing = 8,
                    Children =
            {
                new TextBlock { Text = "모델이 학습 중입니다. 잠시만 기다려주세요.", FontSize = 15 },
                new ProgressRing { IsActive = true, Width = 40, Height = 40, HorizontalAlignment = HorizontalAlignment.Center }
            }
                },
                CloseButtonText = "닫기",
                XamlRoot = this.Content.XamlRoot
            };

            _ = Task.Run(async () =>
            {
                await Task.Delay(2000);

                await DispatcherQueue.EnqueueAsync(() =>
                {
                    trainingDialog.Content = new TextBlock
                    {
                        Text = "✅ 학습이 완료되었습니다!",
                        FontSize = 18,
                        Foreground = new SolidColorBrush(Microsoft.UI.Colors.Green)
                    };
                });
            });

            await trainingDialog.ShowAsync();
        }


        private void CloseInfo_Click(object sender, RoutedEventArgs e) =>
            InfoCard.Visibility = Visibility.Collapsed;
        #endregion

        #region 전처리
        private async Task ShowMessageAsync(string title, string content)
        {
            var dlg = new ContentDialog
            {
                Title = title,
                Content = content,
                CloseButtonText = "확인",
                XamlRoot = App.MainWindow.Content.XamlRoot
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
            ImageClassList.ItemsSource = ImageClasses;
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
                var projectFolder = IOPath.Combine(localFolder, "Datasets", "Custom", MakeSafeFilename(_currentProject?.Name ?? "DefaultProject"));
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
                            await storageFile.CopyAsync(await StorageFolder.GetFolderFromPathAsync(classFolder),
                                destFileName, NameCollisionOption.ReplaceExisting);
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
                    _currentpreprocessingModel.CustomDatasets ??= new List<DatasetInfo>();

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

                AddDatasetToListView(datasetName, datasetFolder);

                ImageClasses.Clear();
                ImageClassList.ItemsSource = ImageClasses;
                DatasetNameTextBox.Text = "";
            }
            catch (Exception ex)
            {
                await ShowMessageAsync("오류", $"저장 중 오류 발생: {ex.Message}");
            }
        }

        private string MakeSafeFilename(string name)
        {
            foreach (var c in IOPath.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }

        private void AddDatasetToListView(string datasetName, string datasetPath)
        {
            if (DatasetItems.Any(d => d.Name == datasetName))
                return;

            DatasetItems.Add(new DatasetItemModel
            {
                Name = datasetName,
                Path = datasetPath
            });
        }
        #endregion
    }
}

