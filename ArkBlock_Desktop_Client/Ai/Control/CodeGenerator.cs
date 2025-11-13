using ArkBlock.Datas;
using ArkBlock.Verification;
using ArkBlock.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ArkBlock.Control
{ 
    public class CodeGenerator
    {
        /// UI에서 호출할 메인 메서드 - JSON을 받아 검증 후 Keras와 PyTorch 코드 생성
        public static string GenerateCode(string projectJson)
        {
            try
            {
                // 1. JSON 역직렬화
                var project = ModelSerialization.DeserializeModelConfig(projectJson);
                if (project?.modelconfig == null)
                {
                    return CreateErrorResponse("Invalid JSON: Project configuration is null");
                }

                // 2. 검증 단계
                var validationErrors = ValidateModel(project.modelconfig);
                if (validationErrors.Count > 0)
                {
                    return CreateValidationErrorResponse(validationErrors);
                }

                // 3. 코드 생성
                var codeGenerator = new ArkBlock.CodeGenerator.ModelCodeGenerator(projectJson);

                string kerasCode = "";
                string pytorchCode = "";

                // Keras 코드 생성
                if (project.freamworktype == FreamWorkType.Keras || ShouldGenerateBoth(project))
                {
                    kerasCode = codeGenerator.GetKerasCode();
                }

                // PyTorch 코드 생성
                if (project.freamworktype == FreamWorkType.PyTorch || ShouldGenerateBoth(project))
                {
                    pytorchCode = codeGenerator.GetPyTorchCode();
                }

                // 4. 응답 생성
                var response = new GeneratedCodeResponse
                {
                    success = true,
                    keras_code = kerasCode,
                    pytorch_code = pytorchCode,
                    error_message = null,
                    validation_errors = null
                };

                return ModelSerialization.SerializeGeneratedCode(response);
            }
            catch (Exception ex)
            {
                return CreateErrorResponse($"Unexpected error: {ex.Message}");
            }
        }

        /// 모델 검증 수행
        private static List<string> ValidateModel(ModelConfig modelConfig)
        {
            var allErrors = new List<string>();

            // 1. 학습 설정 검증
            var trainingErrors = VerificationTrainingConfig.Validate(modelConfig);
            allErrors.AddRange(trainingErrors);

            // 2. 레이어 검증
            var layerErrors = VerificationLayer.Validate(modelConfig);
            allErrors.AddRange(layerErrors);

            // 3. 연결 검증
            var connectionErrors = VerificationConnect.Validate(modelConfig);
            allErrors.AddRange(connectionErrors);

            // 4. 순환 참조 검증
            var cyclicErrors = VerificationRecurrentBlockAnalyzer.Validate(modelConfig);
            allErrors.AddRange(cyclicErrors);

            return allErrors;
        }

        /// <summary>
        /// 두 프레임워크 모두 생성해야 하는지 판단
        /// </summary>
        private static bool ShouldGenerateBoth(ProjectConfig project)
        {
            // 필요시 로직 추가 (예: 설정에 따라 항상 두 개 생성)
            // 현재는 각 프레임워크만 생성
            return false;
        }

        /// <summary>
        /// 에러 응답 생성
        /// </summary>
        private static string CreateErrorResponse(string errorMessage)
        {
            var response = new GeneratedCodeResponse
            {
                success = false,
                keras_code = null,
                pytorch_code = null,
                error_message = errorMessage,
                validation_errors = null
            };

            return System.Text.Json.JsonSerializer.Serialize(response);
        }

        /// <summary>
        /// 검증 에러 응답 생성
        /// </summary>
        private static string CreateValidationErrorResponse(List<string> validationErrors)
        {
            var response = new GeneratedCodeResponse
            {
                success = false,
                keras_code = null,
                pytorch_code = null,
                error_message = "Validation failed",
                validation_errors = validationErrors
            };

            return System.Text.Json.JsonSerializer.Serialize(response);
        }
    }
}