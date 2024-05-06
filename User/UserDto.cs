using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Objects
{
    public class UserDto
    {
        public string? License { get; set; }
        public string? Guid { get; set; }
        public string? Token { get; set; }
        public Company? Company { get; set; }
        public int UserInfo { get; set; }
        public int Redis { get; set; }


    }
}
