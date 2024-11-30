using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Bio: Identity
    {
        public string? Picture{ get; set; }
        public string? Text { get; set; }
        public string? Contact { get; set; }
        public string? Gender { get; set; }
    }
}
