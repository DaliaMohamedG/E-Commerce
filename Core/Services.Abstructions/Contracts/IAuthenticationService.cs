using Shared.DTOs.IdentityDto;

namespace Services.Abstructions.Contracts
{
    public interface IAuthenticationService
    {
        Task<UserDro> LoginAsync(LoginDto loginDto);
        Task<UserDro> RegisterAsync(RegisterDto registerDto);
    }
}
