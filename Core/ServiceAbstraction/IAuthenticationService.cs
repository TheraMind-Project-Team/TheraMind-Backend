using SharedDTO.DataTransferObjects;
using SharedDTO.DataTransferObjects.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAbstraction
{
    public interface IAuthenticationService
    {
        Task<UserDTO> RegisterAsync(RegisterDTO dto);
        Task<UserDTO> LoginAsync(LoginDTO dto);
    }
}
