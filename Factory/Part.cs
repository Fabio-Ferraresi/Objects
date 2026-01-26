using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Objects
{

    public class Assembly
    {
        [XmlAttribute] public string? id { get; set; }
        [XmlAttribute] public string? stringid { get; set; }
        public Account? Account { get; set; }
        [XmlAttribute] public string? name { get; set; }
        [XmlAttribute] public string? description { get; set; }
        [XmlAttribute] public string? version { get; set; }
        [XmlAttribute] public int qt { get; set; }
        public string? xml { get; set; }
        [XmlElement("Assembly")] public List<Assembly>? Assemblies { get; set; }
        [XmlElement("Part")] public List<Part>? Parts { get; set; }
        [XmlElement("text")] public string? Text { get; set; }
        [XmlElement("RTFtext")] public XmlCData? RTFtext { get; set; }
        [XmlElement("HTMLtext")] public XmlCData? HTMLtext { get; set; } // New: HTML content preserved inside CDATA under <HTMLtext>
    }

    public class Part
    {
        [XmlAttribute] public string? name { get; set; }
        [XmlAttribute] public string? description { get; set; }
        [XmlAttribute] public string? stringid { get; set; }
        [XmlAttribute] public int qt { get; set; }
        [XmlAttribute] public string? unit { get; set; }
        [XmlAttribute] public decimal thickness { get; set; }
        [XmlElement("Component")] public List<PComponent>? Components { get; set; }
        [XmlElement("CostBreakDown")] public CostBreakDown? CostBreakDown { get; set; }
        [XmlElement("Cost")] public RateBase? Cost { get; set; }
        [XmlElement("RTFtext")] public XmlCData? RTFtext { get; set; }
        [XmlElement("HTMLtext")] public XmlCData? HTMLtext { get; set; }
        public string? xml { get; set; }
        public string? Parent { get; set; }
    }

    public class CostBreakDown
    {
        [XmlAttribute] public decimal outputrate { get; set; }
        [XmlAttribute] public string? outputtime { get; set; }
        [XmlElement("SumGroup")] public SumGroup ? Summary { get; set; }
        [XmlElement("Group")] public List<Groups>? Groups { get; set; }
        [XmlElement("Item")] public List<CostItem>? Items { get; set; }
        [XmlElement("HTMLtext")] public XmlCData? HTMLtext { get; set; }
    }

    public class Groups
    {
        [XmlAttribute] public string? stringid { get; set; }
        [XmlAttribute] public string? unit { get; set; }
        [XmlElement("Item")] public List<CostItem>? Items { get; set; }
    }
    public class SumGroup
    {
        [XmlElement("DirectCost")] public SumItems? DirectCost { get; set; }
        [XmlElement("Overhead")] public SumItems? Overhead { get; set; }
        [XmlElement("Profit")] public SumItems? Profit { get; set; }
    }

    public class SumItems
    {
        // store raw CSV as an XML attribute
        [XmlAttribute("items")] public string? Items { get; set; }

        //provide a parsed list(ignored by XML serializer)
        //[XmlIgnore]
        //public List<string> CostsList
        //{
        //    get
        //    {
        //        if (string.IsNullOrWhiteSpace(Items)) return new List<string>();
        //        return Items.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
        //    }
        //}
    }

    public class Output
    {
        [XmlAttribute] public decimal rate { get; set; }
        [XmlAttribute] public string? time { get; set; }
    }

    public class CostItem
    {
        [XmlAttribute] public string? group { get; set; }
        [XmlAttribute] public string? stringid { get; set; }
        [XmlAttribute] public string? description { get; set; }
        [XmlAttribute] public decimal quantity { get; set; }
        [XmlAttribute] public string? unit { get; set; }
        [XmlAttribute] public decimal price { get; set; }
        [XmlAttribute] public string? on { get; set; }
        [XmlAttribute] public string? currency { get; set; }
    }

    public class RateBase
    {
        [XmlAttribute] public string? unit { get; set; }
        [XmlAttribute] public string? currency { get; set; }
        [XmlElement("Rate")] public List<BaseRate>? Items { get; set; }
        [XmlElement("HTMLtext")] public XmlCData? HTMLtext { get; set; }
    }

   
    public class BaseRate
    {
        [XmlAttribute] public int id { get; set; }
        [XmlAttribute] public DateTime date { get; set; }
        [XmlAttribute] public decimal amount { get; set; }
        [XmlAttribute] public string source { get; set; }
        [XmlAttribute] public int type { get; set; }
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

    public class XmlCData : IXmlSerializable
    {
        public string? Value { get; set; }

        public XmlCData() { }

        public XmlCData(string? value) { Value = value; }

        public XmlSchema? GetSchema() => null;

        public void ReadXml(XmlReader reader)
        {
            if (reader.IsEmptyElement)
            {
                Value = string.Empty;
                reader.ReadStartElement();
                return;
            }

            reader.ReadStartElement();
            // If there's a CDATA node present, read its value; otherwise read element content as string.
            if (reader.NodeType == XmlNodeType.CDATA)
            {
                Value = reader.Value;
                reader.Read();
            }
            else
            {
                Value = reader.ReadContentAsString();
            }
            reader.ReadEndElement();
        }

        public void WriteXml(XmlWriter writer)
        {
            if (Value is not null)
            {
                writer.WriteCData(Value);
            }
        }

        // convenience implicit conversions
        public static implicit operator string?(XmlCData? c) => c?.Value;
        public static implicit operator XmlCData?(string? s) => new XmlCData(s);
    }


}
