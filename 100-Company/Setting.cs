using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Objects
{
    public class Setting
    {
       public List<Rate>? Rates { get; set; } = new List<Rate>();
       public Dictionary< string, string>? Formats { get; set; }
       public Dictionary<string, string>? Contributions { get; set; }
       public Dictionary<string, string>? Rounding { get; set; }
    }


    public class Rate : Identity
    {
        public string? CalculateOn { get; set; }
        public decimal? Value { get; set; }
    }
    [XmlRoot("Configuration")]
    public class Configuration
    {
        [XmlAttribute("name")]
        public string? name { get; set; }

        [XmlElement("Biometric")]
        public Biometric? biometric { get; set; }
    }

    public class Biometric
    {
        [XmlAttribute("name")]
        public string? name { get; set; }

        [XmlAttribute("address")]
        public string? address { get; set; }

        [XmlAttribute("device")]
        public string? device { get; set; }

        [XmlAttribute("port")]
        public string? port { get; set; }
    }

}
