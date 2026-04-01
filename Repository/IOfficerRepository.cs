using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Models;

namespace LoanManagementApi2026.Repository
{
    public interface IOfficerRepository
    {
        Task<IEnumerable<BackgroundVerification>> GetBackgroundVerificationsAsync(int userId);
        Task<IEnumerable<LoanVerification>> GetLoanVerificationsAsync(int userId);
        Task<bool> UpdateBackgroundVerificationAsync(int verificationId, int userId, UpdateVerificationStatusDto dto);
        Task<bool> UpdateLoanVerificationAsync(int verificationId, int userId, UpdateVerificationStatusDto dto);
    }
}
