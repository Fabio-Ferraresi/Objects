using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{

    public class Span
    {
        public Punch? PunchIn { get; set; }
        public Punch? PunchOut { get; set; }
        public int ActualMinutes { get; set; }
        public int ExpectedMinutes { get; set; }
        public int LateEntry { get; set; }
        public int EarlyLeave { get; set; }

    }
}
