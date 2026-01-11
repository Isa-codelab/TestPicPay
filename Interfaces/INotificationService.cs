using TestPicPay.Models;

namespace TestPicPay.Services
{
    public interface INotificatioService
    {
        Task NotifyAsync(User payee, decimal value);
    }
}