using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class EMail
    {
        public string? Template { get; set; }
        public string? Sender { get; set; }
        public string? Name { get; set; }
        public string? Recipient { get; set; }
        public string? Credential { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }
    }
}
