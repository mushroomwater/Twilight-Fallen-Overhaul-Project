using BepInEx;
using HarmonyLib;

using TTOP.Client.MultiCaliber;
using TTOP.Client.MultiCaliber.Patches;

namespace TTOP.Client
{
    [BepInPlugin("com.sp-tarkov.TTOP.Client", "Total Tarkov Overhaul Project", "0.0.1")]
    public class Plugin : BaseUnityPlugin
    {
        private readonly MultiCaliberSystem multiCaliberSystem = new MultiCaliberSystem();

        private void Awake()
        {
            var harmony = new Harmony("com.sp-tarkov.TTOP.Client");
            bool barrelConfigCheck = multiCaliberSystem.FetchBarrelConfig();

            if (!barrelConfigCheck || multiCaliberSystem.BarrelConfig == null)
            {
                Logger.LogError("Failed to load barrel configuration!");
            }
            else
            {
                WeaponCaliberPatch.Initialize(multiCaliberSystem);
                ChamberFilterPatch.Initialize(multiCaliberSystem);

                harmony.PatchAll();

                Logger.LogInfo($"Successfully loaded TTOP Client!\nNumber of Barrels {multiCaliberSystem.BarrelConfig.Barrels.Count}");

                foreach (var barrel in multiCaliberSystem.BarrelConfig.Barrels)
                {
                    Logger.LogInfo(
                        $"Barrel Id: {barrel.Key}\n" +
                        $"Caliber: {barrel.Value.Caliber}\n" +
                        $"Compatible Ammo Count: {barrel.Value.CompatibleAmmo.Count}\n");

                    foreach (var ammo in barrel.Value.CompatibleAmmo)
                    {
                        Logger.LogInfo($"Compatible Ammo: {ammo}");
                    }
                }

                Logger.LogInfo("Harmony patches loaded.");
            }
        }
    }
}
