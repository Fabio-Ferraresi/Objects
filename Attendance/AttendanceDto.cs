using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class AttendanceDto
    {
        public List<Employee>? Employees { get; set; }
        public User? user { get; set; }
        public Period? Period { get; set; }
    }
}
