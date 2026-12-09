using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Utils;

using System.Reflection;
using Path = System.IO.Path;

namespace TTOP.Core.Systems.Traders;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public class AddTraderWithAssortJson(
    ModHelper modHelper,
    ImageRouter imageRouter,
    TraderConfig traderConfig,
    RagfairConfig ragfairConfig,
    TimeUtil timeUtil,
    AddCustomTraderHelper addCustomTraderHelper, // This is a custom class we add for this mod, we made it injectable so it can be accessed like other classes here
    ISptLogger<AddTraderWithAssortJson> logger
)
    : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        logger.Info("-----------------------------------------------------------------------------------------------------------------------");
        logger.Info("Trader System Start\n");

        List<string> traderNames = new List<string>();
        traderNames.Add("Wolf");
        traderNames.Add("Iesous");

        LoadNewTrader(traderNames);

        logger.Info("\nTrader System End");
        logger.Info("-----------------------------------------------------------------------------------------------------------------------");
        return Task.CompletedTask;
    }

    private void LoadNewTrader(List<string> traderNames)
    {
        var pathToMod = FindModFolder();

        foreach (var traderName in traderNames)
        {
            // A relative path to the trader icon to show
            var traderImagePath = Path.Combine(pathToMod, $"Data/Traders/{traderName}/{traderName}.jpg");

            if (!File.Exists(traderImagePath))
            {
                logger.Error($"Trader name: {traderName} Could not find path to trader image");
                continue;
            }

            // The base json containing trader settings we will add to the server
            var traderBase = modHelper.GetJsonDataFromFile<TraderBase>(pathToMod, $"Data/Traders/{traderName}/{traderName}_base.json");

            imageRouter.AddRoute(traderBase.Avatar!.Replace(".jpg", ""), traderImagePath);
            addCustomTraderHelper.SetTraderUpdateTime(traderConfig, traderBase, timeUtil.GetHoursAsSeconds(1), timeUtil.GetHoursAsSeconds(2));

            // Add our trader to the config file, this lets it be seen by the flea market
            ragfairConfig.Traders.TryAdd(traderBase.Id, true);

            // Add our trader (with no items yet) to the server database
            // An 'assort' is the term used to describe the offers a trader sells, it has 3 parts to an assort
            // 1: The item
            // 2: The barter scheme, cost of the item (money or barter)
            // 3: The Loyalty level, what rep level is required to buy the item from trader
            addCustomTraderHelper.AddTraderWithEmptyAssortToDb(traderBase);

            // Add localisation text for our trader to the database so it shows to people playing in different languages
            addCustomTraderHelper.AddTraderToLocales(traderBase, $"{traderName}", "");

            // Get the assort data from JSON
            var assort = modHelper.GetJsonDataFromFile<TraderAssort>(pathToMod, $"Data/Traders/{traderName}/{traderName}_assort.json");

            // Save the data we loaded above into the trader we've made
            addCustomTraderHelper.OverwriteTraderAssort(traderBase.Id, assort);
        }
    }

    private string FindModFolder()
    {
        // A path to the mods files we use below
        var pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

        return pathToMod;
    }
}