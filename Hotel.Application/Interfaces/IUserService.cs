using Hotel.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterAsync(RegisterUserDto dto);
        Task<string> LoginAsync(LoginUserDto dto);
        Task<UserResponseDto?> GetByIdAsync(Guid id);
        Task<List<UserResponseDto>> GetAllAsync();
    }
}
