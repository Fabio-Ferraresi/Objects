using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class CompanyGetDto : Identity
    {
        public int collectionid { get; set; }
        public String? Acronym { get; set; }
        public String? AccessCode { get; set; }
        public int CompanyInfo { get; set; }
        public string? Tin { get; set; }
        public int Redis { get; set; }
        public User? User { get; set; }


    }
}
