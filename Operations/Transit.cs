using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Objects
{
    public class Transit: Identity
    {      
        public Company? Stakeholder { get; set; }
        public Company? Company { get; set; }
        public DateTime? Date { get; set; }   
        public string? Xml { get; set; }
        public List<Commitment>? Commitment { get; set; }
        public List<Dossier>? Dossier { get; set; }
        public XTreeDto? Documents { get; set; }
        //public Dictionary<string,List<DocumentFile>>? Documents { get; set; }
        //public Documents? Documents { get; set; }
        public List<Container>? Packing { get; set; }
        public List<Declaration>? Declarations { get; set; }
        public Person? Operator { get; set; }
    }

    public class Commitment
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public DateTime? Date { get; set; }
        public DocumentFile? Document { get; set; }
    }

    public class Container
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? Size { get; set; }
        public List<Package> Packages { get; set; }
    }

    public class Package
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public string? Packages { get; set; }
        public string? Weight { get; set; }
        public string? Description { get; set; }

    }

    public class TransitDetail : Identity
    {
        public string? HSCode { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public decimal Insurance { get; set; }
        public decimal Freight { get; set; }
        public Identity? Port { get; set; }
        public string? Bol { get; set; }
        public decimal Package { get; set; }
        public decimal Weight { get; set; }
        public string? Remarks { get; set; }
    }

   
    public class Declaration : Identity
    {
        public DateTime? Date { get; set; }
        public string? Currency { get; set; }
        public decimal Exchange { get; set; }
        public List<Overhead>? Overhead { get; set; }
        public List<CustomsTax>? CustomsTaxes { get; set; }
    }

    public class Overhead
    {
        public string? Type { get; set; }
        public string? Name { get; set; }
        public decimal Amount1 { get; set; }
        public decimal Amount2 { get; set; }
        public string? Currency { get; set; }
        public string? DocName { get; set; }

    }

    public class CustomsTax
    {
        public int id { get; set; }
        public string? HSCode { get; set; }
        public decimal Amount1 { get; set; }
        public decimal Amount2 { get; set; }
        public List<Overhead>? Overhead { get; set; }
        public List<CustomsRate>? Customs { get; set; }
    }

    public class CustomsRate
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public decimal Rate { get; set; }
        public decimal Base { get; set; }
        public decimal Amount { get; set; }

    }

    public class DocumentFile : Identity
    {
        public int Parentid { get; set; }
        public DateTime? Date { get; set; }
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
        public string? Remark { get; set; }
        public bool? Status { get; set; }
        public string? Guid { get; set; }

    }

    public class HSCode : Identity
    {
        public string? Description { get; set; }
        public string? FullDescription { get; set; }
        public List<HSCodeDetail>? Details { get; set; }

    }

    public class HSCodeGroup
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    public class HSCodeDetail
    {
        public HSCodeGroup? HSGroup { get; set; }
        public int id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal DutyRate { get; set; }
        public decimal? SurTaxRate { get; set; }
    }


public class Chapters
    {
        public List<Chapter> ChapterList { get; set; } = new List<Chapter>();
    }

    public class Chapter
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Section> Sections { get; set; } = new List<Section>();
    }

    public class Section
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<HCode> HSCodeList { get; set; } = new List<HCode>();
    }

    public class HCode
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Items> ItemsList { get; set; } = new List<Items>();
    }

    public class Items
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Item> ItemList { get; set; } = new List<Item>();
    }

    public class Item
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Unit { get; set; }
        public decimal DutyRate { get; set; }
        public decimal ExciseTaxRate { get; set; }
    }

}

