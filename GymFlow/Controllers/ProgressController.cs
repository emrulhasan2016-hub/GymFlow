using GymFlow.BLL.DTOs;
using GymFlow.BLL.Services;
using GymFlow.Guard;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.Controllers
{
    [Route("api/progress")]
    [ApiController]
    [RoleAuthorizer("Member")]
    public class ProgressController : ControllerBase
    {
        private readonly IProgressService _progressService;

        public ProgressController(IProgressService progressService)
        {
            _progressService = progressService;
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateProgressDto dto)
        {
            var memberId = Guid.Parse(HttpContext.Session.GetString("userId")!);
            var log = await _progressService.AddLog(memberId, dto);
            return Ok(new { message = "Progress log added.", data = log });
        }

        [HttpGet]
        public async Task<IActionResult> GetHistory()
        {
            var memberId = Guid.Parse(HttpContext.Session.GetString("userId")!);
            var history = await _progressService.GetHistory(memberId);
            return Ok(history);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var memberId = Guid.Parse(HttpContext.Session.GetString("userId")!);
            var summary = await _progressService.GetSummary(memberId);
            return Ok(summary);
        }
    }
}
