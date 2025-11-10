//epoch별 학습 데이터 수신
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Text;
using System.IO;

namespace ArkBlock.CodeExecute
{
    public class SocketTrainingRunner
    {
        #region [멤버 필드]
        public string PythonExe { get; set; }
        public string ScriptPath { get; set; }
        public int ServerPort { get; set; } = 9999;

        private TcpListener tcpListener;
        private Process pythonProcess;
        private bool isListening = false;

        // 이벤트
        public event Action<TrainingProgress> OnProgressUpdate;
        public event Action<string> OnError;
        public event Action OnTrainingComplete;
        #endregion

        #region [생성자 및 초기화]
        public SocketTrainingRunner() { }

        public SocketTrainingRunner(string pythonExe, string scriptPath)
        {
            PythonExe = pythonExe;
            ScriptPath = scriptPath;
        }

        public void Init()
        {
            tcpListener = new TcpListener(IPAddress.Loopback, ServerPort);
            tcpListener.Server.SetSocketOption(
                SocketOptionLevel.Socket,
                SocketOptionName.ReuseAddress,
                true
            );
        }
        #endregion

        #region [소켓 통신 및 학습 실행]
        public async Task RunAsync()
        {
            try
            {
                // 1. 소켓 리스너 시작
                tcpListener.Start();
                isListening = true;
                Console.WriteLine($"서버 대기 중... (포트: {ServerPort})");

                // 2. Python 프로세스 시작
                Task pythonTask = StartPythonProcessAsync();

                // 3. Python 연결 수신 (타임아웃 30초)
                Task<TcpClient> acceptTask = tcpListener.AcceptTcpClientAsync();
                if (await Task.WhenAny(acceptTask, Task.Delay(30000)) == acceptTask)
                {
                    TcpClient client = acceptTask.Result;
                    Console.WriteLine("Python 클라이언트 연결됨!");

                    // 4. 진행률 데이터 수신
                    await HandleClientCommunication(client);
                }
                else
                {
                    OnError?.Invoke("Python 프로세스 연결 타임아웃");
                }

                // Python 프로세스 종료 대기
                pythonProcess?.WaitForExit();
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"오류: {ex.Message}");
            }
            finally
            {
                isListening = false;
                tcpListener?.Stop();
                pythonProcess?.Dispose();
            }
        }

        private async Task StartPythonProcessAsync()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = PythonExe,
                    Arguments = $"{ScriptPath} {ServerPort}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                pythonProcess = Process.Start(psi);

                // Python stdout 모니터링
                _ = Task.Run(() =>
                {
                    string line;
                    while ((line = pythonProcess.StandardOutput.ReadLine()) != null)
                    {
                        if (!string.IsNullOrEmpty(line))
                        {
                            Console.WriteLine($"Python: {line}");
                        }
                    }
                });

                // Python stderr 모니터링 (에러만)
                _ = Task.Run(() =>
                {
                    string line;
                    while ((line = pythonProcess.StandardError.ReadLine()) != null)
                    {
                        if (!string.IsNullOrEmpty(line))
                        {
                            string trimmedLine = line.Trim();

                            // 다운로드 진행 상황 필터링
                            if (trimmedLine.EndsWith("%") ||
                                trimmedLine.Contains("Downloading") ||
                                trimmedLine.Contains("Extracting") ||
                                trimmedLine.Contains("Files already downloaded") ||
                                trimmedLine.Contains("Using downloaded"))
                            {
                                continue;
                            }

                            // 실제 에러/경고만 표시
                            if (trimmedLine.Contains("Error") ||
                                trimmedLine.Contains("Exception") ||
                                trimmedLine.Contains("Traceback") ||
                                trimmedLine.Contains("Failed") ||
                                trimmedLine.Contains("Warning"))
                            {
                                OnError?.Invoke($"Python: {line}");
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Python 프로세스 시작 실패: {ex.Message}");
            }
        }

        private async Task HandleClientCommunication(TcpClient client)
        {
            try
            {
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        ParseAndNotifyProgress(line);
                    }
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"통신 오류: {ex.Message}");
            }
            finally
            {
                client?.Close();
                OnTrainingComplete?.Invoke();
            }
        }

        private void ParseAndNotifyProgress(string json)
        {
            try
            {
                if (json.Contains("\"type\""))
                {
                    TrainingProgress progress = ParseJSON(json);
                    OnProgressUpdate?.Invoke(progress);
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"파싱 오류: {ex.Message}");
            }
        }

        private TrainingProgress ParseJSON(string json)
        {
            var progress = new TrainingProgress();

            if (json.Contains("\"type\": \"epoch_start\""))
            {
                progress.Type = "epoch_start";
                progress.Epoch = ExtractInt(json, "\"epoch\"");
                progress.TotalEpochs = ExtractInt(json, "\"total_epochs\"");
            }
            else if (json.Contains("\"type\": \"epoch_end\""))
            {
                progress.Type = "epoch_end";
                progress.Epoch = ExtractInt(json, "\"epoch\"");
                progress.Loss = ExtractDouble(json, "\"loss\"");
                progress.Accuracy = ExtractDouble(json, "\"accuracy\"");
            }
            else if (json.Contains("\"type\": \"complete\""))
            {
                progress.Type = "complete";
            }

            return progress;
        }

        private int ExtractInt(string json, string key)
        {
            int startIdx = json.IndexOf(key) + key.Length + 2;
            int endIdx = json.IndexOf(",", startIdx);
            if (endIdx == -1) endIdx = json.IndexOf("}", startIdx);

            string value = json.Substring(startIdx, endIdx - startIdx).Trim();
            return int.TryParse(value, out int result) ? result : 0;
        }

        private double ExtractDouble(string json, string key)
        {
            try
            {
                int startIdx = json.IndexOf(key) + key.Length + 2;
                int endIdx = json.IndexOf(",", startIdx);
                if (endIdx == -1) endIdx = json.IndexOf("}", startIdx);
                if (endIdx == -1) endIdx = json.Length;

                string value = json.Substring(startIdx, endIdx - startIdx).Trim();

                if (double.TryParse(value, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double result))
                {
                    return result;
                }
                return 0.0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"파싱 오류 - key: {key}, error: {ex.Message}");
                return 0.0;
            }
        }
        #endregion
    }

    // 진행률 데이터 모델
    public class TrainingProgress
    {
        public string Type { get; set; }
        public int Epoch { get; set; }
        public int TotalEpochs { get; set; }
        public double Loss { get; set; }
        public double Accuracy { get; set; }

        public override string ToString()
        {
            if (Type == "epoch_start")
                return $"[Epoch {Epoch}/{TotalEpochs}] 시작...";
            else if (Type == "epoch_end")
                return $"[Epoch {Epoch}/{TotalEpochs}] Loss: {Loss:0.0000}, Accuracy: {Accuracy:0.00}%";
            else
                return "학습 완료!";
        }
    }
}
