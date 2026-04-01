using LoanManagementApi2026.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanManagementApi2026.Repository
{
    public interface ICustomerRepository
    {
        Task<bool> ApplyLoanAsync(int userId, ApplyLoanDto applyLoanDto);
        Task<IEnumerable<LoanRequestViewDto>> GetLoanRequestsAsync(int userId);
        Task<bool> AddHelpReportAsync(int userId, HelpReportDto helpReportDto);
        Task<bool> AddFeedbackAsync(int userId, AddFeedbackDto feedbackDto);
        Task<int?> GetCustomerIdByUserIdAsync(int userId);
    }
}
