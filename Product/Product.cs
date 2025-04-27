
namespace Objects
{
    public class Product: Identity
    {
        public string? Description { get; set; }
        public string? Dimensions { get; set; }
        public decimal Price { get; set; }
        public SubAssembly? Model { get; set; }
        public Part? Part { get; set; }
        public string xml { get; set; }
        public string Parent { get; set; }
        public List<Dossier>? Dossier { get; set; }    
    }
}
