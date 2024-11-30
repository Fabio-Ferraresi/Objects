using System;
using System.Collections.Generic;
using System.Linq;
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
        public List<Event>? Holidays { get; set; }
        public string? Address { get; set; }
        public Registration? Registration { get; set; }
        public XDocument? Settings { get; set; }
        public string? Rates { get; set; }
        public string? Policy { get; set; }
        public string? Configuration { get; set; }
        public Brand? Branding { get; set; }
        public string? Guid { get; set; }
    }
    
}
