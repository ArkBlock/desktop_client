using CommunityToolkit.WinUI;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using SkiaSharp;
using System;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;


namespace ArkBlock.Pages
{
    public sealed partial class DatasetPage : Page
    {
        #region Ai 학습
        private async void CodeConversionButton_Click(object sender, RoutedEventArgs e)
        {
            string json = SaveCanvasToProject();
            if (string.IsNullOrWhiteSpace(json))
            {
                var errorDialog = new ContentDialog
                {
                    Title = "오류",
                    Content = "모델 데이터가 비어 있습니다. 캔버스를 확인해주세요.",
                    CloseButtonText = "확인",
                    XamlRoot = this.Content.XamlRoot
                };
                await errorDialog.ShowAsync();
                return;
            }
            var codeDialog = new ContentDialog
            {
                Title = "코드 변환 기능은 현재 지원되지 않습니다.",
                Content = "이 기능은 향후 업데이트에서 제공될 예정입니다.",
                CloseButtonText = "확인",
                XamlRoot = this.Content.XamlRoot
            };
            await codeDialog.ShowAsync();
        }

        private async void TrainButton_Click(object sender, RoutedEventArgs e)
        {
            string json = SaveCanvasToProject();

            string k = json;
            string kerasCode = ArkBlock.Control.Control.GenerateCodePreview(json, "keras");

            string a = kerasCode;

            if (string.IsNullOrWhiteSpace(json))
            {
                var errorDialog = new ContentDialog
                {
                    Title = "오류",
                    Content = "모델 데이터가 비어 있습니다. 캔버스를 확인해주세요.",
                    CloseButtonText = "확인",
                    XamlRoot = this.Content.XamlRoot
                };
                await errorDialog.ShowAsync();
                return;
            }

            // JSON 확인 다이얼로그
            var jsonDialog = new ContentDialog
            {
                Title = "모델 JSON 확인",
                Content = new ScrollViewer
                {
                    Content = new TextBlock
                    {
                        Text = kerasCode,
                        TextWrapping = TextWrapping.Wrap,
                        FontFamily = new FontFamily("Consolas"),
                        FontSize = 13
                    },
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    Height = 400,
                    Width = 600
                },
                PrimaryButtonText = "이대로 학습 시작",
                CloseButtonText = "취소",
                XamlRoot = this.Content.XamlRoot
            };

            var confirmResult = await jsonDialog.ShowAsync();
            if (confirmResult != ContentDialogResult.Primary)
                return;

            // 학습 진행 다이얼로그
            var trainingDialog = new ContentDialog
            {
                Title = "학습 중...",
                Content = new StackPanel
                {
                    Spacing = 8,
                    Children =
            {
                new TextBlock { Text = "모델이 학습 중입니다. 잠시만 기다려주세요.", FontSize = 15 },
                new ProgressRing { IsActive = true, Width = 40, Height = 40, HorizontalAlignment = HorizontalAlignment.Center }
            }
                },
                CloseButtonText = "닫기",
                XamlRoot = this.Content.XamlRoot
            };

            _ = Task.Run(async () =>
            {
                // 실제 학습 대신 딜레이로 시뮬레이션
                await Task.Delay(2000);

                // 예시용 학습 결과 (손실 / 정확도)
                var epochs = Enumerable.Range(1, 10).ToArray();
                var losses = new double[] { 0.9, 0.8, 0.68, 0.55, 0.43, 0.35, 0.29, 0.25, 0.22, 0.20 };
                var accuracies = new double[] { 0.45, 0.56, 0.63, 0.70, 0.76, 0.81, 0.85, 0.88, 0.90, 0.92 };

                await DispatcherQueue.EnqueueAsync(() =>
                {
                    var chart = new LiveChartsCore.SkiaSharpView.WinUI.CartesianChart
                    {
                        Series = new ISeries[]
                        {
            new LineSeries<double>
            {
                Name = "손실 (Loss)",
                Values = losses,
                Stroke = new SolidColorPaint(SKColors.Red, 3),
                GeometrySize = 6,
                GeometryStroke = new SolidColorPaint(SKColors.Red),
                GeometryFill = new SolidColorPaint(SKColors.Red)
            },
            new LineSeries<double>
            {
                Name = "정확도 (Accuracy)",
                Values = accuracies,
                Stroke = new SolidColorPaint(SKColors.Blue, 3),
                GeometrySize = 6,
                GeometryStroke = new SolidColorPaint(SKColors.Blue),
                GeometryFill = new SolidColorPaint(SKColors.Blue)
            }
                        },
                        XAxes = new[]
                        {
            new LiveChartsCore.SkiaSharpView.Axis
            {
                Name = "Epoch",
                Labels = epochs.Select(e => e.ToString()).ToArray(),
                NamePaint = new SolidColorPaint(SKColors.Black),
                LabelsPaint = new SolidColorPaint(SKColors.Gray)
            }
        },
                        YAxes = new[]
                        {
            new LiveChartsCore.SkiaSharpView.Axis
            {
                Name = "값",
                NamePaint = new SolidColorPaint(SKColors.Black),
                LabelsPaint = new SolidColorPaint(SKColors.Gray)
            }
        },
                        LegendPosition = LiveChartsCore.Measure.LegendPosition.Bottom,
                        Width = 600,
                        Height = 400
                    };

                    trainingDialog.Title = "📈 학습 결과 그래프";
                    trainingDialog.Content = new ScrollViewer
                    {
                        Content = new StackPanel
                        {
                            Spacing = 10,
                            HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Center,
                            Children =
            {
                new TextBlock
                {
                    Text = "✅ 학습이 완료되었습니다!",
                    FontSize = 18,
                    Foreground = new SolidColorBrush(Colors.Green),
                    HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Center
                },
                chart
            }
                        },
                        HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                        VerticalScrollBarVisibility = ScrollBarVisibility.Auto
                    };
                });
            });

            await trainingDialog.ShowAsync();
        }

        #endregion
    }
}
