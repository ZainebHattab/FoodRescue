using System.Security.Claims;
using System.Text;
using FoodRescue.web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FoodRescue.web.Api
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthApiController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly IConfiguration _config;

        public AuthApiController(UserManager<ApplicationUser> users, IConfiguration config)
        {
            _users = users;
            _config = config;
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            var user = await _users.FindByEmailAsync(request.Email);

            // Same answer for "unknown email" and "wrong password", so the API does not reveal which emails exist
            if (user == null || !await _users.CheckPasswordAsync(user, request.Password))
            {
                return Unauthorized();
            }

            var roles = await _users.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? "")
            };
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var minutes = _config.GetValue<int?>("Jwt:ExpiresMinutes") ?? 60;
            var expires = DateTime.UtcNow.AddMinutes(minutes);

            // Exactly the same key and byte conversion as the validation in Program.cs
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                Expires = expires,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(descriptor);

            return Ok(new LoginResponseDto
            {
                Token = token,
                ExpiresAtUtc = expires,
                Email = user.Email ?? "",
                Roles = roles.ToList()
            });
        }
    }
}