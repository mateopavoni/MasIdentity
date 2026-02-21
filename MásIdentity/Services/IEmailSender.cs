namespace MásIdentity.Services
{
    public interface IEmailSender
    {
        // Método estándar para enviar correos de forma asíncrona
        Task SendEmailAsync(string email, string subject, string htmlMessage);
    }
}