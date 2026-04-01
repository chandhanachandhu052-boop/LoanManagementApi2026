using LoanManagementApi2026.DTOs;

namespace LoanManagementApi2026.Service
{
    public interface ICustomerService
    {
        Task<bool> ApplyLoanAsync(int userId, ApplyLoanDto applyLoanDto);
        Task<IEnumerable<LoanRequestViewDto>> GetLoanRequestsAsync(int userId);
        Task<bool> AddHelpReportAsync(int userId, HelpReportDto helpReportDto);
        Task<bool> AddFeedbackAsync(int userId, AddFeedbackDto feedbackDto);
    }
}
