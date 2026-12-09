namespace TTOP.Core.Configs
{
    public class CaliberConfig
    {
        public string? Name { get; set; }
        public List<string> Ammo {  get; set; } = new List<string>();
        public List<string> Weapons { get; set; } = new List<string>();
        public List<string> Magazines { get; set; } = new List<string>();
    }
}
