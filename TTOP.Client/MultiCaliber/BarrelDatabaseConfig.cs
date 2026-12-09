using System.Collections.Generic;

namespace TTOP.Client.MultiCaliber
{
    public class BarrelDatabaseConfig
    {
        public Dictionary<string, BarrelConfig> Barrels { get; set; } = new Dictionary<string, BarrelConfig>();
    }
}