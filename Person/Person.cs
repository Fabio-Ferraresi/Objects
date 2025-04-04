using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Objects
{
    public class Person: Identity
    {
        public Employee? Employee { get; set; }
        public List<Address>? Address { get; set; }
        public Bio?  Bio { get; set; }
        public List<Education>? Education { get; set; }
        public List<Experience>? Experience { get; set; }
        public List<IdDoc>? Documents { get; set; }
        public List<Card>? Cards { get; set; }
        public List<Contact>? Contacts { get; set; }
        public List<Skills>? Skills { get; set; }
        public List<Contact>? Reference { get; set; }
        public List<Person>? Dependant { get; set; }
        public string? Notes { get; set; }
        public string? guid { get; set; }
        public string? Xml { get; set; }
    }

    public class Bio : Identity
    {
        public DateTime Date { get; set; }
        public int? Age { get; set; }
        public string? Picture { get; set; }
        public string? Text { get; set; }
        public string? Nationality { get; set; }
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


    public class Skills
    {
        public string? Name { get; set; }
        public List<Skill>? Skill { get; set; }

    }
    public class Skill : Identity
    {
        public string? Level { get; set; }
        public string? Description { get; set; }
    }

    public class SelectionOpt 
    {
        public List<SelectionOptions>? SelectionOptions { get; set; }
        public string? Xml { get; set; }
    }

    public class SelectionOptions
    {
        public string? name { get; set; }
        public List<SelectionOption>? options { get; set; }

    }

    public class SelectionOption
    {
        public string? label { get; set; }
        public string? stringid { get; set; }
    }


}
