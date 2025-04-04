using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class ProfileDto
    {
        public int id { get; set; }
        public Bio? Bio { get; set; }
        public List<Education>? Education { get; set; }
        public List<Experience>? Experience { get; set; }
        public List<IdDoc>? Documents { get; set; }
        public List<Contact>? Contacts { get; set; }
        public List<Skills>? Skills { get; set; }
        public User? user { get; set; }
    }
}
