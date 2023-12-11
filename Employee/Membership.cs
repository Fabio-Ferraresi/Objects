using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Membership: Identity
    {
        public int Employeeid { get; set; }
        public decimal Value { get; set; }
        public int Base { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public int Taxable { get; set; }
    }
}
