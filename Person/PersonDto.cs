using Objects;

namespace Objects
{
    public class PersonDto
    {
        public int Employeeid { get; set; }
        public int Personid { get; set; }       
        public int PersonInfo { get; set; }
        public User? user { get; set; }
        public Dictionary<int,object>? Persmission { get; set; }
        public int Redis { get; set; }

    }
}
