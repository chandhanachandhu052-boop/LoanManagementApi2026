using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementApi2026.Repository
{
    public class OfficerRepositoryImpl : IOfficerRepository
    {
        private readonly Lmsv2026Context _context;

        public OfficerRepositoryImpl(Lmsv2026Context context)
        {
            _context = context;
        }

        private async Task<int?> GetOfficerIdByUserIdAsync(int userId)
        {
            var officer = await _context.LoanOfficers.FirstOrDefaultAsync(o => o.UserId == userId);
            return officer?.OfficerId;
        }

        public async Task<IEnumerable<BackgroundVerification>> GetBackgroundVerificationsAsync(int userId)
        {
            var officerId = await GetOfficerIdByUserIdAsync(userId);
            if (officerId == null) return new List<BackgroundVerification>();

            return await _context.BackgroundVerifications
                .Include(v => v.Loan).ThenInclude(l => l!.Customer)
                .Where(v => v.OfficerId == officerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanVerification>> GetLoanVerificationsAsync(int userId)
        {
            var officerId = await GetOfficerIdByUserIdAsync(userId);
            if (officerId == null) return new List<LoanVerification>();

            return await _context.LoanVerifications
                .Include(v => v.Loan).ThenInclude(l => l!.Customer)
                .Where(v => v.OfficerId == officerId)
                .ToListAsync();
        }

        public async Task<bool> UpdateBackgroundVerificationAsync(int verificationId, int userId, UpdateVerificationStatusDto dto)
        {
            var officerId = await GetOfficerIdByUserIdAsync(userId);
            if (officerId == null) return false;

            var verification = await _context.BackgroundVerifications
                .FirstOrDefaultAsync(v => v.VerificationId == verificationId && v.OfficerId == officerId);
            
            if (verification == null) return false;

            verification.Status = dto.Status;
            verification.Remarks = dto.Remarks;
            verification.VerifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateLoanVerificationAsync(int verificationId, int userId, UpdateVerificationStatusDto dto)
        {
            var officerId = await GetOfficerIdByUserIdAsync(userId);
            if (officerId == null) return false;

            var verification = await _context.LoanVerifications
                .FirstOrDefaultAsync(v => v.LoanVerificationId == verificationId && v.OfficerId == officerId);
            
            if (verification == null) return false;

            verification.Status = dto.Status;
            verification.Remarks = dto.Remarks;
            verification.VerifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
