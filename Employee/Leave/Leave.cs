
namespace Objects
{
    public class Leave: Identity
    {
        public int Employeeid { get; set; }
        public DateTime? Date { get; set; }
        public Period? Period { get; set; }
        public Absence? Absence { get; set; }

        public string? Note { get; set; }
        public string? Remark { get; set; }
    }
}
