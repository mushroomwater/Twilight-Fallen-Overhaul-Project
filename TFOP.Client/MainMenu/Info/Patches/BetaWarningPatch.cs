using HarmonyLib;
using EFT.UI;

namespace TFOP.Client.MainMenu.Info.Patches
{
    [HarmonyPatch(typeof(MenuScreen), nameof(MenuScreen.ChangeToReconnectionAvailable))]
    public class BetaWarningPatch
    {
        [HarmonyPostfix]
        public static void BetaWarning(MenuScreen __instance)
        {
            var warningObject = __instance._alphaWarningGameObject;

            if (warningObject != null)
            {
                warningObject.SetActive(false);
            }
        }
    }
}
