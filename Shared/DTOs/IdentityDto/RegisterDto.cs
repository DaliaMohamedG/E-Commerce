using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.IdentityDto
{
    public class RegisterDto
    {
        [EmailAddress]
        public string EmailAddress { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;

    }
}
