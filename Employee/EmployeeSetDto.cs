namespace Objects
{
    public class EmployeeSetDto
    {
        public Person? Person { get; set; }
        public Account? Account { get; set; }
        public CorrespondenceSetDto? Correspondence { get; set; }
        public ContractSetDto? Contract { get; set; }
        public User? user { get; set; }
    }
}
