using Microsoft.AspNetCore.Identity;

namespace Auth_Login___Protect.Interfaces
{
    public interface IRole
    {
        Task<IdentityRole> CreateRole(string roleName);
        
        Task<IdentityResult> AssignRole(ApplicationUser user, string roleName);
    }
}
