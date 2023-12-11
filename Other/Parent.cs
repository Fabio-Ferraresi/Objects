
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Parent:Identity
    {
        public List<Identity>? Allowance { get; set; }
        public decimal? Quota { get; set; }
    }
}
