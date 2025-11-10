using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.Foundation;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace ArkBlock.Pages
{
    public sealed partial class DatasetPage : Page
    {
        #region 선
        private void UpdateBezier(Path path, UIElement fromPort, UIElement toPort)
        {
            var start = fromPort.TransformToVisual(MainCanvas)
                .TransformPoint(new Point(fromPort.RenderSize.Width / 2, fromPort.RenderSize.Height / 2));
            var end = toPort.TransformToVisual(MainCanvas)
                .TransformPoint(new Point(toPort.RenderSize.Width / 2, toPort.RenderSize.Height / 2));

            double dx = end.X - start.X;
            double dy = end.Y - start.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            var figure = new PathFigure { StartPoint = start };

            if (distance < 30)
            {
                figure.Segments.Add(new LineSegment { Point = end });
            }
            else
            {
                double horizontalRatio = Math.Abs(dx) / (Math.Abs(dy) + 1);
                double curvature = Math.Clamp(horizontalRatio * 0.3, 0.1, 0.5);

                double offsetX = distance * curvature;

                var control1 = new Point(start.X + offsetX, start.Y);
                var control2 = new Point(end.X - offsetX, end.Y);

                figure.Segments.Add(new BezierSegment
                {
                    Point1 = control1,
                    Point2 = control2,
                    Point3 = end
                });
            }

            path.Data = new PathGeometry { Figures = { figure } };
            path.Stroke = new SolidColorBrush(Microsoft.UI.Colors.Black);
            path.StrokeThickness = 2.5;
            path.StrokeStartLineCap = PenLineCap.Round;
            path.StrokeEndLineCap = PenLineCap.Round;
            path.Opacity = 0.9;

            SendPathToBack(path);
        }

        private void UpdateBezierPreview(Path path, UIElement fromPort, Point mousePos)
        {
            var start = fromPort.TransformToVisual(MainCanvas)
                .TransformPoint(new Point(fromPort.RenderSize.Width / 2, fromPort.RenderSize.Height / 2));
            var end = mousePos;

            double dx = end.X - start.X;
            double dy = end.Y - start.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            var figure = new PathFigure { StartPoint = start };

            if (distance < 30)
            {
                figure.Segments.Add(new LineSegment { Point = end });
            }
            else
            {
                double horizontalRatio = Math.Abs(dx) / (Math.Abs(dy) + 1);
                double curvature = Math.Clamp(horizontalRatio * 0.3, 0.1, 0.5);

                double offsetX = distance * curvature;

                var control1 = new Point(start.X + offsetX, start.Y);
                var control2 = new Point(end.X - offsetX, end.Y);

                figure.Segments.Add(new BezierSegment
                {
                    Point1 = control1,
                    Point2 = control2,
                    Point3 = end
                });
            }

            path.Data = new PathGeometry { Figures = { figure } };

            path.Stroke = new SolidColorBrush(Microsoft.UI.Colors.Gray);
            path.StrokeThickness = 2;
            path.StrokeDashArray = new DoubleCollection { 4, 2 };
            path.Opacity = 0.8;

            SendPathToBack(path);
        }

        private void SendPathToBack(Path path)
        {
            if (MainCanvas.Children.Contains(path))
            {
                MainCanvas.Children.Remove(path);
                MainCanvas.Children.Insert(0, path);
                Canvas.SetZIndex(path, 0);
            }
        }
        #endregion
    }
}
