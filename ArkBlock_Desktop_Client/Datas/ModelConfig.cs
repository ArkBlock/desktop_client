using ArkBlock.Datas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ArkBlock.Datas
{
    #region [ArkBlock Json Data Object]
    public class ProjectConfig
    {
        public FreamWorkType freamworktype { get; set; } = FreamWorkType.Keras;
        public ModelConfig modelconfig { get; set; } = new ModelConfig();
    }

    public class ModelConfig
    {
        public int version { get; set; } = 1;
        public List<InputConfig> inputs { get; set; } = new();
        public List<LayerConfig> layers { get; set; } = new();
        public CompileConfig compile { get; set; } = new CompileConfig();
        public FitConfig fit { get; set; } = new FitConfig();
}

    public class InputConfig
    {
        public int id { get; set; }
        public InputType type { get; set; } 
        public Dictionary<string, object> options { get; set; } 
        public List<int> next_ids { get; set; } 
        public List<int> prev_ids { get; set; } 
        public string? image_size { get; set; } 
    }

    public class LayerConfig
    {
        public int id { get; set; }
        public LayerType type { get; set; } 
        public Dictionary<string, object> options { get; set; } 
        public List<int> next_ids { get; set; } 
        public List<int> prev_ids { get; set; } 
    }

    public class CompileConfig
    {
        public OptimizerConfig optimizer { get; set; } = new OptimizerConfig();
        public LossType loss { get; set; } = LossType.CategoricalCrossentropy;
        public List<MetricType> metrics { get; set; }  = new() { MetricType.Accuracy };
}

    public class OptimizerConfig
    {
        public OptimizerType type { get; set; } = OptimizerType.Adam;
        public double learning_rate { get; set; } = 0.001;
}

    public class FitConfig
    {
        public int epochs { get; set; } = 10;
        public int batch_size { get; set; } = 128;
    }
    #endregion
}
