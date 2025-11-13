//코드 생성 통합
using ArkBlock.Datas;
using ArkBlock.Utils;
using System.Text;
using System.Linq;         
using System.Collections.Generic;


namespace ArkBlock.CodeGenerator
{
    public class ModelCodeGenerator
    {
        public ProjectConfig? Project { get; set; }

        public ModelCodeGenerator(string projectJson)
        {
            Project = ModelSerialization.DeserializeModelConfig(projectJson);
        }

        public string GetKerasCode()
        {
            if (Project?.modelconfig == null)
                return "# Error: Model configuration is null";

            var code = new StringBuilder();

            // Imports
            code.AppendLine("import tensorflow as tf");
            code.AppendLine("from tensorflow.keras.models import Sequential");
            code.AppendLine("from tensorflow.keras.layers import Dense, Conv2D, MaxPooling2D, Flatten, Dropout, LSTM, Embedding, BatchNormalization, Activation");
            code.AppendLine();

            // Model definition
            code.AppendLine("# Model definition");
            code.AppendLine("model = Sequential([");

            var modelConfig = Project.modelconfig;

            // 레이어를 순서대로 정렬 (topological sort)
            var sortedLayers = TopologicalSort(modelConfig);

            foreach (var layer in sortedLayers)
            {
                code.AppendLine(ArkBlock.CodeGenerator.LayerCodeGenerator.GenerateKerasLayer(layer, 4) + ",");
            }

            code.AppendLine("])");
            code.AppendLine();

            // Compile
            code.AppendLine("# Compile model");
            code.Append(ArkBlock.CodeGenerator.CompileCodeGenerator.GenerateKerasCompile(modelConfig.compile));
            code.AppendLine();

            // Train
            code.AppendLine("# Train model");
            var firstInput = modelConfig.inputs?.FirstOrDefault();
            if (firstInput != null)
            {
                code.Append(TrainCodeGenerator.GenerateKerasTrain(modelConfig.fit, firstInput));
            }

            return code.ToString();
        }

        public string GetPyTorchCode()
        {
            if (Project?.modelconfig == null)
                return "# Error: Model configuration is null";

            var code = new StringBuilder();

            // Imports
            code.AppendLine("import torch");
            code.AppendLine("import torch.nn as nn");
            code.AppendLine("import torch.optim as optim");
            code.AppendLine();

            var modelConfig = Project.modelconfig;

            // Model class definition
            code.AppendLine("# Model definition");
            code.AppendLine("class CustomModel(nn.Module):");
            code.AppendLine("    def __init__(self):");
            code.AppendLine("        super(CustomModel, self).__init__()");

            var sortedLayers = TopologicalSort(modelConfig);

            for (int i = 0; i < sortedLayers.Count; i++)
            {
                var layer = sortedLayers[i];
                string layerVarName = $"layer{i + 1}";
                code.AppendLine(ArkBlock.CodeGenerator.LayerCodeGenerator.GeneratePyTorchLayer(layer, layerVarName));
            }

            code.AppendLine();
            code.AppendLine("    def forward(self, x):");

            for (int i = 0; i < sortedLayers.Count; i++)
            {
                var layer = sortedLayers[i];
                string layerVarName = $"layer{i + 1}";
                code.AppendLine(ArkBlock.CodeGenerator.LayerCodeGenerator.GeneratePyTorchForwardCall(layer, layerVarName, "x"));
            }

            code.AppendLine("        return x");
            code.AppendLine();

            // Model instantiation
            code.AppendLine("# Create model instance");
            code.AppendLine("model = CustomModel()");
            code.AppendLine("print(model)");
            code.AppendLine();

            // Compile (optimizer and loss)
            code.Append(ArkBlock.CodeGenerator.CompileCodeGenerator.GeneratePyTorchCompile(modelConfig.compile));

            // Train
            var firstInput = modelConfig.inputs?.FirstOrDefault();
            if (firstInput != null)
            {
                code.Append(TrainCodeGenerator.GeneratePyTorchTrain(modelConfig.fit, firstInput));
            }

            return code.ToString();
        }

        private List<LayerConfig> TopologicalSort(ModelConfig modelConfig)
        {
            var sorted = new List<LayerConfig>();
            var visited = new HashSet<int>();

            // inputs에서 시작하여 연결된 레이어들을 순회
            if (modelConfig.inputs != null)
            {
                foreach (var input in modelConfig.inputs)
                {
                    if (input.next_ids != null)
                    {
                        foreach (var nextId in input.next_ids)
                        {
                            TopologicalSortUtil(nextId, modelConfig, visited, sorted);
                        }
                    }
                }
            }

            return sorted;
        }

        private void TopologicalSortUtil(int layerId, ModelConfig modelConfig, HashSet<int> visited, List<LayerConfig> sorted)
        {
            if (visited.Contains(layerId))
                return;

            visited.Add(layerId);

            var layer = modelConfig.layers?.FirstOrDefault(l => l.id == layerId);
            if (layer == null)
                return;

            sorted.Add(layer);

            if (layer.next_ids != null)
            {
                foreach (var nextId in layer.next_ids)
                {
                    TopologicalSortUtil(nextId, modelConfig, visited, sorted);
                }
            }
        }
    }
}
