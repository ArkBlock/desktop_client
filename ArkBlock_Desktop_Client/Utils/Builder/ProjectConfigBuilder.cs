using ArkBlock.Datas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkBlock.Utils
{
    public class ProjectConfigBuilder : IProjectConfigBuilder
    {
        private FreamWorkType? freamWorkType;
        private OptimizerConfig? optimizer;
        private LossType? lossType;
        private List<MetricType> metricTypes;
        private int? epochs;
        private int? batch_size;
        private readonly List<LayerConfig> layers;

        public ProjectConfigBuilder()
        {
            metricTypes = new List<MetricType>();
            layers = new List<LayerConfig>();
        }

        public IProjectConfigBuilder CreateCompile(OptimizerConfig optimizer, LossType loss, List<MetricType> metrics)
        {
            this.optimizer = optimizer;
            metricTypes = metrics;
            lossType = loss;
            return this;
        }
        public IProjectConfigBuilder CreateFit(int epochs, int batch_size)
        {
            this.epochs = epochs;
            this.batch_size = batch_size;
            return this;
        }
        public IProjectConfigBuilder Createfreamworktype(FreamWorkType freamwork)
        {
            freamWorkType = freamwork;
            return this;
        }
        public IProjectConfigBuilder CreateLayers(int id, LayerType type, List<int> next_ids, List<int> prev_ids, Dictionary<string, object> options)
        {
            LayerConfig layerConfig = new LayerConfig();
            layerConfig.id = id;
            layerConfig.type = type;
            layerConfig.prev_ids = prev_ids;
            layerConfig.options = options;
            layerConfig.next_ids = next_ids;
            layers.Add(layerConfig);
            return this;
        }
        public ProjectConfig build()
        {
            if (freamWorkType == null) throw new Exception("not define freamwork type");
            if (optimizer == null) throw new Exception("not define optimizer");
            if (lossType == null) throw new Exception("not define loss type");
            if (metricTypes == null) throw new Exception("not define metrics");
            if (epochs == null) throw new Exception("not define epochs");
            if (batch_size == null) throw new Exception("not define batch size");
            if (layers.Count == 0) throw new Exception("not define layers");

            ProjectConfig projectConfig = new ProjectConfig();
            projectConfig.freamworktype = (FreamWorkType)freamWorkType;
            projectConfig.modelconfig = new ModelConfig();
            projectConfig.modelconfig.compile = new CompileConfig();
            projectConfig.modelconfig.layers = new List<LayerConfig>();
            projectConfig.modelconfig.fit = new FitConfig();

            projectConfig.modelconfig.compile.optimizer = optimizer;
            projectConfig.modelconfig.compile.loss = (LossType)lossType;
            projectConfig.modelconfig.compile.metrics = metricTypes;
            projectConfig.modelconfig.layers.AddRange(layers);
            projectConfig.modelconfig.fit.epochs = (int)epochs;
            projectConfig.modelconfig.fit.batch_size = (int)batch_size;

            return projectConfig;
        }
    }
}
