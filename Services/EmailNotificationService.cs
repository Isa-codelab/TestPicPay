using TestPicPay.Models;

namespace TestPicPay.Services
{
    public class EmailNotificationService : INotificatioService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<EmailNotificationService> _logger;

        public EmailNotificationService(HttpClient httpClient, ILogger<EmailNotificationService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }
        public async Task NotifyAsync(User payee, decimal value)
        {
            var payload = new
            {
                to = payee.Email,
                subject = "Você recebeu um pagamento!",
                body = $"Olá {payee.FullName}, você recebeu um pagamento de {value:C} em sua conta."
            };

            try
            {
                await _httpClient.PostAsJsonAsync(
                    "https://util.devi.tools/api/v1/notify",
                    payload
                );
            }catch( Exception ex)
            {
                //logando
                _logger.LogWarning(
                    ex,
                    "Falha ao enviar notificação para o usuário {UserId}",
                    payee.Id
                );
            } 
        }
    }
}