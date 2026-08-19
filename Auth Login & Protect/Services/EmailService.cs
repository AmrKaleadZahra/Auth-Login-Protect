using Auth_Login___Protect.DTOs;
using Auth_Login___Protect.Interfaces;
using Microsoft.Extensions.Options;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace Auth_Login___Protect.Services
{
    public class EmailService : IEmail
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(
                new MailboxAddress(_emailSettings.DisplayName
                                    ,_emailSettings.From));

            email.To.Add(MailboxAddress.Parse(to));

            email.Subject = subject;

            email.Body = new BodyBuilder
            {
                HtmlBody = body,
            }.ToMessageBody();

            var stmpClient = new SmtpClient();

            try
            {
                await stmpClient.ConnectAsync(_emailSettings.Host, _emailSettings.Port, true);
                await stmpClient.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
                await stmpClient.SendAsync(email);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                stmpClient.Disconnect(true);
                stmpClient.Dispose();
            }

        }

        public string GenerateEmailBody(string userName,int otp)
        {
            return $@"
                <html>
                    <body>
                        <h1>Welcome, {userName}!</h1>
                        <h3>Your OTP is: {otp}</h3>
                        <h4>This epires in 10 mins.</h4>
                        <h4>Please use this OTP to complete your registration process.</h4>
                        <p>Thank you for registering with our application. We're excited to have you on board!</p>
                        <p>Best regards,<br/>The Team</p>
                    </body>
                </html>";
        }
    }
}
