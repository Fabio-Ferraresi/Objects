using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Person: Identity
    {
        public Employee? Employee { get; set; }
        public List<Contact>? Address { get; set; }
        public DateTime Date { get; set; }
        public int? Age { get; set; }
        public List<Bio>?  Bio { get; set; }
        public List<Education>? Education { get; set; }
        public List<Experience>? Experience { get; set; }
        public List<IdDoc>? Document { get; set; }
        public List<Card>? Card { get; set; }
        public List<Contact>? Contact { get; set; }
        public List<Skill>? Skill { get; set; }
        public List<Contact>? Reference { get; set; }
        public List<Person>? Dependant { get; set; }

    }
}
