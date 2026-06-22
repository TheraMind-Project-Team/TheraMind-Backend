using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAbstraction
{
    public interface ITokenService
    {
        string CreateToken(int userId, string email, string role);
    }
}
