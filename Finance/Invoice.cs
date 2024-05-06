namespace Objects
{
    public class Invoice: Identity
    {
        public string? iName { get; set; }
        public DateTime? Date { get; set; }
        public Company? Company { get; set; }
        public bool HasVat { get; set; }
        public decimal Amount { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public double ExRate { get; set; }
        public decimal Vat { get; set; }
        public decimal WithHolding { get; set; }
        public string? Table { get; set; }
        //public List<Secondary.Detail> Details { get; set; }
        //public List<Secondary.Finance> Finance { get; set; }
        //public List<Secondary.StockDetail> Stock { get; set; }
        public string? Location { get; set; }
    }

}

