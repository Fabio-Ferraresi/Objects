using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Objects
{
    public class RateDto
    {
        public Country?  Country { get; set; }
        public string? id { get; set; }
        public decimal amount { get; set; }
        public DateTime date { get; set; }
        public string? category { get; set; }
        public bool value { get; set; }
        public User? user { get; set; }

    }

    public class RatesDto
    {
        public string? Stringid { get; set; }
        public string? category { get; set; }
        public decimal amount { get; set; }
        public PaySlip? payslip { get; set; }
        public bool value { get; set; }
        public Dictionary<string, List<Proclamation>>? rule { get; set; }


    }
}
