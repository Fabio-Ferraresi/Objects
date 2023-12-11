using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{ 
    public class Subscription
    {
        public int id { get; set; }
        public String? Holding { get; set; }
        public Company? Company { get; set; }
        public Country? Country { get; set; }
        public String? UserName { get; set; }
        public String? Password { get; set; }
        public License? License { get; set; }
        public String? Guid { get; set; }
        public string? Database { get; set; }
        public Server? Server { get; set; }
        public User? user { get; set; }
    }


    public class Server
    {
        public int id { get; set; }
        public String? Name { get; set; }
        public String? Acronym { get; set; }
        public String? Guid { get; set; }
        public Access? Development { get; set; }
        public Access? Production { get; set; }

    }

    public class Access
    {
        public string? Name { get; set; }
        public String? Server { get; set; }
        public String? Password { get; set; }
        public string? Redis { get; set; }
    }
}
