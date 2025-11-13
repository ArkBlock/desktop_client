using Microsoft.ML.OnnxRuntime;
using System.Collections.Generic;

namespace ArkBlock.Datas
{
    public class GeneratedCodeResponse
    {
        public bool success { get; set; }
        public string? keras_code { get; set; }
        public string? pytorch_code { get; set; }
        public string? error_message { get; set; }
        public List<string>? validation_errors { get; set; }
        public List<double>? loss { get; set; }
    }
}