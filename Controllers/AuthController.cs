using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TestPicPay.Data;
using TestPicPay.DTOs;

namespace TestPicPay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly IAuthenticate _authenticate;

        public AuthController( AppDbContext appDbContext, IAuthenticate authenticate)
        {
            _appDbContext = appDbContext;
            _authenticate = authenticate;
        }

        [HttpPost("login")]
        public async Task<IActionResult> AuthLogin(LoginRequest req)
        {
            var userLogged = await _authenticate.AuthenticateAsync( req.Email, req.Password);
            if ( userLogged == null)
            {
                return Unauthorized("Invalid credentials");
            }

            var token = _authenticate.GenerateToken(userLogged.Id, userLogged.Email);
            return Ok(new { token});
        }
    }
}