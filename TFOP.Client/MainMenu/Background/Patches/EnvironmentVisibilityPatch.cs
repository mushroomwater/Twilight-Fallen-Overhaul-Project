using BepInEx.Logging;
using EFT.UI;
using HarmonyLib;
using UnityEngine;

namespace TFOP.Client.MainMenu.Background.Patches
{
    [HarmonyPatch(typeof(EnvironmentUI), nameof(EnvironmentUI.ShowEnvironment))]
    public class EnvironmentVisibilityPatch
    {
        private static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("TFOP.Background");
        private static BackgroundDisplay? Display;

        [HarmonyPostfix]
        static void ShowEnvironmentCheck(EnvironmentUI __instance, bool value)
        {
            Log.LogInfo($"{__instance.name} {value}");

            if (value)
            {
                if (Display == null)
                {
                    Log.LogInfo("Creating a new canvas");

                    var tFOPBackground = new GameObject("TFOP.BackgroundCanvas", typeof(RectTransform), typeof(Canvas));

                    UnityEngine.Object.DontDestroyOnLoad(tFOPBackground);

                    Log.LogInfo(tFOPBackground.scene.name);

                    var canvas = tFOPBackground.GetComponent<Canvas>();

                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;

                    canvas.sortingOrder = -1001;

                    Display = tFOPBackground.AddComponent<BackgroundDisplay>();
                }

                Display.ShowBackground();
            }
            else
            {
                if (Display != null)
                {
                    Display.HideBackground();
                }
            }
        }
    }
}
