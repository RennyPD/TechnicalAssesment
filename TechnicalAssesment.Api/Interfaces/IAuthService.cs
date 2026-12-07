using TechnicalAssesment.Api.DTOs;

namespace TechnicalAssesment.Api.Interfaces
{
    public interface IAuthService
    {
        Task<RegisterResponse> RegisterAsync(RegisterRequest request);
        Task<string> LoginAsync(LoginRequest request);
    }
}
