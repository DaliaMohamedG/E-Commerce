using Microsoft.AspNetCore.Identity;

namespace Domain.Entities.Identity_Module
{
    public class ApplicationUser : IdentityUser
    {
        public string? DisplayName { get; set; }
        public Address? Address { get; set; }
    }
}
