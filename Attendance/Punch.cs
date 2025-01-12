using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Punch
    {
        public DateTime Actual { get; set; }
        public DateTime Scheduled { get; set; }
        public int Entry { get; set; }
        public int Leave { get; set; }
        public bool isFixed { get; set; }
    }

}
