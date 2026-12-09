using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace TTOP.Core.Tools
{
    [Injectable]
    public class ItemLocalization(LocaleTable localeTable)
    {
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
