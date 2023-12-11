using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class TimeSheet
    {
        public DateTime Date { get; set; }
        public List<Span>? Spans { get; set; }
        public int ExpectedMinutes { get; set; }
        public int ActualMinutes { get; set; }
        public string? Daytype { get; set; }
        public int LeaveType { get; set; }
        public Account? LeaveAccount { get; set; }
        public string? Description { get; set; }
        public int LateEntry { get; set; }
        public int EarlyLeave { get; set; }
        public Overtime? Overtime { get; set; }
        public string? WorkShedule { get; set; }
        public Boolean active { get; set; }

    }
}
