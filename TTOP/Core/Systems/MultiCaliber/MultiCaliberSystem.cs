using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Modding.Custom;
using TTOP.Core.Configs;
using TTOP.Core.Configs.Databases;
using TTOP.Core.Tools;

namespace TTOP.Core.Systems.MultiCaliber
{
    [Injectable(InjectionType.Singleton, TypePriority = OnLoadOrder.Preload + 1)]
    public class MultiCaliberSystem(
        ISptLogger<MultiCaliberSystem> logger,
        TemplateTable templateTable,
        JsonLoader jsonLoader,
        ItemValidator itemValidator,
        CustomItemService customItemService,
        Compatibility compatibility)
        : IOnLoad
    {
        public BarrelDatabaseConfig? BarrelConfig { get; private set; }

        public Task OnLoadAsync(CancellationToken cancellationToken)
        {
            logger.Info("-----------------------------------------------------------------------------------------------------------------------");
            logger.Info("MultiCaliber System Start\n");

            List<string> barrelConfigPath = new List<string> { "MultiCaliber", "BarrelConfig.json" };

            var barrelConfig = jsonLoader.ConfigLoader(typeof(BarrelDatabaseConfig), barrelConfigPath);

            if (barrelConfig is BarrelDatabaseConfig barrel)
            {
                BarrelConfig = barrel;

                if (!CreateCustomBarrel(BarrelConfig.CustomBarrels))
                {
                    logger.Error("[ERROR] There was an error when creating new barrels!");
                }

                GenerateAmmoCompatibilityForBarrel();

                foreach (var entry in barrel.OverwriteBarrels)
                {
                    ApplyConflictConfiguration(entry.Key, entry.Value);
                    logger.Success($"[SUCCESS] Barrel ID: {entry.Key}\n Caliber: {entry.Value.Caliber}\nCompatible Ammo count {entry.Value.CompatibleAmmo.Count}");
                }

                foreach (var entry in barrel.CustomBarrels)
                {
                    ApplyConflictConfiguration(entry.Key, entry.Value);
                    logger.Success($"[SUCCESS] Barrel ID: {entry.Key}\n Caliber: {entry.Value.Caliber}\nCompatible Ammo count {entry.Value.CompatibleAmmo.Count}");
                }

                foreach (var entry in barrel.ItemConflicts)
                {
                    ApplyConflictConfigurationItem(entry.Key, entry.Value);
                }
            }

            logger.Info("\nMultiCaliber System End");
            return Task.CompletedTask;
        }
        
        private bool CreateCustomBarrel(Dictionary<string, CustomBarrelConfig>? customBarrels)
        {
            bool allSuccessful = true;
            int barrelsAdded = 0;
            List<string> failedBarrels = new();

            if (customBarrels == null)
            {
                logger.Error("[ERROR] Configs.customBarrels is null");
                return false;
            }

            foreach (var barrel in customBarrels)
            {
                string description = string.Join("\n", barrel.Value.Description);
                var barrelId = new MongoId(barrel.Key);

                if (!itemValidator.TryGetItemOfCategory(barrel.Value.CloneFrom, BaseClasses.BARREL, out var sourceBarrel))
                {
                    allSuccessful = false;
                    failedBarrels.Add(barrel.Key);
                    continue;
                }

                var sourceBarrelId = sourceBarrel.Id;

                var locals = new Dictionary<string, LocaleDetails>();

                var englishLocale = new LocaleDetails
                {
                    Name = barrel.Value.Name,
                    ShortName = barrel.Value.ShortName,
                    Description = description
                };

                locals.Add("en", englishLocale);

                var sourceHandbook = templateTable.Handbook.Items.FirstOrDefault(p => p.Id == sourceBarrelId);

                if (sourceHandbook == null)
                {
                    logger.Error($"[ERROR] Barrel Id: {barrel.Key} SourceHandbook is null!");
                    continue;
                }

                bool ableToFindPrice = templateTable.Prices.TryGetValue(sourceBarrelId, out var sourceFleaPrice);
                var finalHandbookPrice = barrel.Value.HandbookPriceRoubles ?? sourceHandbook.Price;
                var finalFleaPrice = barrel.Value.FleaPriceRoubles ?? sourceFleaPrice;
                var finalHandbookParentId = barrel.Value.HandbookParentId ?? sourceHandbook.ParentId;

                var cloneDetails = new NewItemFromCloneDetails
                {
                    ItemTplToClone = sourceBarrelId,
                    NewId = barrelId,
                    ParentId = sourceBarrel.Parent,
                    NewItemName = $"ttop_barrel_{barrelId}",
                    Locales = locals,
                    AddToHandbook = true,
                    HandbookPriceRoubles = finalHandbookPrice,
                    HandbookParentId = finalHandbookParentId,
                    AddToFleaPriceDb = true,
                    FleaPriceRoubles = finalFleaPrice,
                    AddToWeaponShelf = false
                };

                var creationResult = customItemService.CreateItemFromClone(cloneDetails);

                if (!creationResult.Success)
                {
                    logger.Error($"[ERROR] Clone Details error");
                    allSuccessful = false;
                    failedBarrels.Add(barrel.Key);
                    continue;
                }

                if (barrel.Value.InheritCompatibility)
                {
                    InheritBarrelCompatibility(sourceBarrelId, barrelId);
                }

                barrelsAdded++;
            }

            foreach (var barrel in failedBarrels)
            {
                customBarrels.Remove(barrel);
            }

            return allSuccessful;
        }

        private void GenerateAmmoCompatibilityForBarrel()
        {
            if (BarrelConfig == null)
            {
                return;
            }

            foreach (var barrel in BarrelConfig.OverwriteBarrels)
            {
                GenerateCompatibleAmmo(barrel.Value);
            }

            foreach (var barrel in BarrelConfig.CustomBarrels)
            {
                GenerateCompatibleAmmo(barrel.Value);
            }
        }

        private void GenerateCompatibleAmmo(OverwriteBarrel config)
        {

            config.CompatibleAmmo.Clear();

            foreach (var item in templateTable.Items)
            {
                if (item.Value.Parent != BaseClasses.AMMO)
                {
                    continue;
                }

                if (config.Caliber == item.Value.Properties?.Caliber)
                {
                    config.CompatibleAmmo.Add(item.Key.ToString());
                }
            }
        }
        private void InheritBarrelCompatibility(
           MongoId sourceBarrelId,
            MongoId customBarrelId)
        {
            foreach (var entry in templateTable.Items)
            {
                compatibility.InheritSlotCompatibility(entry.Value.Properties?.Slots, sourceBarrelId, customBarrelId);
            }
        }

        private void ApplyConflictConfiguration(string itemTemplateId, OverwriteBarrel config)
        {
            if (!itemValidator.TryGetItemOfCategory(itemTemplateId, BaseClasses.BARREL, out var item))
            {
                logger.Error($"[ERROR] Unable to find item {itemTemplateId}!");
                return;
            }

            if (item?.Properties == null)
            {
                logger.Error($"[ERROR] Item {itemTemplateId} has no properties!");
                return;
            }

            logger.Info($"Number of conflicting items: {item.Properties.ConflictingItems.Count}");
            compatibility.ItemConflictDecide(config.ConflictingItemsToRemove, item.Properties.ConflictingItems);
            logger.Info($"Number of conflicting items: {item.Properties.ConflictingItems.Count}");
        }

        private void ApplyConflictConfigurationItem(string itemTemplateId, List<string>? conflictingItemsToRemove)
        {
            if (!itemValidator.TryGetItem(itemTemplateId, out var item))
            {
                logger.Error($"[ERROR] Unable to find item {itemTemplateId}!");
                return;
            }

            if (item?.Properties == null)
            {
                logger.Error($"[ERROR] Item {itemTemplateId} has no properties!");
                return;
            }

            compatibility.ItemConflictDecide(conflictingItemsToRemove, item.Properties.ConflictingItems);
        }
    }
}
