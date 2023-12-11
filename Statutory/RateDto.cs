using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class RateDto
    {
        public Country?  Country { get; set; }
        public string? id { get; set; }
        public decimal amount { get; set; }
        public DateTime date { get; set; }
        public String? category { get; set; }
        public bool value { get; set; }
        public User? user { get; set; }
    }
}
