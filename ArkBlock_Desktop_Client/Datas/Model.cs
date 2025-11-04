using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Windows.Data.Xml.Dom;
using Windows.Foundation;
using Windows.Media.AppBroadcasting;
using Windows.Storage;

namespace ArkBlocks.Model
{
    #region 회원 정보 모델
    //회원 정보 모델
    public class Models
    {
        public required string Name { get; set; }
        public required string Password { get; set; }
        public required string Email { get; set; }
        public required string ID { get; set; }
    }
    #endregion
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
    #region 회원 관련 저장 및 로드
    public static class User
    {
        private const string FileName = "users.json";
        private static async Task<StorageFile> GetUserFileAsync()
        {
            var localFolder = ApplicationData.Current.LocalFolder;
            return await localFolder.CreateFileAsync(FileName, CreationCollisionOption.OpenIfExists);
        }
        public static async Task AddUserAsync(Models user)
        {
            var users = await LoadUsersAsync();
            users.Add(user);

            string json = JsonSerializer.Serialize(users);

            var file = await GetUserFileAsync();
            await FileIO.WriteTextAsync(file, json);
        }
        public static async Task<List<Models>> LoadUsersAsync()
        {
            try
            {
                var file = await GetUserFileAsync();
                string json = await FileIO.ReadTextAsync(file);
                return JsonSerializer.Deserialize<List<Models>>(json) ?? new List<Models>();
            }
            catch
            {
                return new List<Models>();
            }
        }
        public static async Task<bool> AuthenticateUserAsync(string id, string password)
        {
            var users = await LoadUsersAsync();
            var user = users.Find(u => u.ID == id && u.Password == password);

            return user != null;
        }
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
    #region 프로젝트 저장 및 로드
    public class CanvasItemData
    {
        public string NodeType { get; set; } = "DatasetNode";
        public string Title { get; set; } = string.Empty;
        public double Left { get; set; }
        public double Top { get; set; }
        public Dictionary<string, string> Hyperparameters { get; set; } = new();
        public List<ConnectionData> Connections { get; set; } = new();
    }
    public class ConnectionData
    {
        public int FromIndex { get; set; }
        public string FromPortName { get; set; } = string.Empty;
        public int ToIndex { get; set; }
        public string ToPortName { get; set; } = string.Empty;
    }
    public class ProjectModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<CanvasItemData> CanvasItems { get; set; } = new();
        public string ImagePath { get; set; } = string.Empty;
        public bool IsShared { get; set; } = false;
        public string OwnerID { get; set; } = string.Empty;
    }
    public static class ProjectStorage
    {
        private const string FileName = "projects.json";
        private const string SharedFileName = "shared_projects.json"; // 공유용 파일

        #region 파일 접근
        private static async Task<StorageFile> GetProjectFileAsync()
        {
            var localFolder = ApplicationData.Current.LocalFolder;
            return await localFolder.CreateFileAsync(FileName, CreationCollisionOption.OpenIfExists);
        }

        private static async Task<StorageFile> GetSharedFileAsync()
        {
            var localFolder = ApplicationData.Current.LocalFolder;
            return await localFolder.CreateFileAsync(SharedFileName, CreationCollisionOption.OpenIfExists);
        }
        #endregion

        #region 데이터 로드/저장
        private static async Task<Dictionary<string, List<ProjectModel>>> LoadAllAsync()
        {
            try
            {
                var file = await GetProjectFileAsync();
                string json = await FileIO.ReadTextAsync(file);
                if (string.IsNullOrWhiteSpace(json)) return new();
                return JsonSerializer.Deserialize<Dictionary<string, List<ProjectModel>>>(json) ?? new();
            }
            catch { return new(); }
        }

        private static async Task<Dictionary<string, List<ProjectModel>>> LoadAllSharedAsync()
        {
            try
            {
                var file = await GetSharedFileAsync();
                string json = await FileIO.ReadTextAsync(file);
                if (string.IsNullOrWhiteSpace(json)) return new();
                return JsonSerializer.Deserialize<Dictionary<string, List<ProjectModel>>>(json) ?? new();
            }
            catch { return new(); }
        }

        private static async Task SaveAllAsync(Dictionary<string, List<ProjectModel>> data)
        {
            try
            {
                var file = await GetProjectFileAsync();
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                await FileIO.WriteTextAsync(file, json);
            }
            catch { }
        }

        private static async Task SaveAllSharedAsync(Dictionary<string, List<ProjectModel>> data)
        {
            try
            {
                var file = await GetSharedFileAsync();
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                await FileIO.WriteTextAsync(file, json);
            }
            catch { }
        }
        #endregion

        #region 사용자 프로젝트
        public static async Task<List<ProjectModel>> LoadProjectsAsync(string userId)
        {
            var all = await LoadAllAsync();
            return all.ContainsKey(userId) ? all[userId] : new List<ProjectModel>();
        }

        public static async Task AddProjectAsync(string userId, ProjectModel project)
        {
            var all = await LoadAllAsync();
            if (!all.ContainsKey(userId)) all[userId] = new List<ProjectModel>();
            all[userId].Add(project);
            await SaveAllAsync(all);
        }

        public static async Task UpdateProjectAsync(string userId, ProjectModel project)
        {
            var all = await LoadAllAsync();
            if (!all.ContainsKey(userId)) return;

            var index = all[userId].FindIndex(p => p.Name == project.Name);
            if (index >= 0) all[userId][index] = project;

            await SaveAllAsync(all);
        }
        #endregion

        #region 프로젝트 공유
        public static async Task ShareProjectAsync(string userId, ProjectModel project)
        {
            var sharedAll = await LoadAllSharedAsync();
            if (!sharedAll.ContainsKey(userId)) sharedAll[userId] = new List<ProjectModel>();

            var index = sharedAll[userId].FindIndex(p => p.Name == project.Name);
            if (index >= 0) sharedAll[userId][index] = project;
            else sharedAll[userId].Add(project);

            await SaveAllSharedAsync(sharedAll);
        }

        public static async Task<List<ProjectModel>> LoadAllSharedProjectsAsync()
        {
            var sharedAll = await LoadAllSharedAsync();
            var list = new List<ProjectModel>();
            foreach (var kvp in sharedAll)
            {
                list.AddRange(kvp.Value);
            }
            return list;
        }

        public static async Task<List<ProjectModel>> LoadUserSharedProjectsAsync(string userId)
        {
            var sharedAll = await LoadAllSharedAsync();
            return sharedAll.ContainsKey(userId) ? sharedAll[userId] : new List<ProjectModel>();
        }
        #endregion
    }
    #endregion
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



