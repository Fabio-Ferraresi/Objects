using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Objects
{
    public class Registration:Identity
    {
        public int xfield { get; set; }
        public Country? Country  { get; set; }
        public DateTime? Commencement { get; set; }
        public Brand? Branding { get; set; }
        public string? xml { get; set; }
    }
}
