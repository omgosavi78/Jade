using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using InfoSphere.Data;
using InfoSphere.DTOs;
using InfoSphere.Models;

namespace InfoSphere.Services
{
    public class AuthService : IAuthService
    {
        private readonly InfoSphereContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(InfoSphereContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<LoginResponse?> LoginAdminAsync(LoginRequest request)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Email == request.Email && a.IsActive);

            if (admin == null || !BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
            {
                return null;
            }

            // Update last login
            admin.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(admin.AdminId, admin.Email, admin.FullName, "admin", admin.Role);

            return new LoginResponse
            {
                Token = token,
                User = new UserInfo
                {
                    Id = admin.AdminId,
                    Email = admin.Email,
                    FullName = admin.FullName,
                    Type = "admin",
                    Role = admin.Role
                }
            };
        }

        public async Task<LoginResponse?> LoginEmployeeAsync(LoginRequest request)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == request.Email && e.IsActive);

            if (employee == null || !BCrypt.Net.BCrypt.Verify(request.Password, employee.PasswordHash))
            {
                return null;
            }

            // Update last login and activity
            employee.LastLoginAt = DateTime.UtcNow;
            employee.LastActiveAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Log activity
            var activity = new EmployeeActivity
            {
                EmployeeId = employee.EmployeeId,
                ActivityType = "login",
                OccurredAt = DateTime.UtcNow
            };
            _context.EmployeeActivities.Add(activity);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(employee.EmployeeId, employee.Email, employee.FullName, "employee", null);

            return new LoginResponse
            {
                Token = token,
                User = new UserInfo
                {
                    Id = employee.EmployeeId,
                    Email = employee.Email,
                    FullName = employee.FullName,
                    Type = "employee",
                    Department = employee.Department
                }
            };
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!);
                
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["JwtSettings:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _configuration["JwtSettings:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<UserInfo?> GetUserFromTokenAsync(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwt = tokenHandler.ReadJwtToken(token);

                var userId = long.Parse(jwt.Claims.First(x => x.Type == "sub").Value);
                var email = jwt.Claims.First(x => x.Type == "email").Value;
                var type = jwt.Claims.First(x => x.Type == "type").Value;

                if (type == "admin")
                {
                    var admin = await _context.Admins.FindAsync(userId);
                    if (admin == null || !admin.IsActive) return null;

                    return new UserInfo
                    {
                        Id = admin.AdminId,
                        Email = admin.Email,
                        FullName = admin.FullName,
                        Type = "admin",
                        Role = admin.Role
                    };
                }
                else if (type == "employee")
                {
                    var employee = await _context.Employees.FindAsync(userId);
                    if (employee == null || !employee.IsActive) return null;

                    return new UserInfo
                    {
                        Id = employee.EmployeeId,
                        Email = employee.Email,
                        FullName = employee.FullName,
                        Type = "employee",
                        Department = employee.Department
                    };
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        private string GenerateJwtToken(long userId, string email, string fullName, string type, string? role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!);
            var expiryHours = int.Parse(_configuration["JwtSettings:ExpiryInHours"]!);

            var claims = new List<Claim>
            {
                new Claim("sub", userId.ToString()),
                new Claim("email", email),
                new Claim("full_name", fullName),
                new Claim("type", type)
            };

            if (!string.IsNullOrEmpty(role))
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims, "jwt"),
                Expires = DateTime.UtcNow.AddHours(expiryHours),
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> BootstrapFirstAdminAsync(string email, string password, string fullName)
        {
            // Only allow bootstrap if no admins exist
            if (await _context.Admins.AnyAsync())
            {
                return false;
            }

            var hashed = BCrypt.Net.BCrypt.HashPassword(password);
            var admin = new Admin
            {
                Email = email,
                PasswordHash = hashed,
                FullName = fullName,
                Role = "super_admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

