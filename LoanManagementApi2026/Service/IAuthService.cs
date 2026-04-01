using LoanManagementApi2026.DTOs;

namespace LoanManagementApi2026.Service
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(LoginDto loginDto);
        Task<bool> RegisterAsync(RegisterDto registerDto);
    }
}
