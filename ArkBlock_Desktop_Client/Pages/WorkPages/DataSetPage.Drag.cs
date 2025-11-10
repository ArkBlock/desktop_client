using ArkBlock.Model;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using System;
using System.Linq;
using System.Numerics;


namespace ArkBlock.Pages
{
    public sealed partial class DatasetPage : Page
    {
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
    }
}
