namespace TTOP.Core.Configs
{
    public class AmmoConfig
    {
        public string? Name { get; set; }
        public string? ShortName { get; set; }
        public List<string> Description { get; set; } = new List<string>();
        public int? Damage {  get; set; }
        public int? PenetrationPower { get; set; }
        public double? Velocity { get; set; }
        public double? BulletMassGram { get; set; }
        public double? BC {  get; set; }
        public double? BulletDiameter { get; set; }
    }

    public class CustomAmmoConfig : AmmoConfig
    {
        public string? CloneFrom { get; set; }
        public double? HandbookPriceRoubles { get; set; }
        public double? FleaPriceRoubles { get; set; }
        public string? HandbookParentId { get; set; }
        public string? Caliber {  get; set; }
        public bool InheritCompatibility { get; set; } = true;
    }

    public class AmmoDatabaseConfig
    {
        public Dictionary<string, AmmoConfig?> Overrides { get; set; } = new();
        public Dictionary<string, CustomAmmoConfig?> CustomAmmo {  get; set; } = new();
    }
}
