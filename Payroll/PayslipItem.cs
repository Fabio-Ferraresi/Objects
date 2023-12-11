using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class PayslipItem: Identity
    {
        public string? Base { get; set; }
        public string? Value { get; set; }
        public decimal Rate { get; set; }
        public string? Payee { get; set; }
        public decimal? Amount { get; set; }
        public bool Taxable { get; set; }
        public string? Applicable { get; set; }
        public List<PayslipItem>? Slabs { get; set; }

    }
}
