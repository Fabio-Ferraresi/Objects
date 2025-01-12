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
        public int id { get; set; }
        public Dictionary<string, string>? Method { get; set; }
        public List<TimeSheet> TimeSheet { get; set; } = new List<TimeSheet>();
        public List<Absence>? Absences { get; set; }
        public Dictionary<DateTime, List<DateTime>>? Presence { get; set; }
        public List<aLeave>? Leaves { get; set; }= new List<aLeave>();
        public Punctuality? Punctuality { get; set; }
        public string? xml { get; set; }
        public string? WorkShedule { get; set; }
        public List<Contract>? Contracts { get; set; }
        public int ExpectedMinutes { get; set; }
        public int ActualMinutes { get; set; }
        public Overtime? Overtime { get; set; }
  
    }


}

public class Punctuality
{
    public Irregularity? Entry { get; set; } = new Irregularity();
    public Irregularity? Leave { get; set; } = new Irregularity();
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
    public int LateEntry { get; set; }
    public int EarlyLeave { get; set; }
    public Overtime? Overtime { get; set; }
    public string? WorkShedule { get; set; }
    public Boolean active { get; set; }
    public decimal SalaryperMinute { get; set; }
    public decimal EarningRegular { get; set; }

}

public class Overtime
{
    public int Minutes { get; set; }
    public decimal Rate { get; set; }
    public string? Base { get; set; }
    public decimal Amount { get; set; }

}