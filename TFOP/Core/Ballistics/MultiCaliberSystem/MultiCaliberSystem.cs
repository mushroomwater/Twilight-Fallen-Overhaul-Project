using SPTarkov.Common.Models.Logging;
using TFOP.Tools.FileLoaders;
using TFOP.Tools.Items;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Enums;

namespace TFOP.Core.Ballistics.MultiCaliberSystem
{
    [Injectable(InjectionType.Singleton)]
    public class MultiCaliberSystem(
        JsonLoader jsonLoader,
        ISptLogger<MultiCaliberSystem> logger,
        ItemValidator itemValidator,
        TemplateTable templateTable)
    {
        public Dictionary<string, WeaponConversionConfig> ConversionDatabase { get; private set; } = new();
        private readonly List<string> MultiCaliberJsonPath = new List<string> { "Data", "MultiCaliber", "MultiCaliberConfig.json" };

        public bool LoadConversions()
        {
            Dictionary<string, WeaponConversionConfig> validatedDatabase = new();
            var config = jsonLoader.LoadJason<Dictionary<string, WeaponConversionConfig>>(MultiCaliberJsonPath);

            if (config == null)
            {
                return false;
            }

            var ammoLookup = BuildAmmoLookup();

            foreach (var weaponTempId in config)
            {
                if (!itemValidator.TryGetItem(weaponTempId.Key, out _))
                {
                    logger.Warning($"[WARNING] Weapon Id{weaponTempId.Key} Weapon does not exist");
                    continue;
                }

                if (weaponTempId.Value == null)
                {
                    logger.Warning($"[WARNING] Weapon Id: {weaponTempId.Key} is null");
                    continue;
                }

                if (weaponTempId.Value.Conversions == null)
                {
                    logger.Warning($"[WARNING] Conversions for Weapon Id: {weaponTempId.Key} is null");
                    continue;
                }

                var validEntry = new WeaponConversionConfig();

                foreach (var barrel in weaponTempId.Value.Conversions)
                {
                    if (barrel.Value == null)
                    {
                        logger.Warning($"[WARNING] Weapon Id: {weaponTempId.Key} barrel Id: {barrel.Key} is null");
                        continue;
                    }

                    var validConversions = new List<CaliberConversionConfig>();

                    foreach (var conversion in barrel.Value)
                    {
                        if (!ValidateConversion(barrel.Key, conversion))
                        {
                            continue;
                        }

                        if (!ammoLookup.TryGetValue(conversion.Caliber!, out var ammoIds))
                        {
                            logger.Warning($"[WARNING] Weapon Id: {weaponTempId.Key} conversion caliber: {conversion.Caliber} does not exist");
                            continue;
                        }

                        conversion.CompatibleAmmo = ammoIds.ToList();

                        validConversions.Add(conversion);

                        logger.Info($"[INFO] Weapon Id {weaponTempId.Key}, Barrel Id: {barrel.Key}, Caliber: {conversion.Caliber}, Compatible Ammo count: {conversion.CompatibleAmmo.Count}");
                    }

                    if (validConversions.Count > 0)
                    {
                        validEntry.Conversions.Add(barrel.Key, validConversions);
                    }
                }

                if (validEntry.Conversions.Count > 0)
                {
                    validatedDatabase.Add(weaponTempId.Key, validEntry);
                }
            }

            ConversionDatabase = validatedDatabase;

            logger.Info($"[INFO] ConversionDatabase count: {ConversionDatabase.Count}");

            return true;
        }

        private bool ValidateConversion(string barrelId, CaliberConversionConfig? conversion)
        {
            if (conversion == null)
            {
                logger.Warning($"[WARNING] BarrelId: {barrelId} Conversion argument is null");
                return false;
            }

            if (!itemValidator.TryGetItem(barrelId, out _))
            {
                logger.Warning($"[WARNING] BarrelId: {barrelId} Does not exist");
                return false;
            }

            if (string.IsNullOrWhiteSpace(conversion.Caliber))
            {
                logger.Warning($"[WARNING] BarrelId: {barrelId} Caliber is null or white space");
                return false;
            }

            if (conversion.RequiredParts != null)
            {
                foreach (var part in conversion.RequiredParts)
                {
                    if (!itemValidator.TryGetItem(part, out _))
                    {
                        logger.Warning($"[WARNING] BarrelId: {barrelId} PartId: {part} Part does not exist");
                        return false;
                    }
                }
            }
            else
            {
                return false;
            }

            logger.Info($"[INFO] BarrelId: {barrelId} Validated");

            if (conversion.RequiredParts.Count > 0)
            {
                logger.Info($"\nRequiredParts: {conversion.RequiredParts.Count}");
            }

            return true;
        }

        private Dictionary<string, List<string>> BuildAmmoLookup()
        {
            Dictionary<string, List<string>> ammoLookup = new();

            foreach (var item in templateTable.Items)
            {
                if (item.Value.Parent != BaseClasses.AMMO)
                {
                    continue;
                }

                var caliber = item.Value.Properties?.Caliber;

                if (string.IsNullOrWhiteSpace(caliber))
                {
                    continue;
                }

                if (!ammoLookup.TryGetValue(caliber, out var ammoIds))
                {
                    ammoIds = new List<string>();

                    ammoLookup.Add(caliber, ammoIds);
                }

                ammoIds.Add(item.Key.ToString());
            }

            return ammoLookup;
        }
    }
}