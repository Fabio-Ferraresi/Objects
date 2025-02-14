using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class User:Identity
    {
        public Person? Person { get; set; }
        public Holding? Holding { get; set; }
        public Company? Company { get; set; }
        public Employee? Employee { get; set; }
        public string? License { get; set; }
        public string? Guid { get; set; }
        public string? email { get; set; }
        public Role? Role { get; set; }
        public Setting? Settings { get; set; }
        public Period? Period { get; set; }
        public List<Period>? Periods { get; set; }

        public bool? PeriodFilter { get; set; } = true;
        public int Language { get; set; }
        public String? msg { get; set; }


    }
}
