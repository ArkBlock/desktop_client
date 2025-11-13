//레이어 구조와 연결 관계 검증 -> 입출력 크기 일치,  입력 shape 검증
using ArkBlock.Datas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkBlock.Verification
{
    internal class VerificationLayer
    {
        public static List<string> Validate(ModelConfig modelConfig)
        {
            var errors = new List<string>();

            if (modelConfig.layers == null || modelConfig.layers.Count == 0)
            {
                errors.Add("Model must have at least one layer.");
                return errors;
            }

            foreach (var layer in modelConfig.layers)
            {
                // 레이어 ID 검증
                if (layer.id < 0)
                {
                    errors.Add($"Layer ID must be non-negative (found: {layer.id}).");
                }

                // 필수 옵션 검증
                var layerErrors = ValidateLayerOptions(layer);
                errors.AddRange(layerErrors);

                // prev_ids 검증
                if (layer.prev_ids == null || layer.prev_ids.Count == 0)
                {
                    // Input 레이어가 아닌데 이전 연결이 없으면 에러
                    if (layer.type != LayerType.Input)
                    {
                        bool hasInputConnection = modelConfig.inputs?.Any(i => i.next_ids?.Contains(layer.id) == true) ?? false;
                        if (!hasInputConnection)
                        {
                            errors.Add($"Layer {layer.id} ({layer.type}) has no input connections.");
                        }
                    }
                }
            }

            return errors;
        }

        private static List<string> ValidateLayerOptions(LayerConfig layer)
        {
            var errors = new List<string>();

            if (layer.options == null)
            {
                layer.options = new Dictionary<string, object>();
            }

            switch (layer.type)
            {
                case LayerType.Dense:
                    if (!layer.options.ContainsKey("units"))
                    {
                        errors.Add($"Dense layer {layer.id} missing required option: units");
                    }
                    break;

                case LayerType.Conv2D:
                    if (!layer.options.ContainsKey("filters"))
                    {
                        errors.Add($"Conv2D layer {layer.id} missing required option: filters");
                    }
                    if (!layer.options.ContainsKey("kernel_size"))
                    {
                        errors.Add($"Conv2D layer {layer.id} missing required option: kernel_size");
                    }
                    break;

                case LayerType.MaxPooling2D:
                    if (!layer.options.ContainsKey("pool_size"))
                    {
                        errors.Add($"MaxPooling2D layer {layer.id} missing required option: pool_size");
                    }
                    break;

                case LayerType.Dropout:
                    if (!layer.options.ContainsKey("rate"))
                    {
                        errors.Add($"Dropout layer {layer.id} missing required option: rate");
                    }
                    else
                    {
                        var rate = Convert.ToDouble(layer.options["rate"]);
                        if (rate < 0 || rate >= 1)
                        {
                            errors.Add($"Dropout layer {layer.id} rate must be in range [0, 1)");
                        }
                    }
                    break;

                case LayerType.LSTM:
                    if (!layer.options.ContainsKey("units"))
                    {
                        errors.Add($"LSTM layer {layer.id} missing required option: units");
                    }
                    break;

                case LayerType.Embedding:
                    if (!layer.options.ContainsKey("input_dim"))
                    {
                        errors.Add($"Embedding layer {layer.id} missing required option: input_dim");
                    }
                    if (!layer.options.ContainsKey("output_dim"))
                    {
                        errors.Add($"Embedding layer {layer.id} missing required option: output_dim");
                    }
                    break;

                case LayerType.Activation:
                    if (!layer.options.ContainsKey("activation"))
                    {
                        errors.Add($"Activation layer {layer.id} missing required option: activation");
                    }
                    break;
            }

            return errors;
        }
    }
}
