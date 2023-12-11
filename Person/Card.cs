using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Card
    {
        public int id { get; set; } 
        public DateTime Date { get; set; }  
        public List<CardItem>? Items { get; set; }
    }
}
