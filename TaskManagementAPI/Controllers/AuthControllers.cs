using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Repositories;

namespace TaskManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepo;

        public AuthController(IAuthRepository authRepo)
        {
            _authRepo = authRepo;
        }

        [HttpPost("register")]

        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            if (await _authRepo.UserExists(dto.Username))
                return BadRequest("اسم المستخدم موجود با الفعل");

            var user = await _authRepo.Register(dto);
            return Ok(new { user.Id, user.Username });
        }
        [HttpPost("login")]
        public async Task<IActionResult> login(UserLoginDto dto)
        {
            var token = await _authRepo.Login(dto);

            if (token == null)
                return Unauthorized("اسم المستخدم او كلمة المرور غير صحيحة");

            return Ok(new { token });
        }
    }
        

        
    
}
