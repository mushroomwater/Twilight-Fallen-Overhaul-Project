using HarmonyLib;
using EFT.InventoryLogic;

namespace TTOP.Client.MultiCaliber.Patches
{
    [HarmonyPatch(typeof(Weapon),
            nameof(Weapon.AmmoCaliber),
            MethodType.Getter)]

    public class WeaponCaliberPatch
    {
        private static MultiCaliberSystem? multiCaliberSystem;

        public static void Initialize(MultiCaliberSystem system)
        {
            multiCaliberSystem = system;
        }

        [HarmonyPostfix]
        public static void PostFix(Weapon __instance, ref string __result)
        {
            if (multiCaliberSystem == null)
            {
                return;
            }

            __result = multiCaliberSystem.ResolveCaliber(__instance, __result);
        }
    }
}
