using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Absence
    {
        //public int Id { get; set; }
        //public int EmployeeId { get; set; }
        //public Account? Account { get; set; }
        //public DateTime Date { get; set; }
        //public string? Note { get; set; }
        //public User? User { get; set; }

        public Account? Account { get; set; }
        public DateTime Date { get; set; }
        public string? Event { get; set; }
        public int id { get; set; }
        public int EnployeeId { get; set; }
    }
}
