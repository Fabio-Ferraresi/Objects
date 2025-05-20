using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class IdDoc
    {
        public int id { get; set; }
        public string? xroot { get; set; }
        public string? xnode { get; set; }
        public string? xid { get; set; }
        public int field { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? StringId { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Issuer { get; set; }
        public string? guid { get; set; }
        public string? image { get; set; }
    }
}
