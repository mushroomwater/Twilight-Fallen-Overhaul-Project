namespace TTOP.Core.Configs
{
    public class MagazineConfig
    {
        public string? Name { get; set; }
        public string? ShortName { get; set; }
        public string? Description { get; set; }
        public List<string> Cartridges { get; set; } = new();
        public List<string> CompatibleCalibers { get; set; } = new();
        public int? SpaceBudget { get; set; }
        public Dictionary<string, int> SpaceCosts { get; set; } = new();
    }

    public class CustomMagazineConfig : MagazineConfig
    {
        public int? SlotHeight { get; set; }
        public int? SlotWidth { get; set; }
        public double? MalfunctionChance { get; set; }
        public double? Weight { get; set; }
    }
}
