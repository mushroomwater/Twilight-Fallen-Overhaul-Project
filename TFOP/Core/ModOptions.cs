using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using TFOP.Tools.FileLoaders;

namespace TFOP.Core
{
    [Injectable(InjectionType.Singleton)]
    public class ModOptions
    {
        public bool EnableInfoLogging { get; set; }
    }

    [Injectable(TypePriority = OnLoadOrder.Preload + 2)]
    public class ModOptionsHandler(
        ISptLogger<ModOptionsHandler> logger,
        JsonLoader jsonLoader,
        ModOptions modOptions)
        :IOnLoad
    {
        private List<string> JsonPath = new List<string> { "ModOptions.json" };

        public Task OnLoadAsync(CancellationToken cancellationToken)
        {
            var modOptionsConfig = jsonLoader.LoadJason<ModOptions>(JsonPath);

            if (modOptionsConfig == null)
            {
                return Task.CompletedTask;
            }

            BooleanOptions(modOptionsConfig);

            return Task.CompletedTask;
        }

        public void BooleanOptions(ModOptions options)
        {
            if (options.EnableInfoLogging)
            {
                logger.Info("[INFO] Mod options read");
            }

            modOptions.EnableInfoLogging = options.EnableInfoLogging;
        }
    }
}
