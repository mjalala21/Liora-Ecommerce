using Liora.Application.DTOs.Payment;
using Liora.Application.Interfaces.Payment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Liora.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        private int GetUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // Initiate Payment
        [HttpPost("initiate")]
        public async Task<IActionResult> InitiatePayment(
            InitiatePaymentDto dto)
        {
            try
            {
                var userId = GetUserId();

                var result = await _paymentService.InitiatePaymentAsync(
                    userId, dto);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // Verify Payment
        [HttpPost("verify")]
        public async Task<IActionResult> VerifyPayment(
            VerifyPaymentDto dto)
        {
            try
            {
                var userId = GetUserId();

                var result = await _paymentService.VerifyPaymentAsync(
                    userId, dto);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Payment History
        [HttpGet("history/{orderId:int}")]
        public async Task<IActionResult> GetPaymentHistory(int orderId)
        {
            try
            {
                var userId = GetUserId();

                var result = await _paymentService.GetPaymentHistoryAsync(
                    userId, orderId);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
