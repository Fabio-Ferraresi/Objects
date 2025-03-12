using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Address
    {
        public int id { get; set; }
        public string? Type { get; set; }
        public List<Contact>? Contacts { get; set; }
        public List<Card>? Cards { get; set; }
        public string? xml { get; set; }
    }

    public class Contact : Identity
    {
        public string? Title { get; set; }
        public string? Kinship { get; set; }
        public string? Name { get; set; }
        public List<Card>? Cards { get; set; }
    }

    public class Card
    {
        public int id { get; set; }
        public DateTime Date { get; set; }
        public List<CardItem>? Items { get; set; }
        public Component? Component { get; set; }
    }

    public class CardItem
    {
        public string? id { get; set; }
        public string? Item { get; set; }
        public string? Value { get; set; }
        public string? Tag { get; set; }
    }

}
