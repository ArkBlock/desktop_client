using System.Collections.Generic;

namespace Intelisense_test
{
    public class ModelConfig
    {
        public string code_lang { get; set; } = "keras";
        public Project project { get; set; } = new Project();
    }

    public class Project
    {
        public int version { get; set; } = 1;
        public List<InputLayer> inputs { get; set; } = new();
        public List<Layer> layers { get; set; } = new();
        public CompileConfig compile { get; set; } = new CompileConfig();
        public FitConfig fit { get; set; } = new FitConfig();
    }

    public class InputLayer
    {
        public int id { get; set; }
        public string type { get; set; } = "";
        public Dictionary<string, object> options { get; set; } = new();
        public List<int> next_ids { get; set; } = new();
        public List<int> prev_ids { get; set; } = new();
        public string? image_size { get; set; } = null;
    }

    public class Layer
    {
        public int id { get; set; }
        public string type { get; set; } = "";
        public Dictionary<string, object> options { get; set; } = new();
        public List<int> next_ids { get; set; } = new();
        public List<int> prev_ids { get; set; } = new();
    }

    public class CompileConfig
    {
        public Optimizer optimizer { get; set; } = new Optimizer();
        public string loss { get; set; } = "sparse_categorical_crossentropy";
        public List<string> metrics { get; set; } = new() { "accuracy" };
    }

    public class Optimizer
    {
        public string type { get; set; } = "adam";
        public double learning_rate { get; set; } = 0.001;
    }

    public class FitConfig
    {
        public int epochs { get; set; } = 10;
        public int batch_size { get; set; } = 128;
    }
}
