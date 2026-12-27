using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Server;

using System.Reflection;
using System.Text.Json;

namespace TFOP.Tools.FileLoaders
{
    [Injectable]
    public class JsonLoader(
        ISptLogger<JsonLoader> logger,
        ModHelper modHelper)
    {
        public T? LoadJason<T>(List<string> configPath) where T : class
        {
            if (configPath  == null)
            {
                logger.Error($"[ERROR] Could not find file! Path: {configPath}");
                return null;
            }

            string modPath = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
            string jsonRelativePath = Path.Combine(configPath.ToArray());
            string jsonPath = Path.Combine(modPath, jsonRelativePath);

            try
            {
                string json = File.ReadAllText(jsonPath);

                var options = new JsonSerializerOptions
                {
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    PropertyNameCaseInsensitive = true
                };

                var config = JsonSerializer.Deserialize<T>(json, options);

                if (config == null)
                {
                    logger.Error($"[ERROR] Config path returned null! Path: {jsonPath}");
                }

                return config;
            }
            catch (IOException ex)
            {
                logger.Error($"[ERROR] Could not load json file reason: {ex.Message} path: {jsonPath}");
            }
            catch (UnauthorizedAccessException ex)
            {
                logger.Error($"[ERROR] Could not load json file reason: {ex.Message} path: {jsonPath}");
            }
            catch (JsonException ex)
            {
                logger.Error($"[ERROR] Could not load json file reason: {ex.Message} path: {jsonPath}");
            }

            return null;
        } 
    }
}
