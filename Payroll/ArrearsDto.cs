using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class ArrearsDto
    {
        public int id { get; set; }
        public int Employeeid { get; set; }
        public Account? account { get; set; }
        public Period? Period { get; set; }
        public int Redis { get; set; }
        public User? user { get; set; }
    }
}
