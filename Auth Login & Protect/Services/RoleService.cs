using Auth_Login___Protect.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualBasic;

namespace Auth_Login___Protect.Services
{
    public class RoleService : IRole
    {
        RoleManager<IdentityRole> _roleManager;
        TestDbContext _context;
        UserManager<ApplicationUser> _userManager;
        public RoleService(RoleManager<IdentityRole> roleManager,TestDbContext context
                            , UserManager<ApplicationUser> userManager) 
        {
            _roleManager = roleManager;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IdentityResult> AssignRole(ApplicationUser user, string roleName)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var res = await _userManager.GetRolesAsync(user);                   
                    if (res.Contains(roleName))
                        return null;
                    var res2 = await _userManager.AddToRoleAsync(user, roleName);
                    await transaction.CommitAsync();
                    return res2;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception("Can not assign Role For this user");
                }
            }
        }

        public async Task<IdentityRole> CreateRole(string roleName)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    if (await _roleManager.RoleExistsAsync(roleName))
                        return null;
                    IdentityRole role = new IdentityRole(roleName);
                    await _roleManager.CreateAsync(role);
                    transaction.Commit();
                    return role;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Can not Create new Role");
                }
            }
        }
    }
}
