using TestPicPay.Models;

namespace TestPicPay.Services
{
    public interface INotificatioService
    {
        Task NotifyAsync(User user, string message);
    }
}