using BepInEx.Logging;
using System.IO;
using Newtonsoft.Json;
using HarmonyLib;

namespace TFOP.Client.Configuration
{
    public class ClientModOptionsLoader
    {
        public static ClientModOptions Options { get; private set; } = new ClientModOptions();
        private static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("TFOP.ModOptions");

        public static void LoadModOptions()
        {
            var gameRoot = BepInEx.Paths.GameRootPath;
            var optionsPath = Path.Combine(gameRoot, "SPT_Runtime", "user", "mods", "TFOP", "ModOptions.json");
            var json = File.ReadAllText(optionsPath);

            try
            {
                if (!File.Exists(optionsPath))
                {
                    return;
                }

                var config = JsonConvert.DeserializeObject<ClientModOptions>(json);

                if (config == null)
                {
                    return;
                }

                Options = config;

                return;
            }
            catch (IOException ex)
            {
                Log.LogError($"Failed to load mod options config reason: {ex}");
            }
            catch (JsonException ex)
            {
                Log.LogError($"Failed to load mod options config reason: {ex}");
            }

            return;
        }
    }
}
