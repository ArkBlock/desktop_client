using ArkBlock.Controls;
using ArkBlock.Datas;
using ArkBlock.Utils;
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
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Text.Json;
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
            try
            {
                // 캔버스에서 JSON 생성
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

                IProjectConfigBuilder builder = new ProjectConfigBuilder();

                builder.Createfreamworktype(FreamWorkType.Keras);

                foreach (var item in Items)
                {
                    if (item.Element is not ICanvasNode node) continue;

                    LayerType layerType = GetLayerTypeFromTitle(node.Title);

                    List<int> nextIds = node.NextNodeIds.ToList();

                    List<int> prevIds = Items
                        .Where(i => i.Connections.Any(c => c.To == item))
                        .Select(i => (i.Element as ICanvasNode)?.Id ?? 0)
                        .Where(id => id > 0)
                        .ToList();

                    Dictionary<string, object> options = node.GetOptions();

                    builder.CreateLayers(
                        id: node.Id,
                        type: layerType,
                        next_ids: nextIds,
                        prev_ids: prevIds,
                        options: options
                    );
                }

                #region 나중에 UI에 기본값 말고 입력 해서 넣을 때 수정해야하는 곳
                builder.CreateCompile(
                    optimizer: new OptimizerConfig { type = OptimizerType.Adam, learning_rate = 0.001 },
                    loss: LossType.CategoricalCrossentropy,
                    metrics: new List<MetricType> { MetricType.Accuracy }
                );


                builder.CreateFit(epochs: 10, batch_size: 32);
                #endregion

                ProjectConfig projectConfig = builder.build();

                string debugInfo = GenerateBuilderDebugInfo(projectConfig);

                string configJson = JsonSerializer.Serialize(projectConfig, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                // Keras 코드 생성 (원본 JSON 또는 새로 생성한 configJson 사용)
                string kerasCode = ArkBlock.Control.Control.GenerateCodePreview(configJson, "keras");

                // JSON 확인 다이얼로그
                var jsonDialog = new ContentDialog
                {
                    Title = "모델 구성 확인",
                    Content = new ScrollViewer
                    {
                        Content = new StackPanel
                        {
                            Spacing = 10,
                            Children =
                            {
                                new TextBlock
                                {
                                    Text = "생성된 Keras 코드:",
                                    FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                                    FontSize = 14
                                },
                                new TextBlock
                                {
                                    Text = kerasCode,
                                    TextWrapping = TextWrapping.Wrap,
                                    FontFamily = new FontFamily("Consolas"),
                                    FontSize = 13
                                },
                                new TextBlock
                                {
                                    Text = "\n프로젝트 설정:",
                                    FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                                    FontSize = 14,
                                    Margin = new Thickness(0, 10, 0, 0)
                                },
                                new TextBlock
                                {
                                    Text = configJson,
                                    TextWrapping = TextWrapping.Wrap,
                                    FontFamily = new FontFamily("Consolas"),
                                    FontSize = 12,
                                    Foreground = new SolidColorBrush(Colors.Gray)
                                }
                            }
                        },
                        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                        Height = 500,
                        Width = 700
                    },
                    PrimaryButtonText = "이대로 학습 시작",
                    CloseButtonText = "취소",
                    XamlRoot = this.Content.XamlRoot
                };

                var confirmResult = await jsonDialog.ShowAsync();
                if (confirmResult != ContentDialogResult.Primary)
                    return;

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
                #region 테스트용
                _ = Task.Run(async () =>
                {
                    // 실제 학습 대신 딜레이로 시뮬레이션
                    await Task.Delay(2000);

                    // 예시용 학습 결과 (손실 / 정확도)
                    var epochs = Enumerable.Range(1, projectConfig.modelconfig.fit.epochs).ToArray();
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
                                    new TextBlock
                                    {
                                        Text = $"Framework: {projectConfig.freamworktype}\nEpochs: {projectConfig.modelconfig.fit.epochs}\nBatch Size: {projectConfig.modelconfig.fit.batch_size}",
                                        FontSize = 13,
                                        Foreground = new SolidColorBrush(Colors.Gray),
                                        HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Center,
                                        TextAlignment = TextAlignment.Center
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

            catch (Exception ex)
            {
                var errorDialog = new ContentDialog
                {
                    Title = "오류 발생",
                    Content = $"학습 준비 중 오류가 발생했습니다:\n{ex.Message}",
                    CloseButtonText = "확인",
                    XamlRoot = this.Content.XamlRoot
                };
                await errorDialog.ShowAsync();
            }
            #endregion
        }
        #region 디버그 테스트용
        private string GenerateBuilderDebugInfo(ProjectConfig config)
        {
            var sb = new StringBuilder();

            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine("📦 ProjectConfig 구성 정보");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

            // Framework 정보
            sb.AppendLine($"🔧 Framework: {config.freamworktype}");
            sb.AppendLine($"📊 Model Version: {config.modelconfig.version}\n");

            // Layers 정보
            sb.AppendLine($"🧱 Layers ({config.modelconfig.layers.Count}개):");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            foreach (var layer in config.modelconfig.layers)
            {
                sb.AppendLine($"\n  📍 Layer ID: {layer.id}");
                sb.AppendLine($"     Type: {layer.type}");
                sb.AppendLine($"     Previous IDs: [{string.Join(", ", layer.prev_ids)}]");
                sb.AppendLine($"     Next IDs: [{string.Join(", ", layer.next_ids)}]");

                if (layer.options != null && layer.options.Count > 0)
                {
                    sb.AppendLine($"     Options:");
                    foreach (var opt in layer.options)
                    {
                        sb.AppendLine($"       • {opt.Key}: {opt.Value}");
                    }
                }
            }

            // Compile 정보
            sb.AppendLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine("⚙️ Compile Configuration:");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine($"  Optimizer: {config.modelconfig.compile.optimizer.type}");
            sb.AppendLine($"  Learning Rate: {config.modelconfig.compile.optimizer.learning_rate}");
            sb.AppendLine($"  Loss: {config.modelconfig.compile.loss}");
            sb.AppendLine($"  Metrics: [{string.Join(", ", config.modelconfig.compile.metrics)}]");

            // Fit 정보
            sb.AppendLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine("🎯 Training Configuration:");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine($"  Epochs: {config.modelconfig.fit.epochs}");
            sb.AppendLine($"  Batch Size: {config.modelconfig.fit.batch_size}");

            sb.AppendLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            return sb.ToString();
        }
        #endregion
        private LayerType GetLayerTypeFromTitle(string title)
        {
            return title switch
            {
                // Dataset (Input으로 매핑)
                "MNIST" => LayerType.Input,
                "CIFAR10" => LayerType.Input,
                "CIFAR100" => LayerType.Input,
                "Fashion MNIST" => LayerType.Input,

                // Regression
                "Dense" => LayerType.Dense,
                "Activation" => LayerType.Activation,

                // Convolution
                "Conv1D" => LayerType.Conv1D,
                "Conv2D" => LayerType.Conv2D,
                "Conv3D" => LayerType.Conv3D,
                "SeparableConv1D" => LayerType.SeparableConv1D,
                "SeparableConv2D" => LayerType.SeparableConv2D,

                // Pooling
                "MaxPooling1D" => LayerType.MaxPooling1D,
                "MaxPooling2D" => LayerType.MaxPooling2D,
                "MaxPooling3D" => LayerType.MaxPooling3D,
                "AveragePooling1D" => LayerType.AveragePooling1D,
                "AveragePooling2D" => LayerType.AveragePooling2D,
                "AveragePooling3D" => LayerType.AveragePooling3D,

                // Normalization
                "Dropout" => LayerType.Dropout,
                "BatchNormalization" => LayerType.BatchNormalization,

                // Transformation
                "Flatten" => LayerType.Flatten,
                "Reshape" => LayerType.Reshape,
                "UpSampling1D" => LayerType.UpSampling1D,
                "UpSampling2D" => LayerType.UpSampling2D,
                "UpSampling3D" => LayerType.UpSampling3D,
                "ZeroPadding1D" => LayerType.ZeroPadding1D,
                "ZeroPadding2D" => LayerType.ZeroPadding2D,
                "ZeroPadding3D" => LayerType.ZeroPadding3D,

                // RNN
                "LSTM" => LayerType.LSTM,
                "SimpleRNN" => LayerType.SimpleRNN,

                // Others
                "Embedding" => LayerType.Embedding,
                "Input" => LayerType.Input,

                _ => LayerType.Dense // 기본값
            };
        }

        #endregion
    }
}