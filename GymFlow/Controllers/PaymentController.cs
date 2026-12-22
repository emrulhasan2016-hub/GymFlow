using GymFlow.BLL.Services;
using GymFlow.Guard;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.Controllers
{
    [Route("api/payments")]
    [ApiController]
    [RoleAuthorizer("Member")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMy()
        {
            var userId = Guid.Parse(HttpContext.Session.GetString("userId")!);
            var payments = await _paymentService.GetMyPayments(userId);
            return Ok(payments);
        }
    }
}
