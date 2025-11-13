//블럭 연결 검증
using ArkBlock.Datas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkBlock.Verification
{
    internal class VerificationConnect
    {
        public static List<string> Validate(ModelConfig modelConfig)
        {
            var errors = new List<string>();

            var allIds = new HashSet<int>();

            // 모든 ID 수집
            if (modelConfig.inputs != null)
            {
                foreach (var input in modelConfig.inputs)
                {
                    allIds.Add(input.id);
                }
            }

            if (modelConfig.layers != null)
            {
                foreach (var layer in modelConfig.layers)
                {
                    allIds.Add(layer.id);
                }
            }

            // Input 연결 검증
            if (modelConfig.inputs != null)
            {
                foreach (var input in modelConfig.inputs)
                {
                    if (input.next_ids != null)
                    {
                        foreach (var nextId in input.next_ids)
                        {
                            if (!allIds.Contains(nextId))
                            {
                                errors.Add($"Input {input.id} references non-existent layer: {nextId}");
                            }
                        }
                    }
                    else
                    {
                        errors.Add($"Input {input.id} has no output connections (next_ids is null).");
                    }
                }
            }
            else
            {
                errors.Add("Model must have at least one input.");
            }

            // Layer 연결 검증
            if (modelConfig.layers != null)
            {
                foreach (var layer in modelConfig.layers)
                {
                    // prev_ids 검증
                    if (layer.prev_ids != null)
                    {
                        foreach (var prevId in layer.prev_ids)
                        {
                            if (!allIds.Contains(prevId))
                            {
                                errors.Add($"Layer {layer.id} references non-existent previous node: {prevId}");
                            }
                        }
                    }

                    // next_ids 검증
                    if (layer.next_ids != null)
                    {
                        foreach (var nextId in layer.next_ids)
                        {
                            if (!allIds.Contains(nextId))
                            {
                                errors.Add($"Layer {layer.id} references non-existent next node: {nextId}");
                            }
                        }
                    }
                }

                // 출력 레이어 확인 (next_ids가 null이거나 비어있는 레이어가 최소 1개 있어야 함)
                bool hasOutputLayer = modelConfig.layers.Any(l => l.next_ids == null || l.next_ids.Count == 0);
                if (!hasOutputLayer)
                {
                    errors.Add("Model must have at least one output layer (layer with no next connections).");
                }
            }

            // 고아 노드 검증 (입력에서 도달 불가능한 레이어)
            var reachableIds = GetReachableNodes(modelConfig);
            foreach (var layer in modelConfig.layers ?? new List<LayerConfig>())
            {
                if (!reachableIds.Contains(layer.id))
                {
                    errors.Add($"Layer {layer.id} is unreachable from any input (orphan node).");
                }
            }

            return errors;
        }

        private static HashSet<int> GetReachableNodes(ModelConfig modelConfig)
        {
            var reachable = new HashSet<int>();
            var queue = new Queue<int>();

            // 모든 입력 노드를 시작점으로 추가
            if (modelConfig.inputs != null)
            {
                foreach (var input in modelConfig.inputs)
                {
                    queue.Enqueue(input.id);
                    reachable.Add(input.id);
                }
            }

            // BFS로 도달 가능한 모든 노드 탐색
            while (queue.Count > 0)
            {
                var currentId = queue.Dequeue();

                // Input에서 나가는 연결
                var input = modelConfig.inputs?.FirstOrDefault(i => i.id == currentId);
                if (input?.next_ids != null)
                {
                    foreach (var nextId in input.next_ids)
                    {
                        if (!reachable.Contains(nextId))
                        {
                            reachable.Add(nextId);
                            queue.Enqueue(nextId);
                        }
                    }
                }

                // Layer에서 나가는 연결
                var layer = modelConfig.layers?.FirstOrDefault(l => l.id == currentId);
                if (layer?.next_ids != null)
                {
                    foreach (var nextId in layer.next_ids)
                    {
                        if (!reachable.Contains(nextId))
                        {
                            reachable.Add(nextId);
                            queue.Enqueue(nextId);
                        }
                    }
                }
            }

            return reachable;
        }
    }
}