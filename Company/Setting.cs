using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Setting
    {
       public List<Rate>? Rates { get; set; } = new List<Rate>();
       public Dictionary< string, string>? Formats { get; set; }
       public Dictionary<string, string>? Contributions { get; set; }
       public Dictionary<string, string>? Rounding { get; set; }
    }
}
