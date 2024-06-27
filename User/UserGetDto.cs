using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class UserGetDto
    {
        public int Id { get; set; }
        public Company? Company { get; set; }
        public PersonSetDto? Person { get; set; }
        public string? UserName { get; set; }
        public User? user { get; set; }
        public int Redis { get; set; }

    }
}
