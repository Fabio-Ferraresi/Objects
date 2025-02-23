using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Experience
    {
        public int id { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public string? Company { get; set; }
        public string? Title { get; set; }
        public string? City { get; set; }
        public string? Remark { get; set; }
        public List<Resposibility>? Responsibilities { get; set; }
    }

    public class Resposibility
    {
        public string? Text { get; set; }
    }
}
