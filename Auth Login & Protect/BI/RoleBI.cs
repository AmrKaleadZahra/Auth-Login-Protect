using Auth_Login___Protect.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Auth_Login___Protect.BI
{
    public class RoleBI
    {
        IRole _role;
        IAcountUser _user;

        public RoleBI(IRole role,IAcountUser acountUser)
        {
            _role = role;
            _user = acountUser;
        }

        public async Task<IdentityRole> CreateRoleAsync(string roleName)
        {
            if(roleName == null)   return null;
            var res = await _role.CreateRole(roleName);
            return res;
        }

        public async Task<IdentityResult> AssignRoleAsync(string email, string roleName)
        {
            if(email == null) return null;

            var user = await _user.GetUser(email);
            if(user == null) return null;
            return await _role.AssignRole(user, roleName);
        }
    }
}
