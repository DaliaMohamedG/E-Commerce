using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.IdentityDto
{
    public class LoginDto
    {
        [EmailAddress]
        public string EmailAddress { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
