
namespace Objects
{
    public class EmployeeDto
    {
        public int Companyid { get; set; }
        public int Employeeid { get; set; }       
        public ContractDto? Contract { get; set; }
        public PersonDto? Person { get; set; } 
        public DossierDto? Dossier { get; set; } 
        public LoanDto? Loan { get; set; } 
        public ItemDto? Membership { get; set; } 
        public ArrearsDto? Arrears { get; set; }
        public LumpSumDto? lumpsum { get; set; }
        public int Info { get; set; }
        public User? user { get; set; }
        public int Redis { get; set; }


    }
}
