
namespace Objects
{
    public class Allowance : Identity 
    {
        public decimal Value { get; set; }
        public int Base { get; set; }
        public decimal Amount { get; set; }
        public bool Taxable { get; set; }

    }
}
