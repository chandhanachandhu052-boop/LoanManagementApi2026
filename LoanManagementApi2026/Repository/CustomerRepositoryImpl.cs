using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementApi2026.Repository
{
    public class CustomerRepositoryImpl : ICustomerRepository
    {
        private readonly Lmsv2026Context _context;

        public CustomerRepositoryImpl(Lmsv2026Context context)
        {
            _context = context;
        }

        public async Task<int?> GetCustomerIdByUserIdAsync(int userId)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == userId);
            return customer?.CustomerId;
        }

        public async Task<bool> ApplyLoanAsync(int userId, ApplyLoanDto applyLoanDto)
        {
            var customerId = await GetCustomerIdByUserIdAsync(userId);
            if (customerId == null) return false;

            // Interest rate logic placeholder
            decimal interestRate = 8.5m; 
            
            var loan = new Loan
            {
                CustomerId = customerId,
                LoanType = applyLoanDto.LoanType,
                Amount = applyLoanDto.Amount,
                InterestRate = interestRate,
                Duration = applyLoanDto.Duration,
                Status = "Pending",
                CreatedDate = DateTime.UtcNow
            };

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            var loanRequest = new LoanRequest
            {
                LoanId = loan.LoanId,
                Status = "Pending"
            };

            _context.LoanRequests.Add(loanRequest);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<LoanRequestViewDto>> GetLoanRequestsAsync(int userId)
        {
            var customerId = await GetCustomerIdByUserIdAsync(userId);
            if (customerId == null) return new List<LoanRequestViewDto>();

            return await _context.LoanRequests
                .Include(lr => lr.Loan)
                .Where(lr => lr.Loan!.CustomerId == customerId)
                .Select(lr => new LoanRequestViewDto
                {
                    RequestId = lr.RequestId,
                    LoanType = lr.Loan!.LoanType ?? "Unknown",
                    Amount = lr.Loan.Amount ?? 0,
                    Status = lr.Status ?? "Pending",
                    CreatedDate = lr.Loan.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<bool> AddHelpReportAsync(int userId, HelpReportDto helpReportDto)
        {
            var report = new HelpReport
            {
                UserId = userId,
                Message = helpReportDto.Message,
                Status = "Open",
                CreatedDate = DateTime.UtcNow
            };
            _context.HelpReports.Add(report);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddFeedbackAsync(int userId, AddFeedbackDto feedbackDto)
        {
            var customerId = await GetCustomerIdByUserIdAsync(userId);
            if (customerId == null) return false;

            var feedback = new Feedback
            {
                CustomerId = customerId,
                QuestionId = feedbackDto.QuestionId,
                Answer = feedbackDto.Answer
            };
            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
