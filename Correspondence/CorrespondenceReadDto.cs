namespace Objects
{
    public class CorrespondenceReadDto
    {
        public int id { get; set; }
        public int Template { get; set; }
        public Correspondence? Doc { get; set; }
        public int filetype { get; set; }
        public User? user { get; set; }
    }
}
