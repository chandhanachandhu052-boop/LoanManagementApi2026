using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Models;
using LoanManagementApi2026.Repository;

namespace LoanManagementApi2026.Service
{
    public class AdminServiceImpl : IAdminService
    {
        private readonly IAdminRepository _repository;

        public AdminServiceImpl(IAdminRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> AddFeedbackQuestionAsync(CreateFeedbackQuestionDto dto) => await _repository.AddFeedbackQuestionAsync(dto);
        public async Task<bool> ApproveCustomerAsync(int userId) => await _repository.ApproveCustomerAsync(userId);
        public async Task<bool> ApproveOfficerAsync(int userId) => await _repository.ApproveOfficerAsync(userId);
        public async Task<bool> AssignBackgroundVerificationAsync(AssignVerificationDto dto) => await _repository.AssignBackgroundVerificationAsync(dto);
        public async Task<bool> AssignLoanVerificationAsync(AssignVerificationDto dto) => await _repository.AssignLoanVerificationAsync(dto);
        public async Task<IEnumerable<BackgroundVerification>> GetBackgroundVerificationsAsync() => await _repository.GetBackgroundVerificationsAsync();
        public async Task<IEnumerable<Feedback>> GetCustomerFeedbacksAsync() => await _repository.GetCustomerFeedbacksAsync();
        public async Task<IEnumerable<Customer>> GetCustomersAsync() => await _repository.GetCustomersAsync();
        public async Task<IEnumerable<FeedbackQuestion>> GetFeedbackQuestionsAsync() => await _repository.GetFeedbackQuestionsAsync();
        public async Task<IEnumerable<HelpReport>> GetHelpReportsAsync() => await _repository.GetHelpReportsAsync();
        public async Task<IEnumerable<LoanRequest>> GetLoanRequestsAsync() => await _repository.GetLoanRequestsAsync();
        public async Task<IEnumerable<LoanVerification>> GetLoanVerificationsAsync() => await _repository.GetLoanVerificationsAsync();
        public async Task<IEnumerable<LoanOfficer>> GetOfficersAsync() => await _repository.GetOfficersAsync();
        public async Task<bool> UpdateHelpReportAsync(int reportId, string status) => await _repository.UpdateHelpReportAsync(reportId, status);
    }
}
