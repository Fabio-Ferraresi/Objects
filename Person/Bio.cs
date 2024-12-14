using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Bio: Identity
    {
        public DateTime Date { get; set; }
        public int? Age { get; set; }
        public string? Picture{ get; set; }
        public string? Text { get; set; }
        public string? Contact { get; set; }
        public string? Gender { get; set; }
        public string? Religion { get; set; }
        public string? Education { get; set; }
        public string? Profession { get; set; }
        public string? Skill { get; set; }
        public string? Certification { get; set; }
        public string? Languages { get; set; }
        public string? Tin { get; set; }
    }
}
