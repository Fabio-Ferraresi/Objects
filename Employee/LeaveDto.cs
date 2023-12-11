

namespace Objects
{
    public class LeaveDto: Identity
    {
        public Employee? Employee { get; set; }
        public Period? Period { get; set; }
        public User? user { get; set; }
        public int? Redis { get; set; }

    }
}
