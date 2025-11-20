using ArkBlock.Model;
using ArkBlock.Pages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;


namespace ArkBlock.ViewModel
{
    public partial class ViewModels : ObservableObject
    {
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
