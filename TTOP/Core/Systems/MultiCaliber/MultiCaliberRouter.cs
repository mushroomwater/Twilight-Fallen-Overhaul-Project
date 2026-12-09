using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Utils;

using System.Text.Json;
using TTOP.Core.Configs.Databases;

namespace TTOP.Core.Systems.MultiCaliber
{
    [Injectable(InjectionType.Transient, TypePriority = 400001)]
    public class MultiCaliberRouter(
        JsonUtil jsonUtil,
        ISptLogger<MultiCaliberRouter> logger,
        MultiCaliberSystem multiCaliberSystem)
        : StaticRouter(jsonUtil, new RouteAction[]
        {
            new RouteAction<EmptyRequestData>(
                "/ttop/multicaliber/barrels",
                (url, info, sessionId, output, cancellationToken) =>
                {
                    var config = multiCaliberSystem.BarrelConfig;

                    if (config == null)
                    {
                        logger.Error("Barrel configuration is null!");
                        return ValueTask.FromResult("Configuration unavailable");
                    }

                    var clientConfig = new BarrelClientConfig();

                    foreach (var barrel in config.OverwriteBarrels)
                    {
                         if (!clientConfig.Barrels.TryAdd(barrel.Key, barrel.Value))
                        {
                            logger.Error($"Duplicate barrel ID: {barrel.Key}");
                        }
                    }

                    foreach (var barrel in config.CustomBarrels)
                    {
                        if (!clientConfig.Barrels.TryAdd(barrel.Key, barrel.Value))
                        {
                            logger.Error($"Duplicate barrel ID: {barrel.Key}");
                        }
                    }

                    var json = JsonSerializer.Serialize(clientConfig);

                    logger.Success(json);

                    return ValueTask.FromResult(json);
                })
        })
    {
    }
}
