using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;

using TTOP;
using TFOP.Core;

namespace TFOP.Tools.InfoTools
{
    [Injectable(TypePriority = OnLoadOrder.Preload + 3)]
    public class ModVersionLoader(
        ModMetadata modMetadata,
        ISptLogger<ModVersionLoader> logger,
        ModOptions modOptions)
        :IOnLoad
    {
        public Task OnLoadAsync(CancellationToken cancellationToken)
        {
            var modVersion = modMetadata.Version;

            if (modOptions.EnableInfoLogging)
            {
                logger.Info($"[INFO] Mod Version: {modVersion}");
            }

            return Task.CompletedTask;
        }
    }
}
