using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Storage;

namespace ArkBlock.Model
{
    #region 캔버스 정보 모델
    public class CanvasItem
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public double Left { get; set; }
        public double Top { get; set; }
        public string Text { get; set; } = "";
        public UIElement Element { get; set; } = null!;
        public ObservableCollection<Connection> Connections { get; set; } = new();
    }
    public class Connection
    {
        public CanvasItem From { get; set; } = null!;
        public CanvasItem To { get; set; } = null!;
        public Ellipse FromPort { get; set; } = null!;
        public Ellipse ToPort { get; set; } = null!;
        public Path Line { get; set; } = null!;
    }
    public class DatasetItemModels
    {
        public string ItemName { get; set; }

        public DatasetItemModels(string name)
        {
            ItemName = name;
        }
    }
    public class DatasetItemModel
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }
    #endregion
    #region 캔버스 저장 및 로드
    public static class CanvasStorage
    {
        private const string FileName = "canvas.json";

        private static async Task<StorageFile> GetCanvasFileAsync()
        {
            var localFolder = ApplicationData.Current.LocalFolder;
            return await localFolder.CreateFileAsync(FileName, CreationCollisionOption.OpenIfExists);
        }

        public static async Task SaveCanvasAsync(List<CanvasItem> items)
        {
            string json = JsonSerializer.Serialize(items);

            var file = await GetCanvasFileAsync();
            await FileIO.WriteTextAsync(file, json);
        }

        public static async Task<List<CanvasItem>> LoadCanvasAsync()
        {
            try
            {
                var file = await GetCanvasFileAsync();
                string json = await FileIO.ReadTextAsync(file);
                return JsonSerializer.Deserialize<List<CanvasItem>>(json) ?? new List<CanvasItem>();
            }
            catch
            {
                return new List<CanvasItem>();
            }
        }
    }
    #endregion
}
