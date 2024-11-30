
namespace Objects
{
    public class Receipt : Identity
    {
        public DateTime? Date { get; set; }
        public BankAccount? BankAccount { get; set; }
        public string? Description { get; set; }
        public decimal? Amount { get; set; }

        public int field { get; set; }
    }
}
