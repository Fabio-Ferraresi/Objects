using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class CountryDto
    {
        public Country? Country { get; set; }
        public int Language { get; set; }
        public Period? Period { get; set; }
        public int Redis { get; set; }
        public User? User { get; set; }

    }
}
