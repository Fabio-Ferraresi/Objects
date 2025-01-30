

using System.Xml.Linq;

namespace Objects
{
    public class Leaves: Identity
    {
        public Employee? Employee { get; set; }
        public Leave? Request { get; set; }
        public Leave? Approval { get; set; }
        public Leave? Actual { get; set; }
        public List<Days>? Days { get; set; }
        public List<Absence>? Absences { get; set; }
        public string? years { get; set; }
        public int leavedays { get; set; }
    }


    public class Days 
    {
        public string? name { get; set; }
        public decimal yy { get; set; }
        public int dd { get; set; }
    }

    public class Proclamation
    {
        public int? index { get; set; }
        public XElement xe { get; set; }
        public DateTime date { get; set; }
    }
}
