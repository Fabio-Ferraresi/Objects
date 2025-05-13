using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Objects
{
    public class Model
    {
        [XmlAttribute] public string id { get; set; }
        [XmlAttribute] public string? stringid { get; set; }
        [XmlAttribute] public string? version { get; set; }
        [XmlElement("Subassembly")] public List<SubAssembly>? Assemblies { get; set; }
        public string Selected { get; set; }
    }

    public class SubAssembly
    {
        [XmlAttribute] public string id { get; set; }
        [XmlAttribute] public string name { get; set; }
        [XmlAttribute] public string Description { get; set; }
        [XmlAttribute] public string stringid { get; set; }
        [XmlAttribute] public string? version { get; set; }
        [XmlAttribute] public int qt { get; set; }
        [XmlElement("SubAssembly")] public List<SubAssembly>? Assemblies { get; set; }
        [XmlElement("Part")] public List<Part>? Parts { get; set; }
    }

    public class Part
    {
        [XmlAttribute] public string name { get; set; }
        [XmlAttribute] public string stringid { get; set; }
        [XmlAttribute] public int qt { get; set; }
        [XmlElement("Component")] public List<PComponent>? Components { get; set; }
    }

    public class PComponent
    {
        [XmlAttribute] public string? type { get; set; }
        [XmlAttribute] public string? name { get; set; }
        [XmlAttribute] public string? stringid { get; set; }
        [XmlAttribute] public int length { get; set; }
        [XmlAttribute] public int width { get; set; }
        [XmlAttribute] public int thickness { get; set; }
        [XmlAttribute] public int cut { get; set; }
        [XmlAttribute] public int weld { get; set; }
        [XmlAttribute] public int bend { get; set; }
        [XmlAttribute] public int polish { get; set; }
        [XmlAttribute] public int paint { get; set; }
        [XmlAttribute] public int punch { get; set; }
        [XmlAttribute] public decimal cost { get; set; }

    }


//
       

}
