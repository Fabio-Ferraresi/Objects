using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class LicenseDto
    {
        public License? License { get; set; }
        public string? Guid { get; set; }
        public string? Token { get; set; }
        public Company? Company { get; set; }
       

    }
}
