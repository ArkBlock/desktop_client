using ArkBlock.Model;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.ObjectModel;
using System.Numerics;
using Windows.Foundation;
using IOPath = System.IO.Path;


namespace ArkBlock.Pages
{
    public sealed partial class DatasetPage : Page
    {
        #region 필드 및 속성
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
        #endregion

        public DatasetPage()
        {
            InitializeComponent();

            LoadProjectBasicInfo();
        }
    }
}