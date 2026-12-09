using TTOP.Core.Configs;

namespace TTOP.Core.Configs.Databases
{
    public class BarrelClientConfig
    {
        public Dictionary<string, OverwriteBarrel> Barrels { get; set; } = new();
    }
}
