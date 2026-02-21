using Microsoft.Extensions.Options; // Importante agregar este using
using System.Net;
using System.Net.Mail;
using MásIdentity.Models; // Para acceder a tu clase EmailSettings

namespace MásIdentity.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _emailSettings;

        // Inyectamos IOptions tipado con tu clase
        public EmailSender(IOptions<EmailSettings> options)
        {
            // Extraemos los valores de configuración directamente
            _emailSettings = options.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var mailMessage = new MailMessage
            {
                // Usamos Username como el correo remitente
                From = new MailAddress(_emailSettings.Username),
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true
            };

            mailMessage.To.Add(email);

            // Pasamos los valores tipados directamente sin necesidad de parsear
            using var smtpClient = new SmtpClient(_emailSettings.Host)
            {
                Port = _emailSettings.Port,
                Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password),
                EnableSsl = _emailSettings.EnableSSL
            };

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}