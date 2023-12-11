using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Contact : Identity
    {
        public string? Title { get; set; }
        public string? Kinship { get; set; }
        public string? Company { get; set; }
        public List<Card>? Cards { get; set; }
    }
}
