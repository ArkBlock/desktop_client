using ArkBlocks.Model;
using ArkBlocks.Pages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;


namespace ArkBlocks.ViewModel
{
    public partial class ViewModels : ObservableObject
    {
        #region 회원 관련 데이터
        public Models Users { get; }
        public ViewModels()
        {
            _ = LoadCanvasAsync();
        }

        public ViewModels(Models user)
        {
            Users = user;
        }

        public event Action? SignUpSucceeded;
        public event Action<Models>? LoginSucceeded;
        public event Action? SignUpRequested;
        public event Action? ReturnToLoginRequested;

        [ObservableProperty] private string name;
        [ObservableProperty] private string email;
        [ObservableProperty] private string password;
        [ObservableProperty] private string id;
        [ObservableProperty] private bool isInfoBarOpen;
        [ObservableProperty] private string infoBarMessage;
        [ObservableProperty] private InfoBarSeverity infoBarSeverity;
        [ObservableProperty] private bool isLoginError;

        [RelayCommand]
        private async Task SignUP()
        {
            if (string.IsNullOrEmpty(Name) ||
                string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(Password) ||
                string.IsNullOrEmpty(Id))
            {
                await ShowInfoBarAsync("입력이 잘못된 공간이 있습니다", InfoBarSeverity.Error);
                return;
            }

            try
            {
                var member = new Models
                {
                    Name = this.Name,
                    Email = this.Email,
                    Password = this.Password,
                    ID = this.Id
                };

                await User.AddUserAsync(member);
                await ShowInfoBarAsync($"{Name}님 회원가입이 성공하였습니다", InfoBarSeverity.Success);
                SignUpSucceeded?.Invoke();
            }
            catch (Exception ex)
            {
                await ShowInfoBarAsync($"회원가입 중 오류가 발생했습니다: {ex.Message}", InfoBarSeverity.Error);
            }
        }
        [RelayCommand]
        private async Task Login()
        {
            if (string.IsNullOrEmpty(Id) || string.IsNullOrEmpty(Password))
            {
                InfoBarMessage = "아이디 또는 비밀번호를 입력해주세요.";
                InfoBarSeverity = InfoBarSeverity.Error;
                IsInfoBarOpen = true;
                IsLoginError = true;
                return;
            }

            try
            {
                var users = await User.LoadUsersAsync();
                var user = users.Find(u => u.ID == Id && u.Password == Password);

                if (user != null)
                {
                    InfoBarMessage = $"{Id}님, 로그인 성공!";
                    InfoBarSeverity = InfoBarSeverity.Success;
                    IsInfoBarOpen = true;
                    IsLoginError = false;
                    LoginSucceeded?.Invoke(user);
                }
                else
                {
                    InfoBarMessage = "아이디 또는 비밀번호가 올바르지 않습니다.";
                    InfoBarSeverity = InfoBarSeverity.Error;
                    IsInfoBarOpen = true;
                    IsLoginError = true;
                }
            }
            catch (Exception ex)
            {
                InfoBarMessage = $"로그인 중 오류 발생: {ex.Message}";
                InfoBarSeverity = InfoBarSeverity.Error;
                IsInfoBarOpen = true;
                IsLoginError = true;
            }
        }
        [RelayCommand] private void Sign() => SignUpRequested?.Invoke();
        [RelayCommand] private void Close() => ReturnToLoginRequested?.Invoke();

        private async Task ShowInfoBarAsync(string message, InfoBarSeverity severity)
        {
            InfoBarMessage = message;
            InfoBarSeverity = severity;
            IsInfoBarOpen = true;
            await Task.Delay(3000);
            IsInfoBarOpen = false;
        }
        #endregion
        #region 캔버스 관련
        [ObservableProperty]
        private ObservableCollection<CanvasItem> canvasItems = new();
        public void AddCanvasItem(CanvasItem item)
        {
            CanvasItems.Add(item);
            _ = SaveCanvasAsync();
        }
        public void RemoveCanvasItem(CanvasItem item)
        {
            if (CanvasItems.Contains(item))
            {
                CanvasItems.Remove(item);
                _ = SaveCanvasAsync();
            }
        }
        public void ClearCanvas()
        {
            CanvasItems.Clear();
            _ = SaveCanvasAsync();
        }
        public async Task SaveCanvasAsync()
        {
            try
            {
                await CanvasStorage.SaveCanvasAsync(new System.Collections.Generic.List<CanvasItem>(CanvasItems));
            }
            catch {  }
        }
        public async Task LoadCanvasAsync()
        {
            try
            {
                var items = await CanvasStorage.LoadCanvasAsync();
                CanvasItems.Clear();
                foreach (var item in items)
                    CanvasItems.Add(item);
            }
            catch {  }
        }
        #endregion
    }
}
