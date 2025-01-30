using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class AbsenceDto : Identity
    {
        public List<Employee>? Employees { get; set; }
        public Employee? Employee { get; set; }
        public int? Accountid { get; set; }
        public Period? Period { get; set; }
        public string? Note { get; set; }
        public int? Redis { get; set; }
        public User? user { get; set; }
    }
}
