using System.Collections.Generic;

namespace TTOP.Client.MultiCaliber
{
    public class BarrelConfig
    {
        public string? Caliber { get; set; }
        public List<string> CompatibleAmmo { get; set; } = new List<string>();
    }
}