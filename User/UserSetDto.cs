using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Objects
{
    public class UserSetDto
    {
        public Company? Company { get; set; }
        public PersonSetDto? Person { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? guid { get; set; }


    }
}
