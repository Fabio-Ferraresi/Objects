namespace Objects
{
    public class Welfare : Identity 
    {
        public int Employeeid { get; set; }
        public int Contractid { get; set; }
        public Allowance? Allowances { get; set; }


    }
}
