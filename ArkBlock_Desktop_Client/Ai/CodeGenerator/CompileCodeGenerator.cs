//모델 컴파일 코드 생성 -> optiimizer,loss,metrics 설정
using ArkBlock.Datas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkBlock.CodeGenerator
{
    internal class CompileCodeGenerator
    {
        public static string GenerateKerasCompile(CompileConfig compile)
        {
            var code = new StringBuilder();

            // Optimizer
            string optimizer = GenerateKerasOptimizer(compile.optimizer);

            // Loss
            string loss = GenerateKerasLoss(compile.loss);

            // Metrics
            var metricsList = compile.metrics.Select(m => $"'{MapMetricToKeras(m)}'");
            string metrics = $"[{string.Join(", ", metricsList)}]";

            code.AppendLine($"model.compile(");
            code.AppendLine($"    optimizer={optimizer},");
            code.AppendLine($"    loss='{loss}',");
            code.AppendLine($"    metrics={metrics}");
            code.AppendLine($")");

            return code.ToString();
        }

        private static string GenerateKerasOptimizer(OptimizerConfig optimizer)
        {
            string optimizerType = optimizer.type switch
            {
                OptimizerType.Adam => "Adam",
                OptimizerType.SGD => "SGD",
                OptimizerType.RMSprop => "RMSprop",
                _ => "Adam"
            };

            return $"tf.keras.optimizers.{optimizerType}(learning_rate={optimizer.learning_rate})";
        }

        private static string GenerateKerasLoss(LossType loss)
        {
            return loss switch
            {
                LossType.CategoricalCrossentropy => "categorical_crossentropy",
                LossType.BinaryCrossentropy => "binary_crossentropy",
                LossType.MeanSquaredError => "mean_squared_error",
                _ => "categorical_crossentropy"
            };
        }

        private static string MapMetricToKeras(MetricType metric)
        {
            return metric switch
            {
                MetricType.Accuracy => "accuracy",
                MetricType.Precision => "precision",
                MetricType.Recall => "recall",
                _ => "accuracy"
            };
        }

        public static string GeneratePyTorchCompile(CompileConfig compile)
        {
            var code = new StringBuilder();

            // Optimizer
            string optimizer = GeneratePyTorchOptimizer(compile.optimizer);
            code.AppendLine($"optimizer = {optimizer}");
            code.AppendLine();

            // Loss
            string loss = GeneratePyTorchLoss(compile.loss);
            code.AppendLine($"criterion = {loss}");
            code.AppendLine();

            return code.ToString();
        }

        private static string GeneratePyTorchOptimizer(OptimizerConfig optimizer)
        {
            string optimizerType = optimizer.type switch
            {
                OptimizerType.Adam => "optim.Adam",
                OptimizerType.SGD => "optim.SGD",
                OptimizerType.RMSprop => "optim.RMSprop",
                _ => "optim.Adam"
            };

            return $"{optimizerType}(model.parameters(), lr={optimizer.learning_rate})";
        }

        private static string GeneratePyTorchLoss(LossType loss)
        {
            return loss switch
            {
                LossType.CategoricalCrossentropy => "nn.CrossEntropyLoss()",
                LossType.BinaryCrossentropy => "nn.BCELoss()",
                LossType.MeanSquaredError => "nn.MSELoss()",
                _ => "nn.CrossEntropyLoss()"
            };
        }
    }
}
