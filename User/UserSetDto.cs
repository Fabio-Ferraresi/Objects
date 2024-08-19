using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Objects
{
    public class UserSetDto
    {
        public Company? Company { get; set; }
        public PersonSetDto? Person { get; set; }
        public Login? Login { get; set; }
        public string? guid { get; set; }
        public string? link { get; set; }
        public string? token { get; set; }
        public User? User { get; set; }


    }
}
