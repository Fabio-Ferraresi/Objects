using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class EventDto
    {
        public int Type { get; set; }
        public User? user { get; set; }
        public int Redis { get; set; }
        public Period? Period { get; set; }



    }
}
