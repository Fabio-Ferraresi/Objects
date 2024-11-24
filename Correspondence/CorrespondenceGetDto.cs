namespace Objects
{
    public class CorrespondenceGetDto
    {
        public int id { get; set; }
        public int Collection { get; set; }
        public int Sender { get; set; }
        public int Recipient { get; set; }
        public Account? Account { get; set; }
        public User? user { get; set; }
        public int info { get; set; }
        public int detailinfo { get; set; }
        public int Redis { get; set; }

    }
}
