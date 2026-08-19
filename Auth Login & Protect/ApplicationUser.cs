using Microsoft.AspNetCore.Identity;

namespace Auth_Login___Protect
{
    public class ApplicationUser : IdentityUser
    {
        public int? OTP { get; set; }
        public Profile Profile { get; set; }
        public DateTime? otpCodeExpireDate { get; set; }
    }
}
