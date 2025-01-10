namespace Objects
{
    public class JobDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Accountid { get; set; }
        public int Redis { get; set; }
        public User? user { get; set; }


    }
}
