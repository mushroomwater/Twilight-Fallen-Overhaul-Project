using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using System;
using System.Linq;

namespace TFOP.Client.Ballistics.MultiCaliberSystem.Patches
{
    [HarmonyPatch(typeof(Slot), nameof(Slot.Filters), MethodType.Getter)]
    public class ChamberFilterPatch
    {
        [HarmonyPostfix]
        public static void PostFix(Slot __instance, ref ItemFilter[] __result)
        {
            if (!(__instance.ParentItem is Weapon weapon))
            {
                return;
            }

            if (weapon.Chambers == null)
            {
                return;
            }

            if (!weapon.Chambers.Contains(__instance))
            {
                return;
            }

            if (!MultiCaliberSystem.ConversionDatabase.ContainsKey(weapon.StringTemplateId))
            {
                return;
            }

            var conversion = MultiCaliberSystem.ResolveConversion(weapon);

            if (conversion == null)
            {
                return;
            }

            var compatibleAmmo = conversion.CompatibleAmmo.Select(id => new MongoID(id)).ToArray();

            ItemFilter ammoFilter = new ItemFilter();

            ammoFilter.Filter = compatibleAmmo;

            ammoFilter.ExcludedFilter = Array.Empty<MongoID>();

            ItemFilter[] compatibleAmmoFilter = new ItemFilter[] { ammoFilter };

            __result = compatibleAmmoFilter;
        }
    }
}
