namespace Objects

{
    public class InvoiceDetail: Identity
    {
        public Product? Item { get; set; }
        public Period? Period { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
    }
}
