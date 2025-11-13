using ArkBlock.Datas;
using System.Collections.Generic;

namespace ArkBlock.Utils
{
    public interface IProjectConfigBuilder
    {
        IProjectConfigBuilder CreateLayers(int id, LayerType type, List<int> next_ids, List<int> prev_ids, Dictionary<string, object> options);
        IProjectConfigBuilder CreateCompile(OptimizerConfig optimizer, LossType loss, List<MetricType> metrics);
        IProjectConfigBuilder CreateFit(int epochs, int batch_size);
        IProjectConfigBuilder Createfreamworktype(FreamWorkType freamwork);
        ProjectConfig build();
    }
}
