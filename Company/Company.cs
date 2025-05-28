using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Objects
{
    public class Company: Identity
    {
        public string? Acronym { get; set; }
        public string? AccessCode { get; set; }
        public string? Tin { get; set; }
        public List<Identity>? Section { get; set; }
        public List<Related>? Related { get; set; }
        public string? Address { get; set; }
        public Registration? Registration { get; set; }
        public List<IdDoc>? Documents { get; set; }
        public List<Contact>? Contacts { get; set; }
        public XDocument? Settings { get; set; }
        public string? Rates { get; set; }
        public string? Policy { get; set; }
        public string? Configuration { get; set; }
        public Brand? Branding { get; set; }
        public string? Guid { get; set; }
        public string? Xml { get; set; }
        public string DisplayName => $"{Name} ({Tin})";
    }

    public class Related 
    {
        public int id { get; set; }  
        public string? Name { get; set; }
        public DateTime? Date { get; set; }
        public string? Collection { get; set; }
        public string? Account { get; set; }
        public string? Amount { get; set; }
    }

}
