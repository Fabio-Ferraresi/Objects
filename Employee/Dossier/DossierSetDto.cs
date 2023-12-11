using Objects;

namespace Objects
{
    public class DossierSetDto
    {
        public  Employee? Employee { get; set; }
        public Correspondence? doc { get; set; }
        public Account? Account { get; set; }
        public User? user { get; set; }
    }
}
