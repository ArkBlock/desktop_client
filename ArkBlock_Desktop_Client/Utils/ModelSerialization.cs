using ArkBlock.Datas;
using System.IO;

namespace ArkBlock.Utils
{
    public static class ModelSerialization
    {
        public static string SerializeModelConfig(ProjectConfig project)
        {
            return System.Text.Json.JsonSerializer.Serialize(project);
        }

        public static string SerializeGeneratedCode(GeneratedCodeResponse response)
        {
            return System.Text.Json.JsonSerializer.Serialize(response);
        }

        public static ProjectConfig? DeserializeModelConfig(string modeljson)
        {
            return System.Text.Json.JsonSerializer.Deserialize<ProjectConfig>(modeljson);
        }

        public static string GetModelJsonFromFile(string filePath)
        {
            return File.ReadAllText(filePath);
        }
    }
}
