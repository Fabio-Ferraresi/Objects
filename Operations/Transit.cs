using System.Xml.Linq;

namespace Objects
{
    public class Transit: Identity
    {
        public DateTime? Date { get; set; }
        public Company? Company { get; set; }
        public Company? Stakeholder { get; set; }
        public decimal Amount { get; set; }
        public List<TransitDetail>? Details { get; set; }
        public List<Dossier>? Dossier { get; set; }
        public List<Declaration>? Declarations { get; set; }
        public List<DocumentFile>? Documents { get; set; }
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
        public decimal Amount { get; set; }
        public decimal DutyRate { get; set; }
        public int DutyTax { get; set; }
    }
    public class DocumentFile : Identity
    {
        public int Parentid { get; set; }
        public DateTime? Date { get; set; }
        public string? Remark { get; set; }
        public bool? Status { get; set; }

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

