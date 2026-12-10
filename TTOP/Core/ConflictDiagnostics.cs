using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace TTOP.Core.Tools
{
    [Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
    public class ConflictDiagnostics(
        ISptLogger<ConflictDiagnostics> logger,
        TemplateTable templateTable)
        : IOnLoad
    {
        public Task OnLoadAsync(CancellationToken cancellationToken)
        {
            logger.Info("===== CONFLICT DIAGNOSTICS START =====");

            MongoId itemId = new MongoId("67405e3b83ac5c69ae025406");

            if (templateTable.Items.TryGetValue(itemId, out var item))
            {
                logger.Info($"Item: {item.Name}");
                logger.Info($"Conflict count: {item.Properties?.ConflictingItems?.Count}");
            }
            else
            {
                logger.Error($"Unable to find item: {itemId}");
            }

            logger.Info("===== CONFLICT DIAGNOSTICS END =====");

            return Task.CompletedTask;
        }
    }
}