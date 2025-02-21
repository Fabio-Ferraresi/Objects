using System.Xml.Linq;

namespace Objects
{
    public class JobOrder: Identity
    {
        public DateTime? Date { get; set; }
        public Company? Company { get; set; }
        public Company? Stakeholder { get; set; }
        public decimal Amount { get; set; }
        public List<JobOrderDetail>? Details { get; set; }



    }

    public class JobOrderDetail : Identity
    {
        public Product? Item { get; set; }
        public Period? Period { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
    }

 
}

