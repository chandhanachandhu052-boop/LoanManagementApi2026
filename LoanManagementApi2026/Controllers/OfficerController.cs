using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoanManagementApi2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Officer")]
    public class OfficerController : ControllerBase
    {
        private readonly IOfficerService _officerService;

        public OfficerController(IOfficerService officerService)
        {
            _officerService = officerService;
        }

        private int GetUserId()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdStr!);
        }

        [HttpGet("AssignedBackgroundVerifications")]
        public async Task<IActionResult> GetBackgroundVerifications()
        {
            return Ok(await _officerService.GetBackgroundVerificationsAsync(GetUserId()));
        }

        [HttpGet("AssignedLoanVerifications")]
        public async Task<IActionResult> GetLoanVerifications()
        {
            return Ok(await _officerService.GetLoanVerificationsAsync(GetUserId()));
        }

        [HttpPut("UpdateBackgroundVerification/{id}")]
        public async Task<IActionResult> UpdateBackgroundVerification(int id, UpdateVerificationStatusDto dto)
        {
            var result = await _officerService.UpdateBackgroundVerificationAsync(id, GetUserId(), dto);
            if (!result) return BadRequest(new { Message = "Failed to update background verification." });
            return Ok(new { Message = "Background verification updated successfully." });
        }

        [HttpPut("UpdateLoanVerification/{id}")]
        public async Task<IActionResult> UpdateLoanVerification(int id, UpdateVerificationStatusDto dto)
        {
            var result = await _officerService.UpdateLoanVerificationAsync(id, GetUserId(), dto);
            if (!result) return BadRequest(new { Message = "Failed to update loan verification." });
            return Ok(new { Message = "Loan verification updated successfully." });
        }
    }
}
