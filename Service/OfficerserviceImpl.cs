using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Models;
using LoanManagementApi2026.Repository;

namespace LoanManagementApi2026.Service
{
    public class OfficerserviceImpl : IOfficerService
    {
        private readonly IOfficerRepository _repository;

        public OfficerserviceImpl(IOfficerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<BackgroundVerification>> GetBackgroundVerificationsAsync(int userId)
            => await _repository.GetBackgroundVerificationsAsync(userId);

        public async Task<IEnumerable<LoanVerification>> GetLoanVerificationsAsync(int userId)
            => await _repository.GetLoanVerificationsAsync(userId);

        public async Task<bool> UpdateBackgroundVerificationAsync(int verificationId, int userId, UpdateVerificationStatusDto dto)
            => await _repository.UpdateBackgroundVerificationAsync(verificationId, userId, dto);

        public async Task<bool> UpdateLoanVerificationAsync(int verificationId, int userId, UpdateVerificationStatusDto dto)
            => await _repository.UpdateLoanVerificationAsync(verificationId, userId, dto);
    }
}
