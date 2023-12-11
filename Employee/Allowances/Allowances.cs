using static System.Formats.Asn1.AsnWriter;

namespace Objects
{
    public class Allowances
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public List<Allowance>? Scale { get; set; }
    }
}


