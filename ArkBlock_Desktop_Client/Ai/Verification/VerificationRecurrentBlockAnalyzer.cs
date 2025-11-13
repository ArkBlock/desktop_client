using ArkBlock.Datas;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ArkBlock.Verification
{
    internal class VerificationRecurrentBlockAnalyzer
    {
        public static List<string> Validate(ModelConfig modelConfig)
        {
            var errors = new List<string>();

            var visited = new HashSet<int>();
            var recursionStack = new HashSet<int>();

            if (modelConfig.inputs != null)
            {
                foreach (var input in modelConfig.inputs)
                {
                    if (HasCycle(input.id, modelConfig, visited, recursionStack))
                    {
                        errors.Add($"Cyclic dependency detected starting from input {input.id}");
                    }
                }
            }

            if (modelConfig.layers != null)
            {
                foreach (var layer in modelConfig.layers)
                {
                    if (!visited.Contains(layer.id))
                    {
                        if (HasCycle(layer.id, modelConfig, visited, recursionStack))
                        {
                            errors.Add($"Cyclic dependency detected involving layer {layer.id}");
                        }
                    }
                }
            }

            return errors;
        }

        private static bool HasCycle(int nodeId, ModelConfig modelConfig, HashSet<int> visited, HashSet<int> recursionStack)
        {
            visited.Add(nodeId);
            recursionStack.Add(nodeId);

            var nextIds = GetNextIds(nodeId, modelConfig);

            if (nextIds != null)
            {
                foreach (var nextId in nextIds)
                {
                    if (!visited.Contains(nextId))
                    {
                        if (HasCycle(nextId, modelConfig, visited, recursionStack))
                        {
                            return true;
                        }
                    }
                    else if (recursionStack.Contains(nextId))
                    {
                        return true;
                    }
                }
            }

            recursionStack.Remove(nodeId);
            return false;
        }

        private static List<int>? GetNextIds(int nodeId, ModelConfig modelConfig)
        {
            var input = modelConfig.inputs?.FirstOrDefault(i => i.id == nodeId);
            if (input != null)
            {
                return input.next_ids;
            }

            var layer = modelConfig.layers?.FirstOrDefault(l => l.id == nodeId);
            if (layer != null)
            {
                return layer.next_ids;
            }

            return null;
        }
    }
}