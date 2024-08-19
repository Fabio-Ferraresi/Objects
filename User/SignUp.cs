using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class SignUp
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string VerifyPassword { get; set; }
        public string? AccessCode { get; set; }
        public string Name { get; set; }
        public DateOnly DateofBirth { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
    }
}
