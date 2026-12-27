using EFT.InventoryLogic;
using HarmonyLib;

namespace TFOP.Client.Ballistics.MultiCaliberSystem.Patches
{
    [HarmonyPatch(typeof(Weapon), nameof(Weapon.AmmoCaliber), MethodType.Getter)]
    public class WeaponCaliberPatch
    {
        [HarmonyPostfix]
        public static void Postfix(Weapon __instance, ref string __result)
        {
            if (!MultiCaliberSystem.ConversionDatabase.ContainsKey(__instance.StringTemplateId))
            {
                return;
            }

            var conversion = MultiCaliberSystem.ResolveConversion(__instance);

            if (conversion == null)
            {
                __result = " ";
                return;
            }

            if (conversion.Caliber == null)
            {
                __result = "Caliber Missing";
                return;
            }

            __result = conversion.Caliber.Replace("Caliber", string.Empty);
        }
    }
}
