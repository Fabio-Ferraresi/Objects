
namespace Objects
{
    public class EmployeeDto
    {
        public int Companyid { get; set; }
        public int Employeeid { get; set; }       
        public ContractDto? Contract { get; set; } = new ContractDto();
        public PersonDto? Person { get; set; } = new PersonDto();
        public DossierDto? Dossier { get; set; } = new DossierDto();
        public LoanDto? Loan { get; set; } = new LoanDto();
        public ItemDto? Membership { get; set; } = new ItemDto();
        public ArrearsDto? Arrears { get; set; }= new ArrearsDto();
        public LumpSumDto? lumpsum { get; set; }
        public int Info { get; set; }
        public User? user { get; set; }
        public int Redis { get; set; }


    }
}
