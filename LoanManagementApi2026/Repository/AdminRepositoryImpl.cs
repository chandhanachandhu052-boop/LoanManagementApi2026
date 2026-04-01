using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementApi2026.Repository
{
    public class AdminRepositoryImpl : IAdminRepository
    {
        private readonly Lmsv2026Context _context;

        public AdminRepositoryImpl(Lmsv2026Context context)
        {
            _context = context;
        }

        public async Task<bool> AddFeedbackQuestionAsync(CreateFeedbackQuestionDto dto)
        {
            _context.FeedbackQuestions.Add(new FeedbackQuestion { QuestionText = dto.QuestionText });
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveCustomerAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null || user.RoleId != 2) return false;

            user.IsApproved = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveOfficerAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null || user.RoleId != 3) return false;

            user.IsApproved = true;

            var officer = await _context.LoanOfficers.FirstOrDefaultAsync(o => o.UserId == userId);
            if (officer != null) officer.IsApproved = true;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignBackgroundVerificationAsync(AssignVerificationDto dto)
        {
            var loan = await _context.Loans.FindAsync(dto.LoanId);
            if (loan == null) return false;

            var verification = new BackgroundVerification
            {
                LoanId = dto.LoanId,
                OfficerId = dto.OfficerId,
                Status = "Assigned",
                Remarks = dto.Remarks,
                VerifiedDate = DateTime.UtcNow
            };
            
            _context.BackgroundVerifications.Add(verification);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignLoanVerificationAsync(AssignVerificationDto dto)
        {
            var loan = await _context.Loans.FindAsync(dto.LoanId);
            if (loan == null) return false;

            var verification = new LoanVerification
            {
                LoanId = dto.LoanId,
                OfficerId = dto.OfficerId,
                Status = "Assigned",
                Remarks = dto.Remarks,
                VerifiedDate = DateTime.UtcNow
            };
            
            _context.LoanVerifications.Add(verification);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<BackgroundVerification>> GetBackgroundVerificationsAsync()
        {
            return await _context.BackgroundVerifications.Include(v => v.Loan).Include(v => v.Officer).ThenInclude(o => o!.User).ToListAsync();
        }

        public async Task<IEnumerable<Feedback>> GetCustomerFeedbacksAsync()
        {
            return await _context.Feedbacks.Include(f => f.Customer).ThenInclude(c => c!.User).Include(f => f.Question).ToListAsync();
        }

        public async Task<IEnumerable<Customer>> GetCustomersAsync()
        {
            return await _context.Customers.Include(c => c.User).ToListAsync();
        }

        public async Task<IEnumerable<FeedbackQuestion>> GetFeedbackQuestionsAsync()
        {
            return await _context.FeedbackQuestions.ToListAsync();
        }

        public async Task<IEnumerable<HelpReport>> GetHelpReportsAsync()
        {
            return await _context.HelpReports.Include(hr => hr.User).ToListAsync();
        }

        public async Task<IEnumerable<LoanRequest>> GetLoanRequestsAsync()
        {
            return await _context.LoanRequests
                .Include(lr => lr.Loan).ThenInclude(l => l!.Customer).ThenInclude(c => c!.User)
                .Include(lr => lr.AssignedOfficer).ThenInclude(o => o!.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanVerification>> GetLoanVerificationsAsync()
        {
            return await _context.LoanVerifications.Include(v => v.Loan).Include(v => v.Officer).ThenInclude(o => o!.User).ToListAsync();
        }

        public async Task<IEnumerable<LoanOfficer>> GetOfficersAsync()
        {
            return await _context.LoanOfficers.Include(o => o.User).ToListAsync();
        }

        public async Task<bool> UpdateHelpReportAsync(int reportId, string status)
        {
            var report = await _context.HelpReports.FindAsync(reportId);
            if (report == null) return false;

            report.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
