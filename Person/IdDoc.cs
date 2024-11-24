using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class IdDoc : Identity
    {
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Issuer { get; set; }
        public string? Image { get; set; }
    }
}
