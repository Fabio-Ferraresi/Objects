namespace Objects
{
    public class InvoiceFinance: Identity
    {
        public decimal? Amount { get; set; }
        public Receipt? Receipt { get; set; }
        public Receipt? Check { get; set; }

    }
}
