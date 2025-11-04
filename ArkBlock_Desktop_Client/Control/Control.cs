using ArkBlocks.Controls;
using ArkBlocks.Model;
using Intelisense_test;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace ArkBlocks.Control
{
    public class Control
    {
        public static class ModelExporter
        {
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

                var config = new ModelConfig();

                foreach (var node in nodes)
                {
                    var options = node.GetOptions();
                    var prevIds = prevMap.ContainsKey(node.Id) ? prevMap[node.Id] : new List<int>();

                    if (node is DatasetNode)
                    {
                        config.project.inputs.Add(new InputLayer
                        {
                            id = node.Id,
                            type = node.Title.ToLower(),
                            options = options,
                            next_ids = node.NextNodeIds.ToList(),
                            prev_ids = prevIds.ToList(),
                            image_size = null
                        });
                    }
                    else
                    {
                        config.project.layers.Add(new Layer
                        {
                            id = node.Id,
                            type = node.Title.ToLower(),
                            options = options,
                            next_ids = node.NextNodeIds.ToList(),
                            prev_ids = prevIds.ToList()
                        });
                    }
                }

                var optionsJson = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                return JsonSerializer.Serialize(config, optionsJson);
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
    }
}
