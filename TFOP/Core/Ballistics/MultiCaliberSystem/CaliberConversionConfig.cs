namespace TFOP.Core.Ballistics.MultiCaliberSystem
{
    public class CaliberConversionConfig
    {
        public string? Caliber { get; set; }
        public List<string> RequiredParts { get; set; } = new();
        public List<string> CompatibleAmmo { get; set; } = new();
    }
}
