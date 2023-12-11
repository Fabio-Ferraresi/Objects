using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Asset:Identity
    {
        public string? Model { get; set; }
        public string? Serial { get; set; }
    }
}
