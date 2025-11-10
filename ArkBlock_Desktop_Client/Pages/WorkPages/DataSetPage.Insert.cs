using ArkBlock.Controls;
using ArkBlock.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using System;
using System.Linq;
using System.Numerics;
using Windows.ApplicationModel.DataTransfer;

namespace ArkBlock.Pages
{
    public sealed partial class DatasetPage : Page
    {
        private Border _dragPreviewBorder;
        private NodeControl _dragPreviewNode;
        private bool _isDraggingFromList = false;

        #region 드래그 앤 드롭
        private void Item_DragStarting(UIElement sender, DragStartingEventArgs args)
        {
            if (sender is Grid grid && grid.DataContext is DatasetItemModel item)
            {
                args.Data.Properties.Add("NodeName", item.Name);
                args.Data.Properties.Add("NodeType", item.Type);

                _dragPreviewNode = new NodeControl(item.Type) { Title = item.Name };
                _dragPreviewBorder = new Border
                {
                    Child = _dragPreviewNode,
                    Opacity = 0.7,
                    IsHitTestVisible = false
                };

                _isDraggingFromList = true;
                args.Data.RequestedOperation = DataPackageOperation.Copy;

                args.DragUI.SetContentFromDataPackage();
            }
        }

        private void Item_DropCompleted(UIElement sender, DropCompletedEventArgs args)
        {
            // 미리보기 제거
            CleanupDragPreview();
        }

        private void Canvas_DragOver(object sender, DragEventArgs e)
        {
            e.AcceptedOperation = DataPackageOperation.Copy;

            if (_isDraggingFromList && _dragPreviewBorder != null)
            {
                var position = e.GetPosition(MainCanvas);

                if (!MainCanvas.Children.Contains(_dragPreviewBorder))
                {
                    MainCanvas.Children.Add(_dragPreviewBorder);
                }

                Canvas.SetLeft(_dragPreviewBorder, position.X - 75);
                Canvas.SetTop(_dragPreviewBorder, position.Y - 30);
            }

            e.DragUIOverride.IsContentVisible = false;
            e.DragUIOverride.IsCaptionVisible = false;
            e.DragUIOverride.IsGlyphVisible = false;
        }

        private void Canvas_DragLeave(object sender, DragEventArgs e)
        {
            // 캔버스에서 드래그가 벗어날 때 미리보기 제거
            CleanupDragPreview();
        }

        private async void Canvas_Drop(object sender, DragEventArgs e)
        {
            CleanupDragPreview();

            var position = e.GetPosition(MainCanvas);

            if (e.DataView.Properties.TryGetValue("NodeName", out object nameObj) &&
                e.DataView.Properties.TryGetValue("NodeType", out object typeObj))
            {
                string name = nameObj?.ToString() ?? "Node";
                string type = typeObj?.ToString() ?? "Dataset";

                await CreateNodeAtPosition(name, type, position.X - 75, position.Y - 30);
            }
        }

        private void CleanupDragPreview()
        {
            if (_dragPreviewBorder != null && MainCanvas.Children.Contains(_dragPreviewBorder))
            {
                MainCanvas.Children.Remove(_dragPreviewBorder);
            }
            _isDraggingFromList = false;
            _dragPreviewBorder = null;
            _dragPreviewNode = null;
        }

        private async System.Threading.Tasks.Task CreateNodeAtPosition(string name, string type, double x, double y)
        {
            ICanvasNode node = new NodeControl(type) { Title = name };

            int maxId = Items.Count > 0
                ? Items.Select(i => i.Element).OfType<ICanvasNode>().Max(n => n.Id)
                : 0;
            node.Id = maxId + 1;

            if (node is UIElement element)
            {
                element.PointerPressed += Node_PointerPressed;
                element.PointerMoved += Node_PointerMoved;
                element.PointerReleased += Node_PointerReleased;
            }

            node.RegisterPortEvents(Port_PointerPressed, Port_PointerEntered, Port_PointerExited);

            var item = new CanvasItem
            {
                Left = x,
                Top = y,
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
    }
}