using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Models;

namespace LoanManagementApi2026.Repository
{
    public interface IAdminRepository
    {
        Task<bool> ApproveCustomerAsync(int userId);
        Task<bool> ApproveOfficerAsync(int userId);
        Task<IEnumerable<Customer>> GetCustomersAsync();
        Task<IEnumerable<LoanOfficer>> GetOfficersAsync();
        
        Task<IEnumerable<LoanRequest>> GetLoanRequestsAsync();
        Task<bool> AssignBackgroundVerificationAsync(AssignVerificationDto dto);
        Task<bool> AssignLoanVerificationAsync(AssignVerificationDto dto);

        Task<IEnumerable<BackgroundVerification>> GetBackgroundVerificationsAsync();
        Task<IEnumerable<LoanVerification>> GetLoanVerificationsAsync();

        Task<IEnumerable<HelpReport>> GetHelpReportsAsync();
        Task<bool> UpdateHelpReportAsync(int reportId, string status);

        Task<IEnumerable<FeedbackQuestion>> GetFeedbackQuestionsAsync();
        Task<bool> AddFeedbackQuestionAsync(CreateFeedbackQuestionDto dto);
        Task<IEnumerable<Feedback>> GetCustomerFeedbacksAsync();
    }
}
