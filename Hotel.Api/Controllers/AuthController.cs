using Hotel.Application.DTOs.Users;
using Hotel.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Api.Controllers
{
    /// <summary>
    /// Inscription et connexion. Seul contrôleur accessible sans jeton JWT.
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        // POST api/auth/signup
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] RegisterUserDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var user = await _userService.RegisterAsync(dto);
                return CreatedAtAction(nameof(UsersController.GetById), "Users", new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var token = await _userService.LoginAsync(dto);
                return Ok(new { Token = token });
            }
            catch (Exception)
            {
                // Message volontairement générique : ne pas révéler si l'email existe
                return Unauthorized(new { Message = "Email ou mot de passe invalide." });
            }
        }
    }
}
