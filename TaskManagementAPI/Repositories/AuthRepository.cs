using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbcontext _context;
        private readonly IConfiguration _config;

        public AuthRepository(AppDbcontext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        public async Task<bool> UserExists(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username == username.ToLower());
        }
        public async Task<User> Register(UserRegisterDto dto)
        {
            CreatePasswordHash(dto.Password, out byte[] hash, out byte[] salt);

            var user = new User
            {
                Username = dto.Username.ToLower(),
                PasswordHash = hash,
                PasswordSalt = salt,

            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<string?> Login(UserLoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username.ToLower());
            if (user == null || !verifypassword(dto.Password,user.PasswordHash,user.PasswordSalt))
                return null;
            return GenerateToken(user);

        }
        private void CreatePasswordHash(string Password, out byte[] hash, out byte[] salt)
        {
            using var hmac = new System.Security.Cryptography.HMACSHA512();
            salt = hmac.Key;
            hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(Password));
        }
        private bool verifypassword(string Password, byte[] hash, byte[] salt)
        {
            using var hmac = new System.Security.Cryptography.HMACSHA512(salt);
            var ComputedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(Password));
            return ComputedHash.SequenceEqual(hash);
        }
        private string GenerateToken(User user)
        {
            var Claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Username)

            };

            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]!));
            var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                claims: Claims,
                // expires: DateTime.Now.AddDays(1),
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds


            );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }

          

    }
}
        
