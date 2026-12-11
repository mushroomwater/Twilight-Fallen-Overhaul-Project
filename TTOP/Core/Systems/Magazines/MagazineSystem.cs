using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Common;

using TTOP.Core.Configs;
using TTOP.Core.Configs.Databases;
using TTOP.Core.Tools;

namespace TTOP.Core.Systems.Magazines
{
    [Injectable(InjectionType.Singleton, TypePriority = OnLoadOrder.Preload + 1)]
    public class MagazineSystem(
        ISptLogger<MagazineSystem> logger,
        TemplateTable templateTable,
        ItemValidator itemValidator,
        JsonLoader jsonLoader)
        : IOnLoad
    {
        public MagazineDatabaseConfig? MagazineConfig { get; private set; }
        public MagazineClientConfig MagClientConfig { get; private set; } = new();

        public Task OnLoadAsync(CancellationToken cancellationToken)
        {
            logger.Info("-----------------------------------------------------------------------------------------------------------------------");
            logger.Info("Magazine System Start\n");

            List<string> magazineConfigPath = new List<string> { "Magazines", "MagazineConfig.json" };

            var magazineConfig = jsonLoader.ConfigLoader(typeof(MagazineDatabaseConfig), magazineConfigPath);

            if (magazineConfig is MagazineDatabaseConfig magazines)
            {
                MagazineConfig = magazines;
                GenerateAmmoCompatibility();
                EditMagazine(magazines.Magazines);
                BuildClientConfig(magazines);

                logger.Info($"[INFO] {MagClientConfig.MagazineSpaceData.Count} enties added to MagClientConfig.MagazineSpaceData");

                logger.Success($"Magazines edited: {magazines.Magazines.Count}\n");

                foreach (var entry in magazines.Magazines)
                {
                    logger.Success($"Magazine id: {entry.Key}");
                    logger.Info($"\tMagazine Name: {entry.Value.Name}");
                    logger.Info($"\tNumber of Compatible Calibers: {entry.Value.CompatibleCalibers.Count}");
                    logger.Info($"\tNumber of Compatible Rounds: {entry.Value.Cartridges.Count}\n");

                }
            }

            logger.Info("\nMagazine System End");

            return Task.CompletedTask;
        }

        private void EditMagazine(Dictionary<string, MagazineConfig> overrides)
        {
            var items = templateTable.Items;

            foreach (var entry in overrides)
            {
                if (!itemValidator.TryGetItemOfCategory(entry.Key, BaseClasses.MAGAZINE, out var magazine))
                {
                    continue;
                }

                if ((magazine.Properties == null) || magazine.Properties.Cartridges == null)
                {
                    logger.Error($"[ERROR] Entry: {entry.Key} Magazine Properties is null!");
                    continue;
                }

                foreach (var slot in magazine.Properties.Cartridges)
                {
                    if ((slot.Properties == null) || slot.Properties.Filters == null)
                    {
                        logger.Error($"[ERROR] Entry: {entry.Key} Slot Properties is null!");
                        continue;
                    }

                    foreach (var filter in slot.Properties.Filters)
                    {
                        filter.Filter = entry.Value.Cartridges.Select(id => new MongoId(id)).ToHashSet();
                    }
                }
            }

            return;
        }

        private void GenerateAmmoCompatibility()
        {
            if (MagazineConfig == null)
            {
                return;
            }

            foreach (var magazine in MagazineConfig.Magazines)
            {
                magazine.Value.Cartridges.Clear();

                foreach (var item in templateTable.Items)
                {
                    if ((item.Value == null) || (item.Value.Properties == null) || item.Value.Properties.Caliber == null || item.Value.Parent != BaseClasses.AMMO)
                    {
                        continue;
                    }

                    if (magazine.Value.CompatibleCalibers.Contains(item.Value.Properties.Caliber))
                    {
                        magazine.Value.Cartridges.Add(item.Key.ToString());
                    }
                }
            }
        }

        private bool ValidateSpaceConfiguration(MagazineConfig config)
        {
            if (config.SpaceBudget == null)
            {
                return true;
            }

            if (config.SpaceBudget <= 0)
            {
                logger.Error("[ERROR] Space budget must be greater than zero!");
                return false;
            }

            if ((config.SpaceCosts == null) || config.SpaceCosts.Count == 0)
            {
                logger.Error("[ERROR] Space costs cannot be null or empty!");
                return false;
            }

            bool allPass = true;

            foreach (var entry in config.SpaceCosts)
            {
                if (entry.Value < 1)
                {
                    logger.Error($"[ERROR] Space costs entry {entry.Key} less than 1!");
                    allPass = false;
                }
            }

            return allPass;
        }

        private void BuildClientConfig(MagazineDatabaseConfig? config)
        {
            if (config  == null)
            {
                logger.Error("[ERROR] Magazine Config returned null!");
                return;
            }

            MagClientConfig.MagazineSpaceData.Clear();

            foreach (var entry in config.Magazines)
            {
                if (!entry.Value.SpaceBudget.HasValue)
                {
                    continue;
                }

                if (!ValidateSpaceConfiguration(entry.Value))
                {
                    logger.Error($"[ERROR] Magzine id: {entry.Key} Failed ValidateSpaceConfiguration check!");
                    continue;
                }

                var magSpaceConfig = new MagazineSpaceConfig
                {
                    SpaceBudget = entry.Value.SpaceBudget.Value,
                    SpaceCosts = entry.Value.SpaceCosts
                };

                MagClientConfig.MagazineSpaceData.Add(entry.Key, magSpaceConfig);
            }
        }
    }
}
