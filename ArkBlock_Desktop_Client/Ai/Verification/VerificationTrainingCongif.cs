//학습 설정 파라미터 검증, 필수 파라미터 존재 여부
using ArkBlock.Datas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkBlock.Verification
{ 
    internal class VerificationTrainingConfig
    {
        public static List<string> Validate(ModelConfig modelConfig)
        {
            var errors = new List<string>();

            // FitConfig 검증
            if (modelConfig.fit == null)
            {
                errors.Add("FitConfig is missing.");
                return errors;
            }

            if (modelConfig.fit.epochs <= 0)
            {
                errors.Add("Epochs must be greater than 0.");
            }

            if (modelConfig.fit.batch_size <= 0)
            {
                errors.Add("Batch size must be greater than 0.");
            }

            // CompileConfig 검증
            if (modelConfig.compile == null)
            {
                errors.Add("CompileConfig is missing.");
                return errors;
            }

            if (modelConfig.compile.optimizer == null)
            {
                errors.Add("Optimizer configuration is missing.");
            }
            else
            {
                if (modelConfig.compile.optimizer.learning_rate <= 0)
                {
                    errors.Add("Learning rate must be greater than 0.");
                }
            }

            if (modelConfig.compile.metrics == null || modelConfig.compile.metrics.Count == 0)
            {
                errors.Add("At least one metric must be specified.");
            }

            return errors;
        }
    }
}
