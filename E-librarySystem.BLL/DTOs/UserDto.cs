using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_librarySystem.BLL.DTOs
{
    public record UserDto:BaseDto
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }

       
    }
}
