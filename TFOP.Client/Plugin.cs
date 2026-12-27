using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using TFOP.Client.Ballistics.MultiCaliberSystem;
using TFOP.Client.Configuration;

namespace TFOP.Client
{
    [BepInPlugin("com.tfop.client", "TFOP Client", "0.0.1")]
    public class Plugin : BaseUnityPlugin
    {
        private static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("TFOP.Plugin");
        private void Awake()
        {
            var harmony = new Harmony("com.tfop.client");
            ClientModOptionsLoader.LoadModOptions();

            if (!MultiCaliberSystem.FetchConversion())
            {
                Log.LogWarning("MultiCaliberSystem had one or more errors well trying to load");
            }

            harmony.PatchAll();
            Logger.LogInfo("TFOP Client successfully loaded!");
        }
    }
}
