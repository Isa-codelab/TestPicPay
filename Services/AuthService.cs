using TestPicPay.Utils;
using TestPicPay.Data;
using Microsoft.EntityFrameworkCore;
using TestPicPay.DTOs;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using TestPicPay.Models;

namespace TestPicPay.Services
{
    public class AuthService : IAuthenticate
    {
        public readonly AppDbContext _appDbContext;
        private readonly IConfiguration _configuration;
        public AuthService( AppDbContext appDbContext, IConfiguration configuration)
        {
            _appDbContext = appDbContext;
            _configuration = configuration;
        }


        public async Task<User?> AuthenticateAsync( string email, string pwd)
        {
           var userFind = await _appDbContext.User.FirstOrDefaultAsync( u => u.Email == email);
            if ( userFind == null)
            {
                return null;
            }
                
            var isPwdValid = PasswordHasher.Verify(pwd, userFind.PasswordHash);
            if (!isPwdValid)
            {
                return null;
            }

            return userFind;
        }

        public async Task<bool> UserExists(string email){
            var userFind = await _appDbContext.User.FirstOrDefaultAsync( u => u.Email == email);
            if ( userFind == null)
            {
                return false;
            }
            return true;
        }

        public string GenerateToken( Guid id, string email)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),

                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            var jwtKey = _configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(jwtKey))
            {
                throw new InvalidOperationException("JWT key is not configured.");
            }
            var privateKey = new SymmetricSecurityKey( System.Text.Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials( privateKey, SecurityAlgorithms.HmacSha256);

            var expiration = DateTime.UtcNow.AddMinutes(10);

            JwtSecurityToken token =  new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }    
    }
}