namespace TFOP.Core.Ballistics.MultiCaliberSystem
{
    public class WeaponConversionConfig
    {
        public Dictionary<string, List<CaliberConversionConfig>> Conversions { get; set; } = new();
    }
}
