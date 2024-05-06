using System.Xml.Linq;

namespace Objects
{
    public class SettingsDto
    {
        public int Companyid { get; set; }
        public int objectid { get; set; }
        public int field { get; set; }
        public string? type { get; set; }
        public string? name { get; set; }
        public string? set { get; set; }
        public Period? period { get; set; }
        public bool Flat { get; set; }
        public int Redis { get; set; }
        public User? user { get; set; }
    }
}
