using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace ArkBlock.Model
{
    #region 전처리 모델

    public class ImageClassModel
    {
        public string Name { get; set; } = "";
        public ObservableCollection<BitmapImage> Images { get; set; } = new();
        public ObservableCollection<StorageFile> ImageFiles { get; } = new();
    }
    public class preprocessingModel
    {
        public List<CanvasItemData> CanvasItems { get; set; } = new();
        public List<DatasetInfo> CustomDatasets { get; set; } = new();
    }
    public class DatasetInfo
    {
        public string DatasetName { get; set; } = "";
        public string DatasetPath { get; set; } = "";
    }
    #endregion
}
