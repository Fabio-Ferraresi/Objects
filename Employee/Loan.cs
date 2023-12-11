namespace Objects
{
    public class Loan: Identity
    {
        public int Employee { get; set; }
        public DateTime DateStart { get; set; }
        public decimal Amount { get; set; }
        public int Tenure { get; set; }
        public decimal Percentage { get; set; }
        public decimal Emi { get; set; }
        public int Remain { get; set; }
        public decimal Paid { get; set; }
        public decimal Due { get; set; }
        public List<Payment>? Repayments { get; set; }

    }
}
