
namespace Objects
{
    public class Disbursment
    {
        public int? id { get; set; }
        public DateTime? Date { get; set; }
        public int? Referenceid { get; set; }
        public string? Description { get; set; }
        public BankAccount? BankAccount { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Check { get; set; }
    }
}
