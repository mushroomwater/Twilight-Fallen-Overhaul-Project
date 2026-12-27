using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.DI.Annotations;

namespace TFOP.Tools.Locals
{
    public class CaliberConfig
    {
        public string? Name { get; set; }
        public List<string> Ammo { get; set; } = new List<string>();
        public List<string> Weapons { get; set; } = new List<string>();
        public List<string> Magazines { get; set; } = new List<string>();
    }

    public class CaliberDatabase
    {
        public Dictionary<string, CaliberConfig> Calibers { get; set; } = new();
    }

    [Injectable]
    public class CalibersRegistration(
        ISptLogger<CalibersRegistration> logger,
        LocaleTable localeTable,
        LocaleService localeService)
    {
        public void RegisterCaliberLocale(string caliberId, CaliberConfig config)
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
    }
}
