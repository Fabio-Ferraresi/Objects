using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class EducationSetDto
    {
        public int Personid { get; set; }
        public DateTime Date { get; set; }
        public int Level { get; set; }
        public string? Qualification { get; set; }
        public string? Institute { get; set; }
        public string? Result { get; set; }
        public string? Reference { get; set; }
        public string? Remark { get; set; }
        public User? user { get; set; }
    }
}
