//코드 저장 및 실행 통합 관리
using System;
using System.IO;
using System.Threading.Tasks;

namespace ArkBlock.CodeExecute
{
    public class CodeExecutionManager
    {
        private string pythonExePath;
        private string workingDirectory;

        //저장 위치 수정
        public CodeExecutionManager(string pythonExePath, string workingDirectory = null)
        {
            this.pythonExePath = pythonExePath;

            // 기본 경로를 사용자 폴더 아래로 변경
            string safeDefaultDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "ArkBlock",
                "python_scripts"
            );

            this.workingDirectory = workingDirectory ?? safeDefaultDir;

            // 폴더 생성
            if (!Directory.Exists(this.workingDirectory))
                Directory.CreateDirectory(this.workingDirectory);
        }


        /// Python 코드를 파일로 저장
        public string SavePythonCode(string code, string fileName = null)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = $"model_{DateTime.Now:yyyyMMdd_HHmmss}.py";
            }

            string filePath = Path.Combine(workingDirectory, fileName);
            File.WriteAllText(filePath, code);

            return filePath;
        }

        /// 간단한 Python 코드 실행 (소켓 없이)
        public void RunSimple(string scriptPath, Action<string> onOutput = null, Action<string> onError = null)
        {
            var runner = new PythonRunner(pythonExePath, scriptPath);

            if (onOutput != null)
                runner.OnOutput += onOutput;

            if (onError != null)
                runner.OnError += onError;

            runner.Init();
            runner.Run();
        }

        /// 소켓 통신 기반 학습 실행 (실시간 진행률)
        public async Task RunTrainingAsync(
            string scriptPath,
            Action<TrainingProgress> onProgress = null,
            Action<string> onError = null,
            Action onComplete = null)
        {
            var runner = new SocketTrainingRunner(pythonExePath, scriptPath);

            if (onProgress != null)
                runner.OnProgressUpdate += onProgress;

            if (onError != null)
                runner.OnError += onError;

            if (onComplete != null)
                runner.OnTrainingComplete += onComplete;

            runner.Init();
            await runner.RunAsync();
        }

        /// 코드 생성 → 저장 → 실행 (한 번에)
        public async Task GenerateAndRunAsync(
            string pythonCode,
            string fileName,
            Action<TrainingProgress> onProgress = null,
            Action<string> onError = null,
            Action onComplete = null)
        {
            // 1. 코드 저장
            string scriptPath = SavePythonCode(pythonCode, fileName);

            // 2. 실행
            await RunTrainingAsync(scriptPath, onProgress, onError, onComplete);
        }

        /// 작업 디렉토리의 모든 파일 삭제
        public void CleanWorkingDirectory()
        {
            if (Directory.Exists(workingDirectory))
            {
                var files = Directory.GetFiles(workingDirectory);
                foreach (var file in files)
                {
                    File.Delete(file);
                }
            }
        }

        /// 특정 파일 삭제
        public void DeleteScript(string fileName)
        {
            string filePath = Path.Combine(workingDirectory, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
