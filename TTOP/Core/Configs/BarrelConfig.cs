namespace TTOP.Core.Configs
{
    public class OverwriteBarrel
    {
        public string? Caliber {  get; set; }
        public List<string> CompatibleAmmo { get; set; } = new();
        public List<string>? ConflictingItemsToRemove { get; set; } = new();
    }

    public class CustomBarrelConfig : OverwriteBarrel
    {
        public string? CloneFrom { get; set; }
        public string? Name { get; set; }
        public string? ShortName { get; set; }
        public List<string> Description { get; set; } = new List<string>();
        public double? HandbookPriceRoubles { get; set; }
        public double? FleaPriceRoubles { get; set; }
        public string? HandbookParentId { get; set; }
        public bool InheritCompatibility { get; set; } = true;
    }
}
