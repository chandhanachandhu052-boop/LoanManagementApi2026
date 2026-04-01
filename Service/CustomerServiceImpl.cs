using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Repository;

namespace LoanManagementApi2026.Service
{
    public class CustomerServiceImpl : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerServiceImpl(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> ApplyLoanAsync(int userId, ApplyLoanDto applyLoanDto)
        {
            return await _repository.ApplyLoanAsync(userId, applyLoanDto);
        }

        public async Task<bool> AddFeedbackAsync(int userId, AddFeedbackDto feedbackDto)
        {
            return await _repository.AddFeedbackAsync(userId, feedbackDto);
        }

        public async Task<bool> AddHelpReportAsync(int userId, HelpReportDto helpReportDto)
        {
            return await _repository.AddHelpReportAsync(userId, helpReportDto);
        }

        public async Task<IEnumerable<LoanRequestViewDto>> GetLoanRequestsAsync(int userId)
        {
            return await _repository.GetLoanRequestsAsync(userId);
        }
    }
}
