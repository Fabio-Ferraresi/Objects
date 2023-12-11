using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Dossier : Identity
    {
        //public Employee? Employee { get; set; }
        public int? Employeeid { get; set; }
        public DateTime Date { get; set; }
        public Correspondence? Document { get; set; }
        public String? Note { get; set; }
        public List<Identity>? Related { get; set; }
    }
}
