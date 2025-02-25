using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class PersonSetDto: Identity
    {
        public DateTime? Date { get; set; }
        public List<IdDoc>? Document { get; set; }
        public string? email { get; set; }
        public string? guid { get; set; }
        public string? image { get; set; }
        public User? user { get; set; }
    }
}
