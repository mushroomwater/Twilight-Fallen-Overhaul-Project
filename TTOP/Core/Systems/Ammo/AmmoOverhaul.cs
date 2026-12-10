using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Services.Modding.Custom;

using TTOP.Core.Configs;
using TTOP.Core.Configs.Databases;
using TTOP.Core.Tools;

namespace TTOP.Core.Systems.Ammo;

[Injectable(TypePriority = OnLoadOrder.Preload)]
public class AmmoOverHaul(
    ISptLogger<AmmoOverHaul> logger,
    TemplateTable templateTable,
    CustomItemService customItemService,
    ItemValidator itemValidator,
    LocaleTable localeTable,
    LocaleService localeService,
    JsonLoader jsonLoader,
    Compatibility compatibility,
    ItemLocalization itemLocalization)
    : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        logger.Info("-----------------------------------------------------------------------------------------------------------------------");
        logger.Info("Ammo System Start\n");

        List<string> editAmmoConfigPath = new List<string> { "AmmoConfig.json" };
        List<string> caliberConfigPath = new List<string> { "Calibers", "CaliberConfig.json" };
        var editAmmoConfig = jsonLoader.ConfigLoader(typeof(AmmoDatabaseConfig), editAmmoConfigPath);
        var customCaliberConfig = jsonLoader.ConfigLoader(typeof(CaliberDatabaseConfig), caliberConfigPath);

        if ((editAmmoConfig) == null || (customCaliberConfig) == null)
        {
            logger.Error("[ERROR] Componenet ammo system failed to load!\neditAmmoConfig or customCaliberConfig returned null!");
            logger.Info("\nAmmo System End");

            return Task.CompletedTask;
        }

        if (customCaliberConfig is CaliberDatabaseConfig customCalibers)
        {
            int customCalibersAdded = 0;

            foreach (var caliber in customCalibers.Calibers)
            {
                RegisterCaliberLocale(caliber.Key, caliber.Value);

                customCalibersAdded++;
            }

            logger.Success($"[SUCCESS] {customCalibersAdded} New calibers added!");
        }

        if (editAmmoConfig is AmmoDatabaseConfig editAmmo)
        {
            bool ammoCustomStatus = CreateCustomAmmo(editAmmo.CustomAmmo);
            bool ammoEditStatus = EditAmmo(editAmmo.Overrides);

            if (!(ammoEditStatus && ammoCustomStatus))
            {
                logger.Error("[ERROR] Componenet ammo system failed to load!");
            }
        }

        logger.Info("\nAmmo System End");

        return Task.CompletedTask;
    }

    private bool EditAmmo(Dictionary<string, AmmoConfig?>? overrides)
    {
        var items = templateTable.Items;
        int itemCount = items.Count;
        bool allSuccessful = true;
        int ammoCount = 0;

        if (overrides == null)
        {
            logger.Error("[ERROR] Configs.Overrides is null");
            return false;
        }

        foreach (var entry in overrides)
        {
            if (entry.Value == null)
            {
                logger.Error($"[ERROR] {entry.Key} Value is null!");
                allSuccessful = false;
                continue;
            }

            if (!itemValidator.TryGetItemOfCategory(entry.Key, BaseClasses.AMMO, out var ammo))
            {
                allSuccessful = false;
                continue;
            }

            if (!ValidateAmmoStats(entry.Value, entry.Key))
            {
                logger.Error($"[ERROR] {entry.Key} Name: {ammo.Name} ammo stats validation failed!");
                allSuccessful = false;
                continue;
            }

            if (ammo.Properties == null)
            {
                logger.Error($"[ERROR] {entry.Key} Name: {ammo.Name} ammo properties  is null!");
                continue;
            }

            if (entry.Value.Description == null)
            {
                continue;
            }

            string description = string.Join("\n", entry.Value.Description);
            ammo.Properties.Description = description;

            itemLocalization.UpdateItemLocale(entry.Key, entry.Value.Name, entry.Value.ShortName, description);

            if (entry.Value.Damage.HasValue)
            {
                ammo.Properties.Damage = entry.Value.Damage.Value;
            }

            if (entry.Value.PenetrationPower.HasValue)
            {
                ammo.Properties.PenetrationPower = entry.Value.PenetrationPower.Value;
            }

            if (entry.Value.Velocity.HasValue)
            {
                ammo.Properties.InitialSpeed = entry.Value.Velocity.Value;
            }

            if (entry.Value.BulletMassGram.HasValue)
            {
                ammo.Properties.BulletMassGram = entry.Value.BulletMassGram.Value;
            }

            if (entry.Value.BC.HasValue)
            {
                ammo.Properties.BallisticCoeficient = entry.Value.BC.Value;
            }

            if (entry.Value.BulletDiameter.HasValue)
            {
                ammo.Properties.BulletDiameterMilimeters = entry.Value.BulletDiameter.Value;
            }

            ammoCount += 1;
            logger.Info($"vel: {ammo.Properties.Velocity}");
        }

        logger.Success($"[SUCCESS] {ammoCount} Ammo stats edited!");

        return allSuccessful;
    }

    private bool CreateCustomAmmo(Dictionary<string, CustomAmmoConfig?>? customAmmo)
    {
        bool allSuccessful = true;
        int roundsAdded = 0;

        if (customAmmo == null)
        {
            logger.Error("[ERROR] Configs.customAmmo is null");
            return false;
        }

        foreach (var entry in customAmmo)
        {
            if (entry.Value == null)
            {
                allSuccessful = false;
                continue;
            }

            if (entry.Value.Description == null)
            {
                allSuccessful = false;
                continue;
            }

            string description = string.Join("\n", entry.Value.Description);

            if (!itemValidator.IsValidItemId(entry.Key))
            {
                allSuccessful = false;
                continue;
            }

            var ammoId = new MongoId(entry.Key);

            if (!itemValidator.TryGetItemOfCategory(entry.Value.CloneFrom, BaseClasses.AMMO, out var sourceAmmo))
            {
                allSuccessful = false;
                continue;
            }

            var sourceAmmoId = sourceAmmo.Id;

            if (!itemValidator.IsValidLocale(entry.Value.Name, entry.Value.ShortName, description))
            {
                allSuccessful = false;
                continue;
            }

            if (!ValidateAmmoStats(entry.Value, entry.Key))
            {
                logger.Error($"[ERROR] {entry.Key} Name: {entry.Value.Name} ammo stats validation failed!");
                allSuccessful = false;
                continue;
            }

            var locales = new Dictionary<string, LocaleDetails>();

            var englishLocale = new LocaleDetails
            {
                Name = entry.Value.Name,
                ShortName = entry.Value.ShortName,
                Description = description,
            };
            locales.Add("en", englishLocale);

            var overrideProperties = new TemplateItemProperties
            {
                Damage = entry.Value.Damage,
                PenetrationPower = entry.Value.PenetrationPower,
                Caliber = entry.Value.Caliber,
                Velocity = entry.Value.Velocity,
                BulletMassGram = entry.Value.BulletMassGram,
                BallisticCoeficient = entry.Value.BC,
                BulletDiameterMilimeters = entry.Value.BulletDiameter
            };

            var sourceHandbook = templateTable.Handbook.Items.FirstOrDefault(p => p.Id == sourceAmmoId);

            if (sourceHandbook == null)
            {
                logger.Error($"[ERROR] Source handbook id did not match sourceAmmoId: {sourceAmmoId}");
                allSuccessful = false;
                continue;
            }

            bool ableToFindPrice = templateTable.Prices.TryGetValue(sourceAmmoId, out var sourceFleaPrice);

            if (!ableToFindPrice)
            {
                logger.Error($"[ERROR] {entry.Key} Could not find price!");
                allSuccessful = false;
                continue;
            }

            var finalHandbookPrice = entry.Value.HandbookPriceRoubles ?? sourceHandbook.Price;
            var finalFleaPrice = entry.Value.FleaPriceRoubles ?? sourceFleaPrice;
            var finalHandbookParentId = entry.Value.HandbookParentId ?? sourceHandbook.ParentId;

            if (!itemValidator.IsValidPricing(finalHandbookPrice, finalFleaPrice, finalHandbookParentId))
            {
                allSuccessful = false;
                continue;
            }
            
            var cloneDetails = new NewItemFromCloneDetails
            {
                ItemTplToClone = sourceAmmoId,
                NewId = ammoId,
                ParentId = sourceAmmo.Parent,
                NewItemName = $"ttop_ammo_{ammoId}",
                Locales = locales,
                OverrideProperties = overrideProperties,
                AddToHandbook = true,
                HandbookPriceRoubles = finalHandbookPrice,
                HandbookParentId = finalHandbookParentId,
                AddToFleaPriceDb = true,
                FleaPriceRoubles = finalFleaPrice,
                AddToWeaponShelf = false
            };

            try
            {
                var creationResult = customItemService.CreateItemFromClone(cloneDetails);

                if (!creationResult.Success)
                {
                    foreach (var error in creationResult.Errors)
                    {
                        logger.Error($"[ERROR] Clone Details error: {error}");
                    }
                    allSuccessful = false;
                    continue;
                }

                if (entry.Value.InheritCompatibility)
                {
                    InheritAmmoCompatibility(sourceAmmoId, ammoId);
                }
            }

            catch (InvalidOperationException ex)
            {
                logger.Error($"[ERROR] {ammoId}: {ex.Message}");
                return false;
            }
            roundsAdded += 1;
        }

        logger.Success($"[SUCCESS] {roundsAdded} New Rounds Added!");

        return allSuccessful;
    }

    private void RegisterCaliberLocale(string caliberId, CaliberConfig config)
    {
        if (string.IsNullOrWhiteSpace(config.Name))
        {
            return;
        }

        if (!localeTable.Global.TryGetValue("en", out var locale))
        {
            return;
        }

        locale.AddTransformer(localeData =>
        {
            if (localeData != null)
            {
                localeData[caliberId] = config.Name;
            }

            return localeData;
        });

        var dictionary = localeService.GetLocaleDb("en");

        if (!dictionary.TryGetValue(caliberId, out var value))
        {
            logger.Error($"[ERROR] Localization value: FAILED");
        }
    }

    private void InheritAmmoCompatibility(
        MongoId sourceAmmoId,
        MongoId customAmmoId)
    {
        foreach (var entry in templateTable.Items)
        {
            compatibility.InheritSlotCompatibility(entry.Value.Properties?.Cartridges, sourceAmmoId, customAmmoId);
            compatibility.InheritSlotCompatibility(entry.Value.Properties?.Chambers, sourceAmmoId, customAmmoId);
        }
    }

    private bool ValidateAmmoStats(AmmoConfig config, string itemId)
    {
        bool allSuccessful = true;

        if (config.Damage < 0)
        {
            logger.Error($"[ERROR] {itemId} Damage is less than 0!");
            allSuccessful = false;
        }

        if (config.PenetrationPower < 0)
        {
            logger.Error($"[ERROR] {itemId} PenetrationPower is less than 0!");
            allSuccessful = false;
        }

        return allSuccessful;
    }
}