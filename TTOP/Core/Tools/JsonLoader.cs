using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.DI.Annotations;

using System.Reflection;
using System.Text.Json;

namespace TTOP.Core.Tools
{
    [Injectable]
    public class JsonLoader(
        ISptLogger<JsonLoader> logger,
        ModHelper modHelper)
    {
        public object? ConfigLoader(Type configType, List<string> configPathFromData)
        {
            if (configPathFromData == null)
            {
                logger.Error($"[ERROR] ConfigLoader type: {configType} Returned null!");
                return null;
            }

            string modPath = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
            string relativePath = Path.Combine(configPathFromData.ToArray());
            string configPath = Path.Combine(modPath, "Data", relativePath);


            if (!File.Exists(configPath))
            {
                logger.Error($"[ERROR] Could not find config! Path: {configPath}");
                return null;
            }

            if (configType == null)
            {
                return null;
            }

            string json = File.ReadAllText(configPath);
            var options = new JsonSerializerOptions
            {
                ReadCommentHandling = JsonCommentHandling.Skip,
                PropertyNameCaseInsensitive = true
            };
            var config = JsonSerializer.Deserialize(json, configType, options);

            return config ?? throw new ($"Deserialization of {configPath} returned null.");
        }
    }
}
