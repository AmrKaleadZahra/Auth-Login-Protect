using Auth_Login___Protect.DTOs;
using Auth_Login___Protect.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Auth_Login___Protect.Services
{
    public class AccountService : IAcountUser
    {
        TestDbContext _context;
        SignInManager<ApplicationUser> _signInManager;
        UserManager<ApplicationUser> _userManager;
        RoleManager<IdentityRole> _roleManager;

        public AccountService(TestDbContext context, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<ApplicationUser> LoginUser(loginDto loginDto)
        {
            var user = await GetUser(loginDto.Email);
            if (user == null)
                throw new ArgumentNullException("Can not found this user");
            using (var tranaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, true);
                    if (result.Succeeded)
                    {
                        tranaction.Commit();
                        return user;
                    }
                    throw new ArgumentNullException("Password is not correct");
                }
                catch (Exception ex)
                {
                    await tranaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }
            }

        }

        public async Task<ApplicationUser> GetUser(string email)
        {
            if (email == null)
                throw new ArgumentNullException(nameof(email));

            var result = await _context.Users.SingleOrDefaultAsync(e => e.Email == email);

            if (result == null)
                throw new ArgumentNullException($"Not Found this user with this id: {email}");

            return result;
        }

        public async Task<ApplicationUser> RegisterUser(registerDto registerDto)
        {
            ApplicationUser user = new ApplicationUser

            {
                UserName = registerDto.Email,
                Email = registerDto.Email,
            };

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var result = await _userManager.CreateAsync(user, registerDto.Password);
                    if (result.Succeeded)
                    {
                        if (_roleManager.RoleExistsAsync("User").Result)
                            await _userManager.AddToRoleAsync(user, "User");
                        transaction.Commit();
                        return user;
                    }
                    throw new ArgumentNullException("Can not create this user");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task<ApplicationUser> UpdateUser(ApplicationUser user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        transaction.Commit();
                        return user;
                    }
                    throw new ArgumentNullException("Can not update this user");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }
            }
            
        }

        
    }
       
}
      


