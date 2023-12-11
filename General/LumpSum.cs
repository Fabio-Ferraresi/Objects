using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class LumpSum : Identity
    {
        public int Employeeid { get; set; }
        public decimal Value { get; set; }
        public int Base { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? Timesheet { get; set; }
        public Boolean Taxable { get; set; }
    }
}
