using System;
using Microsoft.AspNetCore.Mvc;
using TestPicPay.Services;
using TestPicPay.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace TestPicPay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransferController : ControllerBase
    {
        private readonly TransferService _transfer = null!;

        public TransferController( TransferService transfer)
        {
            _transfer = transfer;
        }

        [Authorize]
        [HttpPost("transfer")]
        public async Task<IActionResult> DoTransfer( [FromBody] TransferRequest req)
        {
            
            var payerId = Guid.Parse( User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            try
            {
                await _transfer.TransferAsync(payerId, req.payeeId, req.Value);
                return Ok("Transferência realizada com sucesso");
            }
            catch ( Exception ex)
            {
                return BadRequest( new { message = ex.Message });
            }
        }
    }
}