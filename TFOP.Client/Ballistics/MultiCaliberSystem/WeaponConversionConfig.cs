using System.Collections.Generic;

namespace TFOP.Client.Ballistics.MultiCaliberSystem
{
    public class WeaponConversionConfig
    {
        public Dictionary<string, List<CaliberConversionConfig>> Conversions { get; set; } = new Dictionary<string, List<CaliberConversionConfig>>();
    }
}
