using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Attendance
    {
        public Dictionary<string, string>? Method { get; set; }
        public List<TimeSheet> TimeSheet { get; set; } = new List<TimeSheet>();
        public List<Absence>? Absences { get; set; }
        public Dictionary<DateTime, List<DateTime>>? Presence { get; set; }
        public List<aLeave>? Leaves { get; set; }= new List<aLeave>();
        public Punctuality? Punctuality { get; set; }
        public List<Contract>? Contracts { get; set; }
        public int ExpectedMinutes { get; set; }
        public int ActualMinutes { get; set; }
        public string? Xml { get; set; }

    }
}

public class TimeSheet
{
    public DateTime Date { get; set; }
    public List<Span>? Spans { get; set; }
    public int ExpectedMinutes { get; set; }
    public int ActualMinutes { get; set; }
    public string? Daytype { get; set; }
    public Account? LeaveAccount { get; set; }
    public string? Description { get; set; }
    public Overtime? Overtime { get; set; }
    public Dictionary<DateTime, List<DateTime>>? WorkShedule { get; set; }
    public decimal SalaryperMinute { get; set; }
    public decimal EarningRegular { get; set; }
}
public class Span
{
    public Punch? PunchIn { get; set; }
    public Punch? PunchOut { get; set; }
    public int ActualMinutes { get; set; }
    public int ExpectedMinutes { get; set; }
    public int Entry { get; set; }
    public int Leave { get; set; }

}

public class Punch
{
    public DateTime Actual { get; set; }
    public DateTime Scheduled { get; set; }
    public int Entry { get; set; }
    public int Leave { get; set; }
    public bool isFixed { get; set; }
}


public class Punctuality
{
    public Irregularity? Entry { get; set; } = new Irregularity();
    public Irregularity? Leave { get; set; } = new Irregularity();
}

public class Overtime
{
    public int Minutes { get; set; }
    public decimal Rate { get; set; }
    public string? Base { get; set; }
    public decimal Amount { get; set; }

}

public class Irregularity
{
    public decimal Compliance { get; set; }
    public int Frequency { get; set; }
    public int Max { get; set; }
    public int Average { get; set; }
}