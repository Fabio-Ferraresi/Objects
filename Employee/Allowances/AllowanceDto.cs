
namespace Objects
{
    public class AllowanceDto
    {
        public string? Name { get; set; }
        public string? Scale { get; set; }
        public decimal Value { get; set; }
        public int Base { get; set; }
        public decimal Amount { get; set; }
        public bool Taxable { get; set; }
        public User? user { get; set; }


    }
}
