using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using TFOP.Tools.FileLoaders;
using TFOP.Tools.Items;
using TFOP.Tools.Locals;
using TFOP.Core.Ballistics.MultiCaliberSystem;

namespace TFOP.Core
{
    [Injectable(TypePriority = OnLoadOrder.Preload + 4)]
    public class CoreSystems(
        ISptLogger<CoreSystems> logger,
        TFOPItemCreationTools itemCreationTools,
        TFOPItemOverrideTools itemOverrideTools,
        JsonLoader jsonLoader,
        CalibersRegistration calibersRegistration,
        MultiCaliberSystem multiCaliberSystem)
        :IOnLoad
    {
        private List<string> CaliberJsonPath = new List<string> { "Data", "Ammo", "Calibers.json" };
        private List<string> AmmoJsonPath = new List<string> { "Data", "Items", "Ammo.json" };
        private List<string> BarrelJsonPath = new List<string> { "Data", "Items", "WeaponParts", "Barrels.json" };
        public Task OnLoadAsync(CancellationToken cancellationToken)
        {
            var caliberConfig = jsonLoader.LoadJason<CaliberDatabase>(CaliberJsonPath);
            var ammoConfig = jsonLoader.LoadJason<ItemDataBases>(AmmoJsonPath);
            var barrelConfig = jsonLoader.LoadJason<ItemDataBases>(BarrelJsonPath);

            if (caliberConfig == null)
            {
                logger.Error("[ERROR] Caliber config json is null!");
                return Task.CompletedTask;
            }

            if (ammoConfig == null)
            {
                logger.Error("[ERROR] Ammo config json is null!");
                return Task.CompletedTask;
            }

            if (barrelConfig == null)
            {
                logger.Error("[ERROR] Barrel config json is null!");
                return Task.CompletedTask;
            }

            foreach (var caliber in caliberConfig.Calibers)
            {
                calibersRegistration.RegisterCaliberLocale(caliber.Key, caliber.Value);
            }

            int ammoOverrides = 0;
            int ammoAdded = 0;

            foreach (var ammo in ammoConfig.AmmoDataBase)
            {
                if (ammo.Value == null)
                {
                    logger.Error($"[ERROR] Ammo entry has no value! Id{ammo.Key}");
                    continue;
                }

                if (ammo.Value.isOverride)
                {
                    if (!itemOverrideTools.EditItem(ammo.Value, ammo.Key))
                    {
                        continue;
                    }

                    ammoOverrides++;
                }
                else
                {
                    if (!itemCreationTools.ItemCreation(ammo.Value, ammo.Key))
                    {
                        logger.Error($"[ERROR] Could not create item id: {ammo.Key}");
                        continue;
                    }

                    ammoAdded++;
                }
            }

            logger.Info($"{ammoOverrides} Rounds edited");
            logger.Info($"{ammoAdded} Rounds added");

            int barrelOverrides = 0;
            int barrelsAdded = 0;

            foreach (var barrel in barrelConfig.BarrelDatabase)
            {
                if (barrel.Value == null)
                {
                    logger.Error($"[ERROR] Barrel entry has no value! Id{barrel.Key}");
                    continue;
                }

                if (barrel.Value.isOverride)
                {
                    if (!itemOverrideTools.EditItem(barrel.Value, barrel.Key))
                    {
                        continue;
                    }

                    barrelOverrides++;
                }
                else
                {
                    if (!itemCreationTools.ItemCreation(barrel.Value, barrel.Key))
                    {
                        logger.Error($"[ERROR] Could not create item id: {barrel.Key}");
                        continue;
                    }

                    barrelsAdded++;
                }
            }

            logger.Info($"{barrelOverrides} Barrels edited");
            logger.Info($"{barrelsAdded} Barrels added");

            if (!multiCaliberSystem.LoadConversions())
            {
                logger.Warning("Multicaliber system failed to load");
            }

            return Task.CompletedTask;
        }
    }
}
