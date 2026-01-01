

using TestPicPay.Utils;

namespace TestPicPay.Models
{
    public class User
    {
        public Guid Id {get; set;}
        public string FullName { get; set; } = null!;
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public decimal Balance { get; set; }

        public UserType Type { get; private set; }
        public string Document { get; private set; }

        private User(){} // EF Core constructor


        public User(string fullName, string email, string passwordHash, UserType type, string document)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            Email = email;
            PasswordHash = passwordHash;
            Type = type;
            Document = document;
            Balance = 0m;
        }
    }

}


//Nome Completo, CPF, e-mail e Senha
/*
Para ambos tipos de usuário, precisamos do Nome Completo, CPF, e-mail e Senha. CPF/CNPJ e e-mails devem ser únicos no sistema. 
Sendo assim, seu sistema deve permitir apenas um cadastro com o mesmo CPF ou endereço de e-mail;
*/
public enum UserType
{
    common = 1,
    merchant =2

}