using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArkBlock.CodeExecute
{
    public class PythonRunner
    {
        public string PythonExe { get; set; }
        public string ScriptPath { get; set; }
        public ProcessStartInfo Psi { get; set; }

        public event Action<string> OnOutput;
        public event Action<string> OnError;

        public PythonRunner() { }

        public PythonRunner(string pythonExe, string scriptPath)
        {
            PythonExe = pythonExe;
            ScriptPath = scriptPath;
            Init();
        }

        public void Init()
        {
            Psi = new ProcessStartInfo
            {
                FileName = PythonExe,
                Arguments = ScriptPath,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
        }

        public void Run()
        {
            try
            {
                using (Process process = Process.Start(Psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string errors = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(output))
                    {
                        OnOutput?.Invoke(output);
                    }

                    if (!string.IsNullOrEmpty(errors))
                    {
                        OnError?.Invoke(errors);
                    }
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"실행 오류: {ex.Message}");
            }
        }
    }
}
