using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Login
    {
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Password { get; set; }

    }
}
