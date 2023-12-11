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
        public String? License { get; set; }
        public String? Guid { get; set; }
        public string? Token { get; set; }
        public Role? Role { get; set; }
        public Setting? Settings { get; set; }
        public Period? Period { get; set; } = new Period();
        public int Language { get; set; }
        public int? Sidebar { get; set; }
        public object? info { get; set; }

    }
}
