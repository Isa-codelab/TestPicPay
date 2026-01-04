using TestPicPay.Models;

public interface IAuthenticate{
    
    Task<User?> AuthenticateAsync(string email, string pwd );

    Task<bool> UserExists(string email);
    public string GenerateToken( int id, string email);
}