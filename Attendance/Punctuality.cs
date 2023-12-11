using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Punctuality
    {
        public Irregularity? Entry { get; set; } = new Irregularity();
        public Irregularity? Leave { get; set; } = new Irregularity();
    }
}
