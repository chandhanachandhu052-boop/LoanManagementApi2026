using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementApi2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("Customers")]
        public async Task<IActionResult> GetCustomers() => Ok(await _adminService.GetCustomersAsync());

        [HttpPut("ApproveCustomer/{userId}")]
        public async Task<IActionResult> ApproveCustomer(int userId)
        {
            var result = await _adminService.ApproveCustomerAsync(userId);
            if (!result) return NotFound(new { Message = "Customer not found or invalid role." });
            return Ok(new { Message = "Customer approved." });
        }

        [HttpGet("Officers")]
        public async Task<IActionResult> GetOfficers() => Ok(await _adminService.GetOfficersAsync());

        [HttpPut("ApproveOfficer/{userId}")]
        public async Task<IActionResult> ApproveOfficer(int userId)
        {
            var result = await _adminService.ApproveOfficerAsync(userId);
            if (!result) return NotFound(new { Message = "Officer not found or invalid role." });
            return Ok(new { Message = "Officer approved." });
        }

        [HttpGet("LoanRequests")]
        public async Task<IActionResult> GetLoanRequests() => Ok(await _adminService.GetLoanRequestsAsync());

        [HttpPost("AssignBackgroundVerification")]
        public async Task<IActionResult> AssignBackgroundVerification(AssignVerificationDto dto)
        {
            var result = await _adminService.AssignBackgroundVerificationAsync(dto);
            if (!result) return BadRequest(new { Message = "Assignment failed." });
            return Ok(new { Message = "Background verification assigned successfully." });
        }

        [HttpPost("AssignLoanVerification")]
        public async Task<IActionResult> AssignLoanVerification(AssignVerificationDto dto)
        {
            var result = await _adminService.AssignLoanVerificationAsync(dto);
            if (!result) return BadRequest(new { Message = "Assignment failed." });
            return Ok(new { Message = "Loan verification assigned successfully." });
        }

        [HttpGet("BackgroundVerifications")]
        public async Task<IActionResult> GetBackgroundVerifications() => Ok(await _adminService.GetBackgroundVerificationsAsync());

        [HttpGet("LoanVerifications")]
        public async Task<IActionResult> GetLoanVerifications() => Ok(await _adminService.GetLoanVerificationsAsync());

        [HttpGet("HelpReports")]
        public async Task<IActionResult> GetHelpReports() => Ok(await _adminService.GetHelpReportsAsync());

        [HttpPut("HelpReport/{reportId}")]
        public async Task<IActionResult> UpdateHelpReport(int reportId, UpdateHelpReportDto dto)
        {
            var result = await _adminService.UpdateHelpReportAsync(reportId, dto.Status);
            if (!result) return NotFound(new { Message = "Help report not found." });
            return Ok(new { Message = "Help report updated." });
        }

        [HttpGet("FeedbackQuestions")]
        public async Task<IActionResult> GetFeedbackQuestions() => Ok(await _adminService.GetFeedbackQuestionsAsync());

        [HttpPost("FeedbackQuestion")]
        public async Task<IActionResult> AddFeedbackQuestion(CreateFeedbackQuestionDto dto)
        {
            await _adminService.AddFeedbackQuestionAsync(dto);
            return Ok(new { Message = "Question added." });
        }

        [HttpGet("CustomerFeedbacks")]
        public async Task<IActionResult> GetCustomerFeedbacks() => Ok(await _adminService.GetCustomerFeedbacksAsync());
    }
}
