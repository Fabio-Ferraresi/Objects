using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Registration:Identity
    {
        public Country? Country  { get; set; }
        public DateTime? Commencement { get; set; }
    }
}
