namespace Objects
{
    public class Invoice: Identity
    {
        public string? iName { get; set; }
        public DateTime? Date { get; set; }
        public Company? Company { get; set; }
        public Company? Stakeholder { get; set; }
        public bool HasVat { get; set; }
        public decimal Amount { get; set; }
        public double ExRate { get; set; }
        public decimal Vat { get; set; }
        public decimal WithHolding { get; set; }
        public List<InvoiceDetail>? Details { get; set; }
        public List<InvoiceFinance>? Finance { get; set; }

        //public List<Secondary.StockDetail> Stock { get; set; }

    }

}

