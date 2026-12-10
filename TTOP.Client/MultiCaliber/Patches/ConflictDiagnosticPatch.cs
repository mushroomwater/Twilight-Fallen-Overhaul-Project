using BepInEx.Logging;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using HarmonyLib;

namespace TTOP.Client.MultiCaliber.Patches
{
    [HarmonyPatch(typeof(Slot), nameof(Slot.CheckConflictingItems))]
    public class ConflictDiagnosticPatch
    {
        private static readonly ManualLogSource logger =
    Logger.CreateLogSource("TTOP.ConflictDiagnostics");

        [HarmonyPostfix]
        public static void Postfix(Option<bool> __result)
        {
            if (__result.Error is Slot.ConflictingItemError conflict)
            {
                logger.LogInfo($"Item ID: {conflict.Item.TemplateId}");
                logger.LogInfo($"Item ConflictingItem: {conflict.ConflictingItem.TemplateId}");
                logger.LogInfo($"Item RootItem: {conflict.RootItem.TemplateId}");
            }
        }
    }
}