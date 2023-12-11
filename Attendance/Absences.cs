using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Absences : Identity
    {
        public int days { get; set; }
        public List<DateTime>? Dates { get; set; }
        public Employee? Employee { get; set; }

    }
}
