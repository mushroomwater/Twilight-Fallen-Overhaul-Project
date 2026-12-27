using System.Collections.Generic;
using BepInEx.Logging;
using SPT.Common.Http;
using Newtonsoft.Json;
using System;
using EFT;
using EFT.InventoryLogic;
using System.Linq;

namespace TFOP.Client.Ballistics.MultiCaliberSystem
{
    public static class MultiCaliberSystem
    {
        private static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("TFOP.MultiCaliberSystem");
        public static Dictionary<string, WeaponConversionConfig> ConversionDatabase {  get; private set; } = new Dictionary<string, WeaponConversionConfig>();

        public static bool FetchConversion()
        {
            try
            {
                var json = RequestHandler.GetJson("/tfop/multicaliber/conversions");

                if (string.IsNullOrWhiteSpace(json))
                {
                    Log.LogError("json is whitespace or null!");
                    return false;
                }

                var conversionData = JsonConvert.DeserializeObject<Dictionary<string, WeaponConversionConfig>>(json);

                if (conversionData == null)
                {
                    Log.LogWarning("failed to deserialize json");
                    return false;
                }

                ConversionDatabase = conversionData;

                Log.LogInfo($"Number of configured weapons: {ConversionDatabase.Count}");
            }
            catch (Exception ex)
            {
                Log.LogError(ex);
                return false;
            }

            return true;
        }

        public static CaliberConversionConfig? ResolveConversion(Weapon weapon)
        {
            if (!ConversionDatabase.TryGetValue(weapon.StringTemplateId, out var weaponConfig))
            {
                return null;
            }

            var barrel = weapon.GetItemComponentsInChildren<BarrelComponent>().FirstOrDefault();

            if (barrel == null)
            {
                return null;
            }

            if (!weaponConfig.Conversions.TryGetValue(barrel.Item.StringTemplateId, out var conversions))
            {
                return null;
            }

            HashSet<string> modifications = new HashSet<string>(weapon.Mods.Select(mod => mod.StringTemplateId));

            CaliberConversionConfig? bestConversion = null;
            int bestRequiredParts = -1;
            bool ambiguous = false;

            foreach (var conversion in conversions)
            {
                if (!conversion.RequiredParts.All(modifications.Contains))
                {
                    continue;
                }

                var requiredPartCount = conversion.RequiredParts.Distinct().Count();

                if (requiredPartCount > bestRequiredParts)
                {
                    bestConversion = conversion;
                    bestRequiredParts = requiredPartCount;
                    ambiguous = false;
                }
                else if (requiredPartCount == bestRequiredParts &&
                         conversion.Caliber != bestConversion?.Caliber)
                {
                    ambiguous = true;
                }
            }

            if (ambiguous)
            {
                return null;
            }

            return bestConversion;
        }
    }
}
