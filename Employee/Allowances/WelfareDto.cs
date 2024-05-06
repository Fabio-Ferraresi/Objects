namespace Objects
{
    public class WelfareDto
    {
        public int Contractid { get; set; }
        public string? Name { get; set; }
        public string? Scale { get; set; }
        public AllowanceDto? Allowances { get; set; }
        public User? user { get; set; }

    }
}
