using Auth_Login___Protect.DTOs;

namespace Auth_Login___Protect.Interfaces
{
    public interface IAcountUser
    {
        Task<ApplicationUser> RegisterUser(registerDto registerDto);

        Task<ApplicationUser> LoginUser(loginDto loginDto);

        Task<ApplicationUser> GetUser(string email);

        Task<ApplicationUser> UpdateUser(ApplicationUser user);

    }
}
