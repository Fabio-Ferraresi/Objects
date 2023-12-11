

namespace Objects
{
    public class Disciplinary : Identity
    {
        public Employee? Employee { get; set; }
        public Person? Person { get; set; }
        public DateTime Date { get; set; }
        public List<Offence>? Offences { get; set; }

    }
}
