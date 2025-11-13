using ArkBlock.CodeExecute;
using ArkBlock.Controls;
using ArkBlock.Datas;
using ArkBlock.Model;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ArkBlock.Control
{
    public class Control
    {
        public static class ModelExporter
        {
            private static readonly HashSet<string> LayerTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Dense", "Activation",
               
                "Conv1D", "Conv2D", "Conv3D", "SeparableConv1D", "SeparableConv2D",

                "MaxPooling1D", "MaxPooling2D", "MaxPooling3D",
                "AveragePooling1D", "AveragePooling2D", "AveragePooling3D",

                "Dropout", "BatchNormalization",

                "Flatten", "Reshape",
                "UpSampling1D", "UpSampling2D", "UpSampling3D",
                "ZeroPadding1D", "ZeroPadding2D", "ZeroPadding3D",

                "LSTM", "SimpleRNN"
            };

            public static string ExportToJson(Canvas canvas, IList<CanvasItem> items)
            {
                var nodes = items.Select(i => i.Element).OfType<ICanvasNode>().ToList();


                int nextId = 1;
                foreach (var node in nodes)
                {
                    if (node.Id == 0)
                        node.Id = nextId++;
                }

                foreach (var item in items)
                {
                    if (item.Element is ICanvasNode node)
                    {
                        node.NextNodeIds.Clear();
                        foreach (var conn in item.Connections.Where(c => c.From == item))
                        {
                            if (conn.To.Element is ICanvasNode targetNode)
                                node.NextNodeIds.Add(targetNode.Id);
                        }
                    }
                }

                var prevMap = new Dictionary<int, List<int>>();
                foreach (var node in nodes)
                {
                    foreach (var nextNodeId in node.NextNodeIds)
                    {
                        if (!prevMap.ContainsKey(nextNodeId))
                            prevMap[nextNodeId] = new List<int>();
                        prevMap[nextNodeId].Add(node.Id);
                    }
                }

                var config = new ProjectConfig();

                foreach (var node in nodes)
                {
                    var options = node.GetOptions();
                    var prevIds = prevMap.ContainsKey(node.Id) ? prevMap[node.Id] : new List<int>();

                    if (IsDatasetNode(node))
                    {
                        // InputConfig 생성
                        if (!Enum.TryParse<InputType>(node.Title, true, out var inputType))
                            inputType = InputType.Custom;

                        config.modelconfig.inputs.Add(new InputConfig
                        {
                            id = node.Id,
                            type = inputType,
                            options = options,
                            next_ids = node.NextNodeIds.ToList(),
                            prev_ids = prevIds.ToList(),
                            image_size = null
                        });
                    }
                    else
                    {
                        if (!Enum.TryParse<LayerType>(node.Title, true, out var layerType))
                            layerType = LayerType.Dense;

                        config.modelconfig.layers.Add(new LayerConfig
                        {
                            id = node.Id,
                            type = layerType,
                            options = options,
                            next_ids = node.NextNodeIds.ToList(),
                            prev_ids = prevIds.ToList()
                        });
                    }
                }
                var optionsJson = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
                };

                return JsonSerializer.Serialize(config, optionsJson);
            }

            private static bool IsDatasetNode(ICanvasNode node)
            {
                return !LayerTypes.Contains(node.Title);
            }
        }

        public static class CanvasConnectionHelper
        {
            public static void UpdateConnections(Canvas canvas)
            {
                var nodes = canvas.Children.OfType<ICanvasNode>().ToList();
                var lines = canvas.Children.OfType<Line>().ToList();

                foreach (var node in nodes)
                    node.NextNodeIds.Clear();

                const double tolerance = 15;

                foreach (var line in lines)
                {
                    var startNode = FindNodeByPort(nodes, line.X1, line.Y1, tolerance);
                    var endNode = FindNodeByPort(nodes, line.X2, line.Y2, tolerance);

                    if (startNode != null && endNode != null && startNode != endNode)
                    {
                        if (!startNode.NextNodeIds.Contains(endNode.Id))
                            startNode.NextNodeIds.Add(endNode.Id);
                    }
                }
            }

            private static ICanvasNode? FindNodeByPort(IEnumerable<ICanvasNode> nodes, double x, double y, double tolerance)
            {
                foreach (var node in nodes)
                {
                    if (node.TopPortEllipse != null)
                    {
                        var portPos = GetCenter(node.TopPortEllipse);
                        if (IsNear(portPos, (x, y), tolerance))
                            return node;
                    }
                    if (node.BottomPortEllipse != null)
                    {
                        var portPos = GetCenter(node.BottomPortEllipse);
                        if (IsNear(portPos, (x, y), tolerance))
                            return node;
                    }
                }
                return null;
            }

            private static (double X, double Y) GetCenter(Ellipse ellipse)
            {
                double left = Canvas.GetLeft(ellipse);
                double top = Canvas.GetTop(ellipse);
                double cx = left + ellipse.Width / 2;
                double cy = top + ellipse.Height / 2;
                return (cx, cy);
            }

            private static bool IsNear((double X, double Y) a, (double X, double Y) b, double tolerance)
            {
                return (Math.Abs(a.X - b.X) < tolerance && Math.Abs(a.Y - b.Y) < tolerance);
            }
        }

        public static async Task<string> RunTrainingAsync(
            string projectJson,
            string frameworkType = "keras",
            string pythonExePath = "python",
            Action<TrainingProgress> onProgress = null,
            Action<string> onError = null,
            Action onComplete = null)
        {
            try
            {
                var aiLearning = new AiLearning(pythonExePath);

                string result = await aiLearning.RunTrainingAsync(
                    projectJson,
                    frameworkType,
                    onProgress,
                    onError,
                    onComplete
                );

                return result;
            }
            catch (Exception ex)
            {
                string errorMsg = $"학습 실행 실패: {ex.Message}";
                onError?.Invoke(errorMsg);
                return errorMsg;
            }
        }

        public static string GenerateCodePreview(string projectJson, string frameworkType = "keras")
        {
            try
            {
                var aiLearning = new AiLearning("python");
                return aiLearning.GetGeneratedCode(projectJson, frameworkType);
            }
            catch (Exception ex)
            {
                return $"// 코드 생성 실패: {ex.Message}";
            }
        }
    }
}