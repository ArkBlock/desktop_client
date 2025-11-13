//단일 레이어 생성 -> 레이어 타입, 옵션, 입력 연결 처리
using ArkBlock.Datas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkBlock.CodeGenerator
{ 
    internal class LayerCodeGenerator
    {
        public static string GenerateKerasLayer(LayerConfig layer, int indent = 2)
        {
            var indentStr = new string(' ', indent);
            var code = new StringBuilder();

            switch (layer.type)
            {
                case LayerType.Dense:
                    var units = layer.options["units"];
                    var activation = layer.options.ContainsKey("activation") ? $", activation='{layer.options["activation"]}'" : "";
                    code.Append($"{indentStr}Dense({units}{activation})");
                    break;

                case LayerType.Conv2D:
                    var filters = layer.options["filters"];
                    var kernelSize = layer.options["kernel_size"];
                    var conv_activation = layer.options.ContainsKey("activation") ? $", activation='{layer.options["activation"]}'" : "";
                    var padding = layer.options.ContainsKey("padding") ? $", padding='{layer.options["padding"]}'" : "";
                    code.Append($"{indentStr}Conv2D({filters}, {kernelSize}{conv_activation}{padding})");
                    break;

                case LayerType.MaxPooling2D:
                    var poolSize = layer.options["pool_size"];
                    code.Append($"{indentStr}MaxPooling2D(pool_size={poolSize})");
                    break;

                case LayerType.Flatten:
                    code.Append($"{indentStr}Flatten()");
                    break;

                case LayerType.Dropout:
                    var rate = layer.options["rate"];
                    code.Append($"{indentStr}Dropout({rate})");
                    break;

                case LayerType.LSTM:
                    var lstm_units = layer.options["units"];
                    var returnSequences = layer.options.ContainsKey("return_sequences") ? $", return_sequences={layer.options["return_sequences"].ToString().ToLower()}" : "";
                    code.Append($"{indentStr}LSTM({lstm_units}{returnSequences})");
                    break;

                case LayerType.Embedding:
                    var inputDim = layer.options["input_dim"];
                    var outputDim = layer.options["output_dim"];
                    code.Append($"{indentStr}Embedding({inputDim}, {outputDim})");
                    break;

                case LayerType.BatchNormalization:
                    code.Append($"{indentStr}BatchNormalization()");
                    break;

                case LayerType.Activation:
                    var act = layer.options["activation"];
                    code.Append($"{indentStr}Activation('{act}')");
                    break;

                default:
                    code.Append($"{indentStr}# Unknown layer type: {layer.type}");
                    break;
            }

            return code.ToString();
        }

        public static string GeneratePyTorchLayer(LayerConfig layer, string layerVarName)
        {
            var code = new StringBuilder();

            switch (layer.type)
            {
                case LayerType.Dense:
                    var units = layer.options["units"];
                    // PyTorch에서는 in_features를 동적으로 결정하거나 사용자 입력 필요
                    code.Append($"        self.{layerVarName} = nn.Linear(in_features_placeholder, {units})");
                    break;

                case LayerType.Conv2D:
                    var filters = layer.options["filters"];
                    var kernelSize = layer.options["kernel_size"];
                    var padding = layer.options.ContainsKey("padding") && layer.options["padding"].ToString() == "same" ? $", padding={kernelSize}/2" : "";
                    code.Append($"        self.{layerVarName} = nn.Conv2d(in_channels_placeholder, {filters}, kernel_size={kernelSize}{padding})");
                    break;

                case LayerType.MaxPooling2D:
                    var poolSize = layer.options["pool_size"];
                    code.Append($"        self.{layerVarName} = nn.MaxPool2d(kernel_size={poolSize})");
                    break;

                case LayerType.Flatten:
                    code.Append($"        self.{layerVarName} = nn.Flatten()");
                    break;

                case LayerType.Dropout:
                    var rate = layer.options["rate"];
                    code.Append($"        self.{layerVarName} = nn.Dropout(p={rate})");
                    break;

                case LayerType.LSTM:
                    var lstm_units = layer.options["units"];
                    code.Append($"        self.{layerVarName} = nn.LSTM(input_size_placeholder, {lstm_units}, batch_first=True)");
                    break;

                case LayerType.Embedding:
                    var inputDim = layer.options["input_dim"];
                    var outputDim = layer.options["output_dim"];
                    code.Append($"        self.{layerVarName} = nn.Embedding({inputDim}, {outputDim})");
                    break;

                case LayerType.BatchNormalization:
                    code.Append($"        self.{layerVarName} = nn.BatchNorm2d(num_features_placeholder)");
                    break;

                case LayerType.Activation:
                    var act = layer.options["activation"].ToString().ToLower();
                    if (act == "relu")
                        code.Append($"        self.{layerVarName} = nn.ReLU()");
                    else if (act == "sigmoid")
                        code.Append($"        self.{layerVarName} = nn.Sigmoid()");
                    else if (act == "tanh")
                        code.Append($"        self.{layerVarName} = nn.Tanh()");
                    else if (act == "softmax")
                        code.Append($"        self.{layerVarName} = nn.Softmax(dim=1)");
                    else
                        code.Append($"        # Activation {act} - implement manually");
                    break;

                default:
                    code.Append($"        # Unknown layer type: {layer.type}");
                    break;
            }

            return code.ToString();
        }

        public static string GeneratePyTorchForwardCall(LayerConfig layer, string layerVarName, string inputVar)
        {
            var code = new StringBuilder();

            switch (layer.type)
            {
                case LayerType.LSTM:
                    code.Append($"        {inputVar}, _ = self.{layerVarName}({inputVar})");
                    break;

                default:
                    code.Append($"        {inputVar} = self.{layerVarName}({inputVar})");
                    break;
            }

            return code.ToString();
        }
    }
}