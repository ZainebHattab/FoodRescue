using System.ComponentModel.DataAnnotations;

namespace FoodRescue.web.Api
{
    public class LoginRequestDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = "";
        public DateTime ExpiresAtUtc { get; set; }
        public string Email { get; set; } = "";
        public List<string> Roles { get; set; } = new();
    }
}