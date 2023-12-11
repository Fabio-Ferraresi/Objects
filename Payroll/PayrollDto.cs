
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class PayrollDto
    {

        public int id { get; set; }
        public List<Employee>? Employees { get; set; }
        public DateTime Date { get; set; }
        public Period? Period { get; set; }
        public Account? Account { get; set; }
        public User? user { get; set; }
        public AttendanceSource? AttendanceSource { get; set; }

    }
}
