
using System.Diagnostics.Contracts;

namespace Objects
{
    public class AllowanceSetDto
    {
        public Contract? Contract { get; set; }
        public int Welfare { get; set; }
        public int Scale { get; set; }
        public User? user { get; set; }

    }
}
