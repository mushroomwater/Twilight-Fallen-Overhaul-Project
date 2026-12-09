using SPT.Common.Http;
using SPT.Common.Utils;
using EFT;
using EFT.InventoryLogic;
using BepInEx;

using System.Linq;
using System;

namespace TTOP.Client.MultiCaliber
{
    public class MultiCaliberSystem
    {
        public BarrelDatabaseConfig? BarrelConfig { get; private set; }

        public bool FetchBarrelConfig()
        {
            var json = RequestHandler.GetJson("/ttop/multicaliber/barrels");

            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }
         
            BarrelConfig = Json.Deserialize<BarrelDatabaseConfig>(json);

            return BarrelConfig != null;
        }

        public string ResolveCaliber(Weapon weapon, string originalCaliber)
        {
            if (BarrelConfig  == null)
            {
                return originalCaliber;
            }

            var barrel = weapon.GetItemComponentsInChildren<BarrelComponent>().FirstOrDefault();

            if (barrel == null)
            {
                return " ";
            }

            string barrelTemplateId = barrel.Item.StringTemplateId;

            if (!BarrelConfig.Barrels.TryGetValue(barrelTemplateId, out var value))
            {
                return originalCaliber;
            }

            if (string.IsNullOrWhiteSpace(value.Caliber))
             {
                 return originalCaliber;
             }

            return value.Caliber.Replace("Caliber", string.Empty);
        }

        private MongoID[] ConvertAmmoIds(BarrelConfig config)
        {
            MongoID[] ammoIds = config.CompatibleAmmo
                .Select(id => new MongoID(id))
                .ToArray();

            return ammoIds;
        }

        private ItemFilter CreateAmmoFilter(BarrelConfig config)
        {
            var convertedIds = ConvertAmmoIds(config);

            var filter = new ItemFilter()
            {
                Filter = convertedIds,
                ExcludedFilter = Array.Empty<MongoID>()
            };

            return filter;
        }

        public ItemFilter[] ResolveChamberFilters(Slot slot, ItemFilter[] originalFilters)
        {
            if (!(slot.ParentItem is Weapon weapon))
            {
                return originalFilters;
            }

            if (weapon.Chambers == null || !weapon.Chambers.Contains(slot))
            {
                return originalFilters;
            }

            if (BarrelConfig == null)
            {
                return originalFilters;
            }

            var installedBarrel = weapon.
                GetItemComponentsInChildren<BarrelComponent>()
                .FirstOrDefault();

            if (installedBarrel == null)
            {
                return originalFilters;
            }

            string installedBarrelTemplateId = installedBarrel.Item.StringTemplateId;

            if (!BarrelConfig.Barrels.TryGetValue(installedBarrelTemplateId, out var value) || value == null)
            {
                return originalFilters;
            }

            var compatibleAmmo = CreateAmmoFilter(value);

            ItemFilter[] filters = new ItemFilter[] { compatibleAmmo };

            return filters;
        }
    }
}
