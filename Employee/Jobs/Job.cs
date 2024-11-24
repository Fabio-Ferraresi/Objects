using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Job:Identity
    {
        public String? Department { get; set; }
        public String? Title { get; set; }
        public String? Description { get; set; }
        public Account? Category { get; set; }
        public String? Supervisor { get; set; }
        public string? Text { get; set; }
    }
}
