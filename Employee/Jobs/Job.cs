using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Job:Identity
    {
        public string? Department { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Account? Category { get; set; }
        public string? Supervisor { get; set; }
        public string? WorkShedule { get; set; }
        public string? Text { get; set; }
    }
}
