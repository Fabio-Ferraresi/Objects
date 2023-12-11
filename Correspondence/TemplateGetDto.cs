using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class TemplateGetDto
    {
        public int id { get; set; }
        public int Accountid { get; set; }
        public String? String { get; set; }
        public int Redis { get; set; }
        public User? user { get; set; }

    }
}
