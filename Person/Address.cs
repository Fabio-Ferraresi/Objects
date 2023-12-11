using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Address
    {
        public int id { get; set; }
        public string? Type { get; set; }
        public List<Contact>? Contacts { get; set; }
        public List<Card>? Cards { get; set; }
        public string? xml { get; set; }
    }
}
