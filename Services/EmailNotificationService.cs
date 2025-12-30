using TestPicPay.Models;

namespace TestPicPay.Services
{
    public class EmailNotificationService : INotificatioService
    {
        public Task NotifyAsync(User user, string message)
        {
            // Lógica para enviar notificação por e-mail
            Console.WriteLine($"Enviando e-mail para {user.Email}: {message}");
            return Task.CompletedTask;
        }
    }
}