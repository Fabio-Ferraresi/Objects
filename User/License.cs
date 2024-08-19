using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class License
    {
        public string? id { get; set; }
        public string? Name { get; set; }
        public string? Guid { get; set; }
        public string? xGuid { get; set; }
        public string? Server { get; set; }
        public string? DataBase { get; set; }
        public string? Password { get; set; }
        public string? Redis { get; set; }
        public string? Company { get; set; }
        public int? Country { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? SubscriptionType { get; set; }
    }
}
