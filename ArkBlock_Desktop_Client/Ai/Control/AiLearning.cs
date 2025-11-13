//ui에서 호출할 메인 컨트롤
using ArkBlock.Datas;
using ArkBlock.Control;
using ArkBlock.CodeExecute;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ArkBlock.Control
{ 
    public class AiLearning
    {
        private CodeExecutionManager executionManager;
        private string pythonExePath;

        /// 학습 초기화
        /// <param name="pythonExePath">Python 실행 파일 경로</param>
        /// <param name="workingDirectory">작업 디렉토리 (선택)</param>
        public AiLearning(string pythonExePath, string workingDirectory = null)
        {
            this.pythonExePath = pythonExePath;
            this.executionManager = new CodeExecutionManager(pythonExePath, workingDirectory);
        }

        /// UI에서 호출할 메인 메서드 - 코드 생성 및 학습 실행
        public async Task<string> RunTrainingAsync(
            string projectJson,
            string frameworkType,
            Action<TrainingProgress> onProgress = null,
            Action<string> onError = null,
            Action onComplete = null)
        {
            try
            {
                // 1. 코드 생성
                string generatedCodeJson = ArkBlock.Control.CodeGenerator.GenerateCode(projectJson);
                var response = System.Text.Json.JsonSerializer.Deserialize<GeneratedCodeResponse>(generatedCodeJson);

                if (!response.success)
                {
                    string errorMsg = response.error_message ?? "코드 생성 실패";
                    if (response.validation_errors != null && response.validation_errors.Count > 0)
                    {
                        errorMsg += "\n검증 오류:\n" + string.Join("\n", response.validation_errors);
                    }
                    onError?.Invoke(errorMsg);
                    return errorMsg;
                }

                // 2. 프레임워크에 따라 코드 선택
                string pythonCode = frameworkType.ToLower() == "keras"
                    ? response.keras_code
                    : response.pytorch_code;

                if (string.IsNullOrEmpty(pythonCode))
                {
                    string errorMsg = $"선택한 프레임워크({frameworkType})의 코드가 생성되지 않았습니다.";
                    onError?.Invoke(errorMsg);
                    return errorMsg;
                }

                // 3. 파일명 생성
                string fileName = $"{frameworkType}_model_{DateTime.Now:yyyyMMdd_HHmmss}.py";

                // 4. 실행
                await executionManager.GenerateAndRunAsync(
                    pythonCode,
                    fileName,
                    onProgress,
                    onError,
                    onComplete
                );

                return $"학습이 시작되었습니다. 파일: {fileName}";
            }
            catch (Exception ex)
            {
                string errorMsg = $"학습 실행 오류: {ex.Message}";
                onError?.Invoke(errorMsg);
                return errorMsg;
            }
        }

        /// <summary>
        /// 생성된 코드만 반환 (실행하지 않음)
        /// </summary>
        public string GetGeneratedCode(string projectJson, string frameworkType)
        {
            try
            {
                string generatedCodeJson = CodeGenerator.GenerateCode(projectJson);
                var response = System.Text.Json.JsonSerializer.Deserialize<GeneratedCodeResponse>(generatedCodeJson);

                if (!response.success)
                {
                    return $"// 코드 생성 실패\n// {response.error_message}";
                }

                return frameworkType.ToLower() == "keras"
                    ? response.keras_code
                    : response.pytorch_code;
            }
            catch (Exception ex)
            {
                return $"// 오류 발생: {ex.Message}";
            }
        }

        /// 저장된 Python 파일 직접 실행
        public async Task RunExistingScriptAsync(
            string scriptPath,
            Action<TrainingProgress> onProgress = null,
            Action<string> onError = null,
            Action onComplete = null)
        {
            await executionManager.RunTrainingAsync(
                scriptPath,
                onProgress,
                onError,
                onComplete
            );
        }

        /// 작업 디렉토리 정리
        public void CleanUp()
        {
            executionManager.CleanWorkingDirectory();
        }
    }
}