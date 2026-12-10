using TTOP.Core.Configs;

namespace TTOP.Core.Configs.Databases
{
    public class BarrelDatabaseConfig
    {
        public Dictionary<string, OverwriteBarrel> OverwriteBarrels { get; set; } = new Dictionary<string, OverwriteBarrel>();

        public Dictionary<string, CustomBarrelConfig> CustomBarrels { get; set; } = new Dictionary<string, CustomBarrelConfig>();
        public Dictionary<string, List<string>> ItemConflicts { get; set; } = new();
    }
}
