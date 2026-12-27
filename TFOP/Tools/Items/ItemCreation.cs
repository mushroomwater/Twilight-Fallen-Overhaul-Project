using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Modding.Custom;
using TFOP.Core;

namespace TFOP.Tools.Items
{
    public class ItemDefinition
    {
        public string? CloneFrom { get; set; }
        public bool isOverride { get; set; }
        public string? Name { get; set; }
        public string? Parent { get; set; }
        public List<string>? Description { get; set; }
        public string? ShortName { get; set; }
        public int? ExamineExperience { get; set; }
        public bool? ExaminedByDefault { get; set; }
        public int? SlotHeight { get; set; }
        public int? StackMaxRandom { get; set; }
        public int? StackMaxSize { get; set; }
        public int? StackMinRandom { get; set; }
        public double? Weight { get; set; }
        public int? Width { get; set; }
        public double? HandbookPriceRoubles { get; set; }
        public double? FleaPriceRoubles { get; set; }
        public string? HandbookParentId { get; set; }
        public double? ArmourDamage { get; set; }
        public double? BallisticCoeficient { get; set; }
        public double? BulletDiameterMilimeters { get; set; }
        public double? BulletMassGram { get; set; }
        public string? Caliber { get; set; }
        public double? Damage { get; set; }
        public double? DurabilityBurnModificator { get; set; }
        public double? ExplosionStrength { get; set; }
        public string? ExplosionType { get; set; }
        public string? FragmentType { get; set; }
        public double? FragmentationChance { get; set; }
        public int? FragmentsCount { get; set; }
        public double? HeatFactor { get; set; }
        public double? HeavyBleedingDelta { get; set; }
        public double? InitialSpeed { get; set; }
        public double? LightBleedingDelta { get; set; }
        public double? MalfFeedChance { get; set; }
        public double? MalfMisfireChance { get; set; }
        public int? MaxFragmentsCount { get; set; }
        public int? MinFragmentsCount { get; set; }
        public double? MisfireChance { get; set; }
        public double? PenetrationChanceObstacle { get; set; }
        public double? PenetrationDamageMod { get; set; }
        public double? PenetrationPower { get; set; }
        public string? PrefabPath { get; set; }
        public int? ProjectileCount { get; set; }
        public double? RicochetChance { get; set; }
        public double? StaminaBurnPerDamage { get; set; }
        public bool? Tracer { get; set; }
        public string? TracerColor { get; set; }
        public string? AmmoType { get; set; }
        public int? buckshotBullets { get; set; }
        public double? casingMass { get; set; }
        public string? casingName { get; set; }
        public string? casingSounds { get; set; }
        public string? BaseClass { get; set; }
        public List<string> CompatibleAmmo { get; set; } = new();
        public List<string>? ConflictingItemsToRemove { get; set; } = new();
        public bool InheritCompatibility { get; set; } = true;
    }

    public class ItemDataBases
    {
        public Dictionary<string, ItemDefinition> AmmoDataBase { get; set; } = new();
        public Dictionary<string, ItemDefinition> BarrelDatabase { get; set; } = new();
    }

    [Injectable]
    public class TFOPItemCreationTools(
        ISptLogger<TFOPItemCreationTools> logger,
        ItemValidator itemValidator,
        TemplateTable templateTable,
        CustomItemService customItemService,
        ModOptions modOptions,
        ItemPropertyTools itemPropertyTools,
        Compatibility compatibility)
    {
        public bool ItemCreation(ItemDefinition item, string itemId)
        {
           
            if (!itemValidator.IsValidItemData(item, itemId))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.CloneFrom))
            {
                logger.Error($"[ERROR] Could not create item, Id:{itemId} itemId clone Id is white space or null!");
                return false;
            }
            
            // Get sourceItemId
            if (!itemValidator.TryGetItemOfCategory(item.CloneFrom, item.BaseClass, out var cloneItem))
            {
                return false;
            }
            
            if (cloneItem.Properties == null)
            {
                logger.Error($"[ERROR] Could not create item, Id:{itemId} clone item properties is null!");
                return false;
            }
            
            var cloneItemId = cloneItem.Id;

            string? description = itemPropertyTools.FormatDescription(item.Description);

            if (!itemValidator.IsValidLocale(item.Name, item.ShortName, description))
            {
                if (modOptions.EnableInfoLogging)
                {
                    logger.Warning($"[WARNING] Locale has null properties item: {itemId}");
                }
            }
            
            var locales = new Dictionary<string, LocaleDetails>();

            var englishLocale = new LocaleDetails
            {
                Name = item.Name,
                ShortName = item.ShortName,
                Description = description
            };

            locales.Add("en", englishLocale);

            var overrideProperties = new TemplateItemProperties();

            if (item.BaseClass == "AMMO")
            {
                itemPropertyTools.ApplyAmmoProperties(item, overrideProperties);
            }

            var sourceHandbook = templateTable.Handbook.Items.FirstOrDefault(p => p.Id == cloneItemId);

            if (sourceHandbook == null)
            {
                logger.Error($"[ERROR] Source handbook id did not match sourceItemId: {cloneItemId}");
                return false;
            }
            
            bool ableToFindPrice = templateTable.Prices.TryGetValue(cloneItemId, out var sourceFleaPrice);

            if (!ableToFindPrice)
            {
                logger.Error($"[ERROR] {itemId} Could not find price!");
                return false;
            }
            
            var finalHandbookPrice = item.HandbookPriceRoubles ?? sourceHandbook.Price;
            var finalFleaPrice = item.FleaPriceRoubles ?? sourceFleaPrice;
            var finalHandbookParentId = item.HandbookParentId ?? sourceHandbook.ParentId;

            if (finalHandbookPrice == null || finalHandbookPrice <= 0 || finalFleaPrice <= 0 || string.IsNullOrWhiteSpace(finalHandbookParentId))
            {
                logger.Error($"[ERROR] Cant create item id:{itemId} check handbook values!");
                return false;
            }
            
            var cloneDetails = new NewItemFromCloneDetails
            {
                ItemTplToClone = cloneItemId,
                NewId = itemId,
                ParentId = cloneItem.Parent,
                NewItemName = $"tfop_{item.BaseClass}_{itemId}",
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
                    return false;
                }

                if (item.InheritCompatibility && item.BaseClass == "BARREL")
                {
                    InheritBarrelCompatibility(cloneItemId, new MongoId(itemId));
                }
            }
            
            catch (InvalidOperationException ex)
            {
                logger.Error($"[ERROR] {itemId}: {ex.Message}");
                return false;
            }

            return true;
        }

        private void InheritBarrelCompatibility(
        MongoId sourceBarrelId,
        MongoId customBarrelId)
        {
            foreach (var entry in templateTable.Items)
            {
                compatibility.InheritSlotCompatibility(
                    entry.Value.Properties?.Slots,
                    sourceBarrelId,
                    customBarrelId);
            }
        }
    }

    [Injectable]
    public class Conflicts
    {
        public Dictionary<string, List<string>> ItemConflicts { get; set; } = new();
    }
}
