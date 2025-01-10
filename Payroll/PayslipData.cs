using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class PayslipData
    {
        public int id { get; set; }
        public Period? Period { get; set; }
        public string? xml { get; set; }
    }
}
