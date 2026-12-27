using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace TFOP.Tools.Items
{
    [Injectable]
    public class TFOPItemOverrideTools(
        ISptLogger<TFOPItemOverrideTools> logger,
        ItemValidator itemValidator,
        LocaleTable localeTable,
        ItemPropertyTools itemPropertyTools)
    {
        public bool EditItem(ItemDefinition item, string itemId)
        {

            if (!itemValidator.IsValidItemData(item, itemId))
            {
                return false;
            }

            if (!itemValidator.TryGetItemOfCategory(itemId, item.BaseClass!, out var OgItem))
            {
                return false;
            }

            if (OgItem.Properties == null)
            {
                logger.Error($"[ERROR] Could not edit item, Id:{itemId} clone item properties is null!");
                return false;
            }

            string? description = itemPropertyTools.FormatDescription(item.Description);

            UpdateItemLocale(itemId, item.Name, item.ShortName, description);

            if (item.BaseClass == "AMMO")
            {
                itemPropertyTools.ApplyAmmoProperties(item, OgItem.Properties);
            }

            return true;
        }

        public void UpdateItemLocale(
            string itemId,
            string? name,
            string? shortName,
            string? description)
        {
            if (!localeTable.Global.TryGetValue("en", out var locale))
            {
                return;
            }

            locale.AddTransformer(localeData =>
            {
                if (localeData == null)
                {
                    return localeData;
                }

                if (name != null)
                {
                    localeData[$"{itemId} Name"] = name;
                }

                if (shortName != null)
                {
                    localeData[$"{itemId} ShortName"] = shortName;
                }

                if (description != null)
                {
                    localeData[$"{itemId} Description"] = description;
                }

                return localeData;
            });
        }
    }
}
