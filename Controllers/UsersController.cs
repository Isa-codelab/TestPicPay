using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TestPicPay.Data;
using TestPicPay.Services;
namespace TestPicPay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
       
        private readonly AppDbContext _appDbContext;
        private readonly UserService _userService;

        public UsersController( AppDbContext appDbContext, UserService userService)
        {
           
            _appDbContext = appDbContext;
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> AddUser( [FromBody] CreateUserDto dto)
        {
           var createUser = _userService.CreateUserAsync(dto);
           return Ok(createUser);
        }

        
       
    }
}