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
        public Personal?  Personal { get; set; }
        public IdDoc? Picture { get; set; }
        public IdDoc? Curriculum { get; set; }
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

    public class Personal
    {
        public int id { get; set; }
        public DateTime Date { get; set; }
        public int? Age { get; set; }
        public string? Nationality { get; set; }
        public string? Gender { get; set; }
        public string? Religion { get; set; }
    }

    public class Education
    {
        public int id { get; set; }
        public DateTime Date { get; set; }
        public string? Level { get; set; }
        public string? Qualification { get; set; }
        public string? Institute { get; set; }
        public string? Result { get; set; }
        public string? Reference { get; set; }
        public string? Remark { get; set; }
        public string? City { get; set; }
    }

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
        public int id { get; set; }
        public string? Name { get; set; }
        public string? Tin { get; set; }
        public string? stringid { get; set; }
        public string? DisplayName { get; set; }
        public string? NewName { get; set; }
    }


}
