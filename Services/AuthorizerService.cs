using TestPicPay.Data;

namespace TestPicPay.Services
{
    public class AuthorizerService
    {
        public readonly HttpClient _httpClient;
        public readonly ILogger<AuthorizerService> _logger;

        public AuthorizerService(HttpClient httpClient, ILogger<AuthorizerService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<bool> IsAuthorized()
        {
            try
            {
                var isAuth = await _httpClient.GetAsync(
                     "https://util.devi.tools/api/v2/authorize"
                );

                if (!isAuth.IsSuccessStatusCode)
                {
                    return false;
                }

                var result = await isAuth.Content.ReadFromJsonAsync<AuthorizationResponse>();

                return result?.Message == "Authorized";
            
            }catch( Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar serviço autorizador");
                return false;
            }
            
        }

    }
}

public class AuthorizationResponse
{
    public string Message { get; set; } = null!;
}