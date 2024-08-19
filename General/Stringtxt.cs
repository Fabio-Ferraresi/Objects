using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Rate : Identity
    {
        public string? CalculateOn { get; set; }
        public decimal? Value { get; set; }
    }
}
