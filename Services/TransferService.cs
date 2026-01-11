using TestPicPay.Data;

namespace TestPicPay.Services
{
    public class TransferService
    {
        public readonly AppDbContext _appDbContext;
        public readonly INotificatioService _notificationService;

        public readonly AuthorizerService _authorizerService = null!;


        public TransferService( AppDbContext appDbContext, INotificatioService notificationService, AuthorizerService authorizerService)
        {
            _appDbContext = appDbContext;
            _notificationService = notificationService;
            _authorizerService = authorizerService;
        }

        public async Task TransferAsync( Guid payerId, Guid payeeId, decimal value)
        {
            // buscar os ids
            var payer = await _appDbContext.User.FindAsync(payerId);
            var payee = await _appDbContext.User.FindAsync(payeeId);

            if ( payer == null || payee == null)
            {
                throw new Exception("Payer or Payee not found.");
            }

            //ver se é lojista
            if (payer.Type == UserType.merchant)
                throw new Exception("Lojistas não podem enviar dinheiro");

            //checar se tem saldo suficiente 
            if(payer.Balance < value)
                throw new Exception("Você não possui saldo suficiente");

            var checkAuthorizer = _authorizerService.IsAuthorized().Result;
            if (!checkAuthorizer)
                throw new Exception("Transação não autorizada pelo serviço autorizador");

            //comçar transação 
            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            try
            {
                //diminuir o saldo do pagador
                payer.Balance -= value;
                await _appDbContext.SaveChangesAsync();

                //aumentar o saldo do recebedor
                payee.Balance += value;
                await _appDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch ( Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }

            //xhamndo a notificação
            _ = Task.Run(() => _notificationService.NotifyAsync(payee, value));
           
        }
    }
}