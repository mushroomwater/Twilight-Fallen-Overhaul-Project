using System.Collections.Generic;

namespace TFOP.Client.Ballistics.MultiCaliberSystem
{
    public class CaliberConversionConfig
    {
        public string? Caliber {  get; set; }
        public List<string> RequiredParts { get; set; } = new List<string>();
        public List<string> CompatibleAmmo {  get; set; } = new List<string>();
    }
}
