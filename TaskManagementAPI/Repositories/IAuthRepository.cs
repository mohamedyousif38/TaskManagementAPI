using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories
{
    public interface IAuthRepository
    {
        Task<bool> UserExists(string username);
        Task<User> Register(UserRegisterDto dto);
        Task<string?> Login(UserLoginDto dto);
    }
}
