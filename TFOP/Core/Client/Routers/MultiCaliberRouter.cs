using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Utils;
using System.Text.Json;
using TFOP.Core.Ballistics.MultiCaliberSystem;

namespace TFOP.Core.Client.Routers
{
    [Injectable(InjectionType.Transient, TypePriority = 400001)]
    public class MultiCaliberRouter(
        JsonUtil jsonUtil,
        MultiCaliberSystem multiCaliberSystem) 
        : StaticRouter(jsonUtil, new RouteAction[]
        {
            new RouteAction<EmptyRequestData>(
                "/tfop/multicaliber/conversions",
                (url, info, sessionId, output, cancellationToken) =>
                {
                    var json = JsonSerializer.Serialize(multiCaliberSystem.ConversionDatabase);

                    return ValueTask.FromResult(json);
                })
        })
    {

    }
}
