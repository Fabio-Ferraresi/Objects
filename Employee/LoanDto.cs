namespace Objects
{
    public class LoanDto
    {
        public int Employeeid { get; set; }
        public int Loanid { get; set; }      
        public int LoanInfo { get; set; }
        public int Redis { get; set; }
        public User? user { get; set; }


    }
}
