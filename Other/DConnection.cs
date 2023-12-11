using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class DConnection 
    {
        public string? Server  { get; set; }
        public string? DataBase { get; set; }
        public string? PassWord { get; set; }
        public UserDto? User { get; set; }
    }
}
