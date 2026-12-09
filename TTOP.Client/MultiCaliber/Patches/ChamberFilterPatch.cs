using EFT.InventoryLogic;
using HarmonyLib;

namespace TTOP.Client.MultiCaliber.Patches
{
    [HarmonyPatch(typeof(Slot),
            nameof(Slot.Filters),
            MethodType.Getter)]
    public class ChamberFilterPatch
    {
        private static MultiCaliberSystem? multiCaliberSystem;

        public static void Initialize(MultiCaliberSystem system)
        {
            multiCaliberSystem = system;
        }

        [HarmonyPostfix]
        public static void PostFix(Slot __instance, ref ItemFilter[] __result)
        {
            if (multiCaliberSystem == null)
            {
                return;
            }

            __result = multiCaliberSystem.ResolveChamberFilters(__instance, __result);
        }
    }
}
