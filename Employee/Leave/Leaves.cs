

namespace Objects
{
    public class Leaves: Identity
    {
        public Employee? Employee { get; set; }
        public Leave? Request { get; set; }
        public Leave? Approval { get; set; }
        public Leave? Actual { get; set; }
    }
}
