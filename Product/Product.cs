
namespace Objects
{
    public class Product: Identity
    {
        public string? Description { get; set; }
        public string? Dimensions { get; set; }
        public decimal Price { get; set; }
        public Assembly? Model { get; set; }
        public Part? Part { get; set; }
        public string? xml { get; set; }
        public string? Parent { get; set; }
        public List<Dossier>? Dossier { get; set; }
        public List<Inventory>? Inventory { get; set; }
    }

    public class Inventory 
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public DateTime? Date { get; set; }
        public Company? Stakeholder { get; set; }
        public Product? Item { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
        public string? Location { get; set; }
    }
}
