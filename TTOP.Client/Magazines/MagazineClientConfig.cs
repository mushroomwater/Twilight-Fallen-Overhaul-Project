using System.Collections.Generic;

namespace TTOP.Client.Magazines
{
    public class MagazineClientConfig
    {
        public Dictionary<string, MagazineSpaceConfig> MagazineSpaceData { get; set; } = new Dictionary<string, MagazineSpaceConfig>();
    }

    public class MagazineSpaceConfig
    {
        public int SpaceBudget { get; set; }
        public Dictionary<string, int> SpaceCosts { get; set; } = new Dictionary<string, int>();
    }
}
