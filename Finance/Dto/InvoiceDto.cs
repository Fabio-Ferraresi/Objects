
namespace Objects
{
    public class InvoiceDto
    {
        public int id { get; set; }
        public int Accountid { get; set; }
        public int Info { get; set; }
        public User? user { get; set; }
        public int Redis { get; set; }
        //public Period? Period { get; set; }
    }

}

