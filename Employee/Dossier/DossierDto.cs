using Objects;

namespace Objects
{
    public class DossierDto
    {
        public int Employeeid { get; set; }
        public int Accountid { get; set; }
        public List<int>? Accounts { get; set; }
        public Period? Period { get; set; }
        public int? DocumentInfo { get; set; }
        public int Redis { get; set; }
        public User? user { get; set; }
    }
}
