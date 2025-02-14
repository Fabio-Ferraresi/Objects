using System.Xml.Linq;

namespace Objects
{
    public class Transit: Identity
    {
        public DateTime? Date { get; set; }
        public Company? Company { get; set; }
        public Company? Stakeholder { get; set; }
        public decimal Amount { get; set; }
        public TransitDetail? Details { get; set; }
        public List<Dossier>? Dossier { get; set; }

    }

    public class TransitDetail : Identity
    {
        public string? Description { get; set; }
        public Identity? Port { get; set; }
        public string? Bol { get; set; }
        public decimal Package { get; set; }
        public decimal Weight { get; set; }
        public string? Remarks { get; set; }
    }

    public class Port 
    {
        public int id { get; set; }
        public string? Name { get; set; }

    }

    public class Declaration : Identity
    {

    }
}

