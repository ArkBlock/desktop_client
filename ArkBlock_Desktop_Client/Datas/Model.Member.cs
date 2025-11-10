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

namespace ArkBlock.Model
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
}



