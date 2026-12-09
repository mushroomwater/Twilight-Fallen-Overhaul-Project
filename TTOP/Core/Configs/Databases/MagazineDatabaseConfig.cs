using TTOP.Core.Configs;

namespace TTOP.Core.Configs.Databases
{
    public class MagazineDatabaseConfig
    {
        public Dictionary<string, MagazineConfig> Magazines {  get; set; } = new Dictionary<string, MagazineConfig>(); 
    }
}
