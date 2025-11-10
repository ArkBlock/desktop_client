using ArkBlock.Controls;
using ArkBlock.Model;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Linq;
using Windows.Foundation;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace ArkBlock.Pages
{
    public sealed partial class DatasetPage : Page
    {
        #region 연결
        private void Port_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (sender is not Ellipse port || _isPortDragging) return;

            _isPortDragging = true;
            _startPortElement = port;

            _startPortItem = Items.FirstOrDefault(i =>
            {
                if (i.Element is ICanvasNode node)
                    return node.TopPortEllipse == port || node.BottomPortEllipse == port;
                return false;
            });

            _previewPath = new Path
            {
                Stroke = new SolidColorBrush(Microsoft.UI.Colors.Gray),
                StrokeThickness = 2,
                StrokeDashArray = new DoubleCollection { 4, 2 },
                Data = new PathGeometry()
            };

            MainCanvas.Children.Add(_previewPath);
            SendPathToBack(_previewPath);

            port.CapturePointer(e.Pointer);
            MainCanvas.PointerMoved += MainCanvas_PointerMovedForLine;
            MainCanvas.PointerReleased += MainCanvas_PointerReleasedForLine;
        }
        private void MainCanvas_PointerMovedForLine(object sender, PointerRoutedEventArgs e)
        {
            if (!_isPortDragging || _previewPath == null || _startPortElement == null) return;

            var pos = e.GetCurrentPoint(MainCanvas).Position;
            UpdateBezierPreview(_previewPath, _startPortElement, pos);

            Ellipse? nearestPort = null;
            double nearestDist = double.MaxValue;
            double margin = 20;

            foreach (var item in Items)
            {
                if (item.Element is ICanvasNode node)
                {
                    foreach (var port in new[] { node.TopPortEllipse, node.BottomPortEllipse })
                    {
                        if (port == null || port == _startPortElement) continue;

                        var portCenter = port.TransformToVisual(MainCanvas)
                                             .TransformPoint(new Point(port.Width / 2, port.Height / 2));

                        var dist = Math.Sqrt(Math.Pow(portCenter.X - pos.X, 2) + Math.Pow(portCenter.Y - pos.Y, 2));
                        double radius = port.Width / 2 + margin;

                        if (dist <= radius && dist < nearestDist)
                        {
                            nearestPort = port;
                            nearestDist = dist;
                        }
                    }
                }
            }

            if (_hoveredPort != null && _hoveredPort != nearestPort)
                ResetPortFill(_hoveredPort);

            if (nearestPort != null)
                nearestPort.Fill = new SolidColorBrush(Microsoft.UI.Colors.LightSkyBlue);

            _hoveredPort = nearestPort;
        }
        private void ResetPortFill(Ellipse port)
        {
            if (port.Name.Contains("TopPort"))
                port.Fill = new SolidColorBrush(Microsoft.UI.Colors.LightBlue);
            else
                port.Fill = new SolidColorBrush(Microsoft.UI.Colors.LightGreen);
        }
        private void MainCanvas_PointerReleasedForLine(object sender, PointerRoutedEventArgs e)
        {
            if (_startPortElement != null)
                _startPortElement.ReleasePointerCapture(e.Pointer);

            var pos = e.GetCurrentPoint(MainCanvas).Position;
            Ellipse? nearestPort = null;
            double nearestDist = double.MaxValue;
            double margin = 20;

            foreach (var item in Items)
            {
                if (item.Element is ICanvasNode node)
                {
                    foreach (var port in new[] { node.TopPortEllipse, node.BottomPortEllipse })
                    {
                        if (port == null || port == _startPortElement) continue;

                        var portCenter = port.TransformToVisual(MainCanvas)
                                             .TransformPoint(new Point(port.Width / 2, port.Height / 2));
                        var dist = Math.Sqrt(Math.Pow(portCenter.X - pos.X, 2) + Math.Pow(portCenter.Y - pos.Y, 2));
                        double radius = port.Width / 2 + margin;

                        if (dist <= radius && dist < nearestDist)
                        {
                            nearestPort = port;
                            nearestDist = dist;
                        }
                    }
                }
            }

            _hoveredPort = nearestPort;

            if (_hoveredPort != null && _startPortElement != null && _hoveredPort != _startPortElement)
            {
                var endItem = Items.FirstOrDefault(i =>
                {
                    if (i.Element is ICanvasNode node)
                        return node.TopPortEllipse == _hoveredPort || node.BottomPortEllipse == _hoveredPort;
                    return false;
                });

                if (endItem != null && _startPortItem != null)
                {
                    var path = new Path
                    {
                        Stroke = new SolidColorBrush(Microsoft.UI.Colors.Black),
                        StrokeThickness = 2,
                    };

                    MainCanvas.Children.Add(path);
                    SendPathToBack(path);
                    path.PointerPressed += Path_PointerPressed;

                    var conn = new Connection
                    {
                        From = _startPortItem,
                        To = endItem,
                        FromPort = _startPortElement,
                        ToPort = _hoveredPort,
                        Line = path
                    };

                    _startPortItem.Connections.Add(conn);
                    endItem.Connections.Add(conn);

                    UpdateBezier(path, _startPortElement, _hoveredPort);

                    if (_startPortItem.Element is ICanvasNode fromNode &&
                        endItem.Element is ICanvasNode toNode)
                    {
                        if (!fromNode.NextNodeIds.Contains(toNode.Id))
                            fromNode.NextNodeIds.Add(toNode.Id);
                    }
                }
            }

            if (_hoveredPort != null)
                ResetPortFill(_hoveredPort);

            _isPortDragging = false;

            if (_previewPath != null)
                MainCanvas.Children.Remove(_previewPath);

            _previewPath = null;
            _hoveredPort = null;

            MainCanvas.PointerMoved -= MainCanvas_PointerMovedForLine;
            MainCanvas.PointerReleased -= MainCanvas_PointerReleasedForLine;

            SaveCanvasToProject();
        }
        private void Port_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Ellipse port)
            {
                _hoveredPort = port;
                port.Fill = new SolidColorBrush(Microsoft.UI.Colors.LightSkyBlue);
            }
        }
        private void Port_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            if (!_isPortDragging && sender is Ellipse port)
            {
                if (_hoveredPort == port)
                    _hoveredPort = null;
                ResetPortFill(port);
            }
        }
        private async void Path_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Path path)
            {
                foreach (var item in Items)
                {
                    var conn = item.Connections.FirstOrDefault(c => c.Line == path);
                    if (conn != null)
                    {
                        MainCanvas.Children.Remove(path);
                        conn.From.Connections.Remove(conn);
                        conn.To.Connections.Remove(conn);
                        break;
                    }
                }
            }

            SaveCanvasToProject();
            await SaveProjectImageAsync();
        }
        #endregion
    }
}
