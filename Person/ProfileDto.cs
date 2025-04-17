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
        public Education? Education { get; set; }
        public Experience? Experience { get; set; }
        public IdDoc? Document { get; set; }
        public Contact? Contact { get; set; }
        public Skills? Skill { get; set; }
        public bool? Delete { get; set; }
        public bool? isEditing { get; set; }
        public User? user { get; set; }
    }
}
