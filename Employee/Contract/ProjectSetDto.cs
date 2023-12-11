
using System.Diagnostics.Contracts;

namespace Objects
{
    public class ProjectSetDto
    {
        public Employee? Employee { get; set; }
        public int? Contractid { get; set; }
        public Project? Project { get; set; }
        public User? user { get; set; }

    }
}
