using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Relation
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public int Value { get; set; }
    }

    public class ShortText
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public string? Value { get; set; }
    }

    public class LongText
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public string? Value { get; set; }
    }

    public class Integer
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public int Value { get; set; }
    }
    public class Decimal
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public decimal Value { get; set; }
    }

    public class Date
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public DateTime Value { get; set; }
    }

    public class Time
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public DateTime Value { get; set; }
    }

    public class Xml
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public string? Value { get; set; }
    }

    public class Binary
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public byte[]? Value { get; set; }
    }


}
