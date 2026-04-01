using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LoanManagementApi2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        private int GetUserId()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdStr!);
        }

        [HttpPost("ApplyLoan")]
        public async Task<IActionResult> ApplyLoan(ApplyLoanDto applyLoanDto)
        {
            var result = await _customerService.ApplyLoanAsync(GetUserId(), applyLoanDto);
            if (!result) return BadRequest(new { Message = "Could not apply for loan. User might not be an approved customer." });
            return Ok(new { Message = "Loan applied successfully." });
        }

        [HttpGet("LoanRequests")]
        public async Task<IActionResult> GetLoanRequests()
        {
            var requests = await _customerService.GetLoanRequestsAsync(GetUserId());
            return Ok(requests);
        }

        [HttpPost("HelpReport")]
        public async Task<IActionResult> AddHelpReport(HelpReportDto dto)
        {
            var result = await _customerService.AddHelpReportAsync(GetUserId(), dto);
            if (!result) return BadRequest(new { Message = "Failed to add help report." });
            return Ok(new { Message = "Help report submitted successfully." });
        }

        [HttpPost("Feedback")]
        public async Task<IActionResult> AddFeedback(AddFeedbackDto dto)
        {
            var result = await _customerService.AddFeedbackAsync(GetUserId(), dto);
            if (!result) return BadRequest(new { Message = "Failed to add feedback." });
            return Ok(new { Message = "Feedback submitted successfully." });
        }
    }
}
