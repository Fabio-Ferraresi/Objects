namespace Objects
{
    public class ContractDto
    {
        public int id { get; set; }
        public int Employeeid { get; set; }
        public int ContractInfo { get; set; }
        public Period? Period { get; set; } //do not initialize Value null needed//
        public int? Account { get; set; }
        public int Active { get; set; }
        public int Redis { get; set; }
        public User? user { get; set; }
    }
}
