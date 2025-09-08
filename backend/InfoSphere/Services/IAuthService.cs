using InfoSphere.DTOs;

namespace InfoSphere.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAdminAsync(LoginRequest request);
        Task<LoginResponse?> LoginEmployeeAsync(LoginRequest request);
        Task<bool> ValidateTokenAsync(string token);
        Task<UserInfo?> GetUserFromTokenAsync(string token);
        Task<bool> BootstrapFirstAdminAsync(string email, string password, string fullName);
    }
}

