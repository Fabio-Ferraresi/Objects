
using System.ComponentModel.DataAnnotations;

namespace Objects
{
    public class Employee: Identity
    {
        public Company? Company { get; set; }
        public Person? Person { get; set; }
        public List<Contract>? Contract { get; set; }
        public List<Dossier>? Dossier { get; set; }
        public List<Loan>? Loan { get; set; }
        public List<PaySlip>? PaySlip { get; set; }
        public List<Membership>? Membership { get; set; }
        public List<Arrears>? Overtime { get; set; }
        public List<LumpSum>? lumpsum { get; set; }
        public Terminal? Terminal { get; set; }
        public string? AttendanceMachineId { get; set; }
        public Boolean? Active { get; set; }
        public BankAccount? BankAccount { get; set; }
        //public int collectionid { get; set; }
        public ContractType? Type { get; set; }


    }

    public class ContractType
    {
        public int? id { get; set; }
        public string? Stringid { get; set; }
    }
}
