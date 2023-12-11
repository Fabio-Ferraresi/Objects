using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class PaySlipDto
    {
        public int id { get; set; }
        public Employee? Employee { get; set; }
        public Period? Period { get; set; } = new Period();
        public User? user { get; set; }
    }
}
