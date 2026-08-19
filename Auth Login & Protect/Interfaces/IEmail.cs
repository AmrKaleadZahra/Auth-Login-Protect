namespace Auth_Login___Protect.Interfaces
{
    public interface IEmail
    {
        Task SendEmailAsync(string to,string subject,string body);

        string GenerateEmailBody(string userName, int otp);
    }
}
