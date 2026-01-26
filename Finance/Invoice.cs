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
        public decimal ExchangeRate { get; set; }
        public List<InvoiceDetail>? Details { get; set; }
        public List<InvoiceFinance>? Finance { get; set; }
        public InvoiceSummary? Summary { get; set; }
        public bool IsPeriodBased { get; set; }
        public FileItem Attachment { get; set; }
        //public List<Secondary.StockDetail> Stock { get; set; }

    }

    public class InvoiceDetail
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public Account? Account { get; set; }
        public Product? Item { get; set; }
        public Period? Period { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
    }

    public class InvoiceFinance : Identity
    {
        public decimal? Amount { get; set; }
        public Receipt? Receipt { get; set; }
        public Receipt? Check { get; set; }

    }

    public class InvoiceSummary
    {
        public decimal? Total { get; set; }
        public decimal? TotalVat { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalWithHolding { get; set; }
        public decimal? Net { get; set; }
    }

    public class InvoiceHeader
    {
       public string? Account { get; set; }
        public string? Name { get; set; }
        public string? iName { get; set; }
        public DateTime? Date { get; set; }

    }

    public class FinanceDetail
    {
        public int id { get; set; }
        public string Account { get; set; }
        public string Receipt { get; set; }
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
    }

    public class AmountDetail
    {
        public string? Label { get; set; }
        public decimal? Value { get; set; }
    }
}

