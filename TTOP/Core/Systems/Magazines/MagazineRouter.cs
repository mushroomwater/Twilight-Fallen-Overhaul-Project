using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Utils;
using System.Text.Json;

namespace TTOP.Core.Systems.Magazines
{
    [Injectable(InjectionType.Transient, TypePriority = 400001)]
    public class MagazineRouter(
        JsonUtil jsonUtil,
        ISptLogger<MagazineRouter> logger,
        MagazineSystem magazineSystem)
        : StaticRouter(jsonUtil, new RouteAction[]
        {
            new RouteAction<EmptyRequestData>(
                "/ttop/magazines/capacity",
                (url, info, sessionId, output, cancellationToken) =>
                {
                    var config = magazineSystem.MagClientConfig;
                    var json = JsonSerializer.Serialize(config);

                    logger.Info(json);

                    return ValueTask.FromResult(json);
                })
        })
    {

    }
}
