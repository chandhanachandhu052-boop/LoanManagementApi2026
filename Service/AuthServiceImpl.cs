using LoanManagementApi2026.DTOs;
using LoanManagementApi2026.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace LoanManagementApi2026.Service
{
    public class AuthServiceImpl : IAuthService
    {
        private readonly Lmsv2026Context _context;
        private readonly IConfiguration _configuration;

        public AuthServiceImpl(Lmsv2026Context context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<string?> LoginAsync(LoginDto loginDto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .SingleOrDefaultAsync(u => u.Email == loginDto.Email);

            bool isPasswordValid = false;
            try
            {
                isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // Fallback for plain text seeded passwords from the DB script
                if (user.PasswordHash == loginDto.Password)
                {
                    isPasswordValid = true;
                    
                    // Auto-migrate to secure hash
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(loginDto.Password);
                    await _context.SaveChangesAsync();
                }
            }

            if (!isPasswordValid)
            {
                return null;
            }

            // Check if user is approved (excluding Admin)
            if (user.Role?.RoleName != "Admin" && user.IsApproved != true)
            {
                throw new UnauthorizedAccessException("Your account is not approved yet.");
            }

            // Generate JWT Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyStr = _configuration["Jwt:Key"];
            var key = Encoding.ASCII.GetBytes(keyStr!);
            
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name)
            };

            if (user.Role != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, user.Role.RoleName));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> RegisterAsync(RegisterDto registerDto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
            {
                return false; // Email already exists
            }

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == registerDto.RoleName);
            if (role == null)
            {
                return false; // Role does not exist
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            var user = new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                PasswordHash = passwordHash,
                RoleId = role.RoleId,
                IsApproved = role.RoleName == "Admin" ? true : false,
                CreatedDate = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(); // Save to get UserId

            if (role.RoleName == "Customer")
            {
                var customer = new Customer
                {
                    UserId = user.UserId,
                    Address = registerDto.Address,
                    Phone = registerDto.Phone,
                    Income = registerDto.Income
                };
                _context.Customers.Add(customer);
            }
            else if (role.RoleName == "Officer")
            {
                var officer = new LoanOfficer
                {
                    UserId = user.UserId,
                    Experience = registerDto.Experience,
                    IsApproved = false
                };
                _context.LoanOfficers.Add(officer);
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
