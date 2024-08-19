using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Role:Identity
    {
        public int Sidebar { get; set; }
        public Dictionary<int, object>? Privileges { get; set; }
        public string? Privilege { get; set; }
    }
}
