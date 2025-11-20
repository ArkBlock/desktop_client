using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Storage;

namespace ArkBlock.Model
{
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

        #region AI폴더 생성
        public static async Task CreateAIFolderAsync()
        {
            var localFolder = ApplicationData.Current.LocalFolder;
            await localFolder.CreateFolderAsync("AI", CreationCollisionOption.OpenIfExists);
        }
        #endregion
    }

    #endregion
}
