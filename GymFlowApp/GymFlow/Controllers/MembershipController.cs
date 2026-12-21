using System.Security.Claims;
using GymFlow.BLL;
using GymFlow.BLL.DTOs;
using GymFlow.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.Controllers
{
    [ApiController]
    [Route("api/memberships")]
    [Authorize(Policy = "MemberOnly")]
    public class MembershipController : ControllerBase
    {
        private readonly IMembershipService _memberships;
        public MembershipController(IMembershipService memberships) => _memberships = memberships;

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        public async Task<IActionResult> Purchase(PurchaseMembershipDto dto) =>
            StatusCode(201, await _memberships.PurchaseAsync(UserId, dto));

        [HttpGet("my")]
        public async Task<IActionResult> My() =>
            Ok(await _memberships.GetMyAsync(UserId)
               ?? throw new AppException(404, "No membership found."));
    }
}
