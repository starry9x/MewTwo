using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Koda.Services
{
    public class Email
    {
        private readonly IConfiguration _cfg;
        public Email(IConfiguration cfg) => _cfg = cfg;

        public async Task SendPinAsync(string to, string pin)
        {
            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress("Koda AI Assistant", _cfg["Email:From"]));
            msg.To.Add(MailboxAddress.Parse(to));
            msg.Subject = "Your Koda verification code";
            msg.Body = new TextPart("html")
            {
                Text = $"<p>Your verification code is:</p><h2>{pin}</h2><p>It expires in 10 minutes.</p>"
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(_cfg["Email:Host"], int.Parse(_cfg["Email:Port"]!), SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_cfg["Email:User"], _cfg["Email:Key"]);
            await client.SendAsync(msg);
            await client.DisconnectAsync(true);
        }
    }
}
