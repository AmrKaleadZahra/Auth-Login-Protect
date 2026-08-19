using Auth_Login___Protect.DTOs;
using Auth_Login___Protect.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;
using System.Threading.Tasks;

namespace Auth_Login___Protect.BI
{
    public class AccountBI
    {


        IAcountUser _account;
        IEmail _email;
        JwtTokenService _jwtTokenService;

        public AccountBI(IAcountUser account, IEmail email, JwtTokenService jwtTokenService)
        {
            _account = account;
            _email = email;
            _jwtTokenService = jwtTokenService;
        }


        public static bool IsvalidInfo(registerDto registerDto)
        {
            if (registerDto == null)
                return false;

            if (registerDto.Email == null) return false;

            if (registerDto.Password == null || registerDto.ConfirmPassword == null) return false;

            if (registerDto.Password != registerDto.ConfirmPassword) return false;

            return true;
        }

        public static bool IsvalidInfo(ConfirmationDto confirmationDto)
        {
            if (confirmationDto == null)
                return false;
            if (confirmationDto.Email == null) return false;
            if (confirmationDto.OTP <= 0) return false;
            return true;
        }

        public static bool IsvalidInfo(loginDto loginDto)
        {
            if (loginDto == null)
                return false;

            if (loginDto.Email == null) return false;

            if (loginDto.Password == null) return false;
            return true;
        }


        public async Task<ApplicationUser> SignUpAsync(registerDto registerDto)
        {
            if (!IsvalidInfo(registerDto)) return null;

            var user = await _account.RegisterUser(registerDto);

            if (user == null) return null;

            int otp = await setuoOTP(user);

            await SentToEmailAsync(user?.Email, "Welcome to our application", user?.UserName,otp);

            return user;

        }

        private async Task<int> setuoOTP(ApplicationUser user)
        {
            int otp = new Random().Next(100000, 9999999);
            user.OTP = otp;
            user.otpCodeExpireDate = DateTime.UtcNow.AddMinutes(10);
            await _account.UpdateUser(user);
            return otp;
        }

        public async Task<ApplicationUser> LoginAsync(loginDto loginDto)
        {
            if (!IsvalidInfo(loginDto)) return null;

            return await _account.LoginUser(loginDto);
        }

        public async Task SentToEmailAsync(string to, string subject, string username,int otp)
        {
            
            var body = _email.GenerateEmailBody(username, otp);
            await _email.SendEmailAsync(to, subject, body);
        }

        public async Task<string> GenerateTokenAsync(ApplicationUser user)
        {
            return await _jwtTokenService.GenerateTokenAsync(user);
        }

        public async Task<string> ConfirmEmailAsync(ConfirmationDto confirmationDto)
        {
            if (!IsvalidInfo(confirmationDto)) return null;
            var user = await _account.GetUser(confirmationDto.Email);
            if (user == null) return null;
            if (user.OTP != confirmationDto.OTP) return null;
            if (user.otpCodeExpireDate < DateTime.UtcNow)
                return null;
            user.EmailConfirmed = true;
            await _account.UpdateUser(user);
            return await GenerateTokenAsync(user);
        }
    }
}
