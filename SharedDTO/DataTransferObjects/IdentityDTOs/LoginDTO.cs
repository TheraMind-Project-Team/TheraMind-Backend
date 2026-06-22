using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects.IdentityDTOs
{
    public class LoginDTO
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
