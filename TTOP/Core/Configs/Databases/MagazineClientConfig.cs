namespace TTOP.Core.Configs.Databases
{
    public class MagazineClientConfig
    {
        public Dictionary<string, MagazineSpaceConfig> MagazineSpaceData { get; set; } = new();
    }

    public class MagazineSpaceConfig
    {
        public int SpaceBudget { get; set; }
        public Dictionary<string, int> SpaceCosts { get; set; } = new();
    }
}
