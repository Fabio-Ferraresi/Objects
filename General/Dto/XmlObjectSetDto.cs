using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class XmlObjectSetDto
    {
        public int id { get; set; }
        public string? xml { get; set; }
        public string? xroot { get; set; }
        public string? xnode { get; set; }
        public string? xtype { get; set; }
        public string? xid { get; set; }
        public string? guid { get; set; }
        public string? data { get; set; }
        public int field { get; set; }
        public int imgfield { get; set; }
        public int xmlfield { get; set; }
        public bool? Xmlexist { get; set; }
        public List<XmlAttribute>? XmlAttributes { get; set; }
        public User? user { get; set; }
    }
    public class XmlAttribute
    {
        public string? name { get; set; }
        public string? value { get; set; }
        public bool hasguid { get; set; }
    }

}
