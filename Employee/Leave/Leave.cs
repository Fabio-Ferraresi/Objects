

using System.Xml.Linq;

namespace Objects
{
    public class Leave: Identity
    {
        public Employee? Employee { get; set; }
        public LeaveRequest? Request { get; set; }
        public Leave? Actual { get; set; }
        public List<Days>? Days { get; set; }
        public List<Absence>? Absences { get; set; }
        public string? years { get; set; }
        public int Accrued { get; set; }
        public int ActualAccrued { get; set; }
        public int Used { get; set; }
        public int Balance { get; set; }

    }




    public class Days 
    {
        public decimal yy { get; set; }
        public int Used { get; set; }
        public int Accrued { get; set; }
        public int Balance { get; set; }
    }

    public class Proclamation
    {
        public int? index { get; set; }
        public XElement xe { get; set; }
        public DateTime date { get; set; }
    }

    public class LeaveRequest:Identity
    {
        public Employee? Employee { get; set; }
        public Period? Period { get; set; }
        public Approval? Approval { get; set; }
        public string? Remarks { get; set; }
        public int ActualDays { get; set; }

    }

    public class Approval : Identity
    {
        public DateTime? Date { get; set; }
        public string Status { get; set; } = "_pending_";
        public string? Remarks { get; set; }

    }
}
