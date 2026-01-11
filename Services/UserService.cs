using TestPicPay.Utils;
using TestPicPay.Models;
using TestPicPay.Data;
using Microsoft.EntityFrameworkCore;
namespace TestPicPay.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateUserAsync(CreateUserDto dto)
        {
           //validações
           if(!DocumentValidator.IsValid(dto.Document))
            {
                throw new ArgumentException("Invalid document.");
            }

           if(dto.Type != UserType.common && dto.Type != UserType.merchant)
            {
                throw new ArgumentException("Invalid user type.");
            }

           if( await _context.User.AnyAsync(u => u.Document == dto.Document))
            {
                 throw new ArgumentException("Document already in use.");
            }

           if(await _context.User.AnyAsync(u => u.Email == dto.Email))
            {
                throw new ArgumentException("Email already in use.");
            }

              //criação do usuário
            var passwordHash = PasswordHasher.Hash(dto.Password);

            var user = new User(
                dto.Name,
                dto.Email,
                passwordHash,
                dto.Type,
                dto.Document
            );

            await _context.User.AddAsync(user);
            await _context.SaveChangesAsync();

            return user;

        }

        
    }
}