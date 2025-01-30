using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class PaySlipDto
    {
        public int id { get; set; }
        public Employee? Employee { get; set; }
        public Period? Period { get; set; } = new Period();
        public User? user { get; set; }
        public Dictionary<string, string>? method { get; set; } = new Dictionary<string, string>();
        public List<Event> events { get; set; } = new List<Event>();
        public List<Proclamation> rules { get; set; } = new List<Proclamation>();
        public Dictionary<string, List<Proclamation>>? rule { get; set; } = new Dictionary<string, List<Proclamation>>();
        public List<Settings>? Settings { get; set; } = new List<Settings>();

    }

}
