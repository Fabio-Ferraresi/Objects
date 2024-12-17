using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class PeriodDto
    {
        public int id { get; set; }
        public Account? Account { get; set; }
        public string? Name { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public int serial { get; set; }
        public List<Period>? SubPeriods { get; set; }
        public int info { get; set; }
        public int Redis { get; set; }
        public User? user { get; set; }
    }



}
