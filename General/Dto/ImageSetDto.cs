using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class ImageSetDto
    {
        public int id { get; set; }
        public string? xid { get; set; }
        public string? guid { get; set; }
        public string? data { get; set; }
        public int filetype { get; set; }
        public string? collection { get; set; }
        public string? stringid { get; set; }
        public User? user { get; set; }
        public string? Xml { get; set; }
    }
}
