namespace LoanManagementApi2026.DTOs
{
    public class LoginDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class RegisterDto
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string RoleName { get; set; } = null!; // "Admin", "Customer", "Officer"
        
        // Additional customer fields
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public decimal? Income { get; set; }

        // Additional officer fields
        public int? Experience { get; set; }
    }
}
