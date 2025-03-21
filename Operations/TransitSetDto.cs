using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class TransitSetDto
    {
        public int id { get; set; }
        public int Parentid { get; set; }
        public Account? Account { get; set; }
        public DateTime? Date { get; set; }
        public decimal Amount { get; set; }
        public string? Name { get; set; }
        public string? File { get; set; }
        public string? Remark { get; set; }
        public User? User { get; set; }
    }
}
