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
